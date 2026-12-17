using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Application.Expenses.Commands;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Expenses.Commands;

public class ExpenseCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IExpenseRepository> _repository;
    private readonly Mock<IGuidProvider> _guidProvider;
    private readonly ExpenseCommandHandler _handler;

    public ExpenseCommandHandlerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _repository = new Mock<IExpenseRepository>();
        _guidProvider = new Mock<IGuidProvider>();

        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(Guid.NewGuid);
        _handler = new ExpenseCommandHandler(_unitOfWork.Object, _repository.Object, _guidProvider.Object);
    }

    [Fact]
    public async Task Create_InsertsExpenseAndSaves()
    {
        Expense inserted = null!;
        _repository
            .Setup(repository => repository.InsertAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
            .Callback<Expense, CancellationToken>((expense, _) => inserted = expense)
            .Returns(Task.CompletedTask);

        await _handler.Handle(new CreateExpenseCommand(SampleData()), CancellationToken.None);

        inserted.Should().NotBeNull();
        inserted.Id.Should().NotBeEmpty();
        inserted.Purpose.Should().Be("Ads");
        inserted.Amount.Value.Should().Be(25m);
        inserted.PaymentMethod.Should().Be(PaymentMethod.Cash);
        inserted.Category.Should().Be(ExpenseCategory.Advertising);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WhenExpenseIsMissing_ThrowsEntityNotFoundException()
    {
        var command = new UpdateExpenseCommand(Guid.NewGuid(), SampleData());
        _repository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_AppliesChangesToStoredExpense_AndSaves()
    {
        var stored = NewExpense();
        _repository
            .Setup(repository => repository.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stored);

        await _handler.Handle(new UpdateExpenseCommand(stored.Id, SampleData()), CancellationToken.None);

        stored.Purpose.Should().Be("Ads");
        stored.Amount.Value.Should().Be(25m);
        stored.SupplierName.Should().Be("Agency");
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WhenAmountIsNotPositive_ThrowsBusinessLogicException()
    {
        var stored = NewExpense();
        _repository
            .Setup(repository => repository.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stored);

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(new UpdateExpenseCommand(stored.Id, SampleData() with { Amount = 0 }), CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Delete_WhenExpenseIsMissing_ThrowsEntityNotFoundException()
    {
        var command = new DeleteExpenseCommand(Guid.NewGuid());
        _repository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _repository.Verify(repository => repository.Delete(It.IsAny<Expense>()), Times.Never);
    }

    [Fact]
    public async Task Delete_DeletesExpenseAndSaves()
    {
        var stored = NewExpense();
        _repository
            .Setup(repository => repository.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stored);

        await _handler.Handle(new DeleteExpenseCommand(stored.Id), CancellationToken.None);

        _repository.Verify(repository => repository.Delete(stored), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static Expense NewExpense() =>
        new Expense(Guid.NewGuid(), new DateTime(2024, 1, 1), ExpenseCategory.Other, "Old", new Money(1), PaymentMethod.LiqPay);

    private static ExpenseData SampleData() =>
        new ExpenseData(new DateTime(2024, 2, 3), ExpenseCategory.Advertising, "Ads", 25m, PaymentMethod.Cash, "Agency", "note");
}