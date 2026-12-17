using System;
using FluentAssertions;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.Sales.Exhibitions.Events;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestExhibitions;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Sales.Exhibitions;

public class ExhibitionTests
{
    // ---- Construction and totals ----

    [Fact]
    public void Ctor_WithValidData_SetsProperties()
    {
        var id = Guid.NewGuid();
        var lines = new[] { Line("A", 2, 100m, 40m) };

        var exhibition = new Exhibition(
            id, "Kyiv Fashion", From, To, "Kyiv", lines, Paid(1000m), Paid(500m, PaymentMethod.TransferToCard), Paid(200m), "booth 12");

        exhibition.Id.Should().Be(id);
        exhibition.Name.Should().Be("Kyiv Fashion");
        exhibition.FromDate.Should().Be(From);
        exhibition.ToDate.Should().Be(To);
        exhibition.City.Should().Be("Kyiv");
        exhibition.ParticipationCost.Should().Be(Paid(1000m));
        exhibition.AccommodationCost.Should().Be(Paid(500m, PaymentMethod.TransferToCard));
        exhibition.FareCost.Should().Be(Paid(200m));
        exhibition.Notes.Should().Be("booth 12");
        exhibition.Lines.Should().Equal(lines);
    }

    [Fact]
    public void Revenue_IsSumOfLineTotals()
    {
        var exhibition = Create(Line("A", 3, 100m), Line("B", 2, 50.5m));

        exhibition.Revenue.Value.Should().Be(401m);
    }

    [Fact]
    public void TotalExpenses_IsSumOfAllCosts()
    {
        var exhibition = CreateWith([], Paid(1000m), Paid(500m), Paid(200m));

        exhibition.TotalExpenses.Value.Should().Be(1700m);
    }

    [Fact]
    public void TotalExpenses_WithoutCosts_IsZero()
    {
        Create().TotalExpenses.Should().Be(Money.Zero());
    }

    [Fact]
    public void Profit_IsRevenueMinusGoodsCostMinusExpenses()
    {
        var exhibition = CreateWith([Line("A", 10, 200m, 80m), Line("B", 5, 100m, 30m)], Paid(500m), fare: Paid(100m));

        // Revenue 2500; goods 800 + 150 = 950; expenses 600.
        exhibition.Revenue.Value.Should().Be(2500m);
        exhibition.Profit.Should().Be(950m);
    }

    [Fact]
    public void Profit_WithoutSales_IsMinusExpenses()
    {
        var exhibition = CreateWith([], Paid(300m), Paid(200m));

        exhibition.Revenue.Should().Be(Money.Zero());
        exhibition.Profit.Should().Be(-500m);
    }

    [Fact]
    public void Ctor_WithSales_RaisesExhibitionRecorded_WithLineSnapshots()
    {
        var exhibition = Create(Line("A", 3, 1m), Line("B", 1, 1m));

        var recorded = exhibition.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ExhibitionRecorded>().Subject;
        recorded.ExhibitionId.Should().Be(exhibition.Id);
        recorded.Name.Should().Be("Kyiv Fashion");
        recorded.Lines.Should().Equal(
            new ExhibitionLineSnapshot(SkuOf("A"), Units(3)),
            new ExhibitionLineSnapshot(SkuOf("B"), Units(1)));
    }

    [Fact]
    public void Ctor_WithoutSales_RaisesNoEvent()
    {
        Create().DomainEvents.Should().BeEmpty();
    }

    /// <summary>
    /// Suspected domain bug: every other aggregate trims its name (Product, Supplier, Expense purpose,
    /// CorporateOrderLine), but Exhibition stores Name, City and Notes untrimmed.
    /// </summary>
    [Fact]
    public void Ctor_TrimsName()
    {
        var exhibition = CreateWith([], name: "  Kyiv Fashion  ");

        exhibition.Name.Should().Be("Kyiv Fashion");
    }

    // ---- Validation ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Ctor_WithBlankName_ThrowsValidation(string? name)
    {
        Action act = () => CreateWith([], name: name!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithNullLines_ThrowsValidation()
    {
        Action act = () => CreateWith(null!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithEndDateBeforeStartDate_ThrowsBusinessRule()
    {
        Action act = () => CreateWith([], from: new DateOnly(2026, 10, 2), to: new DateOnly(2026, 10, 1));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Ctor_OneDayExhibition_IsAllowed()
    {
        var day = new DateOnly(2026, 10, 2);

        var exhibition = CreateWith([], from: day, to: day);

        exhibition.FromDate.Should().Be(exhibition.ToDate);
    }

    [Fact]
    public void Ctor_WithDuplicateSku_ThrowsBusinessRule()
    {
        Action act = () => Create(Line("A", 1, 1m), Line("a", 2, 1m));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Ctor_WithZeroQuantityLine_ThrowsBusinessRule()
    {
        Action act = () => Create(Line("A", 0, 1m));

        act.ShouldThrowBusinessRule();
    }

    // ---- Update ----

    [Fact]
    public void Update_ReplacesValues_AndRecalculatesTotals()
    {
        var exhibition = Create(Line("A", 1, 100m, 50m));
        var from = new DateOnly(2026, 11, 1);

        exhibition.Update("Lviv Expo", from, from.AddDays(1), "Lviv", [Line("A", 3, 100m, 50m)], Paid(100m), notes: "n");

        exhibition.Name.Should().Be("Lviv Expo");
        exhibition.FromDate.Should().Be(from);
        exhibition.ToDate.Should().Be(from.AddDays(1));
        exhibition.City.Should().Be("Lviv");
        exhibition.ParticipationCost.Should().Be(Paid(100m));
        exhibition.AccommodationCost.Should().BeNull();
        exhibition.FareCost.Should().BeNull();
        exhibition.Notes.Should().Be("n");
        exhibition.Revenue.Value.Should().Be(300m);
        exhibition.Profit.Should().Be(50m);
    }

    [Fact]
    public void Update_WhenQuantitiesChange_RaisesExhibitionRevised_WithPreviousAndCurrentLines()
    {
        var exhibition = Create(Line("A", 3, 1m));
        exhibition.ClearDomainEvents();

        exhibition.Update("Renamed", From, To, null, [Line("A", 1, 1m), Line("B", 2, 1m)]);

        var revised = exhibition.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ExhibitionRevised>().Subject;
        revised.ExhibitionId.Should().Be(exhibition.Id);
        revised.Name.Should().Be("Renamed");
        revised.Previous.Should().Equal(new ExhibitionLineSnapshot(SkuOf("A"), Units(3)));
        revised.Current.Should().Equal(
            new ExhibitionLineSnapshot(SkuOf("A"), Units(1)),
            new ExhibitionLineSnapshot(SkuOf("B"), Units(2)));
    }

    [Fact]
    public void Update_FromNoSalesToSales_RaisesExhibitionRevised()
    {
        var exhibition = Create();

        exhibition.Update("Kyiv Fashion", From, To, null, [Line("A", 1, 1m)]);

        var revised = exhibition.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ExhibitionRevised>().Subject;
        revised.Previous.Should().BeEmpty();
        revised.Current.Should().ContainSingle();
    }

    [Fact]
    public void Update_WhenOnlyPricesAndDetailsChange_RaisesNoEvent()
    {
        var exhibition = Create(Line("A", 3, 1m), Line("B", 1, 1m));
        exhibition.ClearDomainEvents();

        exhibition.Update("Other", From, To.AddDays(1), "Lviv", [Line("B", 1, 9m), Line("A", 3, 2m)], Paid(1m));

        exhibition.DomainEvents.Should().BeEmpty();
        exhibition.Revenue.Value.Should().Be(15m);
    }

    [Fact]
    public void Update_WithInvalidData_Throws_AndKeepsState()
    {
        var exhibition = Create(Line("A", 3, 10m));

        Action dates = () => exhibition.Update("X", To, From, null, [Line("A", 1, 1m)]);
        Action duplicate = () => exhibition.Update("X", From, To, null, [Line("A", 1, 1m), Line("A", 1, 1m)]);
        Action zero = () => exhibition.Update("X", From, To, null, [Line("A", 0, 1m)]);
        Action blankName = () => exhibition.Update(" ", From, To, null, [Line("A", 1, 1m)]);
        Action nullLines = () => exhibition.Update("X", From, To, null, null!);

        dates.ShouldThrowBusinessRule();
        duplicate.ShouldThrowBusinessRule();
        zero.ShouldThrowBusinessRule();
        blankName.ShouldThrowValidation();
        nullLines.ShouldThrowValidation();
        exhibition.Name.Should().Be("Kyiv Fashion");
        exhibition.Revenue.Value.Should().Be(30m);
        exhibition.Lines.Should().ContainSingle();
    }

    // ---- Delete ----

    [Fact]
    public void Delete_WithSales_RaisesExhibitionDeleted_WithLineSnapshots()
    {
        var exhibition = Create(Line("A", 3, 1m));
        exhibition.ClearDomainEvents();

        exhibition.Delete();

        var deleted = exhibition.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<ExhibitionDeleted>().Subject;
        deleted.ExhibitionId.Should().Be(exhibition.Id);
        deleted.Name.Should().Be("Kyiv Fashion");
        deleted.Lines.Should().Equal(new ExhibitionLineSnapshot(SkuOf("A"), Units(3)));
    }

    [Fact]
    public void Delete_WithoutSales_RaisesNoEvent()
    {
        var exhibition = Create();

        exhibition.Delete();

        exhibition.DomainEvents.Should().BeEmpty();
    }

    // ---- ExhibitionLine ----

    [Fact]
    public void ExhibitionLine_Totals_AreUnitAndCostPriceTimesQuantity()
    {
        var line = Line("A", 4, 25m, 10m);

        line.Total.Value.Should().Be(100m);
        line.CostTotal.Value.Should().Be(40m);
    }

    [Fact]
    public void ExhibitionLine_WithNullPart_ThrowsValidation()
    {
        Action sku = () => new ExhibitionLine(null!, Units(1), Uah(1m), Uah(1m));
        Action quantity = () => new ExhibitionLine(SkuOf("A"), null!, Uah(1m), Uah(1m));
        Action unitPrice = () => new ExhibitionLine(SkuOf("A"), Units(1), null!, Uah(1m));
        Action costPrice = () => new ExhibitionLine(SkuOf("A"), Units(1), Uah(1m), null!);

        sku.ShouldThrowValidation();
        quantity.ShouldThrowValidation();
        unitPrice.ShouldThrowValidation();
        costPrice.ShouldThrowValidation();
    }

    [Fact]
    public void ExhibitionLine_Equality_IsByAllFields()
    {
        Line("A", 1, 2m, 1m).Should().Be(Line("a", 1, 2m, 1m));
        Line("A", 1, 2m, 1m).Should().NotBe(Line("A", 1, 2m, 0m));
    }
}
