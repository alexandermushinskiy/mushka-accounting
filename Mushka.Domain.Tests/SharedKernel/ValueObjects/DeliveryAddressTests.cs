using System;
using FluentAssertions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.SharedKernel.ValueObjects;

public class DeliveryAddressTests
{
    [Fact]
    public void Ctor_TrimsCityAndRegion_AndBuildsFullAddress()
    {
        var address = new DeliveryAddress(" Lviv ", " Lviv oblast ");

        address.City.Should().Be("Lviv");
        address.Region.Should().Be("Lviv oblast");
        address.FullAddress.Should().Be("Lviv, Lviv oblast");
        address.ToString().Should().Be("Lviv, Lviv oblast");
    }

    [Theory]
    [InlineData(null, "Region")]
    [InlineData(" ", "Region")]
    [InlineData("City", null)]
    [InlineData("City", "")]
    public void Ctor_WithBlankPart_ThrowsValidation(string? city, string? region)
    {
        Action act = () => new DeliveryAddress(city!, region!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Equality_IsByCityAndRegion()
    {
        new DeliveryAddress("Kyiv", "Kyiv").Should().Be(new DeliveryAddress(" Kyiv", "Kyiv "));
        new DeliveryAddress("Kyiv", "Kyiv").Should().NotBe(new DeliveryAddress("Kyiv", "Other"));
    }
}
