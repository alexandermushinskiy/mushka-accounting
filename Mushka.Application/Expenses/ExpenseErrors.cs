using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Expenses;

/// <summary>
/// Error codes the client relies on (camelCase).
/// </summary>
public static class ExpenseErrors
{
    public static readonly Error ExpenseNotFound = new("expenseNotFound", "The expense is not found.");
}