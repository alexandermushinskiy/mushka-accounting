using Mushka.Domain.SharedKernel.Persistence;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Catalog.Products;

public interface IProductRepository : IGenericRepository<Product>
{
    /// <summary>
    /// Global SKU uniqueness check across all products.
    /// When <paramref name="exceptProductId"/> is set, that product is ignored (its own SKUs are not a conflict).
    /// </summary>
    Task<bool> SkuExistsAsync(Sku sku, Guid? exceptProductId = null, CancellationToken cancellationToken = default);
}
