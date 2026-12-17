using Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Application.Exceptions;
using Mushka.Domain.Sales.Exhibitions.Events;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Inventory.StockItems;

namespace Mushka.Application.Exhibitions.Events;

/// <summary>
/// Keeps stock in sync with exhibition sales. Runs inside the same unit of work as the exhibition change.
/// </summary>
public sealed class ExhibitionEventHandler :
    INotificationHandler<ExhibitionRecorded>,
    INotificationHandler<ExhibitionRevised>,
    INotificationHandler<ExhibitionDeleted>
{
    private readonly IStockItemRepository _stockItemRepository;

    public ExhibitionEventHandler(IStockItemRepository stockItemRepository)
    {
        _stockItemRepository = stockItemRepository;
    }

    public async ValueTask Handle(ExhibitionRecorded notification, CancellationToken cancellationToken)
    {
        foreach (var line in notification.Lines)
        {
            var stockItem = await GetStockItem(line.Sku, cancellationToken);
            stockItem.Sell(line.Quantity);
        }
    }

    public async ValueTask Handle(ExhibitionRevised notification, CancellationToken cancellationToken)
    {
        var before = notification.Previous.ToDictionary(l => l.Sku, l => l.Quantity.Value);
        var after = notification.Current.ToDictionary(l => l.Sku, l => l.Quantity.Value);

        foreach (var sku in before.Keys.Union(after.Keys))
        {
            var delta = after.GetValueOrDefault(sku) - before.GetValueOrDefault(sku);
            if (delta == 0)
            {
                continue;
            }

            var stockItem = await GetStockItem(sku, cancellationToken);
            var quantity = new Quantity(Math.Abs(delta));
            if (delta > 0)
            {
                stockItem.Sell(quantity);
            }
            else
            {
                stockItem.Return(quantity);
            }
        }
    }

    public async ValueTask Handle(ExhibitionDeleted notification, CancellationToken cancellationToken)
    {
        foreach (var line in notification.Lines)
        {
            var stockItem = await GetStockItem(line.Sku, cancellationToken);
            stockItem.Return(line.Quantity);
        }
    }

    private async Task<StockItem> GetStockItem(Sku sku, CancellationToken cancellationToken)
    {
        var stockItem = await _stockItemRepository.GetBySkuAsync(sku, cancellationToken);
        EntityNotFoundException.ThrowIfNull(stockItem, $"Stock item with SKU {sku} is not found.");

        return stockItem!;
    }
}
