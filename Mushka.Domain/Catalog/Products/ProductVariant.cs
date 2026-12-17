using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Catalog.Products;

public sealed class ProductVariant : Entity
{
    public Sku Sku { get; private set; }
    public Money Price { get; private set; }
    public VariantStatus Status { get; private set; }
    /// <summary>Hosiery-only characteristics. Null for products that are not hosiery.</summary>
    public HosieryVariantDetails? Hosiery { get; private set; }
    /// <summary>Size label, or null when the variant has no size (it is not hosiery).</summary>
    public string? SizeName => Hosiery?.Size.Label;

    internal ProductVariant(
        Guid id,
        Sku sku,
        HosieryVariantDetails? hosiery,
        Money price)
    {
        Id = id;
        Sku = sku;
        Hosiery = hosiery;
        Price = price;
        Status = VariantStatus.Active;
    }

    /// <summary>The price is only a recommendation: real deals store their own prices in order/supply lines.</summary>
    internal void UpdateRecommendedPrice(Money recommendedPrice)
    {
        Price = recommendedPrice;
    }

    internal void Archive()
    {
        Status = VariantStatus.Archived;
    }

    internal void Restore()
    {
        Status = VariantStatus.Active;
    }

#pragma warning disable CS8618
    private ProductVariant()
#pragma warning restore CS8618
    {
    }
}
