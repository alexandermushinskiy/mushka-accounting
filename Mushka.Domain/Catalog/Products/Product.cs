using Mushka.Domain.Catalog.Products.Events;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Catalog.Products;

/// <summary>
/// Catalog (reference data): describes which products we sell or used to sell. It is not about state:
/// stock lives in StockItem, prices of real deals live in the order/supply lines.
/// Nothing is deleted, variants are archived, because history refers to their SKUs.
/// A product has no status of its own: it is archived when all its variants are.
/// Hosiery (Socks, KneeHighs, Stockings) and accessories (everything else) are created and extended
/// through separate methods, because they have different characteristics.
/// </summary>
public sealed class Product : AggregateRoot
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public ProductType Type { get; private set; }

    /// <summary>Hosiery-only characteristics shared by all variants. Null for accessories.</summary>
    public HosieryDetails? Hosiery { get; private set; }

    /// <summary>Packaging and auxiliary products: they are not hosiery and have no hosiery characteristics.</summary>
    public bool IsAccessory => !IsHosiery(Type);

    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();
    public bool IsArchived => _variants.Count > 0 && _variants.All(v => v.Status == VariantStatus.Archived);

    private readonly List<ProductVariant> _variants = [];

    internal Product(
        Guid id,
        string name,
        string? description,
        ProductType type,
        HosieryDetails? hosiery)
    {
        Id = id;
        Name = name.Trim();
        Description = description?.Trim();
        Type = type;
        Hosiery = hosiery;
    }

    public static bool IsHosiery(ProductType type) =>
        type is ProductType.Socks or ProductType.KneeHighs or ProductType.Stockings;

    /// <summary>Creates a hosiery product (Socks, KneeHighs, Stockings) together with its first variant.</summary>
    public static Product CreateHosiery(
        Guid id,
        string name,
        string? description,
        ProductType type,
        HosieryDetails hosiery,
        Guid variantId,
        Sku sku,
        HosieryVariantDetails variantHosiery,
        Money recommendedPrice)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNull(hosiery);
        EnsureType(type, hosieryExpected: true);

        var product = new Product(id, name, description, type, hosiery);
        product.AddHosieryVariant(variantId, sku, variantHosiery, recommendedPrice);
        return product;
    }

    /// <summary>Creates an accessory product (Packaging, Auxiliary) together with its first variant.</summary>
    public static Product CreateAccessory(
        Guid id,
        string name,
        string? description,
        ProductType type,
        Guid variantId,
        Sku sku,
        Money recommendedPrice)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        EnsureType(type, hosieryExpected: false);

        var product = new Product(id, name, description, type, hosiery: null);
        product.AddAccessoryVariant(variantId, sku, recommendedPrice);
        return product;
    }

    public ProductVariant AddHosieryVariant(
        Guid id,
        Sku sku,
        HosieryVariantDetails hosiery,
        Money recommendedPrice)
    {
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(hosiery);
        DomainValidationException.ThrowIfNull(recommendedPrice);
        EnsureType(Type, hosieryExpected: true);
        EnsureNoActiveVariantWithSize(hosiery.Size);

        return AddVariant(id, sku, hosiery, recommendedPrice);
    }

    public ProductVariant AddAccessoryVariant(
        Guid id,
        Sku sku,
        Money recommendedPrice)
    {
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(recommendedPrice);
        EnsureType(Type, hosieryExpected: false);

        return AddVariant(id, sku, hosiery: null, recommendedPrice);
    }

    /// <summary>
    /// Updates a hosiery product and the variant identified by <paramref name="sku"/>:
    /// its recommended price is updated, or a new variant is added when the product has no such SKU yet.
    /// </summary>
    public void UpdateHosiery(
        string name,
        string? description,
        Sku sku,
        Money recommendedPrice,
        HosieryDetails hosiery,
        HosieryVariantDetails variantHosiery,
        Guid newVariantId)
    {
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(recommendedPrice);
        DomainValidationException.ThrowIfNull(hosiery);
        DomainValidationException.ThrowIfNull(variantHosiery);
        EnsureType(Type, hosieryExpected: true);
        EnsureNoActiveVariantWithSize(variantHosiery.Size, exceptSku: sku);

        var variant = _variants.FirstOrDefault(v => v.Sku == sku);
        EnsureVariantSizeIsUnchanged(variant, variantHosiery.Size);

        UpdateDetails(name, description);

        Hosiery = hosiery;

        if (variant is null)
        {
            AddHosieryVariant(newVariantId, sku, variantHosiery, recommendedPrice);
        }
        else
        {
            UpdateVariantPrice(variant, recommendedPrice);
        }
    }

    /// <summary>The accessory counterpart of <see cref="UpdateHosiery"/>.</summary>
    public void UpdateAccessory(
        string name,
        string? description,
        Sku sku,
        Money recommendedPrice,
        Guid newVariantId)
    {
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(recommendedPrice);
        EnsureType(Type, hosieryExpected: false);
        UpdateDetails(name, description);

        var variant = _variants.FirstOrDefault(v => v.Sku == sku);
        if (variant is null)
        {
            AddAccessoryVariant(newVariantId, sku, recommendedPrice);
        }
        else
        {
            UpdateVariantPrice(variant, recommendedPrice);
        }
    }

    private void UpdateVariantPrice(ProductVariant variant, Money recommendedPrice)
    {
        variant.UpdateRecommendedPrice(recommendedPrice);
        AddDomainEvent(new ProductVariantUpdated(Id, variant.Sku));
    }

    public void Restore(Sku sku)
    {
        var variant = GetVariant(sku);
        if (variant.Status == VariantStatus.Active)
        {
            return;
        }

        // Restoring must not give the product a second active variant of the same size.
        if (variant.Hosiery is not null)
        {
            EnsureNoActiveVariantWithSize(variant.Hosiery.Size, exceptSku: sku);
        }

        variant.Restore();
    }

    public void Archive(Sku sku)
    {
        var variant = GetVariant(sku);
        variant.Archive();
    }

    public ProductVariant GetVariant(Sku sku)
    {
        var variant = Variants.FirstOrDefault(v => v.Sku == sku);
        if (variant is null)
        {
            throw new BusinessLogicException($"Variant with SKU '{sku}' is not found in this product.");
        }
        return variant;
    }

    private void UpdateDetails(string name, string? description)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Description = description?.Trim();
    }

    private ProductVariant AddVariant(
        Guid id,
        Sku sku,
        HosieryVariantDetails? hosiery,
        Money recommendedPrice)
    {
        // SKU is unique inside the product, including archived variants (SKUs are never reused).
        EnsureSkuIsUnique(sku);

        var variant = new ProductVariant(id, sku, hosiery, recommendedPrice);
        _variants.Add(variant);
        AddDomainEvent(new ProductVariantAdded(Id, variant.Sku));

        return variant;
    }

    private static void EnsureType(ProductType type, bool hosieryExpected)
    {
        DomainValidationException.ThrowIf(
            IsHosiery(type) != hosieryExpected,
            hosieryExpected
                ? $"Product type {type} is not hosiery."
                : $"Product type {type} is hosiery, use the hosiery method.");
    }

    private void EnsureSkuIsUnique(Sku sku)
    {
        if (_variants.Any(v => v.Sku == sku))
        {
            throw new BusinessLogicException($"A variant with SKU '{sku}' already exists in this product.");
        }
    }

    // The same size can't be sold twice at the same time.
    private void EnsureNoActiveVariantWithSize(Size size, Sku? exceptSku = null)
    {
        if (_variants.Any(v => v.Status == VariantStatus.Active && v.Hosiery?.Size == size && v.Sku != exceptSku))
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

#pragma warning disable CS8618
    private Product()
#pragma warning restore CS8618
    {
    }
}
