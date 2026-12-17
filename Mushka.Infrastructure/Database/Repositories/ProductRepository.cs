using Mushka.Domain.Catalog.Products;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Infrastructure.Database.Repositories;

internal class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }

    public Task<bool> SkuExistsAsync(Sku sku, Guid? exceptProductId = null, CancellationToken cancellationToken = default)
    {
        return AnyAsync(
            p => p.Id != exceptProductId && p.Variants.Any(v => v.Sku == sku),
            cancellationToken);
    }
}
