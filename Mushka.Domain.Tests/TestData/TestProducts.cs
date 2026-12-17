using System;
using Mushka.Domain.Catalog.Products;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.TestData;

internal static class TestProducts
{
    public static readonly HosieryDetails DefaultHosiery = new(KnitType.Classic, 20);

    public static HosieryVariantDetails SizeOf(string label) => new(new Size(label));

    /// <summary>A hosiery product with one active variant.</summary>
    public static Product Hosiery(
        string sku = "SOCK-M",
        string size = "M",
        decimal price = 100m,
        ProductType type = ProductType.Socks,
        string name = "Classic socks")
    {
        return Product.CreateHosiery(
            Guid.NewGuid(), name, "Cotton", type, DefaultHosiery,
            Guid.NewGuid(), SkuOf(sku), SizeOf(size), Uah(price));
    }

    /// <summary>An accessory product with one active variant.</summary>
    public static Product Accessory(
        string sku = "BOX-1",
        decimal price = 20m,
        ProductType type = ProductType.Packaging,
        string name = "Gift box")
    {
        return Product.CreateAccessory(Guid.NewGuid(), name, null, type, Guid.NewGuid(), SkuOf(sku), Uah(price));
    }
}
