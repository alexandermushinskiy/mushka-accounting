using Mushka.Domain.SharedKernel.Persistence;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Inventory.StockItems;

public interface IStockItemRepository : IGenericRepository<StockItem>
{
    Task<StockItem?> GetBySkuAsync(Sku sku, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Sku sku, CancellationToken cancellationToken = default);
}
