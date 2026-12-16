using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Catalog.Products;

/// <summary>
/// Characteristics of a product that exist only for hosiery
/// (<see cref="ProductType.Socks"/>, <see cref="ProductType.KneeHighs"/>, <see cref="ProductType.Stockings"/>)
/// and are the same for all its variants. Variant-level ones live in <see cref="HosieryVariantDetails"/>.
/// </summary>
public sealed class HosieryDetails : ValueObject
{
    public KnitType KnitType { get; }

    /// <summary>Height in centimeters.</summary>
    public int Height { get; }

    public HosieryDetails(KnitType knitType, int height)
    {
        DomainValidationException.ThrowIf(!Enum.IsDefined(knitType), $"Unknown knit type '{knitType}'.");
        DomainValidationException.ThrowIf(height <= 0, "Height must be greater than zero.");

        KnitType = knitType;
        Height = height;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return KnitType;
        yield return Height;
    }

#pragma warning disable CS8618
    private HosieryDetails()
#pragma warning restore CS8618
    {
    }
}
