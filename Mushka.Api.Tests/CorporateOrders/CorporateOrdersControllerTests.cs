using System.Collections.Generic;
using FluentAssertions;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mushka.Api.CorporateOrders.Models;
using Mushka.Api.CorporateOrders;
using Mushka.Api.CorporateOrders.Converters;
using Mushka.Application.CorporateOrders.Commands;
using Mushka.Application.CorporateOrders.Queries.GetCorporateOrderDetails;
using Mushka.Application.CorporateOrders.Queries.GetCorporateOrders;
using Mushka.Application.CorporateOrders.Queries.ValidateNumber;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.Tests.CorporateOrders;

public class CorporateOrdersControllerTests
{
    private readonly Mock<ISender> _sender = new Mock<ISender>();
    private readonly Mock<ICorporateOrderRequestConverter> _converter = new Mock<ICorporateOrderRequestConverter>();
    private readonly CorporateOrdersController _controller;

    public CorporateOrdersControllerTests()
    {
        _controller = new CorporateOrdersController(_sender.Object, _converter.Object);
    }

    [Fact]
    public async Task GetCorporateOrders_SendsQuery_AndReturnsReadModel()
    {
        var listItem = new CorporateOrderListItemReadModel(Guid.NewGuid(), DateTime.UtcNow, "CO-1", "Company name", "Address");
        var readModel = new List<CorporateOrderListItemReadModel>([listItem]);
        _sender
            .Setup(sender => sender.Send(It.IsAny<GetCorporateOrdersQuery>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<IEnumerable<CorporateOrderListItemReadModel>>(readModel));

        var result = await _controller.Get(CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(readModel);
    }

    [Fact]
    public async Task GetDetails_SendsQueryWithId_AndReturnsReadModel()
    {
        var id = Guid.NewGuid();
        var readModel = new CorporateOrderDetailsReadModel(Guid.NewGuid(), DateTime.UtcNow, "CO-1", 1, PaymentMethod.Cash, null, null, null, null, null, 1, null, null, "Acme", null, null, null, null, new List<CorporateOrderLineReadModel>());
        _sender
            .Setup(sender => sender.Send(It.Is<GetCorporateOrderDetailsQuery>(query => query.Id == id), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<CorporateOrderDetailsReadModel>(readModel));

        var result = await _controller.GetDetails(id, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(readModel);
    }

    [Fact]
    public async Task Post_SendsConvertedCommand_AndReturnsOk()
    {
        var request = new CorporateOrderRequestModel();
        var command = new CreateCorporateOrderCommand(null);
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
        var request = new CorporateOrderRequestModel();
        var command = new UpdateCorporateOrderCommand(id, null);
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
            .Setup(sender => sender.Send(It.Is<DeleteCorporateOrderCommand>(command => command.Id == id), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Unit>(Unit.Value));

        var result = await _controller.Delete(id, CancellationToken.None);

        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task ValidateOrderNumber_SendsQuery_AndReturnsReadModel()
    {
        var request = new ValidateCorporateOrderNumberRequestModel { OrderNumber = "CO-1" };
        _sender
            .Setup(sender => sender.Send(
                It.Is<ValidateCorporateOrderNumberQuery>(query => query.OrderNumber == "CO-1"),
                It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<bool>(true));

        var result = await _controller.ValidateOrderNumber(request, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(true);
    }
}
