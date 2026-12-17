using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.CorporateOrders;

/// <summary>
/// Error codes the client relies on (camelCase).
/// </summary>
public static class CorporateOrderErrors
{
    public static readonly Error CorporateOrderNotFound = new("corporateOrderNotFound", "The corporate order is not found.");

    public static readonly Error CorporateOrderNumberExist = new("corporateOrderNumberExist", "A corporate order with this number already exists.");
}