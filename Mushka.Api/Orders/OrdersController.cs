using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.Orders.Models;
using Mushka.Api.Orders.Converters;
using Mushka.Application.Orders.Commands;
using Mushka.Application.Orders.Queries.GetDefaultProducts;
using Mushka.Application.Orders.Queries.GetOrderDetails;
using Mushka.Application.Orders.Queries.ValidateNumber;
using System;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Api.Common;

namespace Mushka.Api.Orders;

[Route("api/v1/orders")]
public class OrdersController : ApiControllerBase
{
    private readonly IOrderRequestConverter _orderRequestConverter;

    public OrdersController(ISender sender, IOrderRequestConverter orderRequestConverter)
        : base(sender)
    {
        _orderRequestConverter = orderRequestConverter;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] GetOrderRequestModel request, CancellationToken cancellationToken)
    {
        var query = _orderRequestConverter.ToGetOrdersQuery(request);
        var orders = await sender.Send(query, cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderDetails(Guid id, CancellationToken cancellationToken)
    {
        var order = await sender.Send(new GetOrderDetailsQuery(id), cancellationToken);
        return Ok(order);
    }

    [HttpGet("default-products")]
    public async Task<IActionResult> GetDefaultProducts(CancellationToken cancellationToken)
    {
        var products = await sender.Send(new GetDefaultOrderProductsQuery(), cancellationToken);
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] OrderRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_orderRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] OrderRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_orderRequestConverter.ToUpdateCommand(id, request), cancellationToken);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteOrderCommand(id), cancellationToken);
        return Ok();
    }

    [HttpPost("validate-number")]
    public async Task<IActionResult> ValidateOrderNumber(
        [FromBody] ValidateOrderNumberRequestModel request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ValidateOrderNumberQuery(request.OrderNumber), cancellationToken);
        return Ok(result);
    }
}
