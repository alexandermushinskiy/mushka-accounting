using System;
using FluentAssertions;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.Sales.Orders.Events;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestOrders;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Sales.Orders;

public class OrderTests
{
    // ---- Construction and totals ----

    [Fact]
    public void Ctor_WithValidData_SetsProperties()
    {
        var id = Guid.NewGuid();
        var address = new DeliveryAddress("Lviv", "Lviv oblast");
        var lines = new[] { Line("A", 2, 10m, 4m) };

        var order = new Order(
            id, new OrderNumber("ord-7"), Customer, OrderType.Wholesale, SomeDate, PaymentMethod.LiqPay,
            lines, new Discount(10), address, "  gift wrap ");

        order.Id.Should().Be(id);
        order.Number.Value.Should().Be("ORD-7");
        order.Customer.Should().Be(Customer);
        order.Type.Should().Be(OrderType.Wholesale);
        order.OrderDate.Should().Be(SomeDate);
        order.PaymentMethod.Should().Be(PaymentMethod.LiqPay);
        order.Discount.Percent.Should().Be(10);
        order.DeliveryAddress.Should().Be(address);
        order.Notes.Should().Be("gift wrap");
        order.Lines.Should().Equal(lines);
    }

    [Fact]
    public void Ctor_WithoutDiscount_UsesNoDiscount()
    {
        var order = Create(Line("A", 1, 10m));

        order.Discount.Should().Be(Discount.None);
        order.Total.Value.Should().Be(10m);
    }

    [Fact]
    public void Subtotal_IsSumOfLineTotals()
    {
        var order = Create(Line("A", 2, 10.25m), Line("B", 3, 5m));

        order.Subtotal.Value.Should().Be(35.5m);
    }

    [Theory]
    [InlineData(0, 200)]
    [InlineData(15, 170)]
    [InlineData(100, 0)]
    public void Total_IsSubtotalMinusDiscount(int discount, int expected)
    {
        var order = CreateWith([Line("A", 2, 100m)], new Discount(discount));

        order.Total.Value.Should().Be(expected);
    }

    [Fact]
    public void Profit_IsTotalMinusGoodsCost()
    {
        var order = CreateWith([Line("A", 2, 100m, 30m), Line("B", 1, 50m, 20m)], new Discount(10));

        // Total = 250 x 0.9 = 225; cost = 60 + 20 = 80.
        order.Total.Value.Should().Be(225m);
        order.Profit.Should().Be(145m);
    }

    [Fact]
    public void Profit_CanBeNegative()
    {
        var order = CreateWith([Line("A", 1, 100m, 80m)], new Discount(50));

        order.Profit.Should().Be(-30m);
    }

    [Fact]
    public void Ctor_RaisesOrderRecorded_WithLineSnapshots()
    {
        var order = Create(Line("A", 2, 1m), Line("B", 1, 1m));

        var recorded = order.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<OrderRecorded>().Subject;
        recorded.OrderId.Should().Be(order.Id);
        recorded.Number.Should().Be(new OrderNumber("ORD-1"));
        recorded.Lines.Should().Equal(
            new OrderLineSnapshot(SkuOf("A"), Units(2)),
            new OrderLineSnapshot(SkuOf("B"), Units(1)));
    }

    [Fact]
    public void ClearDomainEvents_RemovesRaisedEvents()
    {
        var order = Create(Line("A", 1, 1m));

        order.ClearDomainEvents();

        order.DomainEvents.Should().BeEmpty();
    }

    // ---- Validation ----

    [Fact]
    public void Ctor_WithNullRequiredParts_ThrowsValidation()
    {
        var lines = new[] { Line("A", 1, 1m) };

        Action number = () => new Order(Guid.NewGuid(), null!, Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, lines);
        Action customer = () => new Order(Guid.NewGuid(), new OrderNumber("1"), null!, OrderType.Retail, SomeDate, PaymentMethod.Cash, lines);
        Action nullLines = () => new Order(Guid.NewGuid(), new OrderNumber("1"), Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, null!);

        number.ShouldThrowValidation();
        customer.ShouldThrowValidation();
        nullLines.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithoutLines_ThrowsBusinessRule()
    {
        Action act = () => Create();

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Ctor_WithDuplicateSku_ThrowsBusinessRule()
    {
        Action act = () => Create(Line("A", 1, 1m), Line("a", 1, 2m));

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
        var order = Create(Line("A", 1, 100m, 10m));
        var customer = new CustomerInfo(new PersonName("Ivan", "Franko"), new PhoneNumber("0671112233"));

        order.Update(
            new OrderNumber("ORD-2"), customer, OrderType.Wholesale, SomeDate.AddDays(1), PaymentMethod.TransferToCard,
            [Line("A", 2, 100m, 10m)], new Discount(25), new DeliveryAddress("Kyiv", "Kyiv"), " call first ");

        order.Number.Value.Should().Be("ORD-2");
        order.Customer.Should().Be(customer);
        order.Type.Should().Be(OrderType.Wholesale);
        order.OrderDate.Should().Be(SomeDate.AddDays(1));
        order.PaymentMethod.Should().Be(PaymentMethod.TransferToCard);
        order.Discount.Percent.Should().Be(25);
        order.DeliveryAddress!.City.Should().Be("Kyiv");
        order.Notes.Should().Be("call first");
        order.Total.Value.Should().Be(150m);
        order.Profit.Should().Be(130m);
    }

    [Fact]
    public void Update_WithoutDiscount_ResetsToNoDiscount()
    {
        var order = CreateWith([Line("A", 1, 100m)], new Discount(50));

        order.Update(order.Number, Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, [Line("A", 1, 100m)]);

        order.Discount.Should().Be(Discount.None);
        order.Total.Value.Should().Be(100m);
    }

    [Fact]
    public void Update_WhenQuantitiesChange_RaisesOrderRevised_WithPreviousAndCurrentLines()
    {
        var order = Create(Line("A", 2, 1m));
        order.ClearDomainEvents();

        order.Update(new OrderNumber("ORD-9"), Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, [Line("A", 1, 1m), Line("B", 4, 1m)]);

        var revised = order.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<OrderRevised>().Subject;
        revised.OrderId.Should().Be(order.Id);
        revised.Number.Value.Should().Be("ORD-9");
        revised.Previous.Should().Equal(new OrderLineSnapshot(SkuOf("A"), Units(2)));
        revised.Current.Should().Equal(
            new OrderLineSnapshot(SkuOf("A"), Units(1)),
            new OrderLineSnapshot(SkuOf("B"), Units(4)));
    }

    [Fact]
    public void Update_WhenOnlyPricesAndDetailsChange_RaisesNoEvent()
    {
        var order = Create(Line("A", 2, 1m), Line("B", 1, 1m));
        order.ClearDomainEvents();

        order.Update(order.Number, Customer, OrderType.Wholesale, SomeDate, PaymentMethod.Cash, [Line("B", 1, 5m), Line("A", 2, 3m)], notes: "x");

        order.DomainEvents.Should().BeEmpty();
        order.Total.Value.Should().Be(11m);
    }

    [Fact]
    public void Update_WithInvalidLines_ThrowsBusinessRule_AndKeepsState()
    {
        var order = Create(Line("A", 2, 10m));

        Action empty = () => order.Update(new OrderNumber("X"), Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, []);
        Action duplicate = () => order.Update(new OrderNumber("X"), Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, [Line("B", 1, 1m), Line("B", 1, 1m)]);
        Action zero = () => order.Update(new OrderNumber("X"), Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, [Line("B", 0, 1m)]);

        empty.ShouldThrowBusinessRule();
        duplicate.ShouldThrowBusinessRule();
        zero.ShouldThrowBusinessRule();
        order.Number.Value.Should().Be("ORD-1");
        order.Total.Value.Should().Be(20m);
        order.Lines.Should().ContainSingle();
    }

    [Fact]
    public void Update_WithNullRequiredParts_ThrowsValidation()
    {
        var order = Create(Line("A", 1, 1m));
        var lines = new[] { Line("A", 1, 1m) };

        Action number = () => order.Update(null!, Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, lines);
        Action customer = () => order.Update(order.Number, null!, OrderType.Retail, SomeDate, PaymentMethod.Cash, lines);
        Action nullLines = () => order.Update(order.Number, Customer, OrderType.Retail, SomeDate, PaymentMethod.Cash, null!);

        number.ShouldThrowValidation();
        customer.ShouldThrowValidation();
        nullLines.ShouldThrowValidation();
    }

    // ---- Delete ----

    [Fact]
    public void Delete_RaisesOrderDeleted_WithLineSnapshots()
    {
        var order = Create(Line("A", 2, 1m));
        order.ClearDomainEvents();

        order.Delete();

        var deleted = order.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<OrderDeleted>().Subject;
        deleted.OrderId.Should().Be(order.Id);
        deleted.Number.Value.Should().Be("ORD-1");
        deleted.Lines.Should().Equal(new OrderLineSnapshot(SkuOf("A"), Units(2)));
    }

    // ---- OrderLine ----

    [Fact]
    public void OrderLine_Totals_AreUnitAndCostPriceTimesQuantity()
    {
        var line = Line("A", 3, 12.5m, 4m);

        line.Total.Value.Should().Be(37.5m);
        line.CostTotal.Value.Should().Be(12m);
    }

    [Fact]
    public void OrderLine_WithNullPart_ThrowsValidation()
    {
        Action sku = () => new OrderLine(null!, Units(1), Uah(1m), Uah(1m));
        Action quantity = () => new OrderLine(SkuOf("A"), null!, Uah(1m), Uah(1m));
        Action unitPrice = () => new OrderLine(SkuOf("A"), Units(1), null!, Uah(1m));
        Action costPrice = () => new OrderLine(SkuOf("A"), Units(1), Uah(1m), null!);

        sku.ShouldThrowValidation();
        quantity.ShouldThrowValidation();
        unitPrice.ShouldThrowValidation();
        costPrice.ShouldThrowValidation();
    }

    [Fact]
    public void OrderLine_Equality_IsByAllFields()
    {
        Line("A", 1, 2m, 3m).Should().Be(Line("a", 1, 2m, 3m));
        Line("A", 1, 2m, 3m).Should().NotBe(Line("A", 2, 2m, 3m));
    }
}
