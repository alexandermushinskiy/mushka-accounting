using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Expenses.Queries.GetExpenses;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Expenses.Queries;

public class GetExpensesQueryHandlerTests
{
    [Fact]
    public async Task Handle_OrdersExpensesByDate_AndReturnsReadModel()
    {
        var expenses = new[]
        {
            NewExpense("Later", new DateTime(2024, 2, 2)),
            NewExpense("Earlier", new DateTime(2024, 1, 1))
        };
        var repository = new Mock<IExpenseRepository>();
        repository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<Expense, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expenses);
        var handler = new GetExpensesQueryHandler(repository.Object);

        var actual = await handler.Handle(new GetExpensesQuery(), CancellationToken.None);

        actual.Count.Should().Be(2);
        actual.Should().SatisfyRespectively(
            first => first.Purpose.Should().Be("Earlier"),
            second => second.Purpose.Should().Be("Later"));
    }

    private static Expense NewExpense(string purpose, DateTime date) =>
        new Expense(Guid.NewGuid(), date, ExpenseCategory.Other, purpose, new Money(1), PaymentMethod.Cash);
}