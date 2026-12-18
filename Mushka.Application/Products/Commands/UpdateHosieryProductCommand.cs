using System;
using Mediator;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Commands;

public sealed record UpdateHosieryProductCommand(
    Guid Id,
    string Name,
    string? Description,
    KnitType KnitType,
    int Height,
    string Sku,
    string Size,
    decimal Price) : ICommand;
