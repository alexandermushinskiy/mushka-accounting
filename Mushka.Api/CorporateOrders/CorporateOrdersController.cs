using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.CorporateOrders.Models;
using Mushka.Api.CorporateOrders.Converters;
using Mushka.Application.CorporateOrders.Commands;
using Mushka.Application.CorporateOrders.Queries.GetCorporateOrderDetails;
using Mushka.Application.CorporateOrders.Queries.GetCorporateOrders;
using Mushka.Application.CorporateOrders.Queries.ValidateNumber;
using Mushka.Api.Common;

namespace Mushka.Api.CorporateOrders;

[Route("api/v1/corporate-orders")]
public class CorporateOrdersController : ApiControllerBase
{
    private readonly ICorporateOrderRequestConverter _corporateOrderRequestConverter;

    public CorporateOrdersController(ISender sender, ICorporateOrderRequestConverter corporateOrderRequestConverter)
        : base(sender)
    {
        _corporateOrderRequestConverter = corporateOrderRequestConverter;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var corporateOrders = await sender.Send(new GetCorporateOrdersQuery(), cancellationToken);
        return Ok(corporateOrders);
    }

    [HttpGet("{id:guid}/details")]
    public async Task<IActionResult> GetDetails(Guid id, CancellationToken cancellationToken)
    {
        var corporateOrder = await sender.Send(new GetCorporateOrderDetailsQuery(id), cancellationToken);
        return Ok(corporateOrder);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CorporateOrderRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_corporateOrderRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] CorporateOrderRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_corporateOrderRequestConverter.ToUpdateCommand(id, request), cancellationToken);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteCorporateOrderCommand(id), cancellationToken);
        return Ok();
    }

    [HttpPost("validate-number")]
    public async Task<IActionResult> ValidateOrderNumber(
        [FromBody] ValidateCorporateOrderNumberRequestModel request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ValidateCorporateOrderNumberQuery(request.OrderNumber), cancellationToken);
        return Ok(result);
    }
}
