using System;
using Mediator;

namespace Mushka.Application.Products.Commands;

public sealed record RestoreProductCommand(Guid ProductId, string Sku) : ICommand;
