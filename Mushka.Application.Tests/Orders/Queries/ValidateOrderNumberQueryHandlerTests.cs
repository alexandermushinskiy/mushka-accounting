using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Orders.Queries.ValidateNumber;
using Mushka.Domain.Sales.Orders;
using Xunit;

namespace Mushka.Application.Tests.Orders.Queries;

public class ValidateOrderNumberQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _repository;
    private readonly ValidateOrderNumberQueryHandler _handler;

    public ValidateOrderNumberQueryHandlerTests()
    {
        _repository = new Mock<IOrderRepository>();
        _handler = new ValidateOrderNumberQueryHandler(_repository.Object);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task Handle_ReturnsValidWhenNumberIsNotUsed(bool exists, bool expectedIsValid)
    {
        _repository
            .Setup(repository => repository.ExistsAsync(new OrderNumber("o-1"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);

        var actual = await _handler.Handle(new ValidateOrderNumberQuery(" o-1 "), CancellationToken.None);

        actual.Should().Be(expectedIsValid);
    }

    [Fact]
    public async Task Handle_WhenNumberIsBlank_ReturnsInvalid_WithoutQueryingTheRepository()
    {
        var actual = await _handler.Handle(new ValidateOrderNumberQuery("  "), CancellationToken.None);

        actual.Should().BeFalse();
        _repository.Verify(
            repository => repository.ExistsAsync(It.IsAny<OrderNumber>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
