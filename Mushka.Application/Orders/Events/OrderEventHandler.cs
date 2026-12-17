using Mediator;
using Mushka.Application.Exceptions;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Sales.Orders.Events;
using Mushka.Domain.SharedKernel.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Orders.Events;

/// <summary>
/// Keeps stock in sync with orders. Runs inside the same unit of work as the order change.
/// </summary>
public sealed class OrderEventHandler :
    INotificationHandler<OrderRecorded>,
    INotificationHandler<OrderRevised>,
    INotificationHandler<OrderDeleted>
{
    private readonly IStockItemRepository _stockItemRepository;

    public OrderEventHandler(IStockItemRepository stockItemRepository)
    {
        _stockItemRepository = stockItemRepository;
    }

    public async ValueTask Handle(OrderRecorded notification, CancellationToken cancellationToken)
    {
        foreach (var line in notification.Lines)
        {
            var stockItem = await GetStockItem(line.Sku, cancellationToken);
            stockItem.Sell(line.Quantity);
        }
    }

    public async ValueTask Handle(OrderRevised notification, CancellationToken cancellationToken)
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

    public async ValueTask Handle(OrderDeleted notification, CancellationToken cancellationToken)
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
        EntityNotFoundException.ThrowIfNull(stockItem, $"Stock item with SKU {sku} is not found");

        return stockItem!;
    }
}
