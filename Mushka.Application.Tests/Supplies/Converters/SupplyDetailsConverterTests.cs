using System;
using System.Linq;
using FluentAssertions;
using Mushka.Application.Supplies.Converters;
using Mushka.Application.Supplies.Queries.GetSupplyDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Supplies.Converters;

public class SupplyDetailsConverterTests
{
    private readonly SupplyDetailsConverter _converter;

    public SupplyDetailsConverterTests()
    {
        _converter = new SupplyDetailsConverter();
    }

    [Fact]
    public void ToReadModel_MapsSupplyAndLines_WithCatalogNames()
    {
        var supplier = new Supplier(Guid.NewGuid(), "Acme", null, null, null, null, null, DateTime.UtcNow, [], []);
        var supply = new Supply(
            Guid.NewGuid(),
            supplier.Id,
            "winter",
            new DateTime(2024, 1, 2),
            new DateTime(2024, 1, 3),
            PaymentMethod.Cash,
            new[]
            {
                new SupplyLine(new Sku("SK-1"), new Quantity(2), new Money(4), new Money(5)),
                new SupplyLine(new Sku("SK-2"), new Quantity(3), new Money(1), new Money(1))
            },
            new Payment(new Money(2), PaymentMethod.LiqPay),
            new Payment(new Money(3), PaymentMethod.TransferToCard),
            new Money(1),
            "note");
        var product = TestProducts.Create("Sock", ProductType.Socks, Guid.NewGuid(), new Sku("SK-1"), new HosieryVariantDetails(new Size("M")), new Money(4));

        var readModel = _converter.ToReadModel(supply, supplier, new[] { product });

        readModel.Id.Should().Be(supply.Id);
        readModel.SupplierInfo.Should().BeEquivalentTo(new SupplierInfoReadModel(supplier.Id, supplier.Name));
        readModel.Description.Should().Be("winter");
        readModel.CostMethod.Should().Be(PaymentMethod.Cash);
        readModel.Prepayment.Should().Be(2);
        readModel.PrepaymentMethod.Should().Be(PaymentMethod.LiqPay);
        readModel.DeliveryCost.Should().Be(3);
        readModel.DeliveryCostMethod.Should().Be(PaymentMethod.TransferToCard);
        readModel.BankFee.Should().Be(1);
        readModel.Cost.Should().Be(11);
        readModel.TotalCost.Should().Be(15);
        readModel.ProductsAmount.Should().Be(5);
        readModel.Notes.Should().Be("note");
        readModel.Lines.Should().HaveCount(2);
        readModel.Lines.Single(line => line.Sku == "SK-1").Should().BeEquivalentTo(new
        {
            Sku = "SK-1",
            Name = "Sock",
            SizeName = "M",
            Quantity = 2,
            UnitPrice = 4m,
            CostPrice = 5m
        });
        readModel.Lines.Single(line => line.Sku == "SK-2").Name.Should().BeNull();
    }

    [Fact]
    public void ToReadModel_WhenPaymentsAreMissing_ReturnsNulls()
    {
        var supply = new Supply(
            Guid.NewGuid(),
            Guid.NewGuid(),
            null,
            DateTime.UtcNow,
            DateTime.UtcNow,
            PaymentMethod.Cash,
            new[] { new SupplyLine(new Sku("SK-1"), new Quantity(1), new Money(4), new Money(5)) });

        var readModel = _converter.ToReadModel(supply, null, []);

        readModel.SupplierInfo.Name.Should().BeNull();
        readModel.Prepayment.Should().BeNull();
        readModel.PrepaymentMethod.Should().BeNull();
        readModel.DeliveryCost.Should().BeNull();
        readModel.BankFee.Should().Be(0);
    }
}
