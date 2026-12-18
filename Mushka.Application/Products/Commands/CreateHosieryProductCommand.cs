using Mediator;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Commands;

public sealed record CreateHosieryProductCommand(
    string Name,
    string? Description,
    ProductType Type,
    KnitType KnitType,
    int Height,
    string Sku,
    string Size,
    decimal Price) : ICommand;
