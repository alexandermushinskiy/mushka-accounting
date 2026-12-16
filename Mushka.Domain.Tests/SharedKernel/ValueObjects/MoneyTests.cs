using System;
using System.Globalization;
using FluentAssertions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.SharedKernel.ValueObjects;

public class MoneyTests
{
    [Theory]
    [InlineData("0")]
    [InlineData("0.01")]
    [InlineData("1250.50")]
    public void Ctor_WithNonNegativeValue_StoresValue(string value)
    {
        var money = new Money(Parse(value));

        money.Value.Should().Be(Parse(value));
    }

    [Theory]
    [InlineData("-0.01")]
    [InlineData("-100")]
    public void Ctor_WithNegativeValue_ThrowsValidation(string value)
    {
        Action act = () => new Money(Parse(value));

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData("1.005", "1.01")]
    [InlineData("1.004", "1.00")]
    [InlineData("2.675", "2.68")]
    [InlineData("0.001", "0.00")]
    public void Ctor_RoundsToTwoDecimals_AwayFromZero(string value, string expected)
    {
        var money = new Money(Parse(value));

        money.Value.Should().Be(Parse(expected));
    }

    [Fact]
    public void Zero_HasZeroValue()
    {
        Money.Zero().Value.Should().Be(0m);
    }

    [Fact]
    public void Add_And_PlusOperator_SumValues()
    {
        var a = new Money(10.25m);
        var b = new Money(4.75m);

        a.Add(b).Value.Should().Be(15m);
        (a + b).Value.Should().Be(15m);
    }

    [Fact]
    public void Subtract_And_MinusOperator_SubtractValues()
    {
        var a = new Money(10m);
        var b = new Money(4.5m);

        a.Subtract(b).Value.Should().Be(5.5m);
        (a - b).Value.Should().Be(5.5m);
    }

    [Fact]
    public void Subtract_ToExactlyZero_ReturnsZero()
    {
        (new Money(10m) - new Money(10m)).Value.Should().Be(0m);
    }

    [Fact]
    public void Subtract_WhenResultIsNegative_ThrowsValidation()
    {
        Action act = () => _ = new Money(5m) - new Money(5.01m);

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(0, "0")]
    [InlineData(1, "12.34")]
    [InlineData(3, "37.02")]
    public void Multiply_ByQuantity_MultipliesValue(int quantity, string expected)
    {
        new Money(12.34m).Multiply(quantity).Value.Should().Be(Parse(expected));
    }

    [Fact]
    public void Multiply_ByNegativeQuantity_ThrowsValidation()
    {
        Action act = () => new Money(10m).Multiply(-1);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void ComparisonOperators_CompareValues()
    {
        var small = new Money(1m);
        var big = new Money(2m);
        var sameAsSmall = new Money(1m);

        (small < big).Should().BeTrue();
        (big > small).Should().BeTrue();
        (small <= sameAsSmall).Should().BeTrue();
        (small >= sameAsSmall).Should().BeTrue();
        (big < small).Should().BeFalse();
        (small > big).Should().BeFalse();
        (big <= small).Should().BeFalse();
        (small >= big).Should().BeFalse();
    }

    [Fact]
    public void Equality_IsByRoundedValue()
    {
        var a = new Money(1.001m);
        var b = new Money(1m);

        a.Should().Be(b);
        (a == b).Should().BeTrue();
        a.GetHashCode().Should().Be(b.GetHashCode());
        (new Money(1m) != new Money(2m)).Should().BeTrue();
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
