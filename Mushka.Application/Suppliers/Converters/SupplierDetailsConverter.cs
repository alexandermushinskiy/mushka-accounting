using System.Linq;
using Mushka.Application.Suppliers.Queries.Describe;
using Mushka.Domain.Procurement.Suppliers;

namespace Mushka.Application.Suppliers.Converters;

public sealed class SupplierDetailsConverter : ISupplierDetailsConverter
{
    public SupplierDetailsReadModel ToReadModel(Supplier supplier, int suppliesCount) =>
        new SupplierDetailsReadModel(
            supplier.Id,
            supplier.Name,
            supplier.Address,
            supplier.Email,
            supplier.WebSite,
            supplier.Notes,
            supplier.Service,
            suppliesCount,
            supplier.ContactPersons.Select(ToContactPerson).ToList(),
            supplier.PaymentCards.Select(ToPaymentCard).ToList());

    private static ContactPersonReadModel ToContactPerson(ContactPerson contactPerson) =>
        new ContactPersonReadModel(
            contactPerson.Name,
            contactPerson.Email,
            contactPerson.Phones);

    private static PaymentCardReadModel ToPaymentCard(PaymentCard paymentCard) =>
        new PaymentCardReadModel(paymentCard.Number.Value,
            paymentCard.Owner);
}
