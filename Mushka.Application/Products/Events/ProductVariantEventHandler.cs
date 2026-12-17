using Mediator;
using Mushka.Domain.Catalog.Products.Events;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Products.Events;

/// <summary>
/// Keeps a stock item for every product variant. Runs inside the same unit of work as the product change.
/// </summary>
public sealed class ProductVariantEventHandler :
    INotificationHandler<ProductVariantAdded>,
    INotificationHandler<ProductVariantUpdated>
{
    private readonly IGuidProvider _guidProvider;
    private readonly IStockItemRepository _stockItemRepository;

    public ProductVariantEventHandler(
        IGuidProvider guidProvider,
        IStockItemRepository stockItemRepository)
    {
        _guidProvider = guidProvider;
        _stockItemRepository = stockItemRepository;
    }

    public ValueTask Handle(ProductVariantAdded notification, CancellationToken cancellationToken) =>
        EnsureStockItem(notification.Sku, cancellationToken);

    // Stock items are keyed by SKU, which never changes, so for an update we only make sure the stock item exists
    // (e.g. for variants created before stock items were introduced).
    public ValueTask Handle(ProductVariantUpdated notification, CancellationToken cancellationToken) =>
        EnsureStockItem(notification.Sku, cancellationToken);

    private async ValueTask EnsureStockItem(Sku sku, CancellationToken cancellationToken)
    {
        if (await _stockItemRepository.ExistsAsync(sku, cancellationToken))
        {
            return;
        }

        await _stockItemRepository.InsertAsync(new StockItem(_guidProvider.NewGuid(), sku), cancellationToken);
    }
}
