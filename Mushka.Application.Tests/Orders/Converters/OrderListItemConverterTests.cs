using System;
using System.Collections.Generic;
using FluentAssertions;
using Mushka.Application.Orders.Converters;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Orders.Converters;

public class OrderListItemConverterTests
{
    private readonly OrderListItemConverter _converter;

    public OrderListItemConverterTests()
    {
        _converter = new OrderListItemConverter();
    }

    [Fact]
    public void ToItems_MapsOrdersWithCustomerNameAddressAndProductsCount()
    {
        var customer = new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567"));
        var order = new Order(
            Guid.NewGuid(), new OrderNumber("o-1"), customer, OrderType.Wholesale, new DateTime(2024, 3, 1),
            PaymentMethod.Cash,
            new List<OrderLine>
            {
                new OrderLine(new Sku("A"), new Quantity(2), new Money(40), new Money(15)),
                new OrderLine(new Sku("B"), new Quantity(3), new Money(10), new Money(5))
            },
            new Discount(10),
            new DeliveryAddress("Kyiv", "Kyivska"));

        var items = _converter.ToItems(new[] { order });

        items.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            Id = order.Id,
            OrderDate = new DateTime(2024, 3, 1),
            OrderNumber = "O-1",
            Cost = 99m,
            Address = "Kyiv, Kyivska",
            CustomerName = "Ann Smith",
            ProductsCount = 5,
            IsWholesale = true
        });
    }

    [Fact]
    public void ToItems_WhenInputIsNull_ReturnsEmpty()
    {
        _converter.ToItems(null).Should().BeEmpty();
    }
}
