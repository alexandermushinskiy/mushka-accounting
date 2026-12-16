using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Procurement.Suppliers;

public sealed class Supplier : AggregateRoot
{
    public string Name { get; private set; }
    public string? Address { get; private set; }
    public string? Email { get; private set; }
    public string? WebSite { get; private set; }

    /// <summary>What the supplier provides, as free text.</summary>
    public string? Service { get; private set; }

    public string? Notes { get; private set; }
    public DateTime CreatedOn { get; private set; }

    public IReadOnlyCollection<ContactPerson> ContactPersons => _contactPersons.AsReadOnly();
    public IReadOnlyCollection<PaymentCard> PaymentCards => _paymentCards.AsReadOnly();

    private List<ContactPerson> _contactPersons = new();
    private List<PaymentCard> _paymentCards = new();

    public Supplier(
        Guid id,
        string name,
        string? address,
        string? email,
        string? webSite,
        string? service,
        string? notes,
        DateTime createdOn,
        IReadOnlyCollection<ContactPerson> contactPersons,
        IReadOnlyCollection<PaymentCard> paymentCards)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNull(contactPersons);
        DomainValidationException.ThrowIfNull(paymentCards);

        Id = id;
        Name = name.Trim();
        Address = address?.Trim();
        Email = email?.Trim();
        WebSite = webSite?.Trim();
        Service = service?.Trim();
        Notes = notes?.Trim();
        CreatedOn = createdOn;

        ReplaceContactPersons(contactPersons);
        ReplacePaymentCards(paymentCards);
    }

    public void Update(
        string name,
        string? address,
        string? email,
        string? webSite,
        string? service,
        string? notes,
        IReadOnlyCollection<ContactPerson> contactPersons,
        IReadOnlyCollection<PaymentCard> paymentCards)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNull(contactPersons);
        DomainValidationException.ThrowIfNull(paymentCards);

        Name = name.Trim();
        Address = address?.Trim();
        Email = email?.Trim();
        WebSite = webSite?.Trim();
        Service = service?.Trim();
        Notes = notes?.Trim();

        ReplaceContactPersons(contactPersons);
        ReplacePaymentCards(paymentCards);
    }

    // Contacts are values: the list is simply replaced.
    private void ReplaceContactPersons(IReadOnlyCollection<ContactPerson> contactPersons)
    {
        _contactPersons.Clear();
        _contactPersons.AddRange(contactPersons.Distinct());
    }

    // Cards are values: the list is simply replaced, but a number can be listed only once.
    private void ReplacePaymentCards(IReadOnlyCollection<PaymentCard> paymentCards)
    {
        if (paymentCards.Select(c => c.Number).Distinct().Count() != paymentCards.Count)
        {
            throw new BusinessLogicException("This card is already listed for the supplier.");
        }

        _paymentCards.Clear();
        _paymentCards.AddRange(paymentCards);
    }
    public void AddContactPerson(ContactPerson contactPerson)
    {
        DomainValidationException.ThrowIfNull(contactPerson);

        if (!_contactPersons.Contains(contactPerson))
        {
            _contactPersons.Add(contactPerson);
        }
    }

    public void RemoveContactPerson(ContactPerson contactPerson)
    {
        if (!_contactPersons.Remove(contactPerson))
        {
            throw new BusinessLogicException("Contact person not found in this supplier.");
        }
    }

    public void AddPaymentCard(PaymentCard paymentCard)
    {
        DomainValidationException.ThrowIfNull(paymentCard);

        if (_paymentCards.Any(c => c.Number == paymentCard.Number))
        {
            throw new BusinessLogicException("This card is already listed for the supplier.");
        }

        _paymentCards.Add(paymentCard);
    }

    public void RemovePaymentCard(CardNumber number)
    {
        var card = _paymentCards.FirstOrDefault(c => c.Number == number)
            ?? throw new BusinessLogicException("Payment card not found in this supplier.");

        _paymentCards.Remove(card);
    }
#pragma warning disable CS8618
    private Supplier()
#pragma warning restore CS8618
    {
    }
}
