using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Orders.Converters;
using Mushka.Application.Orders.Queries.GetOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Orders.Queries;

public class GetOrdersQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _orders;
    private readonly IOrderListItemConverter _converter;
    private readonly GetOrdersQueryHandler _handler;

    public GetOrdersQueryHandlerTests()
    {
        _orders = new Mock<IOrderRepository>();
        _converter = new OrderListItemConverter();
        _handler = new GetOrdersQueryHandler(
            _orders.Object,
            _converter);
    }

    [Fact]
    public async Task Handle_SortsByKey_AndReturnsRequestedPage()
    {
        var ann = NewCustomer("Ann", "Smith");
        SetupOrders(
            NewOrder("O-1", ann, new DateTime(2024, 1, 1), 10),
            NewOrder("O-2", ann, new DateTime(2024, 1, 2), 30),
            NewOrder("O-3", ann, new DateTime(2024, 1, 3), 20));

        var actual = await _handler.Handle(
            new GetOrdersQuery(null, null, null, 1, 2, "cost", "DESC"),
            CancellationToken.None);
        actual.Select(item => item.OrderNumber).Should().Equal("O-1");
    }

    [Fact]
    public async Task Handle_WhenSortKeyIsMissing_SortsByDateNewestFirst()
    {
        var ann = NewCustomer("Ann", "Smith");
        SetupOrders(
            NewOrder("O-1", ann, new DateTime(2024, 1, 1), 10),
            NewOrder("O-2", ann, new DateTime(2024, 1, 3), 10));

        var actual = await _handler.Handle(
            new GetOrdersQuery(null, null, null, 0, 10, null, null),
            CancellationToken.None);

        actual.Select(item => item.OrderNumber).Should().Equal("O-2", "O-1");
    }

    [Fact]
    public async Task Handle_SortsByCustomerNameAscending()
    {
        var ann = NewCustomer("Ann", "Smith");
        var bob = NewCustomer("Bob", "Brown");
        SetupOrders(
            NewOrder("O-1", bob, new DateTime(2024, 1, 1), 10),
            NewOrder("O-2", ann, new DateTime(2024, 1, 2), 10));

        var actual = await _handler.Handle(
            new GetOrdersQuery(null, null, null, 0, 10, "customerName", "ASC"),
            CancellationToken.None);

        actual.Select(item => item.CustomerName).Should().Equal("Ann Smith", "Bob Brown");
    }

    [Fact]
    public async Task Handle_WithCustomerName_FiltersOrdersByCustomerNameAndDates()
    {
        var ann = NewCustomer("Ann", "Smith");
        Expression<Func<Order, bool>> capturedPredicate = null!;
        _orders
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<CancellationToken>()))
            .Callback<Expression<Func<Order, bool>>, CancellationToken>((predicate, _) => capturedPredicate = predicate)
            .ReturnsAsync(new List<Order>());

        await _handler.Handle(
            new GetOrdersQuery("Ann", new DateTime(2024, 1, 1), new DateTime(2024, 1, 31), 0, 10, null, null),
            CancellationToken.None);

        var predicate = capturedPredicate.Compile();
        predicate(NewOrder("O-1", ann, new DateTime(2024, 1, 15), 10)).Should().BeTrue();
        predicate(NewOrder("O-2", NewCustomer("Bob", "Brown"), new DateTime(2024, 1, 15), 10)).Should().BeFalse();
        predicate(NewOrder("O-3", ann, new DateTime(2024, 2, 15), 10)).Should().BeFalse();
        predicate(NewOrder("O-4", ann, new DateTime(2023, 12, 31), 10)).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WhenNothingMatches_ReturnsEmptyPage()
    {
        _orders
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order>());

        var actual = await _handler.Handle(
            new GetOrdersQuery(null, null, null, 0, 10, null, null),
            CancellationToken.None);
        actual.Should().BeEmpty();
    }

    private void SetupOrders(params Order[] orders) =>
        _orders
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders.ToList());

    private static CustomerInfo NewCustomer(string firstName, string lastName) =>
        new CustomerInfo(new PersonName(firstName, lastName), new PhoneNumber("0501234567"));

    private static Order NewOrder(string number, CustomerInfo customer, DateTime date, decimal unitPrice) =>
        new Order(
            Guid.NewGuid(),
            new OrderNumber(number),
            customer,
            OrderType.Retail,
            date,
            PaymentMethod.Cash,
            new List<OrderLine> { new OrderLine(new Sku("SK-1"), new Quantity(1), new Money(unitPrice), new Money(1)) });
}
