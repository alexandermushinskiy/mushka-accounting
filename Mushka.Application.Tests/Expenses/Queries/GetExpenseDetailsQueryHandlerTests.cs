using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Expenses.Queries.GetExpenseDetails;
using Mushka.Application.Exceptions;
using Mushka.Domain.Finance.Expenses;
using Xunit;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Tests.Expenses.Queries;

public class GetExpenseDetailsQueryHandlerTests
{
    private readonly Mock<IExpenseRepository> _repository;
    private readonly GetExpenseDetailsQueryHandler _handler;

    public GetExpenseDetailsQueryHandlerTests()
    {
        _repository = new Mock<IExpenseRepository>();
        _handler = new GetExpenseDetailsQueryHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_WhenExpenseIsMissing_ThrowsEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        _repository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new GetExpenseDetailsQuery(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Handle_ReturnsConvertedReadModel()
    {
        var expense = new Expense(Guid.NewGuid(), DateTime.UtcNow, ExpenseCategory.Other, "Ads", new Money(1), PaymentMethod.Cash);
        var readModel = new ExpenseDetailsReadModel(expense.Id, expense.ExpenseDate, expense.Category, expense.Purpose, expense.Amount.Value, expense.PaymentMethod, null, null);
        _repository
            .Setup(repository => repository.GetByIdAsync(expense.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expense);

        var actual = await _handler.Handle(new GetExpenseDetailsQuery(expense.Id), CancellationToken.None);

        actual.Should().BeEquivalentTo(readModel);
    }
}