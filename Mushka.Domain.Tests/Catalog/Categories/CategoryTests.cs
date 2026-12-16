using System;
using FluentAssertions;
using Mushka.Domain.Catalog.Categories;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.Catalog.Categories;

public class CategoryTests
{
    [Fact]
    public void Ctor_WithValidData_SetsProperties()
    {
        var id = Guid.NewGuid();

        var category = new Category(id, "Socks", 2, isSizeRequired: true, isAdditional: false);

        category.Id.Should().Be(id);
        category.Name.Should().Be("Socks");
        category.Order.Should().Be(2);
        category.IsSizeRequired.Should().BeTrue();
        category.IsAdditional.Should().BeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_WithBlankName_ThrowsValidation(string? name)
    {
        Action act = () => new Category(Guid.NewGuid(), name!, 1, false, false);

        act.ShouldThrowValidation();
    }
}
