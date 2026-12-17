using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Domain.Finance.Expenses;

namespace Mushka.Application.Expenses.Queries.GetExpenses;

public sealed class GetExpensesQueryHandler : IQueryHandler<GetExpensesQuery, IReadOnlyCollection<ExpenseListItemReadModel>>
{
    private readonly IExpenseRepository _expenseRepository;

    public GetExpensesQueryHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async ValueTask<IReadOnlyCollection<ExpenseListItemReadModel>> Handle(GetExpensesQuery query, CancellationToken cancellationToken)
    {
        var expenses = (await _expenseRepository.GetListAsync(cancellationToken: cancellationToken))
            .OrderBy(expense => expense.ExpenseDate)
            .ToList();

        var readModels = expenses.Select(ToReadModel).ToList();
        return readModels;
    }

    private static ExpenseListItemReadModel ToReadModel(Expense expense) =>
        new ExpenseListItemReadModel(
            expense.Id,
            expense.ExpenseDate,
            expense.Category,
            expense.Purpose,
            expense.Amount.Value,
            expense.SupplierName);
}
