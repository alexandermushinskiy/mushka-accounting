using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Suppliers;

/// <summary>
/// Error codes the client relies on (camelCase).
/// </summary>
public static class SupplierErrors
{
    public static readonly Error SupplierNotFound = new("supplierNotFound", "The supplier is not found.");

    public static readonly Error SupplierWithNameExist = new("supplierWithNameExist", "A supplier with this name already exists.");
}