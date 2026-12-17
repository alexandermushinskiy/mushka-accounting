using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.CorporateOrders.Queries.GetCorporateOrders;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.CorporateOrders.Queries;

public class GetCorporateOrdersQueryHandlerTests
{
    private readonly Mock<ICorporateOrderRepository> _repository;
    private readonly GetCorporateOrdersQueryHandler _handler;

    public GetCorporateOrdersQueryHandlerTests()
    {
        _repository = new Mock<ICorporateOrderRepository>();
        _handler = new GetCorporateOrdersQueryHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_OrdersByOrderDate_AndReturnsReadModel()
    {
        var orders = new[]
        {
            NewOrder("Later", new DateTime(2024, 5, 2)),
            NewOrder("Earlier", new DateTime(2024, 5, 1))
        };
        _repository
            .Setup(mock => mock.GetListAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);

        var actual = await _handler.Handle(new GetCorporateOrdersQuery(), CancellationToken.None);

        actual.Count().Should().Be(2);
        actual.Select(item => item.OrderNumber).Should().Equal("EARLIER", "LATER");
    }

    private static CorporateOrder NewOrder(string number, DateTime orderDate) =>
        new CorporateOrder(
            Guid.NewGuid(),
            new OrderNumber(number),
            orderDate,
            new CorporateClient("Acme", null, null, null),
            PaymentMethod.Cash,
            new[] { new CorporateOrderLineDraft("Socks", new Quantity(1), new Money(40), new Money(15)) },
            deliveryAddress: new DeliveryAddress("B", "A"));
}
