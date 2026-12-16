namespace Mushka.Application.Orders.Queries.GetDefaultProducts;

public sealed record DefaultOrderProductReadModel(
    string Sku,
    string Name,
    string? SizeName,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);
