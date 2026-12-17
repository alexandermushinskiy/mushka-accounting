using System;
using System.Linq;
using FluentAssertions;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Catalog.Products.Events;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestProducts;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Catalog.Products;

public class ProductTests
{
    [Theory]
    [InlineData(ProductType.Socks, true)]
    [InlineData(ProductType.KneeHighs, true)]
    [InlineData(ProductType.Stockings, true)]
    [InlineData(ProductType.Packaging, false)]
    [InlineData(ProductType.Auxiliary, false)]
    public void IsHosiery_ReturnsTrueOnlyForHosieryTypes(ProductType type, bool expected)
    {
        Product.IsHosiery(type).Should().Be(expected);
    }

    // ---- CreateHosiery ----

    [Fact]
    public void CreateHosiery_WithValidData_CreatesProductWithOneActiveVariant()
    {
        var id = Guid.NewGuid();
        var variantId = Guid.NewGuid();

        var product = Product.CreateHosiery(
            id, "  Classic socks  ", "Cotton", ProductType.KneeHighs, DefaultHosiery,
            variantId, SkuOf("sock-m"), SizeOf("m"), Uah(120m));

        product.Id.Should().Be(id);
        product.Name.Should().Be("Classic socks");
        product.Description.Should().Be("Cotton");
        product.Type.Should().Be(ProductType.KneeHighs);
        product.Hosiery.Should().Be(DefaultHosiery);
        product.IsAccessory.Should().BeFalse();
        product.IsArchived.Should().BeFalse();

        var variant = product.Variants.Should().ContainSingle().Subject;
        variant.Id.Should().Be(variantId);
        variant.Sku.Value.Should().Be("SOCK-M");
        variant.Price.Value.Should().Be(120m);
        variant.Status.Should().Be(VariantStatus.Active);
        variant.SizeName.Should().Be("M");
    }

    [Fact]
    public void CreateAccessory_TrimsNameAndDescription()
    {
        var product = Product.CreateAccessory(
            Guid.NewGuid(), " Gift box ", "  Cardboard ", ProductType.Packaging, Guid.NewGuid(), SkuOf("BOX-9"), Uah(20m));

        product.Name.Should().Be("Gift box");
        product.Description.Should().Be("Cardboard");
    }

    [Fact]
    public void CreateHosiery_RaisesProductVariantAdded()
    {
        var product = Hosiery(sku: "SOCK-M");

        var added = product.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ProductVariantAdded>().Subject;
        added.ProductId.Should().Be(product.Id);
        added.Sku.Should().Be(SkuOf("SOCK-M"));
    }

    [Theory]
    [InlineData(ProductType.Packaging)]
    [InlineData(ProductType.Auxiliary)]
    public void CreateHosiery_WithAccessoryType_ThrowsValidation(ProductType type)
    {
        Action act = () => Hosiery(type: type);

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateHosiery_WithBlankName_ThrowsValidation(string? name)
    {
        Action act = () => Hosiery(name: name!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void CreateHosiery_WithoutHosieryDetails_ThrowsValidation()
    {
        Action act = () => Product.CreateHosiery(
            Guid.NewGuid(), "Socks", null, ProductType.Socks, null!,
            Guid.NewGuid(), SkuOf("S-1"), SizeOf("M"), Uah(10m));

        act.ShouldThrowValidation();
    }

    [Fact]
    public void CreateHosiery_WithoutVariantDetails_ThrowsValidation()
    {
        Action act = () => Product.CreateHosiery(
            Guid.NewGuid(), "Socks", null, ProductType.Socks, DefaultHosiery,
            Guid.NewGuid(), SkuOf("S-1"), null!, Uah(10m));

        act.ShouldThrowValidation();
    }

    // ---- CreateAccessory ----

    [Fact]
    public void CreateAccessory_WithValidData_CreatesProductWithoutHosieryDetails()
    {
        var product = Accessory(sku: "box-1", price: 15m, type: ProductType.Auxiliary, name: " Gift box ");

        product.Name.Should().Be("Gift box");
        product.Type.Should().Be(ProductType.Auxiliary);
        product.Hosiery.Should().BeNull();
        product.IsAccessory.Should().BeTrue();

        var variant = product.Variants.Should().ContainSingle().Subject;
        variant.Sku.Value.Should().Be("BOX-1");
        variant.Hosiery.Should().BeNull();
        variant.SizeName.Should().BeNull();
        variant.Price.Value.Should().Be(15m);

        product.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ProductVariantAdded>();
    }

    [Theory]
    [InlineData(ProductType.Socks)]
    [InlineData(ProductType.KneeHighs)]
    [InlineData(ProductType.Stockings)]
    public void CreateAccessory_WithHosieryType_ThrowsValidation(ProductType type)
    {
        Action act = () => Accessory(type: type);

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void CreateAccessory_WithBlankName_ThrowsValidation(string? name)
    {
        Action act = () => Accessory(name: name!);

        act.ShouldThrowValidation();
    }

    // ---- AddHosieryVariant / AddAccessoryVariant ----

    [Fact]
    public void AddHosieryVariant_WithNewSkuAndSize_AddsActiveVariant_AndRaisesEvent()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");
        product.ClearDomainEvents();
        var variantId = Guid.NewGuid();

        var variant = product.AddHosieryVariant(variantId, SkuOf("SOCK-L"), SizeOf("L"), Uah(130m));

        variant.Id.Should().Be(variantId);
        variant.Status.Should().Be(VariantStatus.Active);
        product.Variants.Should().HaveCount(2);
        var added = product.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ProductVariantAdded>().Subject;
        added.Sku.Should().Be(SkuOf("SOCK-L"));
    }

    [Fact]
    public void AddHosieryVariant_WithExistingSku_ThrowsBusinessRule()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");

        Action act = () => product.AddHosieryVariant(Guid.NewGuid(), SkuOf(" sock-m "), SizeOf("L"), Uah(1m));

        act.ShouldThrowBusinessRule();
        product.Variants.Should().ContainSingle();
    }

    [Fact]
    public void AddHosieryVariant_WithSkuOfArchivedVariant_ThrowsBusinessRule()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");
        product.Archive(SkuOf("SOCK-M"));

        Action act = () => product.AddHosieryVariant(Guid.NewGuid(), SkuOf("SOCK-M"), SizeOf("M"), Uah(1m));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void AddHosieryVariant_WithSizeOfActiveVariant_ThrowsBusinessRule()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");

        Action act = () => product.AddHosieryVariant(Guid.NewGuid(), SkuOf("SOCK-M2"), SizeOf("m"), Uah(1m));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void AddHosieryVariant_WithSizeOfArchivedVariant_Succeeds()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");
        product.Archive(SkuOf("SOCK-M"));

        product.AddHosieryVariant(Guid.NewGuid(), SkuOf("SOCK-M2"), SizeOf("M"), Uah(1m));

        product.Variants.Should().HaveCount(2);
        product.IsArchived.Should().BeFalse();
    }

    [Fact]
    public void AddHosieryVariant_OnAccessory_ThrowsValidation()
    {
        var product = Accessory();

        Action act = () => product.AddHosieryVariant(Guid.NewGuid(), SkuOf("X"), SizeOf("M"), Uah(1m));

        act.ShouldThrowValidation();
    }

    [Fact]
    public void AddHosieryVariant_WithoutDetails_ThrowsValidation()
    {
        var product = Hosiery();

        Action act = () => product.AddHosieryVariant(Guid.NewGuid(), SkuOf("X"), null!, Uah(1m));

        act.ShouldThrowValidation();
    }

    [Fact]
    public void AddAccessoryVariant_WithNewSku_AddsVariant()
    {
        var product = Accessory(sku: "BOX-1");

        product.AddAccessoryVariant(Guid.NewGuid(), SkuOf("BOX-2"), Uah(30m));

        product.Variants.Select(v => v.Sku.Value).Should().BeEquivalentTo("BOX-1", "BOX-2");
    }

    [Fact]
    public void AddAccessoryVariant_WithExistingSku_ThrowsBusinessRule()
    {
        var product = Accessory(sku: "BOX-1");

        Action act = () => product.AddAccessoryVariant(Guid.NewGuid(), SkuOf("box-1"), Uah(30m));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void AddAccessoryVariant_OnHosiery_ThrowsValidation()
    {
        var product = Hosiery();

        Action act = () => product.AddAccessoryVariant(Guid.NewGuid(), SkuOf("BOX-1"), Uah(30m));

        act.ShouldThrowValidation();
    }

    // ---- UpdateHosiery ----

    [Fact]
    public void UpdateHosiery_ForExistingSku_UpdatesDetailsAndPrice_AndRaisesVariantUpdated()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M", price: 100m);
        product.ClearDomainEvents();
        var newHosiery = new HosieryDetails(KnitType.Terry, 35);

        product.UpdateHosiery(" Warm socks ", "  Wool ", SkuOf("SOCK-M"), Uah(150m), newHosiery, SizeOf("M"), Guid.NewGuid());

        product.Name.Should().Be("Warm socks");
        product.Description.Should().Be("Wool");
        product.Hosiery.Should().Be(newHosiery);
        product.Variants.Should().ContainSingle().Which.Price.Value.Should().Be(150m);
        var updated = product.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ProductVariantUpdated>().Subject;
        updated.ProductId.Should().Be(product.Id);
        updated.Sku.Should().Be(SkuOf("SOCK-M"));
    }

    [Fact]
    public void UpdateHosiery_ForNewSku_AddsVariant_AndRaisesVariantAdded()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");
        product.ClearDomainEvents();
        var newVariantId = Guid.NewGuid();

        product.UpdateHosiery("Socks", null, SkuOf("SOCK-L"), Uah(110m), DefaultHosiery, SizeOf("L"), newVariantId);

        product.Variants.Should().HaveCount(2);
        var added = product.GetVariant(SkuOf("SOCK-L"));
        added.Id.Should().Be(newVariantId);
        added.SizeName.Should().Be("L");
        product.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ProductVariantAdded>();
    }

    [Fact]
    public void UpdateHosiery_ChangingSizeOfExistingSku_ThrowsBusinessRule()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");

        Action act = () => product.UpdateHosiery("Socks", null, SkuOf("SOCK-M"), Uah(1m), DefaultHosiery, SizeOf("L"), Guid.NewGuid());

        act.ShouldThrowBusinessRule();
        product.GetVariant(SkuOf("SOCK-M")).SizeName.Should().Be("M");
    }

    /// <summary>
    /// Suspected domain bug: UpdateHosiery applies the name, description and hosiery details before it
    /// rejects a size change of an existing SKU, so a failed call leaves the product half-updated.
    /// </summary>
    [Fact]
    public void UpdateHosiery_WhenRejected_LeavesProductUnchanged()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M", name: "Classic socks");
        var originalHosiery = product.Hosiery;

        Action act = () => product.UpdateHosiery(
            "Renamed", "Changed", SkuOf("SOCK-M"), Uah(1m), new HosieryDetails(KnitType.Terry, 99), SizeOf("L"), Guid.NewGuid());

        act.ShouldThrowBusinessRule();
        product.Name.Should().Be("Classic socks");
        product.Description.Should().Be("Cotton");
        product.Hosiery.Should().Be(originalHosiery);
    }

    [Fact]
    public void UpdateHosiery_NewSkuWithSizeOfAnotherActiveVariant_ThrowsBusinessRule()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");

        Action act = () => product.UpdateHosiery("Socks", null, SkuOf("SOCK-M2"), Uah(1m), DefaultHosiery, SizeOf("M"), Guid.NewGuid());

        act.ShouldThrowBusinessRule();
        product.Variants.Should().ContainSingle();
    }

    [Fact]
    public void UpdateHosiery_ExistingSkuKeepingItsSize_DoesNotConflictWithItself()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");

        Action act = () => product.UpdateHosiery("Socks", null, SkuOf("SOCK-M"), Uah(1m), DefaultHosiery, SizeOf("M"), Guid.NewGuid());

        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void UpdateHosiery_WithBlankName_ThrowsValidation(string? name)
    {
        var product = Hosiery();

        Action act = () => product.UpdateHosiery(name!, null, SkuOf("SOCK-M"), Uah(1m), DefaultHosiery, SizeOf("M"), Guid.NewGuid());

        act.ShouldThrowValidation();
    }

    [Fact]
    public void UpdateHosiery_WithoutHosieryDetails_ThrowsValidation()
    {
        var product = Hosiery();

        Action act = () => product.UpdateHosiery("Socks", null, SkuOf("SOCK-M"), Uah(1m), null!, SizeOf("M"), Guid.NewGuid());

        act.ShouldThrowValidation();
    }

    [Fact]
    public void UpdateHosiery_WithoutVariantDetails_ThrowsValidation()
    {
        var product = Hosiery();

        Action act = () => product.UpdateHosiery("Socks", null, SkuOf("SOCK-M"), Uah(1m), DefaultHosiery, null!, Guid.NewGuid());

        act.ShouldThrowValidation();
    }

    [Fact]
    public void UpdateHosiery_OnAccessory_ThrowsValidation()
    {
        var product = Accessory();

        Action act = () => product.UpdateHosiery("Box", null, SkuOf("BOX-1"), Uah(1m), DefaultHosiery, SizeOf("M"), Guid.NewGuid());

        act.ShouldThrowValidation();
    }

    // ---- UpdateAccessory ----

    [Fact]
    public void UpdateAccessory_ForExistingSku_UpdatesDetailsAndPrice_AndRaisesVariantUpdated()
    {
        var product = Accessory(sku: "BOX-1", price: 20m);
        product.ClearDomainEvents();

        product.UpdateAccessory(" Big box ", "Cardboard", SkuOf("BOX-1"), Uah(25m), Guid.NewGuid());

        product.Name.Should().Be("Big box");
        product.Description.Should().Be("Cardboard");
        product.Variants.Should().ContainSingle().Which.Price.Value.Should().Be(25m);
        product.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ProductVariantUpdated>();
    }

    [Fact]
    public void UpdateAccessory_ForNewSku_AddsVariant()
    {
        var product = Accessory(sku: "BOX-1");
        product.ClearDomainEvents();

        product.UpdateAccessory("Box", null, SkuOf("BOX-2"), Uah(25m), Guid.NewGuid());

        product.Variants.Should().HaveCount(2);
        product.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ProductVariantAdded>();
    }

    [Fact]
    public void UpdateAccessory_OnHosiery_ThrowsValidation()
    {
        var product = Hosiery();

        Action act = () => product.UpdateAccessory("Socks", null, SkuOf("SOCK-M"), Uah(1m), Guid.NewGuid());

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void UpdateAccessory_WithBlankName_ThrowsValidation(string? name)
    {
        var product = Accessory();

        Action act = () => product.UpdateAccessory(name!, null, SkuOf("BOX-1"), Uah(1m), Guid.NewGuid());

        act.ShouldThrowValidation();
    }

    // ---- Archive / Restore / GetVariant ----

    [Fact]
    public void Archive_ArchivesVariant_AndProductIsArchivedWhenAllVariantsAre()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");
        product.AddHosieryVariant(Guid.NewGuid(), SkuOf("SOCK-L"), SizeOf("L"), Uah(1m));

        product.Archive(SkuOf("SOCK-M"));

        product.GetVariant(SkuOf("SOCK-M")).Status.Should().Be(VariantStatus.Archived);
        product.IsArchived.Should().BeFalse();

        product.Archive(SkuOf("SOCK-L"));

        product.IsArchived.Should().BeTrue();
    }

    [Fact]
    public void Archive_AlreadyArchivedVariant_StaysArchived()
    {
        var product = Accessory(sku: "BOX-1");
        product.Archive(SkuOf("BOX-1"));

        product.Archive(SkuOf("BOX-1"));

        product.GetVariant(SkuOf("BOX-1")).Status.Should().Be(VariantStatus.Archived);
    }

    [Fact]
    public void Archive_UnknownSku_ThrowsBusinessRule()
    {
        var product = Hosiery();

        Action act = () => product.Archive(SkuOf("NOPE"));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Restore_ArchivedVariant_MakesItActive()
    {
        var product = Hosiery(sku: "SOCK-M");
        product.Archive(SkuOf("SOCK-M"));

        product.Restore(SkuOf("SOCK-M"));

        product.GetVariant(SkuOf("SOCK-M")).Status.Should().Be(VariantStatus.Active);
        product.IsArchived.Should().BeFalse();
    }

    [Fact]
    public void Restore_ArchivedAccessoryVariant_MakesItActive()
    {
        var product = Accessory(sku: "BOX-1");
        product.Archive(SkuOf("BOX-1"));

        product.Restore(SkuOf("BOX-1"));

        product.GetVariant(SkuOf("BOX-1")).Status.Should().Be(VariantStatus.Active);
    }

    [Fact]
    public void Restore_ActiveVariant_DoesNothing()
    {
        var product = Hosiery(sku: "SOCK-M");

        Action act = () => product.Restore(SkuOf("SOCK-M"));

        act.Should().NotThrow();
        product.GetVariant(SkuOf("SOCK-M")).Status.Should().Be(VariantStatus.Active);
    }

    [Fact]
    public void Restore_WhenAnotherActiveVariantHasTheSameSize_ThrowsBusinessRule()
    {
        var product = Hosiery(sku: "SOCK-M", size: "M");
        product.Archive(SkuOf("SOCK-M"));
        product.AddHosieryVariant(Guid.NewGuid(), SkuOf("SOCK-M2"), SizeOf("M"), Uah(1m));

        Action act = () => product.Restore(SkuOf("SOCK-M"));

        act.ShouldThrowBusinessRule();
        product.GetVariant(SkuOf("SOCK-M")).Status.Should().Be(VariantStatus.Archived);
    }

    [Fact]
    public void Restore_UnknownSku_ThrowsBusinessRule()
    {
        var product = Hosiery();

        Action act = () => product.Restore(SkuOf("NOPE"));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void GetVariant_FindsVariantBySkuIgnoringCase()
    {
        var product = Hosiery(sku: "SOCK-M");

        product.GetVariant(SkuOf("sock-m")).Sku.Value.Should().Be("SOCK-M");
    }
}
