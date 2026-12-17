using System;
using System.Collections.Generic;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.TestData;

internal static class TestCorporateOrders
{
    public static readonly CorporateClient Client = new("Acme LLC", "Petro", "petro@acme.ua", "+380501234567");

    public static CorporateOrderLineDraft Line(string name, int quantity, decimal unitPrice, decimal costPrice = 0m) =>
        new(name, Units(quantity), Uah(unitPrice), Uah(costPrice));

    public static CorporateOrder Create(params CorporateOrderLineDraft[] lines) => CreateWith(lines);

    public static CorporateOrder CreateWith(
        IReadOnlyCollection<CorporateOrderLineDraft> lines,
        TaxRate? tax = null,
        Payment? prepayment = null,
        string number = "CORP-1",
        string? notes = null)
    {
        return new CorporateOrder(
            Guid.NewGuid(), new OrderNumber(number), SomeDate, Client, PaymentMethod.TransferToBankAccount,
            lines, tax, prepayment, deliveryPayment: null, deliveryAddress: null, notes);
    }
}
