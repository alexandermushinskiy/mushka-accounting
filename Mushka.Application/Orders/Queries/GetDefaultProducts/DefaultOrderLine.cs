using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Orders.Queries.GetDefaultProducts;

/// <summary>A product variant that is pre-filled into every new order, with the quantity and cost price to start from.</summary>
public sealed record DefaultOrderLine(Product Product, ProductVariant Variant, int Quantity, decimal CostPrice);
