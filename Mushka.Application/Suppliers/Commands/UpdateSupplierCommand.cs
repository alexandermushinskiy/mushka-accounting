using System;
using Mediator;

namespace Mushka.Application.Suppliers.Commands;

public sealed record UpdateSupplierCommand(
    Guid Id,
    SupplierData Supplier) : ICommand;
