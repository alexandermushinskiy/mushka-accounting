using System;
using System.Collections.Generic;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.SharedKernel.ValueObjects;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.TestData;

internal static class TestExhibitions
{
    public static readonly DateOnly From = new(2026, 10, 1);
    public static readonly DateOnly To = new(2026, 10, 3);

    public static ExhibitionLine Line(string sku, int quantity, decimal unitPrice, decimal costPrice = 0m) =>
        new(SkuOf(sku), Units(quantity), Uah(unitPrice), Uah(costPrice));

    public static Exhibition Create(params ExhibitionLine[] lines) => CreateWith(lines);

    public static Exhibition CreateWith(
        IReadOnlyCollection<ExhibitionLine> lines,
        Payment? participation = null,
        Payment? accommodation = null,
        Payment? fare = null,
        string name = "Kyiv Fashion",
        DateOnly? from = null,
        DateOnly? to = null)
    {
        return new Exhibition(
            Guid.NewGuid(), name, from ?? From, to ?? To, "Kyiv", lines,
            participation, accommodation, fare, notes: null);
    }
}
