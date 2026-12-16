using Mediator;

namespace Mushka.Application.Suppliers.Commands;

public sealed record CreateSupplierCommand(SupplierData Supplier) : ICommand;
