using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.SharedKernel.ValueObjects;

public class Quantity : ValueObject
{
    public int Value { get; }

    public bool IsZero => Value == 0;
    public bool IsNegative => Value < 0;

    public Quantity(int value)
    {
        if (value < 0)
        {
            throw new DomainValidationException("Quantity cannot be negative.");
        }

        Value = value;
    }

    public static Quantity Zero { get; } = new(0);

    public Quantity Add(Quantity other) => new(checked(Value + other.Value));

    /// <summary>Throws if the result would be negative.</summary>
    public Quantity Subtract(Quantity other) => new(Value - other.Value);

    public static Quantity operator +(Quantity a, Quantity b) => a.Add(b);
    public static Quantity operator -(Quantity a, Quantity b) => a.Subtract(b);

    public static bool operator <(Quantity a, Quantity b) => a.Value < b.Value;
    public static bool operator >(Quantity a, Quantity b) => a.Value > b.Value;
    public static bool operator <=(Quantity a, Quantity b) => a.Value <= b.Value;
    public static bool operator >=(Quantity a, Quantity b) => a.Value >= b.Value;

    public int CompareTo(Quantity? other) => other is null ? 1 : Value.CompareTo(other.Value);
    
    public override string ToString() => Value.ToString();

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
