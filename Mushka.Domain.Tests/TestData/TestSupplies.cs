using System;
using System.Collections.Generic;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.TestData;

internal static class TestSupplies
{
    public static readonly Guid SupplierId = Guid.NewGuid();

    public static SupplyLine Line(string sku, int quantity, decimal unitPrice, decimal? costPrice = null) =>
        new(SkuOf(sku), Units(quantity), Uah(unitPrice), Uah(costPrice ?? unitPrice));

    public static Supply Create(params SupplyLine[] lines) => CreateWith(lines);

    public static Supply CreateWith(
        IReadOnlyCollection<SupplyLine> lines,
        Payment? prepayment = null,
        Payment? deliveryPayment = null,
        Money? bankFee = null,
        string? description = null,
        string? notes = null)
    {
        return new Supply(
            Guid.NewGuid(), SupplierId, description, SomeDate.AddDays(-7), SomeDate, PaymentMethod.TransferToCard,
            lines, prepayment, deliveryPayment, bankFee, notes);
    }
}
