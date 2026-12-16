namespace Mushka.Application.Analytics.Queries.GetPopularProducts;

public sealed record PopularProductReadModel(
    string Name,
    string? SizeName,
    string VendorCode,
    int Quantity);
