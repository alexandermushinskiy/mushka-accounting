using System;
using System.Collections.Generic;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.TestData;

internal static class TestOrders
{
    public static readonly CustomerInfo Customer = new(new PersonName("Anna", "Shevchenko"), new PhoneNumber("0501234567"));

    public static OrderLine Line(string sku, int quantity, decimal unitPrice, decimal costPrice = 0m) =>
        new(SkuOf(sku), Units(quantity), Uah(unitPrice), Uah(costPrice));

    public static Order Create(params OrderLine[] lines) => CreateWith(lines);

    public static Order CreateWith(
        IReadOnlyCollection<OrderLine> lines,
        Discount? discount = null,
        string number = "ORD-1",
        string? notes = null)
    {
        return new Order(
            Guid.NewGuid(), new OrderNumber(number), Customer, OrderType.Retail, SomeDate,
            PaymentMethod.Cash, lines, discount, deliveryAddress: null, notes);
    }
}
