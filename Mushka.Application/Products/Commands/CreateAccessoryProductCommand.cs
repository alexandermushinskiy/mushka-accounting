using Mediator;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Commands;

public sealed record CreateAccessoryProductCommand(
    string Name,
    string? Description,
    ProductType Type,
    string Sku,
    decimal Price) : ICommand;
