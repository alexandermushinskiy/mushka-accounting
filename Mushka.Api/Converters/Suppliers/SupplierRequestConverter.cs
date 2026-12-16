using System;
using System.Collections.Generic;
using System.Linq;
using Mushka.Api.ClientModels.Supplier;
using Mushka.Application.Suppliers.Commands;

namespace Mushka.Api.Converters.Suppliers;

public sealed class SupplierRequestConverter : ISupplierRequestConverter
{
    public CreateSupplierCommand ToCreateCommand(CreateSupplierRequestModel request)
    {
        var supplierData = ToSupplier(request.Supplier, request.ContactPersons, request.PaymentCards);
        return new CreateSupplierCommand(supplierData);
    }

    public UpdateSupplierCommand ToUpdateCommand(Guid id, UpdateSupplierRequestModel request)
    {
        var supplierData = ToSupplier(request.Supplier, request.ContactPersons, request.PaymentCards);
        return new UpdateSupplierCommand(id, supplierData);
    }

    private static SupplierData ToSupplier(
        SupplierRequestModel supplierRequest,
        IEnumerable<ContactPersonRequestModel> contactPersonsRequest,
        IEnumerable<PaymentCardRequestModel> paymentCardsRequest)
    {
        return new SupplierData(
            supplierRequest.Name,
            supplierRequest.Address,
            supplierRequest.Email,
            supplierRequest.WebSite,
            supplierRequest.Service,
            supplierRequest.Notes,
            ToContactPersons(contactPersonsRequest),
            ToPaymentCards(paymentCardsRequest));
    }

    private static IReadOnlyList<ContactPersonData> ToContactPersons(IEnumerable<ContactPersonRequestModel> contactPersons) =>
        (contactPersons ?? Enumerable.Empty<ContactPersonRequestModel>())
            .Select(contactPerson => new ContactPersonData(
                contactPerson.Name,
                contactPerson.Email,
                contactPerson.Phones))
            .ToList();

    private static IReadOnlyList<PaymentCardData> ToPaymentCards(IEnumerable<PaymentCardRequestModel> paymentCards) =>
        (paymentCards ?? Enumerable.Empty<PaymentCardRequestModel>())
            .Select(paymentCard => new PaymentCardData(paymentCard.Number,
                paymentCard.Owner))
            .ToList();
}
