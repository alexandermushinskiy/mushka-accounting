using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.Orders;

public sealed class Discount : ValueObject
{
    public int Percent { get; }

    public Discount(int percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new DomainValidationException("Discount must be between 0 and 100 percent.");
        }
        Percent = percent;
    }

    public static Discount None { get; } = new(0);

    /// <summary>
    /// Money rounds to 2 decimals.
    /// </summary>
    public Money ApplyTo(Money amount) => new(amount.Value * (100 - Percent) / 100m);

    public override string ToString() => $"{Percent}%";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Percent;
    }
}
