using System;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Queries.GetProducts;

public sealed record ProductListItemReadModel(
    Guid ProductId,
    Guid VariantId,
    string Sku,
    string Name,
    ProductType Type,
    string? Size,
    int QuantityInStock,
    int DeliveriesCount);
