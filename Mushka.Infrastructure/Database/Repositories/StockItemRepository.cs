using Microsoft.EntityFrameworkCore;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Infrastructure.Database.Repositories;

internal class StockItemRepository : GenericRepository<StockItem>, IStockItemRepository
{
    public StockItemRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }

    public Task<bool> ExistsAsync(Sku sku, CancellationToken cancellationToken = default)
    {
        return AnyAsync(s => s.Sku == sku, cancellationToken);
    }

    public Task<StockItem?> GetBySkuAsync(Sku sku, CancellationToken cancellationToken = default)
    {
        return _dbSet.SingleOrDefaultAsync(s => s.Sku == sku, cancellationToken);
    }
}
