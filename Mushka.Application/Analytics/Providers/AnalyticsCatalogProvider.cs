using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Analytics.Providers;

public sealed class AnalyticsCatalogProvider : IAnalyticsCatalogProvider
{
    private static readonly ProductType[] Tracked =
    [
        ProductType.Socks,
        ProductType.KneeHighs,
        ProductType.Stockings
    ];

    private readonly IProductRepository _productRepository;

    public AnalyticsCatalogProvider(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public IReadOnlyCollection<ProductType> TrackedTypes => Tracked;

    public async Task<IReadOnlyDictionary<string, TrackedVariant>> GetTrackedVariantsAsync(CancellationToken cancellationToken)
    {
        var types = Tracked;
        var products = await _productRepository.GetListAsync(product => types.Contains(product.Type), cancellationToken);

        return products
            .SelectMany(product => product.Variants.Select(variant => (Product: product, Variant: variant)))
            .GroupBy(item => item.Variant.Sku.Value)
            .ToDictionary(
                group => group.Key,
                group =>
                {
                    var (product, variant) = group.First();
                    return new TrackedVariant(
                        product.Name,
                        variant.SizeName,
                        variant.Sku.Value);
                });
    }
}
