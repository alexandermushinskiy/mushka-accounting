using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Catalog.Products;

/// <summary>
/// Hosiery: <see cref="ProductType.Socks"/>, <see cref="ProductType.KneeHighs"/>, <see cref="ProductType.Stockings"/>.
/// Every variant has a size, and the product can't sell the same size twice at the same time.
/// </summary>
public sealed class HosieryProduct : Product
{
    // KnitType and Height are shared by all variants. Hosiery migrated from the legacy data had neither,
    // so it keeps KnitType.None and 0 until it is updated; new and updated products always have real values.

    public KnitType KnitType { get; private set; }

    /// <summary>Height in centimeters.</summary>
    public int Height { get; private set; }

    private HosieryProduct(
        Guid id,
        string name,
        string? description,
        ProductType type,
        KnitType knitType,
        int height)
        : base(id, name, description, type)
    {
        KnitType = knitType;
        Height = height;
    }

    /// <summary>Creates a hosiery product together with its first variant.</summary>
    public static HosieryProduct Create(
        Guid id,
        string name,
        string? description,
        ProductType type,
        KnitType knitType,
        int height,
        Guid variantId,
        Sku sku,
        HosieryVariantDetails variantDetails,
        Money recommendedPrice)
    {
        EnsureHosieryType(type);
        EnsureCharacteristics(knitType, height);

        var product = new HosieryProduct(id, name, description, type, knitType, height);
        product.AddVariant(variantId, sku, variantDetails, recommendedPrice);
        return product;
    }

    public ProductVariant AddVariant(
        Guid id,
        Sku sku,
        HosieryVariantDetails details,
        Money recommendedPrice)
    {
        DomainValidationException.ThrowIfNull(details);
        EnsureNoActiveVariantWithSize(details.Size);

        return AddVariantCore(id, sku, details, recommendedPrice);
    }

    /// <summary>
    /// Updates the product and the variant identified by <paramref name="sku"/>:
    /// its recommended price is updated, or a new variant is added when the product has no such SKU yet.
    /// Nothing changes when the update is rejected.
    /// </summary>
    public void Update(
        string name,
        string? description,
        Sku sku,
        Money recommendedPrice,
        KnitType knitType,
        int height,
        HosieryVariantDetails variantDetails,
        Guid newVariantId)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(recommendedPrice);
        DomainValidationException.ThrowIfNull(variantDetails);
        EnsureCharacteristics(knitType, height);
        EnsureNoActiveVariantWithSize(variantDetails.Size, exceptSku: sku);

        var variant = FindVariant(sku);
        EnsureVariantSizeIsUnchanged(variant, variantDetails.Size);

        UpdateDetails(name, description);
        KnitType = knitType;
        Height = height;

        if (variant is null)
        {
            AddVariant(newVariantId, sku, variantDetails, recommendedPrice);
        }
        else
        {
            UpdateVariantPrice(variant, recommendedPrice);
        }
    }

    // Restoring must not give the product a second active variant of the same size.
    private protected override void EnsureCanRestore(ProductVariant variant)
    {
        if (variant.Hosiery is not null)
        {
            EnsureNoActiveVariantWithSize(variant.Hosiery.Size, exceptSku: variant.Sku);
        }
    }

    private static void EnsureHosieryType(ProductType type)
    {
        DomainValidationException.ThrowIf(!IsHosiery(type), $"Product type {type} is not hosiery.");
    }

    private static void EnsureCharacteristics(KnitType knitType, int height)
    {
        DomainValidationException.ThrowIf(
            knitType == KnitType.None || !Enum.IsDefined(knitType), $"Unknown knit type '{knitType}'.");
        DomainValidationException.ThrowIf(height <= 0, "Height must be greater than zero.");
    }

    // The same size can't be sold twice at the same time.
    private void EnsureNoActiveVariantWithSize(Size size, Sku? exceptSku = null)
    {
        if (Variants.Any(v => v.Status == VariantStatus.Active && v.Hosiery?.Size == size && v.Sku != exceptSku))
        {
            throw new BusinessLogicException($"An active variant {size} already exists.");
        }
    }

    // A SKU stands for one size: orders and supplies already recorded it. A different size is a new variant.
    private static void EnsureVariantSizeIsUnchanged(ProductVariant? variant, Size newSize)
    {
        if (variant?.Hosiery is not null && variant.Hosiery.Size != newSize)
        {
            throw new BusinessLogicException(
                $"The size of variant '{variant.Sku}' can't be changed from {variant.Hosiery.Size} to {newSize}. Add a new variant instead.");
        }
    }

    private HosieryProduct()
    {
    }
}
