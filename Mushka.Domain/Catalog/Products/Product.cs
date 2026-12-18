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
/// This base class holds what all products share (name, variants, SKUs, archiving).
/// What differs lives in the subclasses: <see cref="HosieryProduct"/> (Socks, KneeHighs, Stockings)
/// and <see cref="AccessoryProduct"/> (everything else).
/// </summary>
public abstract class Product : AggregateRoot
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public ProductType Type { get; private set; }

    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();
    public bool IsArchived => _variants.Count > 0 && _variants.All(v => v.Status == VariantStatus.Archived);

    private readonly List<ProductVariant> _variants = [];

    private protected Product(
        Guid id,
        string name,
        string? description,
        ProductType type)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);

        Id = id;
        Name = name.Trim();
        Description = description?.Trim();
        Type = type;
    }

    public static bool IsHosiery(ProductType type) =>
        type is ProductType.Socks or ProductType.KneeHighs or ProductType.Stockings;

    public void Restore(Sku sku)
    {
        var variant = GetVariant(sku);
        if (variant.Status == VariantStatus.Active)
        {
            return;
        }

        EnsureCanRestore(variant);
        variant.Restore();
    }

    public void Archive(Sku sku)
    {
        var variant = GetVariant(sku);
        variant.Archive();
    }

    public ProductVariant GetVariant(Sku sku)
    {
        var variant = FindVariant(sku);
        if (variant is null)
        {
            throw new BusinessLogicException($"Variant with SKU '{sku}' is not found in the product with id '{Id}'.");
        }

        return variant!;
    }

    private protected ProductVariant? FindVariant(Sku sku) => _variants.FirstOrDefault(v => v.Sku == sku);

    private protected void UpdateDetails(string name, string? description)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Description = description?.Trim();
    }

    private protected ProductVariant AddVariantCore(
        Guid id,
        Sku sku,
        HosieryVariantDetails? hosiery,
        Money recommendedPrice)
    {
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(recommendedPrice);

        // SKU is unique inside the product, including archived variants (SKUs are never reused).
        EnsureSkuIsUnique(sku);

        var variant = new ProductVariant(id, sku, hosiery, recommendedPrice);
        _variants.Add(variant);
        AddDomainEvent(new ProductVariantAdded(Id, variant.Sku));

        return variant;
    }

    private protected void UpdateVariantPrice(ProductVariant variant, Money recommendedPrice)
    {
        variant.UpdateRecommendedPrice(recommendedPrice);
        AddDomainEvent(new ProductVariantUpdated(Id, variant.Sku));
    }

    /// <summary>
    /// Product-specific rules that must hold before an archived variant becomes active again.
    /// </summary>
    private protected virtual void EnsureCanRestore(ProductVariant variant)
    {
    }

    private void EnsureSkuIsUnique(Sku sku)
    {
        if (_variants.Any(v => v.Sku == sku))
        {
            throw new BusinessLogicException($"A variant with SKU '{sku}' already exists in the product with id '{Id}'.");
        }
    }

#pragma warning disable CS8618
    private protected Product()
#pragma warning restore CS8618
    {
    }
}
