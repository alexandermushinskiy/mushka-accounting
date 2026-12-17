using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.CorporateOrders.Queries.GetCorporateOrderDetails;
using Mushka.Application.Exceptions;
using Mushka.Application.CorporateOrders;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.CorporateOrders.Queries;

public class GetCorporateOrderDetailsHandlerTests
{
    private readonly Mock<ICorporateOrderRepository> _repository;
    private readonly GetCorporateOrderDetailsHandler _handler;

    public GetCorporateOrderDetailsHandlerTests()
    {
        _repository = new Mock<ICorporateOrderRepository>();
        _handler = new GetCorporateOrderDetailsHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_WhenOrderIsMissing_ThrowsEntityNotFoundWithLegacyKey()
    {
        var id = Guid.NewGuid();
        _repository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new GetCorporateOrderDetailsQuery(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>()
            .Which.Code.Should().Be("corporateOrderNotFound");
    }

    [Fact]
    public async Task Handle_ReturnsConvertedReadModel()
    {
        var order = new CorporateOrder(
            Guid.NewGuid(),
            new OrderNumber("CO-1"),
            new DateTime(2024, 3, 1),
            new CorporateClient("Acme", null, null, null),
            PaymentMethod.Cash,
            new[] { new CorporateOrderLineDraft("Socks", new Quantity(1), new Money(40), new Money(15)) });
        _repository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var actual = await _handler.Handle(new GetCorporateOrderDetailsQuery(order.Id), CancellationToken.None);

        actual.Id.Should().Be(order.Id);
        actual.OrderNumber.Should().Be("CO-1");
        actual.CompanyName.Should().Be("Acme");
        actual.Cost.Should().Be(40M);
        actual.Profit.Should().Be(25M);
        actual.Lines.Should().ContainSingle()
            .Which.Name.Should().Be("Socks");
    }
}
