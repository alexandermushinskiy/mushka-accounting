using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Expenses.Commands;

public sealed class ExpenseCommandHandler :
    ICommandHandler<CreateExpenseCommand>,
    ICommandHandler<UpdateExpenseCommand>,
    ICommandHandler<DeleteExpenseCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExpenseRepository _expenseRepository;
    private readonly IGuidProvider _guidProvider;

    public ExpenseCommandHandler(
        IUnitOfWork unitOfWork,
        IExpenseRepository expenseRepository,
        IGuidProvider guidProvider)
    {
        _unitOfWork = unitOfWork;
        _expenseRepository = expenseRepository;
        _guidProvider = guidProvider;
    }

    public async ValueTask<Unit> Handle(CreateExpenseCommand command, CancellationToken cancellationToken)
    {
        var data = command.Expense;

        var expense = new Expense(
            _guidProvider.NewGuid(),
            data.ExpenseDate,
            data.Category,
            data.Purpose,
            new Money(data.Amount),
            data.PaymentMethod,
            data.SupplierName,
            data.Notes);

        await _expenseRepository.InsertAsync(expense, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateExpenseCommand command, CancellationToken cancellationToken)
    {
        var expense = await GetExpense(command.Id, cancellationToken);
        var data = command.Expense;

        expense.Update(
            data.ExpenseDate,
            data.Category,
            data.Purpose,
            new Money(data.Amount),
            data.PaymentMethod,
            data.SupplierName,
            data.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(DeleteExpenseCommand command, CancellationToken cancellationToken)
    {
        var expense = await GetExpense(command.Id, cancellationToken);

        _expenseRepository.Delete(expense);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<Expense> GetExpense(Guid expenseId, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(expense, ExpenseErrors.ExpenseNotFound);
        return expense!;
    }
}