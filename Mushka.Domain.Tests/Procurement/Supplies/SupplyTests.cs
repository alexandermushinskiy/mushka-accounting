using System;
using FluentAssertions;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Procurement.Supplies.Events;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestSupplies;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Procurement.Supplies;

public class SupplyTests
{
    // ---- Construction and totals ----

    [Fact]
    public void Ctor_WithValidData_SetsProperties()
    {
        var id = Guid.NewGuid();
        var supplierId = Guid.NewGuid();
        var lines = new[] { Line("A", 2, 10m) };

        var supply = new Supply(
            id, supplierId, "  Winter batch ", SomeDate.AddDays(-3), SomeDate, PaymentMethod.Cash, lines,
            notes: "  checked ");

        supply.Id.Should().Be(id);
        supply.SupplierId.Should().Be(supplierId);
        supply.Description.Should().Be("Winter batch");
        supply.RequestDate.Should().Be(SomeDate.AddDays(-3));
        supply.ReceivedDate.Should().Be(SomeDate);
        supply.PaymentMethod.Should().Be(PaymentMethod.Cash);
        supply.Notes.Should().Be("checked");
        supply.Prepayment.Should().BeNull();
        supply.DeliveryPayment.Should().BeNull();
        supply.BankFee.Should().Be(Money.Zero());
        supply.Lines.Should().Equal(lines);
    }

    [Fact]
    public void Cost_IsSumOfLineTotals()
    {
        var supply = Create(Line("A", 3, 10.50m), Line("B", 2, 4m));

        supply.Cost.Value.Should().Be(39.50m);
    }

    [Fact]
    public void TotalCost_AddsDeliveryAndBankFee()
    {
        var supply = CreateWith([Line("A", 10, 10m)], deliveryPayment: Paid(50m), bankFee: Uah(2.5m));

        supply.Cost.Value.Should().Be(100m);
        supply.TotalCost.Value.Should().Be(152.5m);
    }

    [Fact]
    public void TotalCost_WithoutDeliveryAndFee_EqualsCost()
    {
        var supply = Create(Line("A", 10, 10m));

        supply.TotalCost.Should().Be(supply.Cost);
    }

    [Theory]
    [InlineData(null, 100)]
    [InlineData(30, 70)]
    [InlineData(100, 0)]
    public void BalanceDue_IsCostMinusPrepayment(int? prepayment, int expected)
    {
        var supply = CreateWith([Line("A", 10, 10m)], prepayment: prepayment is null ? null : Paid(prepayment.Value));

        supply.BalanceDue.Value.Should().Be(expected);
    }

    [Fact]
    public void BalanceDue_IgnoresDeliveryAndBankFee()
    {
        var supply = CreateWith([Line("A", 10, 10m)], prepayment: Paid(40m), deliveryPayment: Paid(20m), bankFee: Uah(1m));

        supply.BalanceDue.Value.Should().Be(60m);
    }

    [Fact]
    public void Ctor_WithPrepaymentGreaterThanCost_ThrowsValidation()
    {
        Action act = () => CreateWith([Line("A", 10, 10m)], prepayment: Paid(100.01m));

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_PrepaymentIsLimitedByCost_NotByTotalCost()
    {
        Action act = () => CreateWith([Line("A", 10, 10m)], prepayment: Paid(120m), deliveryPayment: Paid(50m));

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_RaisesSupplyRecorded_WithLineSnapshots()
    {
        var supply = Create(Line("A", 3, 1m), Line("B", 5, 1m));

        var recorded = supply.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<SupplyRecorded>().Subject;
        recorded.SupplyId.Should().Be(supply.Id);
        recorded.SupplierId.Should().Be(SupplierId);
        recorded.Lines.Should().Equal(
            new SupplyLineSnapshot(SkuOf("A"), Units(3)),
            new SupplyLineSnapshot(SkuOf("B"), Units(5)));
    }

    // ---- Line validation ----

    [Fact]
    public void Ctor_WithoutLines_ThrowsBusinessRule()
    {
        Action act = () => Create();

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Ctor_WithNullLines_ThrowsValidation()
    {
        Action act = () => CreateWith(null!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithDuplicateSku_ThrowsBusinessRule()
    {
        Action act = () => Create(Line("A", 1, 1m), Line(" a ", 2, 2m));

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
        var supply = Create(Line("A", 1, 10m));
        var newSupplier = Guid.NewGuid();

        supply.Update(
            newSupplier, " New ", SomeDate, SomeDate.AddDays(1), PaymentMethod.LiqPay,
            [Line("A", 4, 10m), Line("B", 1, 5m)], Paid(45m), Paid(10m), Uah(1m), " n ");

        supply.SupplierId.Should().Be(newSupplier);
        supply.Description.Should().Be("New");
        supply.ReceivedDate.Should().Be(SomeDate.AddDays(1));
        supply.PaymentMethod.Should().Be(PaymentMethod.LiqPay);
        supply.Notes.Should().Be("n");
        supply.Lines.Should().HaveCount(2);
        supply.Cost.Value.Should().Be(45m);
        supply.TotalCost.Value.Should().Be(56m);
        supply.BalanceDue.Value.Should().Be(0m);
    }

    [Fact]
    public void Update_WhenQuantitiesChange_RaisesSupplyRevised_WithPreviousAndCurrentLines()
    {
        var supply = Create(Line("A", 3, 1m));
        supply.ClearDomainEvents();

        supply.Update(SupplierId, null, SomeDate, SomeDate, PaymentMethod.Cash, [Line("A", 5, 1m), Line("B", 1, 1m)]);

        var revised = supply.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<SupplyRevised>().Subject;
        revised.SupplyId.Should().Be(supply.Id);
        revised.SupplierId.Should().Be(SupplierId);
        revised.Previous.Should().Equal(new SupplyLineSnapshot(SkuOf("A"), Units(3)));
        revised.Current.Should().Equal(
            new SupplyLineSnapshot(SkuOf("A"), Units(5)),
            new SupplyLineSnapshot(SkuOf("B"), Units(1)));
    }

    [Fact]
    public void Update_WhenSkuIsReplaced_RaisesSupplyRevised()
    {
        var supply = Create(Line("A", 3, 1m));
        supply.ClearDomainEvents();

        supply.Update(SupplierId, null, SomeDate, SomeDate, PaymentMethod.Cash, [Line("B", 3, 1m)]);

        supply.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<SupplyRevised>();
    }

    [Fact]
    public void Update_WhenOnlyPricesAndDetailsChange_RaisesNoEvent()
    {
        var supply = Create(Line("A", 3, 1m), Line("B", 2, 1m));
        supply.ClearDomainEvents();

        supply.Update(Guid.NewGuid(), "x", SomeDate, SomeDate, PaymentMethod.LiqPay, [Line("B", 2, 9m), Line("A", 3, 7m)]);

        supply.DomainEvents.Should().BeEmpty();
        supply.Cost.Value.Should().Be(39m);
    }

    [Fact]
    public void Update_WithPrepaymentGreaterThanCost_ThrowsValidation_AndKeepsState()
    {
        var supply = Create(Line("A", 10, 10m));

        Action act = () => supply.Update(SupplierId, "changed", SomeDate, SomeDate, PaymentMethod.Cash, [Line("A", 1, 10m)], Paid(11m));

        act.ShouldThrowValidation();
        supply.Cost.Value.Should().Be(100m);
        supply.Description.Should().BeNull();
        supply.Lines.Should().ContainSingle().Which.Quantity.Value.Should().Be(10);
    }

    [Fact]
    public void Update_WithInvalidLines_ThrowsBusinessRule_AndKeepsState()
    {
        var supply = Create(Line("A", 10, 10m));

        Action empty = () => supply.Update(SupplierId, null, SomeDate, SomeDate, PaymentMethod.Cash, []);
        Action duplicate = () => supply.Update(SupplierId, null, SomeDate, SomeDate, PaymentMethod.Cash, [Line("A", 1, 1m), Line("A", 2, 1m)]);
        Action zero = () => supply.Update(SupplierId, null, SomeDate, SomeDate, PaymentMethod.Cash, [Line("A", 0, 1m)]);

        empty.ShouldThrowBusinessRule();
        duplicate.ShouldThrowBusinessRule();
        zero.ShouldThrowBusinessRule();
        supply.Lines.Should().ContainSingle();
        supply.Cost.Value.Should().Be(100m);
    }

    // ---- Delete ----

    [Fact]
    public void Delete_RaisesSupplyDeleted_WithLineSnapshots()
    {
        var supply = Create(Line("A", 3, 1m));
        supply.ClearDomainEvents();

        supply.Delete();

        var deleted = supply.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<SupplyDeleted>().Subject;
        deleted.SupplyId.Should().Be(supply.Id);
        deleted.SupplierId.Should().Be(SupplierId);
        deleted.Lines.Should().Equal(new SupplyLineSnapshot(SkuOf("A"), Units(3)));
    }

    // ---- SupplyLine ----

    [Fact]
    public void SupplyLine_Total_IsUnitPriceTimesQuantity()
    {
        var line = new SupplyLine(SkuOf("A"), Units(3), Uah(2.5m), Uah(3m));

        line.Total.Value.Should().Be(7.5m);
        line.CostPrice.Value.Should().Be(3m);
    }

    [Fact]
    public void SupplyLine_WithNullPart_ThrowsValidation()
    {
        Action sku = () => new SupplyLine(null!, Units(1), Uah(1m), Uah(1m));
        Action quantity = () => new SupplyLine(SkuOf("A"), null!, Uah(1m), Uah(1m));
        Action unitPrice = () => new SupplyLine(SkuOf("A"), Units(1), null!, Uah(1m));
        Action costPrice = () => new SupplyLine(SkuOf("A"), Units(1), Uah(1m), null!);

        sku.ShouldThrowValidation();
        quantity.ShouldThrowValidation();
        unitPrice.ShouldThrowValidation();
        costPrice.ShouldThrowValidation();
    }

    [Fact]
    public void SupplyLine_Equality_IsByAllFields()
    {
        Line("A", 1, 2m, 3m).Should().Be(Line("a", 1, 2m, 3m));
        Line("A", 1, 2m, 3m).Should().NotBe(Line("A", 1, 2m, 4m));
    }
}
