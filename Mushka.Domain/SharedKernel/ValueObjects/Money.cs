using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.SharedKernel.ValueObjects;

public sealed class Money : ValueObject
{
    private const string Hryvnia = "UAH";

    public decimal Value { get; }

    public static Money Zero() => new(0);

    public Money(decimal value)
    {
        DomainValidationException.ThrowIf(value < 0, "Money cannot be negative.");

        Value = decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    public Money Add(Money other)
    {
        return new Money(Value + other.Value);
    }

    public Money Subtract(Money other)
    {
        return new Money(Value - other.Value);
    }

    public Money Multiply(int quantity)
    {
        DomainValidationException.ThrowIf(quantity < 0, "Money quantity cannot be negative.");

        return new Money(Value * quantity);
    }

    public static Money operator +(Money a, Money b) => a.Add(b);
    public static Money operator -(Money a, Money b) => a.Subtract(b);

    public static bool operator <(Money a, Money b) => a.Value < b.Value;
    public static bool operator >(Money a, Money b) => a.Value > b.Value;
    public static bool operator <=(Money a, Money b) => a.Value <= b.Value;
    public static bool operator >=(Money a, Money b) => a.Value >= b.Value;

    public override string ToString() => $"{Value:0.00} {Hryvnia}";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
