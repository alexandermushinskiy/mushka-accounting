using Mediator;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Commands;

public sealed record CreateProductCommand(
    string Name,
    string? Description,
    ProductType Type,
    string Sku,
    decimal Price,
    string? Size,
    KnitType? KnitType = null,
    int? Height = null) : ICommand;
