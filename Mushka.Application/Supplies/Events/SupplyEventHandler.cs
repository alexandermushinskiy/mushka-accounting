using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Exceptions;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Supplies.Events;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Supplies.Events;

/// <summary>
/// Keeps stock in sync with supplies. Runs inside the same unit of work as the supply change.
/// </summary>
public sealed class SupplyEventHandler :
    INotificationHandler<SupplyRecorded>,
    INotificationHandler<SupplyRevised>,
    INotificationHandler<SupplyDeleted>
{
    private readonly IStockItemRepository _stockItemRepository;

    public SupplyEventHandler(IStockItemRepository stockItemRepository)
    {
        _stockItemRepository = stockItemRepository;
    }

    public async ValueTask Handle(SupplyRecorded notification, CancellationToken cancellationToken)
    {
        foreach (var line in notification.Lines)
        {
            var stockItem = await GetStockItem(line.Sku, cancellationToken);
            stockItem.Receive(line.Quantity);
        }
    }

    public async ValueTask Handle(SupplyRevised notification, CancellationToken cancellationToken)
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
                stockItem.Receive(quantity);
            }
            else
            {
                stockItem.ReverseReceipt(quantity);
            }
        }
    }

    public async ValueTask Handle(SupplyDeleted notification, CancellationToken cancellationToken)
    {
        foreach (var line in notification.Lines)
        {
            var stockItem = await GetStockItem(line.Sku, cancellationToken);
            stockItem.ReverseReceipt(line.Quantity);
        }
    }

    private async Task<StockItem> GetStockItem(Sku sku, CancellationToken cancellationToken)
    {
        var stockItem = await _stockItemRepository.GetBySkuAsync(sku, cancellationToken);
        EntityNotFoundException.ThrowIfNull(stockItem, $"Stock item with SKU {sku} is not found");

        return stockItem!;
    }
}
