using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Exceptions;
using Mushka.Domain.Finance.Expenses;

namespace Mushka.Application.Expenses.Queries.GetExpenseDetails;

public sealed class GetExpenseDetailsQueryHandler : IQueryHandler<GetExpenseDetailsQuery, ExpenseDetailsReadModel>
{
    private readonly IExpenseRepository _expenseRepository;

    public GetExpenseDetailsQueryHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async ValueTask<ExpenseDetailsReadModel> Handle(GetExpenseDetailsQuery query, CancellationToken cancellationToken)
    {
        var expense = await GetExpense(query.ExpenseId, cancellationToken);
        var readModel = ToReadModel(expense);
        return readModel;
    }

    private async Task<Expense> GetExpense(Guid expenseId, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(expense, ExpenseErrors.ExpenseNotFound);
        return expense!;
    }

    private static ExpenseDetailsReadModel ToReadModel(Expense expense) =>
        new ExpenseDetailsReadModel(
            expense.Id,
            expense.ExpenseDate,
            expense.Category,
            expense.Purpose,
            expense.Amount.Value,
            expense.PaymentMethod,
            expense.SupplierName,
            expense.Notes);
}
