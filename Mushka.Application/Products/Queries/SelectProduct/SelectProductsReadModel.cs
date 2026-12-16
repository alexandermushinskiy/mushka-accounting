namespace Mushka.Application.Products.Queries.SelectProduct;

public sealed record SelectProductReadModel(
    string Name,
    string Sku,
    decimal Price,
    int Quantity,
    string Type,
    string? SizeName);
