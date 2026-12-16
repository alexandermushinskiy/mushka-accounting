using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Supplies.Commands;

/// <summary>
/// Handles supply commands. Stock is not touched here: the Supply aggregate raises
/// SupplyRecorded / SupplyRevised / SupplyDeleted, and <c>SupplyEventHandler</c> updates stock
/// inside the same unit of work.
/// </summary>
public sealed class SupplyCommandHandler :
    ICommandHandler<CreateSupplyCommand>,
    ICommandHandler<UpdateSupplyCommand>,
    ICommandHandler<DeleteSupplyCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISupplyRepository _supplyRepository;
    private readonly IGuidProvider _guidProvider;

    public SupplyCommandHandler(
        IUnitOfWork unitOfWork,
        ISupplyRepository supplyRepository,
        IGuidProvider guidProvider)
    {
        _unitOfWork = unitOfWork;
        _supplyRepository = supplyRepository;
        _guidProvider = guidProvider;
    }

    public async ValueTask<Unit> Handle(CreateSupplyCommand command, CancellationToken cancellationToken)
    {
        var data = command.Supply;

        var supply = new Supply(
            _guidProvider.NewGuid(),
            data.SupplierId,
            data.Description,
            data.RequestDate,
            data.ReceivedDate,
            data.CostMethod,
            ConvertToLines(command.Lines),
            ConvertToPayment(data.Prepayment, data.PrepaymentMethod),
            ConvertToPayment(data.DeliveryCost, data.DeliveryCostMethod),
            ConvertToFee(data.BankFee),
            data.Notes);

        await _supplyRepository.InsertAsync(supply, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateSupplyCommand command, CancellationToken cancellationToken)
    {
        var supply = await GetSupply(command.Id, cancellationToken);
        var data = command.Supply;

        supply.Update(
            data.SupplierId,
            data.Description,
            data.RequestDate,
            data.ReceivedDate,
            data.CostMethod,
            ConvertToLines(command.Lines),
            ConvertToPayment(data.Prepayment, data.PrepaymentMethod),
            ConvertToPayment(data.DeliveryCost, data.DeliveryCostMethod),
            ConvertToFee(data.BankFee),
            data.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(DeleteSupplyCommand command, CancellationToken cancellationToken)
    {
        var supply = await GetSupply(command.Id, cancellationToken);
        supply.Delete();

        _supplyRepository.Delete(supply);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<Supply> GetSupply(Guid supplyId, CancellationToken cancellationToken)
    {
        var supply = await _supplyRepository.GetByIdAsync(supplyId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(supply, SupplyErrors.SupplyNotFound);

        return supply!;
    }

    private static List<SupplyLine> ConvertToLines(IEnumerable<SupplyLineData>? lines) =>
        (lines ?? Enumerable.Empty<SupplyLineData>())
            .Select(line => new SupplyLine(
                new Sku(line.Sku),
                new Quantity(line.Quantity),
                new Money(line.UnitPrice),
                new Money(line.CostPrice)))
            .ToList();

    // Legacy clients send "no payment" as null or 0: in the domain that is no payment at all.
    private static Payment? ConvertToPayment(decimal? amount, PaymentMethod? method)
    {
        if (amount is null or <= 0)
        {
            return null;
        }

        if (method is null)
        {
            throw new ApplicationValidationException("A payment method is required when a payment amount is set.");
        }

        return new Payment(new Money(amount.Value), method.Value);
    }

    private static Money? ConvertToFee(decimal? fee) =>
        fee is null ? null : new Money(fee.Value);
}
