using System;
using Mediator;

namespace Mushka.Application.Products.Commands;

public sealed record UpdateAccessoryProductCommand(
    Guid Id,
    string Name,
    string? Description,
    string Sku,
    decimal Price) : ICommand;
