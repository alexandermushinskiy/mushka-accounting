using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders;

/// <summary>
/// An email address, trimmed and lower-cased so the same address is always recognized.
/// </summary>
public sealed class EmailAddress : ValueObject
{
    public string Value { get; }

    public EmailAddress(string value)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(value);

        Value = value.Trim().ToLowerInvariant();
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
