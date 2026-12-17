using System;
using System.Linq;
using FluentAssertions;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Procurement.Supplies.Services;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Procurement.Supplies;

public class CostPriceCalculatorTests
{
    [Fact]
    public void Calculate_WithNoSupplies_ReturnsZero()
    {
        CostPriceCalculator.Calculate([], Units(5), 1).Should().Be(Money.Zero());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Calculate_WithNoUnitsNeeded_ReturnsZero(int unitsNeeded)
    {
        Calculate(onHand: 10, unitsNeeded, (10, 5m)).Should().Be(0m);
    }

    [Fact]
    public void Calculate_WhenEverythingIsSold_ReturnsZero()
    {
        Calculate(onHand: 0, unitsNeeded: 1, (10, 5m), (10, 7m)).Should().Be(0m);
    }

    [Fact]
    public void Calculate_WhenNothingIsSold_UsesOldestSupply()
    {
        Calculate(onHand: 20, unitsNeeded: 1, (10, 5m), (10, 7m)).Should().Be(5m);
    }

    [Fact]
    public void Calculate_WhenOldestSupplyIsSoldOut_UsesNextSupply()
    {
        Calculate(onHand: 5, unitsNeeded: 1, (10, 5m), (10, 7m)).Should().Be(7m);
    }

    [Fact]
    public void Calculate_WhenUnitsSpanSupplies_AveragesOverUnitsTaken()
    {
        // 5 units are gone from the first supply: 5 x 5 + 5 x 7 = 60 for 10 units.
        Calculate(onHand: 15, unitsNeeded: 10, (10, 5m), (10, 7m)).Should().Be(6m);
    }

    [Fact]
    public void Calculate_WhenMoreUnitsNeededThanOnHand_AveragesOverWhatIsLeft()
    {
        // 12 left: 2 x 5 + 10 x 7 = 80 for 12 units = 6.666... rounded to 6.67.
        Calculate(onHand: 12, unitsNeeded: 100, (10, 5m), (10, 7m)).Should().Be(6.67m);
    }

    [Fact]
    public void Calculate_WhenOnHandExceedsReceived_StartsFromOldestSupply()
    {
        Calculate(onHand: 50, unitsNeeded: 15, (10, 5m), (10, 7m)).Should().Be(Math.Round((10 * 5m + 5 * 7m) / 15, 2, MidpointRounding.AwayFromZero));
    }

    [Fact]
    public void Calculate_UsesCostPrice_NotInvoicePrice()
    {
        var line = new SupplyLine(SkuOf("A"), Units(10), Uah(100m), Uah(4m));

        CostPriceCalculator.Calculate([line], Units(10), 1).Value.Should().Be(4m);
    }

    [Fact]
    public void Calculate_WithNullArguments_ThrowsValidation()
    {
        Action lines = () => CostPriceCalculator.Calculate(null!, Units(1), 1);
        Action onHand = () => CostPriceCalculator.Calculate([], null!, 1);

        lines.ShouldThrowValidation();
        onHand.ShouldThrowValidation();
    }

    private static decimal Calculate(int onHand, int unitsNeeded, params (int Quantity, decimal CostPrice)[] supplies)
    {
        var lines = supplies.Select(s => new SupplyLine(SkuOf("A"), Units(s.Quantity), Uah(s.CostPrice), Uah(s.CostPrice)));

        return CostPriceCalculator.Calculate(lines, Units(onHand), unitsNeeded).Value;
    }
}
