using System;
using System.Collections.Generic;

namespace Mushka.Application.Products.Queries.GetProductDetails;

public sealed record ProductDetailsReadModel(
    Guid Id,
    string Name,
    string? Description,
    string Type,
    bool IsSizeRequired,
    bool IsArchival,
    IEnumerable<ProductVariantReadModel> Variants);

public sealed record ProductVariantReadModel(
    Guid Id,
    string Sku,
    string? SizeName,
    decimal Price,
    bool IsActive,
    bool IsArchival);