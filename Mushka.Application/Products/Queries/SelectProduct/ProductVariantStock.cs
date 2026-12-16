using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Queries.SelectProduct;

/// <summary>A sellable variant together with its product and the number of units currently in stock.</summary>
internal sealed record ProductVariantStock(Product Product, ProductVariant Variant, int Quantity);
