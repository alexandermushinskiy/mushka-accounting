using System.Collections.Generic;
using Mediator;

namespace Mushka.Application.Expenses.Queries.GetExpenses;

public sealed record GetExpensesQuery : IQuery<IReadOnlyCollection<ExpenseListItemReadModel>>;
