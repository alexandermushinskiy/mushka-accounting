using System;
using Mediator;

namespace Mushka.Application.Expenses.Queries.GetExpenseDetails;

public sealed record GetExpenseDetailsQuery(Guid ExpenseId) : IQuery<ExpenseDetailsReadModel>;
