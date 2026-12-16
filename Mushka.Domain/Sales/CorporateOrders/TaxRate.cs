using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.CorporateOrders;

/// <summary>Tax percentage, 0 to 100. 0 means no tax (replaces the legacy nullable int).</summary>
public sealed class TaxRate : ValueObject
{
    public int Percent { get; }

    public bool IsNone => Percent == 0;

    public static TaxRate None { get; } = new(0);

    public TaxRate(int percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new DomainValidationException("Tax must be between 0 and 100 percent.");
        }
        Percent = percent;
    }

    // Tax charged on top of a net amount. Money rounds to 2 decimals.
    public Money AmountOn(Money net) => new(net.Value * Percent / 100m);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Percent;
    }

    public override string ToString() => $"{Percent}%";
}
