using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Catalog.Products;

/// <summary>
/// Packaging and auxiliary products (<see cref="ProductType.Packaging"/>, <see cref="ProductType.Auxiliary"/>):
/// they are not hosiery, so they have no size and no hosiery characteristics.
/// </summary>
public sealed class AccessoryProduct : Product
{
    private AccessoryProduct(
        Guid id,
        string name,
        string? description,
        ProductType type)
        : base(id, name, description, type)
    {
    }

    /// <summary>Creates an accessory product together with its first variant.</summary>
    public static AccessoryProduct Create(
        Guid id,
        string name,
        string? description,
        ProductType type,
        Guid variantId,
        Sku sku,
        Money recommendedPrice)
    {
        EnsureAccessoryType(type);

        var product = new AccessoryProduct(id, name, description, type);
        product.AddVariant(variantId, sku, recommendedPrice);
        return product;
    }

    public ProductVariant AddVariant(
        Guid id,
        Sku sku,
        Money recommendedPrice) =>
        AddVariantCore(id, sku, hosiery: null, recommendedPrice);

    /// <summary>
    /// Updates the product and the variant identified by <paramref name="sku"/>:
    /// its recommended price is updated, or a new variant is added when the product has no such SKU yet.
    /// </summary>
    public void Update(
        string name,
        string? description,
        Sku sku,
        Money recommendedPrice,
        Guid newVariantId)
    {
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(recommendedPrice);
        UpdateDetails(name, description);

        var variant = FindVariant(sku);
        if (variant is null)
        {
            AddVariant(newVariantId, sku, recommendedPrice);
        }
        else
        {
            UpdateVariantPrice(variant, recommendedPrice);
        }
    }

    private static void EnsureAccessoryType(ProductType type)
    {
        DomainValidationException.ThrowIf(
            IsHosiery(type),
            $"Product type {type} is hosiery, use {nameof(HosieryProduct)}.");
    }

    private AccessoryProduct()
    {
    }
}
