using System;
using Mediator;

namespace Mushka.Application.Products.Commands;

public sealed record ArchiveProductCommand(Guid ProductId, string Sku) : ICommand;
