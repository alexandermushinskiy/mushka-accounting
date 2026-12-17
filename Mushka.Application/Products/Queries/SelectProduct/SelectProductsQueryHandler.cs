using Mediator;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Inventory.StockItems;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Products.Queries.SelectProduct;

public sealed class SelectProductsQueryHandler : IQueryHandler<SelectProductsQuery, IEnumerable<SelectProductReadModel>>
{
    private readonly IProductRepository _productRepository;
    private readonly IStockItemRepository _stockItemRepository;

    public SelectProductsQueryHandler(
        IProductRepository productRepository,
        IStockItemRepository stockItemRepository)
    {
        _productRepository = productRepository;
        _stockItemRepository = stockItemRepository;
    }

    public async ValueTask<IEnumerable<SelectProductReadModel>> Handle(SelectProductsQuery query, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetListAsync(cancellationToken: cancellationToken);
        var stockItems = await _stockItemRepository.GetListAsync(cancellationToken: cancellationToken);
        var quantityBySku = stockItems.ToDictionary(stockItem => stockItem.Sku, stockItem => stockItem.OnHand.Value);

        var variants = products
            .SelectMany(product => product.Variants.Select(variant => new ProductVariantStock(
                product,
                variant,
                quantityBySku.TryGetValue(variant.Sku, out var quantity) ? quantity : 0)))
            .Where(item => !query.InStock || item.Quantity > 0)
            .OrderBy(item => item.Product.Name)
            .ToList();

        return variants.Select(ToReadModel).ToList();
    }

    private static SelectProductReadModel ToReadModel(ProductVariantStock item) =>
        new SelectProductReadModel(
            item.Product.Name,
            item.Variant.Sku.Value,
            item.Variant.Price.Value,
            item.Quantity,
            item.Product.Type.ToString(),
            item.Variant.SizeName);
}
