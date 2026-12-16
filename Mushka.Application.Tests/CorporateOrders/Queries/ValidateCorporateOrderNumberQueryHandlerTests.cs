using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.CorporateOrders.Queries.ValidateNumber;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.CorporateOrders.Queries;

public class ValidateCorporateOrderNumberQueryHandlerTests
{
    private readonly Mock<ICorporateOrderRepository> _repository;
    private readonly ValidateCorporateOrderNumberQueryHandler _handler;

    public ValidateCorporateOrderNumberQueryHandlerTests()
    {
        var existing = new CorporateOrder(
            Guid.NewGuid(),
            new OrderNumber("CO-1"),
            new DateTime(2024, 3, 1),
            new CorporateClient("Acme", null, null, null),
            PaymentMethod.Cash,
            new[] { new CorporateOrderLineDraft("Socks", new Quantity(1), new Money(40), new Money(15)) });

        _repository = new Mock<ICorporateOrderRepository>();
        _repository
            .Setup(repository => repository.ExistsAsync(It.IsAny<OrderNumber>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderNumber number, CancellationToken _) => number == existing.Number);
        _handler = new ValidateCorporateOrderNumberQueryHandler(_repository.Object);
    }

    [Theory]
    [InlineData("CO-1")]
    [InlineData(" co-1 ")]
    public async Task Handle_WhenNumberExists_ReturnsInvalid(string number)
    {
        var actual = await _handler.Handle(new ValidateCorporateOrderNumberQuery(number), CancellationToken.None);

        actual.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WhenNumberIsFree_ReturnsValid()
    {
        var actual = await _handler.Handle(new ValidateCorporateOrderNumberQuery("CO-2"), CancellationToken.None);

        actual.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public async Task Handle_WhenNumberIsBlank_ReturnsInvalid(string? number)
    {
        var actual = await _handler.Handle(new ValidateCorporateOrderNumberQuery(number), CancellationToken.None);

        actual.Should().BeFalse();
    }
}
