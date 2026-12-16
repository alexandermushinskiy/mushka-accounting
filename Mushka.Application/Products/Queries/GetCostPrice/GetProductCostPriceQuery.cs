using Mediator;

namespace Mushka.Application.Products.Queries.GetCostPrice;

/// <summary>Cost price of a product variant by its SKU. SKUs are unique across all products, so no product id is needed.</summary>
public sealed record GetProductCostPriceQuery(string Sku, int ProductsCount) : IQuery<GetProductCostPriceReadModel>;
