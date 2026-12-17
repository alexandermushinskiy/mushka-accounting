using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.ClientModels.Supply;
using Mushka.Api.Converters.Supplies;
using Mushka.Application.Supplies.Commands;
using Mushka.Application.Supplies.Queries.GetSupplyDetails;
using Mushka.Application.Supplies.Queries.GetSupplies;

namespace Mushka.Api.Controllers;

[Route("api/v1/supplies")]
public class SuppliesController : ControllerBase
{
    private readonly ISupplyRequestConverter _supplyRequestConverter;

    public SuppliesController(ISender sender, ISupplyRequestConverter supplyRequestConverter)
        : base(sender)
    {
        _supplyRequestConverter = supplyRequestConverter;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] SearchSuppliesRequestModel request, CancellationToken cancellationToken)
    {
        var supplies = await sender.Send(new GetSuppliesQuery(request.SearchKey, request.ProductId), cancellationToken);
        return Ok(supplies);
    }

    [HttpGet("{id:guid}/details")]
    public async Task<IActionResult> GetDetails(Guid id, CancellationToken cancellationToken)
    {
        var supply = await sender.Send(new GetSupplyDetailsQuery(id), cancellationToken);
        return Ok(supply);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] SupplyRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_supplyRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] SupplyRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_supplyRequestConverter.ToUpdateCommand(id, request), cancellationToken);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteSupplyCommand(id), cancellationToken);
        return Ok();
    }
}
