using System;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Tests;

internal static class TestProducts
{
    /// <summary>Creates a product of any type with one variant, picking the right factory method.</summary>
    public static Product Create(
        string name,
        ProductType type,
        Guid variantId,
        Sku sku,
        HosieryVariantDetails? variantHosiery,
        Money price)
    {
        return Product.IsHosiery(type)
            ? Product.CreateHosiery(
                Guid.NewGuid(), name, null, type, new HosieryDetails(KnitType.Classic, 20),
                variantId, sku, variantHosiery ?? new HosieryVariantDetails(new Size("M")), price)
            : Product.CreateAccessory(Guid.NewGuid(), name, null, type, variantId, sku, price);
    }

    public static Product Create(string name, ProductType type, Sku sku, HosieryVariantDetails? variantHosiery, Money price) =>
        Create(name, type, Guid.NewGuid(), sku, variantHosiery, price);
}
