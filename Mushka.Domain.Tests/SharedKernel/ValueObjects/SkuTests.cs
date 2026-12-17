using System;
using FluentAssertions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.SharedKernel.ValueObjects;

public class SkuTests
{
    [Fact]
    public void Ctor_TrimsAndUpperCases()
    {
        var sku = new Sku("  sock-m-01 ");

        sku.Value.Should().Be("SOCK-M-01");
        sku.ToString().Should().Be("SOCK-M-01");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_WithBlankValue_ThrowsValidation(string? value)
    {
        Action act = () => new Sku(value!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Equality_IgnoresCaseAndSurroundingSpaces()
    {
        new Sku("abc").Should().Be(new Sku(" ABC "));
        new Sku("abc").Should().NotBe(new Sku("abd"));
    }
}
