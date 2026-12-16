using System;
using Mushka.Domain.Finance.Expenses;

namespace Mushka.Application.Expenses.Queries.GetExpenses;

public sealed record ExpenseListItemReadModel(
    Guid Id,
    DateTime ExpenseDate,
    ExpenseCategory Category,
    string Purpose,
    decimal Amount,
    string? SupplierName);
