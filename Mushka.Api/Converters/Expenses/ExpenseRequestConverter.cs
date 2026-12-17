using System;
using Mushka.Api.ClientModels.Expense;
using Mushka.Application.Expenses.Commands;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.Converters.Expenses;

public sealed class ExpenseRequestConverter : IExpenseRequestConverter
{
    public CreateExpenseCommand ToCreateCommand(CreateExpenseRequestModel request) =>
        new CreateExpenseCommand(ToExpense(
            request.ExpenseDate,
            request.Category,
            request.Purpose,
            request.Amount,
            request.PaymentMethod,
            request.SupplierName,
            request.Notes));

    public UpdateExpenseCommand ToUpdateCommand(Guid id, UpdateExpenseRequestModel request) =>
        new UpdateExpenseCommand(
            id,
            ToExpense(
                request.ExpenseDate,
                request.Category,
                request.Purpose,
                request.Amount,
                request.PaymentMethod,
                request.SupplierName,
                request.Notes));

    private static ExpenseData ToExpense(
        DateTime expenseDate,
        ExpenseCategory category,
        string purpose,
        decimal amount,
        PaymentMethod paymentMethod,
        string supplierName,
        string notes) =>
        new ExpenseData(expenseDate, category, purpose, amount, paymentMethod, supplierName, notes);
}
