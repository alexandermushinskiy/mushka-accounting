using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Supplies;

/// <summary>
/// Error codes the client relies on (camelCase).
/// </summary>
public static class SupplyErrors
{
    public static readonly Error SupplyNotFound = new("supplyNotFound", "The supply is not found.");
}