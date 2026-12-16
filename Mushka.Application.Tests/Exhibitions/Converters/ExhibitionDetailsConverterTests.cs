using System;
using System.Collections.Generic;
using FluentAssertions;
using Mushka.Application.Exhibitions.Converters;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Exhibitions.Converters;

public class ExhibitionDetailsConverterTests
{
    private readonly ExhibitionDetailsConverter _converter;

    public ExhibitionDetailsConverterTests()
    {
        _converter = new ExhibitionDetailsConverter();
    }

    [Fact]
    public void ToReadModel_MapsExhibitionAndLines_WithCatalogNames()
    {
        var exhibition = new Exhibition(
            Guid.NewGuid(),
            "Fair",
            new DateOnly(2024, 6, 1),
            new DateOnly(2024, 6, 3),
            "Kyiv",
            new List<ExhibitionLine> { new ExhibitionLine(new Sku("SK-1"), new Quantity(3), new Money(12), new Money(6)) },
            new Payment(new Money(100), PaymentMethod.Cash),
            new Payment(new Money(40), PaymentMethod.TransferToCard),
            new Payment(new Money(15), PaymentMethod.LiqPay),
            "note");
        var product = TestProducts.Create("Socks", ProductType.Socks, Guid.NewGuid(), new Sku("SK-1"), new HosieryVariantDetails(new Size("M")), new Money(12));

        var readModel = _converter.ToReadModel(exhibition, new[] { product });

        readModel.Id.Should().Be(exhibition.Id);
        readModel.Name.Should().Be("Fair");
        readModel.FromDate.Should().Be(new DateOnly(2024, 6, 1));
        readModel.City.Should().Be("Kyiv");
        readModel.ParticipationCost.Should().BeEquivalentTo(new { Amount = 100m, Method = PaymentMethod.Cash });
        readModel.AccommodationCost?.Amount.Should().Be(40);
        readModel.FareCost?.Method.Should().Be(PaymentMethod.LiqPay);
        readModel.Profit.Should().Be(-137);
        readModel.Notes.Should().Be("note");
        readModel.Lines.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new
            {
                Sku = "SK-1",
                Name = "Socks",
                SizeName = "M",
                Quantity = 3,
                UnitPrice = 12m,
                CostPrice = 6m
            });
    }

    [Fact]
    public void ToReadModel_WhenCostsAreMissing_ReturnsNullPayments_AndWhenProductIsUnknown_NullName()
    {
        var exhibition = new Exhibition(
            Guid.NewGuid(),
            "Fair",
            new DateOnly(2024, 6, 1),
            new DateOnly(2024, 6, 1),
            null,
            new List<ExhibitionLine> { new ExhibitionLine(new Sku("SK-1"), new Quantity(1), new Money(5), new Money(5)) });

        var readModel = _converter.ToReadModel(exhibition, new List<Product>());

        readModel.ParticipationCost.Should().BeNull();
        readModel.FareCost.Should().BeNull();
        readModel.Lines.Should().ContainSingle().Which.Name.Should().BeNull();
    }
}
