using System;
using Mediator;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Commands;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    string Sku,
    decimal Price,
    string? Size,
    KnitType? KnitType = null,
    int? Height = null) : ICommand;
