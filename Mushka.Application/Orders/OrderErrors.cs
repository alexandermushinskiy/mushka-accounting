using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Orders;

/// <summary>
/// Error codes the client relies on (camelCase).
/// </summary>
public static class OrderErrors
{
    public static readonly Error OrderNotFound = new("orderNotFound", "The order is not found.");

    public static readonly Error OrderNumberExist = new("orderNumberExist", "An order with this number already exists.");

    // not used yet
    public static readonly Error CustomerPhoneNumberExist = new("customerPhoneNumberExist", "A customer with this phone number already exists.");
}