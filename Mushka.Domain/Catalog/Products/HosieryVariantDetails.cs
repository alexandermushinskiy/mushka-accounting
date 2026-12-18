using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Catalog.Products;

/// <summary>
/// Characteristics of a single variant that exist only for hosiery products
/// (<see cref="ProductType.Socks"/>, <see cref="ProductType.KneeHighs"/>, <see cref="ProductType.Stockings"/>).
/// Product-level hosiery characteristics (same for all variants) live on <see cref="HosieryProduct"/>.
/// It stays on <see cref="ProductVariant"/> (and not on a hosiery subclass of it) because EF Core does not map
/// inheritance of owned types; only <see cref="HosieryProduct"/> sets it.
/// </summary>
public sealed class HosieryVariantDetails : ValueObject
{
    public Size Size { get; }

    public HosieryVariantDetails(Size size)
    {
        DomainValidationException.ThrowIfNull(size);

        Size = size;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Size;
    }

#pragma warning disable CS8618
    private HosieryVariantDetails()
#pragma warning restore CS8618
    {
    }
}
