using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Supplies;

namespace Mushka.Application.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductListItemReadModel>>
{
    private readonly IProductRepository _productRepository;
    private readonly IStockItemRepository _stockItemRepository;
    private readonly ISupplyRepository _supplyRepository;

    public GetProductsQueryHandler(
        IProductRepository productRepository,
        IStockItemRepository stockItemRepository,
        ISupplyRepository supplyRepository)
    {
        _productRepository = productRepository;
        _stockItemRepository = stockItemRepository;
        _supplyRepository = supplyRepository;
    }

    public async ValueTask<IReadOnlyList<ProductListItemReadModel>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetListAsync(cancellationToken: cancellationToken);
        var stockBySku = await GetQuantityInStock(cancellationToken);
        var deliveriesBySku = await GetDeliveriesCount(cancellationToken);

        return products
            .OrderBy(p => p.Name)
            .SelectMany(product => product.Variants.Select(variant =>
            {
                var quantityInStock = stockBySku.GetValueOrDefault(variant.Sku.Value, 0);
                var deliveriesCount = deliveriesBySku.GetValueOrDefault(variant.Sku.Value, 0);
                return ToReadModel(product, variant, quantityInStock, deliveriesCount);
            }))
            .ToList();
    }

    private async Task<Dictionary<string, int>> GetQuantityInStock(CancellationToken cancellationToken)
    {
        var stockItems = await _stockItemRepository.GetListAsync(cancellationToken: cancellationToken);
        var stockBySku = stockItems
            .GroupBy(s => s.Sku.Value)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.OnHand.Value));
        return stockBySku;
    }

    private async Task<Dictionary<string, int>> GetDeliveriesCount(CancellationToken cancellationToken)
    {
        var supplies = await _supplyRepository.GetListAsync(cancellationToken: cancellationToken);
        var deliveriesBySku = supplies
            .SelectMany(supply => supply.Lines.Select(l => l.Sku.Value).Distinct())
            .GroupBy(sku => sku)
            .ToDictionary(g => g.Key, g => g.Count());
        return deliveriesBySku;
    }

    private static ProductListItemReadModel ToReadModel(Product product, ProductVariant variant, int quantityInStock, int deliveriesCount)
    {
        return new ProductListItemReadModel(
            ProductId: product.Id,
            VariantId: variant.Id,
            Sku: variant.Sku.Value,
            Name: product.Name,
            Type: product.Type,
            Size: variant.SizeName,
            QuantityInStock: quantityInStock,
            DeliveriesCount: deliveriesCount);
    }
}
