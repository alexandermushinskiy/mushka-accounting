using System;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Expenses.Queries.GetExpenseDetails;

public sealed record ExpenseDetailsReadModel(
    Guid Id,
    DateTime ExpenseDate,
    ExpenseCategory Category,
    string Purpose,
    decimal Amount,
    PaymentMethod PaymentMethod,
    string? Notes,
    string? SupplierName);
