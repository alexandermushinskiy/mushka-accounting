using System;
using FluentAssertions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.SharedKernel.ValueObjects;

public class QuantityTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void Ctor_WithNonNegativeValue_StoresValue(int value)
    {
        var quantity = new Quantity(value);

        quantity.Value.Should().Be(value);
        quantity.IsNegative.Should().BeFalse();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Ctor_WithNegativeValue_ThrowsValidation(int value)
    {
        Action act = () => new Quantity(value);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Zero_IsZero()
    {
        Quantity.Zero.Value.Should().Be(0);
        Quantity.Zero.IsZero.Should().BeTrue();
        new Quantity(1).IsZero.Should().BeFalse();
    }

    [Fact]
    public void Add_And_PlusOperator_SumValues()
    {
        var a = new Quantity(3);
        var b = new Quantity(4);

        a.Add(b).Value.Should().Be(7);
        (a + b).Value.Should().Be(7);
    }

    [Fact]
    public void Add_WhenResultOverflows_ThrowsOverflow()
    {
        Action act = () => _ = new Quantity(int.MaxValue) + new Quantity(1);

        act.Should().Throw<OverflowException>();
    }

    [Theory]
    [InlineData(5, 2, 3)]
    [InlineData(5, 5, 0)]
    public void Subtract_And_MinusOperator_SubtractValues(int a, int b, int expected)
    {
        new Quantity(a).Subtract(new Quantity(b)).Value.Should().Be(expected);
        (new Quantity(a) - new Quantity(b)).Value.Should().Be(expected);
    }

    [Fact]
    public void Subtract_WhenResultIsNegative_ThrowsValidation()
    {
        Action act = () => _ = new Quantity(2) - new Quantity(3);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void ComparisonOperators_CompareValues()
    {
        var small = new Quantity(1);
        var big = new Quantity(2);

        (small < big).Should().BeTrue();
        (big > small).Should().BeTrue();
        (small <= new Quantity(1)).Should().BeTrue();
        (small >= new Quantity(1)).Should().BeTrue();
        (big < small).Should().BeFalse();
        (small > big).Should().BeFalse();
    }

    [Fact]
    public void CompareTo_ComparesValues_AndPutsNullFirst()
    {
        new Quantity(1).CompareTo(new Quantity(2)).Should().BeNegative();
        new Quantity(2).CompareTo(new Quantity(1)).Should().BePositive();
        new Quantity(2).CompareTo(new Quantity(2)).Should().Be(0);
        new Quantity(0).CompareTo(null).Should().Be(1);
    }

    [Fact]
    public void Equality_IsByValue()
    {
        new Quantity(5).Should().Be(new Quantity(5));
        (new Quantity(5) == new Quantity(5)).Should().BeTrue();
        (new Quantity(5) != new Quantity(6)).Should().BeTrue();
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        new Quantity(42).ToString().Should().Be("42");
    }
}
