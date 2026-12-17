using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Providers;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Inventory.StockItems;

namespace Mushka.Application.Orders.Queries.GetDefaultProducts;

public sealed class GetDefaultOrderProductsQueryHandler : IQueryHandler<GetDefaultOrderProductsQuery, IReadOnlyCollection<DefaultOrderProductReadModel>>
{
    // Ids of the postcard and the package variants (variants keep the ids of the legacy products).
    private static readonly Guid PostcardId = Guid.Parse("07DF9000-2680-43E7-BA2C-D4F0C48A8CB5");
    private static readonly Guid PackageId = Guid.Parse("A6BBAD88-3820-4972-8AE9-FC931A62A1E7");
    private static readonly Guid[] DefaultVariantIds = { PostcardId, PackageId };

    private readonly IProductRepository _productRepository;
    private readonly IStockItemRepository _stockItemRepository;
    private readonly ICostPriceProvider _costPriceProvider;

    public GetDefaultOrderProductsQueryHandler(
        IProductRepository productRepository,
        IStockItemRepository stockItemRepository,
        ICostPriceProvider costPriceProvider)
    {
        _productRepository = productRepository;
        _stockItemRepository = stockItemRepository;
        _costPriceProvider = costPriceProvider;
    }

    public async ValueTask<IReadOnlyCollection<DefaultOrderProductReadModel>> Handle(
        GetDefaultOrderProductsQuery query,
        CancellationToken cancellationToken)
    {
        // TODO: add new read-only repo (Dapper) to get default product variants by SKU
        var products = await _productRepository.GetListAsync(
            product => product.Variants.Any(variant => DefaultVariantIds.Contains(variant.Id)),
            cancellationToken);

        var variants = products
            .SelectMany(product => product.Variants
                .Where(variant => DefaultVariantIds.Contains(variant.Id))
                .Select(variant => (Product: product, Variant: variant)))
            .OrderBy(item => Array.IndexOf(DefaultVariantIds, item.Variant.Id))
            .ToList();

        var skus = variants.Select(item => item.Variant.Sku).ToList();
        var stockItems = skus.Count == 0
            ? Enumerable.Empty<StockItem>()
            : await _stockItemRepository.GetListAsync(stockItem => skus.Contains(stockItem.Sku), cancellationToken);
        var onHandBySku = stockItems.ToDictionary(stockItem => stockItem.Sku, stockItem => stockItem.OnHand.Value);

        var lines = new List<DefaultOrderLine>();
        foreach (var (product, variant) in variants)
        {
            // Only what is in stock is offered.
            if (!onHandBySku.TryGetValue(variant.Sku, out var onHand) || onHand <= 0)
            {
                continue;
            }

            var costPrice = await _costPriceProvider.CalculateAsync(variant.Sku, onHand, cancellationToken);
            lines.Add(new DefaultOrderLine(product, variant, 1, costPrice));
        }

        return lines.Select(ToProduct).ToList();
    }

    private static DefaultOrderProductReadModel ToProduct(DefaultOrderLine line) =>
        new DefaultOrderProductReadModel(
            line.Variant.Sku.Value,
            line.Product.Name,
            line.Variant.SizeName,
            line.Quantity,
            0,
            line.CostPrice);
}
