using Mushka.Application.Exhibitions.Queries.GetExhibitionDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.SharedKernel.ValueObjects;
using System.Collections.Generic;
using System.Linq;

namespace Mushka.Application.Exhibitions.Converters;

public sealed class ExhibitionDetailsConverter : IExhibitionDetailsConverter
{
    public ExhibitionDetailsReadModel ToReadModel(Exhibition exhibition, IEnumerable<Product> products)
    {
        var variants = (products ?? Enumerable.Empty<Product>())
            .SelectMany(product => product.Variants.Select(variant => (Product: product, Variant: variant)))
            .ToDictionary(item => item.Variant.Sku);

        var linesReadModel = exhibition.Lines
            .Select(line => ToLine(line, variants.GetValueOrDefault(line.Sku)))
            .ToList();

        return new ExhibitionDetailsReadModel(
            exhibition.Id,
            exhibition.Name,
            exhibition.FromDate,
            exhibition.ToDate,
            exhibition.City,
            ToPayment(exhibition.ParticipationCost),
            ToPayment(exhibition.AccommodationCost),
            ToPayment(exhibition.FareCost),
            exhibition.Profit,
            exhibition.Notes,
            linesReadModel);
    }

    private static ExhibitionPaymentReadModel? ToPayment(Payment? payment) =>
        payment == null
            ? null
            : new ExhibitionPaymentReadModel(payment.Sum.Value, payment.Method);

    private static ExhibitionLineReadModel ToLine(ExhibitionLine line, (Product Product, ProductVariant Variant) catalog) =>
        new ExhibitionLineReadModel(
            line.Sku.Value,
            catalog.Product?.Name,
            catalog.Variant?.SizeName,
            line.Quantity.Value,
            line.UnitPrice.Value,
            line.CostPrice.Value);
}
