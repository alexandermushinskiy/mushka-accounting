using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.SharedKernel.Providers;

namespace Mushka.Application.Suppliers.Commands;

public sealed class SupplierCommandHandler :
    ICommandHandler<CreateSupplierCommand>,
    ICommandHandler<UpdateSupplierCommand>,
    ICommandHandler<DeleteSupplierCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IGuidProvider _guidProvider;
    private readonly IDateTimeProvider _dateTimeProvider;

    public SupplierCommandHandler(
        IUnitOfWork unitOfWork,
        ISupplierRepository supplierRepository,
        IGuidProvider guidProvider,
        IDateTimeProvider dateTimeProvider)
    {
        _unitOfWork = unitOfWork;
        _supplierRepository = supplierRepository;
        _guidProvider = guidProvider;
        _dateTimeProvider = dateTimeProvider;
    }

    public async ValueTask<Unit> Handle(CreateSupplierCommand command, CancellationToken cancellationToken)
    {
        var data = command.Supplier;

        if (await _supplierRepository.AnyAsync(supplier => supplier.Name == data.Name, cancellationToken))
        {
            throw new ConflictException(SupplierErrors.SupplierWithNameExist);
        }

        var supplier = new Supplier(
            _guidProvider.NewGuid(),
            data.Name,
            data.Address,
            data.Email,
            data.WebSite,
            data.Service,
            data.Notes,
            _dateTimeProvider.GetNow(),
            ToContactPersons(data.ContactPersons),
            ToPaymentCards(data.PaymentCards));

        await _supplierRepository.InsertAsync(supplier, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateSupplierCommand command, CancellationToken cancellationToken)
    {
        var supplier = await GetSupplier(command.Id, cancellationToken);
        var data = command.Supplier;

        if (await _supplierRepository.AnyAsync(
                other => other.Id != command.Id && other.Name == data.Name,
                cancellationToken))
        {
            throw new ConflictException(SupplierErrors.SupplierWithNameExist);
        }

        supplier.Update(
            data.Name,
            data.Address,
            data.Email,
            data.WebSite,
            data.Service,
            data.Notes,
            ToContactPersons(data.ContactPersons),
            ToPaymentCards(data.PaymentCards));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(DeleteSupplierCommand command, CancellationToken cancellationToken)
    {
        var supplier = await GetSupplier(command.Id, cancellationToken);

        _supplierRepository.Delete(supplier);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<Supplier> GetSupplier(Guid supplierId, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(supplier, SupplierErrors.SupplierNotFound);

        return supplier!;
    }

    private static IReadOnlyCollection<ContactPerson> ToContactPersons(IEnumerable<ContactPersonData>? contactPersons) =>
        (contactPersons ?? Enumerable.Empty<ContactPersonData>())
            .Select(contactPerson => new ContactPerson(
                contactPerson.Name,
                contactPerson.Email,
                contactPerson.Phones))
            .ToList();

    private static IReadOnlyCollection<PaymentCard> ToPaymentCards(IEnumerable<PaymentCardData>? paymentCards) =>
        (paymentCards ?? Enumerable.Empty<PaymentCardData>())
            .Select(paymentCard => new PaymentCard(new CardNumber(paymentCard.Number),
                paymentCard.Owner))
            .ToList();
}
