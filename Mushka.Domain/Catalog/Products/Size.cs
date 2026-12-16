using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Catalog.Products;

public sealed class Size : ValueObject
{
    public string Label { get; }

    public Size(string label)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(label);

        var normalized = label.Trim().ToUpperInvariant();
        Label = normalized;
    }

    public override string ToString() => Label;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Label;
    }

#pragma warning disable CS8618
    private Size()
#pragma warning restore CS8618
    {
    }
}
