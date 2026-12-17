using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders;

public sealed class OrderNumber : ValueObject
{
    public string Value { get; }

    public OrderNumber(string value)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(value, nameof(value));

        Value = value.Trim().ToUpperInvariant();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
