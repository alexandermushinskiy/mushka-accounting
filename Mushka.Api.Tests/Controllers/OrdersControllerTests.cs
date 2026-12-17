using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mushka.Api.ClientModels.Order;
using Mushka.Api.Controllers;
using Mushka.Api.Converters.Orders;
using Mushka.Application.Orders.Commands;
using Mushka.Application.Orders.Queries.GetOrderDetails;
using Mushka.Application.Orders.Queries.GetDefaultProducts;
using Mushka.Application.Orders.Queries.GetOrders;
using Mushka.Application.Orders.Queries.ValidateNumber;
using Xunit;

namespace Mushka.Api.Tests.Controllers;

public class OrdersControllerTests
{
    private readonly Mock<ISender> _sender;
    private readonly Mock<IOrderRequestConverter> _converter;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _sender = new Mock<ISender>();
        _converter = new Mock<IOrderRequestConverter>();
        _controller = new OrdersController(_sender.Object, _converter.Object);
    }

    [Fact]
    public async Task GetOrders_SendsConvertedQuery_AndReturnsReadModel()
    {
        var request = new GetOrderRequestModel();
        var query = new GetOrdersQuery(null, null, null, 0, 10, null, null);
        var readModel = new List<OrderListItemReadModel>();
        _converter.Setup(converter => converter.ToGetOrdersQuery(request)).Returns(query);
        _sender
            .Setup(sender => sender.Send(query, It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<IReadOnlyCollection<OrderListItemReadModel>>(readModel));

        var result = await _controller.GetOrders(request, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(readModel);
    }

    [Fact]
    public async Task GetDefaultProducts_SendsQuery_AndReturnsReadModel()
    {
        var readModel = new List<DefaultOrderProductReadModel>();
        _sender
            .Setup(sender => sender.Send(It.IsAny<GetDefaultOrderProductsQuery>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<IReadOnlyCollection<DefaultOrderProductReadModel>>(readModel));

        var result = await _controller.GetDefaultProducts(CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(readModel);
    }

    [Fact]
    public async Task GetOrderDetails_SendsQueryWithId_AndReturnsReadModel()
    {
        var id = Guid.NewGuid();
        var readModel = new OrderDetailsReadModel(
            id, "O-1", new DateTime(2024, 3, 1), 0, default, 0, 0, null, null, false, null, null, new List<OrderLineReadModel>());
        _sender
            .Setup(sender => sender.Send(It.Is<GetOrderDetailsQuery>(query => query.OrderId == id), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<OrderDetailsReadModel>(readModel));

        var result = await _controller.GetOrderDetails(id, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(readModel);
    }

    [Fact]
    public async Task Post_SendsConvertedCommand_AndReturnsOk()
    {
        var request = new OrderRequestModel();
        var command = new CreateOrderCommand(null);
        _converter.Setup(converter => converter.ToCreateCommand(request)).Returns(command);
        _sender
            .Setup(sender => sender.Send(command, It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Unit>(Unit.Value));

        var result = await _controller.Post(request, CancellationToken.None);

        result.Should().BeOfType<OkResult>();
        _sender.Verify(sender => sender.Send(command, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Put_SendsConvertedCommand_AndReturnsOk()
    {
        var id = Guid.NewGuid();
        var request = new OrderRequestModel();
        var command = new UpdateOrderCommand(id, null);
        _converter.Setup(converter => converter.ToUpdateCommand(id, request)).Returns(command);
        _sender
            .Setup(sender => sender.Send(command, It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Unit>(Unit.Value));

        var result = await _controller.Put(id, request, CancellationToken.None);

        result.Should().BeOfType<OkResult>();
        _sender.Verify(sender => sender.Send(command, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_SendsCommandWithId_AndReturnsOk()
    {
        var id = Guid.NewGuid();
        _sender
            .Setup(sender => sender.Send(It.Is<DeleteOrderCommand>(command => command.OrderId == id), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Unit>(Unit.Value));

        var result = await _controller.Delete(id, CancellationToken.None);

        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task ValidateOrderNumber_SendsQuery_AndReturnsResult()
    {
        var request = new ValidateOrderNumberRequestModel { OrderNumber = "O-1" };
        var isValid = true;
        _sender
            .Setup(sender => sender.Send(
                It.Is<ValidateOrderNumberQuery>(query => query.OrderNumber == "O-1"),
                It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<bool>(isValid));

        var result = await _controller.ValidateOrderNumber(request, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(isValid);
    }
}
