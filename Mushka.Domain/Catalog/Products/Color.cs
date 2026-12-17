using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Catalog.Products;

public class Color : ValueObject
{
    public string Name { get; }
    public string Code { get; }

    public Color(string name, string code)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNullOrWhiteSpace(code);

        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
    }

    public static Color Empty() => new("N/A", "000000");

    public override string ToString() => Name;

    // Equality by name, case-insensitive: "Black" == "black". Hex is display-only.
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name.ToUpperInvariant();
    }
}
