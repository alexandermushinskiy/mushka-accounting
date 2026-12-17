using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.SharedKernel.ValueObjects;

public sealed class Sku : ValueObject
{
    public string Value { get; }

    public Sku(string value)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(value);

        var normalized = value.Trim().ToUpperInvariant();
        Value = normalized;
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

#pragma warning disable CS8618
    private Sku()
#pragma warning restore CS8618
    {
    }
}
