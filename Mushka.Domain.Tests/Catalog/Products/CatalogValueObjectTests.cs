using System;
using FluentAssertions;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.Catalog.Products;

public class CatalogValueObjectTests
{
    [Fact]
    public void Size_TrimsAndUpperCasesLabel()
    {
        var size = new Size(" xl ");

        size.Label.Should().Be("XL");
        size.ToString().Should().Be("XL");
        size.Should().Be(new Size("XL"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Size_WithBlankLabel_ThrowsValidation(string? label)
    {
        Action act = () => new Size(label!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Color_TrimsName_AndUpperCasesCode()
    {
        var color = new Color(" Black ", " ff00aa ");

        color.Name.Should().Be("Black");
        color.Code.Should().Be("FF00AA");
        color.ToString().Should().Be("Black");
    }

    [Fact]
    public void Color_Equality_IsByNameIgnoringCase_AndIgnoresCode()
    {
        new Color("Black", "000000").Should().Be(new Color("black", "111111"));
        new Color("Black", "000000").Should().NotBe(new Color("White", "000000"));
    }

    [Theory]
    [InlineData(null, "000000")]
    [InlineData(" ", "000000")]
    [InlineData("Black", null)]
    [InlineData("Black", "")]
    public void Color_WithBlankPart_ThrowsValidation(string? name, string? code)
    {
        Action act = () => new Color(name!, code!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Color_Empty_IsNotApplicable()
    {
        var empty = Color.Empty();

        empty.Name.Should().Be("N/A");
        empty.Code.Should().Be("000000");
    }

    [Fact]
    public void HosieryVariantDetails_WithNullSize_ThrowsValidation()
    {
        Action act = () => new HosieryVariantDetails(null!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void HosieryVariantDetails_Equality_IsBySize()
    {
        new HosieryVariantDetails(new Size("m")).Should().Be(new HosieryVariantDetails(new Size("M")));
        new HosieryVariantDetails(new Size("M")).Should().NotBe(new HosieryVariantDetails(new Size("L")));
    }
}
