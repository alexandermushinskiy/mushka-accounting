using System;
using System.Linq;
using FluentAssertions;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestCorporateOrders;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Sales.CorporateOrders;

public class CorporateOrderTests
{
    // ---- Construction and totals ----

    [Fact]
    public void Ctor_WithValidData_SetsProperties()
    {
        var id = Guid.NewGuid();
        var address = new DeliveryAddress("Odesa", "Odesa oblast");

        var order = new CorporateOrder(
            id, new OrderNumber("corp-3"), SomeDate, Client, PaymentMethod.TransferToBankAccount,
            [Line("  Logo socks ", 10, 50m, 20m)], new TaxRate(20), Paid(100m), Paid(30m), address, "  urgent ");

        order.Id.Should().Be(id);
        order.Number.Value.Should().Be("CORP-3");
        order.OrderDate.Should().Be(SomeDate);
        order.Client.Should().Be(Client);
        order.PaymentMethod.Should().Be(PaymentMethod.TransferToBankAccount);
        order.Tax.Percent.Should().Be(20);
        order.Prepayment.Should().Be(Paid(100m));
        order.DeliveryPayment.Should().Be(Paid(30m));
        order.DeliveryAddress.Should().Be(address);
        order.Notes.Should().Be("urgent");

        var line = order.Lines.Should().ContainSingle().Subject;
        line.Name.Should().Be("Logo socks");
        line.Quantity.Value.Should().Be(10);
        line.UnitPrice.Value.Should().Be(50m);
        line.CostPrice.Value.Should().Be(20m);
    }

    [Fact]
    public void Ctor_WithoutTax_UsesNoTax()
    {
        var order = Create(Line("Socks", 2, 10m));

        order.Tax.Should().Be(TaxRate.None);
        order.TaxAmount.Should().Be(Money.Zero());
        order.Total.Value.Should().Be(20m);
    }

    [Theory]
    [InlineData(0, 0, 1000)]
    [InlineData(20, 200, 1200)]
    [InlineData(100, 1000, 2000)]
    public void Total_IsSubtotalPlusTax(int taxPercent, int expectedTax, int expectedTotal)
    {
        var order = CreateWith([Line("A", 10, 60m), Line("B", 8, 50m)], new TaxRate(taxPercent));

        order.Subtotal.Value.Should().Be(1000m);
        order.TaxAmount.Value.Should().Be(expectedTax);
        order.Total.Value.Should().Be(expectedTotal);
    }

    [Fact]
    public void Profit_IsSubtotalMinusProductionCost_ExcludingTax()
    {
        var order = CreateWith([Line("A", 10, 60m, 25m), Line("B", 8, 50m, 30m)], new TaxRate(20));

        // Subtotal 1000; production cost 250 + 240 = 490.
        order.Profit.Should().Be(510m);
    }

    [Fact]
    public void Profit_CanBeNegative()
    {
        var order = Create(Line("A", 1, 10m, 15m));

        order.Profit.Should().Be(-5m);
    }

    [Theory]
    [InlineData(null, 1200)]
    [InlineData(200, 1000)]
    [InlineData(1200, 0)]
    public void BalanceDue_IsTotalMinusPrepayment(int? prepayment, int expected)
    {
        var order = CreateWith([Line("A", 10, 100m)], new TaxRate(20), prepayment is null ? null : Paid(prepayment.Value));

        order.BalanceDue.Value.Should().Be(expected);
    }

    [Fact]
    public void Ctor_WithPrepaymentGreaterThanTotal_ThrowsValidation()
    {
        Action act = () => CreateWith([Line("A", 10, 100m)], new TaxRate(20), Paid(1200.01m));

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_RaisesNoEvents()
    {
        Create(Line("A", 1, 1m)).DomainEvents.Should().BeEmpty();
    }

    // ---- Validation ----

    [Fact]
    public void Ctor_WithNullRequiredParts_ThrowsValidation()
    {
        var lines = new[] { Line("A", 1, 1m) };

        Action number = () => new CorporateOrder(Guid.NewGuid(), null!, SomeDate, Client, PaymentMethod.Cash, lines);
        Action client = () => new CorporateOrder(Guid.NewGuid(), new OrderNumber("1"), SomeDate, null!, PaymentMethod.Cash, lines);
        Action nullLines = () => new CorporateOrder(Guid.NewGuid(), new OrderNumber("1"), SomeDate, Client, PaymentMethod.Cash, null!);

        number.ShouldThrowValidation();
        client.ShouldThrowValidation();
        nullLines.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithoutLines_ThrowsBusinessRule()
    {
        Action act = () => Create();

        act.ShouldThrowBusinessRule();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_WithBlankLineName_ThrowsBusinessRule(string? name)
    {
        Action act = () => Create(Line(name!, 1, 1m));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Ctor_WithZeroQuantityLine_ThrowsBusinessRule()
    {
        Action act = () => Create(Line("A", 0, 1m));

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Ctor_AllowsLinesWithTheSameName()
    {
        var order = Create(Line("Socks", 1, 1m), Line("Socks", 2, 1m));

        order.Lines.Should().HaveCount(2);
    }

    // ---- Update ----

    [Fact]
    public void Update_ReplacesValues_AndRecalculatesTotals()
    {
        var order = Create(Line("A", 1, 100m, 50m));
        var client = new CorporateClient("Globex", null, null, null);

        order.Update(
            new OrderNumber("CORP-2"), SomeDate.AddDays(2), client, PaymentMethod.Cash,
            [Line("B", 4, 100m, 30m)], new TaxRate(10), Paid(440m), notes: " n ");

        order.Number.Value.Should().Be("CORP-2");
        order.OrderDate.Should().Be(SomeDate.AddDays(2));
        order.Client.Should().Be(client);
        order.PaymentMethod.Should().Be(PaymentMethod.Cash);
        order.Notes.Should().Be("n");
        order.Lines.Should().ContainSingle().Which.Name.Should().Be("B");
        order.Subtotal.Value.Should().Be(400m);
        order.Total.Value.Should().Be(440m);
        order.Profit.Should().Be(280m);
        order.BalanceDue.Value.Should().Be(0m);
        order.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Update_WithSameLines_KeepsExistingLineInstances()
    {
        var order = Create(Line("A", 1, 100m, 50m), Line("B", 2, 10m));
        var before = order.Lines.ToList();

        order.Update(order.Number, SomeDate, Client, PaymentMethod.Cash, [Line(" A ", 1, 100m, 50m), Line("B", 2, 10m)]);

        order.Lines.Should().HaveCount(2);
        order.Lines.Zip(before).Should().OnlyContain(pair => ReferenceEquals(pair.First, pair.Second));
    }

    [Fact]
    public void Update_WithChangedLines_ReplacesLines()
    {
        var order = Create(Line("A", 1, 100m), Line("B", 2, 10m));
        var before = order.Lines.ToList();

        order.Update(order.Number, SomeDate, Client, PaymentMethod.Cash, [Line("B", 2, 10m), Line("A", 1, 100m)]);

        order.Lines.Select(l => l.Name).Should().Equal("B", "A");
        order.Lines.Should().NotContain(line => before.Any(old => ReferenceEquals(old, line)));
    }

    [Fact]
    public void Update_WithoutTax_ResetsToNoTax()
    {
        var order = CreateWith([Line("A", 1, 100m)], new TaxRate(20));

        order.Update(order.Number, SomeDate, Client, PaymentMethod.Cash, [Line("A", 1, 100m)]);

        order.Tax.Should().Be(TaxRate.None);
        order.Total.Value.Should().Be(100m);
    }

    [Fact]
    public void Update_WithPrepaymentGreaterThanTotal_ThrowsValidation_AndKeepsState()
    {
        var order = Create(Line("A", 10, 100m));

        Action act = () => order.Update(new OrderNumber("X"), SomeDate, Client, PaymentMethod.Cash, [Line("A", 1, 100m)], prepayment: Paid(101m));

        act.ShouldThrowValidation();
        order.Number.Value.Should().Be("CORP-1");
        order.Total.Value.Should().Be(1000m);
        order.Lines.Should().ContainSingle().Which.Quantity.Value.Should().Be(10);
    }

    [Fact]
    public void Update_WithInvalidLines_ThrowsBusinessRule_AndKeepsState()
    {
        var order = Create(Line("A", 10, 100m));

        Action empty = () => order.Update(order.Number, SomeDate, Client, PaymentMethod.Cash, []);
        Action blankName = () => order.Update(order.Number, SomeDate, Client, PaymentMethod.Cash, [Line(" ", 1, 1m)]);
        Action zero = () => order.Update(order.Number, SomeDate, Client, PaymentMethod.Cash, [Line("A", 0, 1m)]);

        empty.ShouldThrowBusinessRule();
        blankName.ShouldThrowBusinessRule();
        zero.ShouldThrowBusinessRule();
        order.Lines.Should().ContainSingle();
        order.Total.Value.Should().Be(1000m);
    }

    [Fact]
    public void Update_WithNullRequiredParts_ThrowsValidation()
    {
        var order = Create(Line("A", 1, 1m));
        var lines = new[] { Line("A", 1, 1m) };

        Action number = () => order.Update(null!, SomeDate, Client, PaymentMethod.Cash, lines);
        Action client = () => order.Update(order.Number, SomeDate, null!, PaymentMethod.Cash, lines);
        Action nullLines = () => order.Update(order.Number, SomeDate, Client, PaymentMethod.Cash, null!);

        number.ShouldThrowValidation();
        client.ShouldThrowValidation();
        nullLines.ShouldThrowValidation();
    }
}
