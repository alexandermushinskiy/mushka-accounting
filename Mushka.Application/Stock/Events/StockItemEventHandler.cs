using Mediator;
using Microsoft.Extensions.Logging;
using Mushka.Domain.Inventory.StockItems.Events;
using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Stock.Events;

public sealed class StockItemEventHandler :
    INotificationHandler<StockReceived>,
    INotificationHandler<StockShipped>,
    INotificationHandler<LowStockReached>,
    INotificationHandler<StockReceiptReversed>
{
    private readonly ILogger _logger;

    public StockItemEventHandler(ILogger<StockItemEventHandler> logger)
    {
        _logger = logger;
    }

    public ValueTask Handle(StockReceived notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stock received for SKU {Sku}: {Quantity}", notification.Sku, notification.Quantity);
        
        return ValueTask.CompletedTask;
    }

    public ValueTask Handle(StockShipped notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stock shipped for SKU {Sku}: {Quantity}", notification.Sku, notification.Quantity);

        return ValueTask.CompletedTask;
    }

    public ValueTask Handle(LowStockReached notification, CancellationToken cancellationToken)
    {
        _logger.LogWarning("Low stock reached for SKU {Sku}: {Quantity}", notification.Sku, notification.Quantity);

        return ValueTask.CompletedTask;
    }

    public ValueTask Handle(StockReceiptReversed notification, CancellationToken cancellationToken)
    {
        _logger.LogWarning("Stock receipt reversed for SKU {Sku}: {Quantity}", notification.Sku, notification.Quantity);

        return ValueTask.CompletedTask;
    }
}
