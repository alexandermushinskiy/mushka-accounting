using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.CorporateOrders.Commands;

public sealed class CorporateOrderCommandHandler :
    ICommandHandler<CreateCorporateOrderCommand>,
    ICommandHandler<UpdateCorporateOrderCommand>,
    ICommandHandler<DeleteCorporateOrderCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICorporateOrderRepository _corporateOrderRepository;
    private readonly IGuidProvider _guidProvider;

    public CorporateOrderCommandHandler(
        IUnitOfWork unitOfWork,
        ICorporateOrderRepository corporateOrderRepository,
        IGuidProvider guidProvider)
    {
        _unitOfWork = unitOfWork;
        _corporateOrderRepository = corporateOrderRepository;
        _guidProvider = guidProvider;
    }

    public async ValueTask<Unit> Handle(CreateCorporateOrderCommand command, CancellationToken cancellationToken)
    {
        var data = command.Order;
        var number = new OrderNumber(data.OrderNumber);
        await EnsureNumberIsUnique(number, cancellationToken);

        var corporateOrder = new CorporateOrder(
            _guidProvider.NewGuid(),
            number,
            data.CreatedOn,
            ToClient(data),
            data.CostMethod,
            ConvertToLines(data.Lines),
            ToTax(data.Tax),
            ToPayment(data.Prepayment, data.PrepaymentMethod, "Prepayment"),
            ToPayment(data.DeliveryCost, data.DeliveryCostMethod, "Delivery cost"),
            new DeliveryAddress(data.City, data.Region),
            data.Notes);

        await _corporateOrderRepository.InsertAsync(corporateOrder, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateCorporateOrderCommand command, CancellationToken cancellationToken)
    {
        var corporateOrder = await GetCorporateOrder(command.Id, cancellationToken);
        var data = command.Order;
        var number = new OrderNumber(data.OrderNumber);
        if (number != corporateOrder.Number)
        {
            await EnsureNumberIsUnique(number, cancellationToken);
        }

        // The whole line list is replaced on update.
        corporateOrder.Update(
            number,
            data.CreatedOn,
            ToClient(data),
            data.CostMethod,
            ConvertToLines(data.Lines),
            ToTax(data.Tax),
            ToPayment(data.Prepayment, data.PrepaymentMethod, "Prepayment"),
            ToPayment(data.DeliveryCost, data.DeliveryCostMethod, "Delivery cost"),
            new DeliveryAddress(data.City, data.Region),
            data.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(DeleteCorporateOrderCommand command, CancellationToken cancellationToken)
    {
        var corporateOrder = await GetCorporateOrder(command.Id, cancellationToken);

        _corporateOrderRepository.Delete(corporateOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<CorporateOrder> GetCorporateOrder(Guid id, CancellationToken cancellationToken)
    {
        var corporateOrder = await _corporateOrderRepository.GetByIdAsync(id, cancellationToken);
        // Same error key as before, so the API response stays the same.
        EntityNotFoundException.ThrowIfNull(corporateOrder, CorporateOrderErrors.CorporateOrderNotFound);
        return corporateOrder!;
    }

    private async Task EnsureNumberIsUnique(OrderNumber number, CancellationToken cancellationToken)
    {
        if (await _corporateOrderRepository.ExistsAsync(number, cancellationToken))
        {
            throw new ConflictException(CorporateOrderErrors.CorporateOrderNumberExist);
        }
    }

    private static CorporateClient ToClient(CorporateOrderData data) =>
        new CorporateClient(data.CompanyName, data.ContactPerson, data.Email, data.Phone);

    private static TaxRate ToTax(int? tax) => tax is null ? TaxRate.None : new TaxRate(tax.Value);

    private static List<CorporateOrderLineDraft> ConvertToLines(IEnumerable<CorporateOrderLineData> lines) =>
        (lines ?? Enumerable.Empty<CorporateOrderLineData>())
            .Select(line => new CorporateOrderLineDraft(
                line.Name,
                new Quantity(line.Quantity),
                new Money(line.UnitPrice),
                new Money(line.CostPrice)))
            .ToList();

    // Legacy stored amount and method separately; both must be present for a payment to exist.
    // A missing, zero or negative amount means "no payment" (same rule as supplies).
    private static Payment? ToPayment(decimal? amount, PaymentMethod? method, string name)
    {
        if (amount is null or <= 0)
        {
            return null;
        }

        if (method is null)
        {
            throw new ApplicationValidationException($"{name} method is required when the amount is set.");
        }

        return new Payment(new Money(amount.Value), method.Value);
    }
}
