using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Procurement.Supplies.Services;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Providers;

public class CostPriceCalculatorTests
{
    [Fact]
    public void Calculate_WhenNothingIsSold_UsesOldestSupply()
    {
        var actual = Calculate(onHand: 10, unitsNeeded: 1, (10, 1.2m));

        actual.Should().Be(1.2m);
    }

    [Fact]
    public void Calculate_WhenOldestSupplyIsSoldOut_UsesNextSupply()
    {
        var actual = Calculate(onHand: 13, unitsNeeded: 1, (10, 1.2m), (13, 1.5m));

        actual.Should().Be(1.5m);
    }

    [Fact]
    public void Calculate_WhenUnitsSpanSupplies_AveragesOverTheUnitsTaken()
    {
        // 23 received, 15 in stock -> 8 gone; 2 left @1.2, then 13 @2.5; 4 needed = 2 @1.2 + 2 @2.5
        var actual = Calculate(onHand: 15, unitsNeeded: 4, (10, 1.2m), (13, 2.5m));

        actual.Should().Be(1.85m);
    }

    [Fact]
    public void Calculate_WhenSupplyOnlyPartlyCoversRequest_WeightsByUnitsActuallyTaken()
    {
        // 1 unit left @1 and 10 @4; 3 needed = 1 @1 + 2 @4 = 3.00
        var actual = Calculate(onHand: 11, unitsNeeded: 3, (5, 1m), (10, 4m), (0, 9m));
        // 15 received, 11 in stock -> 4 gone: 1 left @1, 10 @4

        actual.Should().Be(3m);
    }

    [Fact]
    public void Calculate_WhenNothingIsInStockOrNeeded_ReturnsZero()
    {
        Calculate(onHand: 0, unitsNeeded: 3, (10, 1.2m)).Should().Be(0);
        Calculate(onHand: 10, unitsNeeded: 0, (10, 1.2m)).Should().Be(0);
        CostPriceCalculator.Calculate(new List<SupplyLine>(), Quantity.Zero, 1).Value.Should().Be(0);
    }

    [Fact]
    public void Calculate_WhenStockExceedsSupplies_StartsFromTheOldestSupply()
    {
        var actual = Calculate(onHand: 50, unitsNeeded: 1, (10, 1.2m), (13, 1.5m));

        actual.Should().Be(1.2m);
    }

    private static decimal Calculate(int onHand, int unitsNeeded, params (int Quantity, decimal CostPrice)[] supplies)
    {
        var lines = supplies
            .Where(s => s.Quantity > 0)
            .Select(s => new SupplyLine(new Sku("SK-1"), new Quantity(s.Quantity), new Money(s.CostPrice), new Money(s.CostPrice)))
            .ToList();

        return CostPriceCalculator.Calculate(lines, new Quantity(onHand), unitsNeeded).Value;
    }
}
