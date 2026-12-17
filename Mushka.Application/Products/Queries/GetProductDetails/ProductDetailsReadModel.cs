using System;
using System.Collections.Generic;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Queries.GetProductDetails;

public sealed record ProductDetailsReadModel(
    Guid Id,
    string Name,
    string? Description,
    string Type,
    bool IsSizeRequired,
    bool IsArchival,
    KnitType? KnitType,
    int? Height,
    IEnumerable<ProductVariantReadModel> Variants);

public sealed record ProductVariantReadModel(
    string Sku,
    string? SizeName,
    decimal Price,
    bool IsActive,
    bool IsArchival);