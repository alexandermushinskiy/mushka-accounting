using System;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Expenses.Commands;

public sealed record ExpenseData(
    DateTime ExpenseDate,
    ExpenseCategory Category,
    string Purpose,
    decimal Amount,
    PaymentMethod PaymentMethod,
    string SupplierName,
    string Notes);