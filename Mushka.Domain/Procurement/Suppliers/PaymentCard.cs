using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Procurement.Suppliers;

/// <summary>
/// A card of the supplier that payments can be sent to. It has no identity of its own: the card number is
/// what identifies it, and the supplier simply holds the current list (one entry per number).
/// </summary>
public sealed class PaymentCard : ValueObject
{
    public CardNumber Number { get; }
    public string Owner { get; }

    public PaymentCard(CardNumber number, string owner)
    {
        DomainValidationException.ThrowIfNull(number);
        DomainValidationException.ThrowIfNullOrWhiteSpace(owner);

        Number = number;
        Owner = owner.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Number;
        yield return Owner;
    }

    // Required by EF Core (owned type materialization).
#pragma warning disable CS8618
    private PaymentCard()
#pragma warning restore CS8618
    {
    }
}
