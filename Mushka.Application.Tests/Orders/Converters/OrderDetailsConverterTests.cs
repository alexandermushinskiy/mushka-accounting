using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Mushka.Application.Orders.Converters;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Orders.Converters;

public class OrderDetailsConverterTests
{
    private readonly OrderDetailsConverter _converter;

    public OrderDetailsConverterTests()
    {
        _converter = new OrderDetailsConverter();
    }

    [Fact]
    public void ToReadModel_MapsOrderCustomerAndLines_WithCatalogNames()
    {
        var customer = new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567"), new EmailAddress("Ann@Example.com"));
        var order = CreateNewOrder(customer, new[] { CreateOrderLine("SK-1", 2, 40, 15) }, discount: 10);
        var socks = CreateProduct("Socks", ProductType.Socks, "SK-1", "M");

        var readModel = _converter.ToReadModel(order, new[] { socks });

        readModel.Should().BeEquivalentTo(new
        {
            Id = order.Id,
            Number = "O-1",
            Cost = 72m,
            CostMethod = PaymentMethod.TransferToCard,
            Discount = 10,
            Profit = 42m,
            Region = "Kyivska",
            City = "Kyiv",
            IsWholesale = true,
            Notes = "note"
        });
        readModel.Customer.Should().BeEquivalentTo(new
        {
            FirstName = "Ann",
            LastName = "Smith",
            Phone = "+380501234567",
            Email = "ann@example.com"
        });
        readModel.Lines.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new
            {
                Sku = "SK-1",
                Name = "Socks",
                SizeName = "M",
                Quantity = 2,
                UnitPrice = 40m,
                CostPrice = 15m
            });
    }

    [Fact]
    public void ToReadModel_PutsAccessoriesFirst()
    {
        var customer = new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567"));
        var order = CreateNewOrder(customer, new[] { CreateOrderLine("SK-1", 1, 40, 15), CreateOrderLine("PC-1", 1, 0, 2) });
        var socks = CreateProduct("Socks", ProductType.Socks, "SK-1", "M");
        var postcard = CreateProduct("Postcard", ProductType.Auxiliary, "PC-1", null);

        var readModel = _converter.ToReadModel(order, new[] { socks, postcard });

        readModel.Lines.Select(product => product.Sku).Should().Equal("PC-1", "SK-1");
        readModel.Lines.First().SizeName.Should().BeNull();
    }

    [Fact]
    public void ToReadModel_WhenProductIsUnknown_ReturnsNullName_AndWithoutAddress_NullRegionAndCity()
    {
        var customer = new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567"));
        var order = new Order(
            Guid.NewGuid(), new OrderNumber("o-2"), customer, OrderType.Retail, new DateTime(2024, 3, 1),
            PaymentMethod.Cash, new List<OrderLine> { CreateOrderLine("SK-9", 1, 10, 5) });

        var readModel = _converter.ToReadModel(order, new List<Product>());

        readModel.Lines.Should().ContainSingle().Which.Name.Should().BeNull();
        readModel.Region.Should().BeNull();
        readModel.City.Should().BeNull();
        readModel.IsWholesale.Should().BeFalse();
        readModel.Customer.Email.Should().BeNull();
    }

    private static Order CreateNewOrder(CustomerInfo customer, IEnumerable<OrderLine> lines, int discount = 0) =>
        new Order(
            Guid.NewGuid(),
            new OrderNumber("o-1"),
            customer,
            OrderType.Wholesale,
            new DateTime(2024, 3, 1),
            PaymentMethod.TransferToCard,
            lines.ToList(),
            new Discount(discount),
            new DeliveryAddress("Kyiv", "Kyivska"),
            "note");

    private static OrderLine CreateOrderLine(string sku, int quantity, decimal unitPrice, decimal costPrice) =>
        new OrderLine(new Sku(sku), new Quantity(quantity), new Money(unitPrice), new Money(costPrice));

    private static Product CreateProduct(string name, ProductType type, string sku, string? size)
    {
        var product = TestProducts.Create(name, type, Guid.NewGuid(), new Sku(sku), Product.IsHosiery(type) ? new HosieryVariantDetails(new Size(size!)) : null, new Money(10));
        return product;
    }
}

