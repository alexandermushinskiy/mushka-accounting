using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Exceptions;
using Mushka.Application.Orders.Converters;
using Mushka.Application.Orders.Queries.GetOrderDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Orders.Queries;

public class GetOrderDetailsQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _orders;
    private readonly Mock<IProductRepository> _products;
    private readonly IOrderDetailsConverter _converter;
    private readonly GetOrderDetailsQueryHandler _handler;

    public GetOrderDetailsQueryHandlerTests()
    {
        _orders = new Mock<IOrderRepository>();
        _products = new Mock<IProductRepository>();
        _converter = new OrderDetailsConverter();
        _handler = new GetOrderDetailsQueryHandler(
            _orders.Object,
            _products.Object,
            _converter);
    }

    [Fact]
    public async Task Handle_WhenOrderIsMissing_ThrowsEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        _orders
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new GetOrderDetailsQuery(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Handle_ReturnsOrderWithCustomerAndCatalogData()
    {
        var customer = new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567"));
        var order = NewOrder(customer);
        var product = TestProducts.Create("Socks", ProductType.Socks, Guid.NewGuid(), new Sku("SK-1"), new HosieryVariantDetails(new Size("M")), new Money(40));
        SetupOrder(order);
        _products
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { product });

        var actual = await _handler.Handle(new GetOrderDetailsQuery(order.Id), CancellationToken.None);

        actual.Id.Should().Be(order.Id);
        actual.Customer.FirstName.Should().Be("Ann");
        actual.Lines.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { Sku = "SK-1", Name = "Socks", SizeName = "M", Quantity = 2 });
    }

    private void SetupOrder(Order order) =>
        _orders
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

    private static Order NewOrder(CustomerInfo customer) =>
        new Order(
            Guid.NewGuid(),
            new OrderNumber("O-1"),
            customer,
            OrderType.Retail,
            new DateTime(2024, 3, 1),
            PaymentMethod.Cash,
            new List<OrderLine> { new OrderLine(new Sku("SK-1"), new Quantity(2), new Money(40), new Money(15)) });
}


