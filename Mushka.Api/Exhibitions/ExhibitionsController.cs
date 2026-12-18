using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.Exhibitions.Models;
using Mushka.Api.Exhibitions.Converters;
using Mushka.Application.Exhibitions.Commands;
using Mushka.Application.Exhibitions.Queries.GetExhibitionDetails;
using Mushka.Application.Exhibitions.Queries.GetExhibitions;
using Mushka.Api.Common;

namespace Mushka.Api.Exhibitions;

[Route("api/v1/exhibitions")]
public class ExhibitionsController : ApiControllerBase
{
    private readonly IExhibitionRequestConverter _exhibitionRequestConverter;

    public ExhibitionsController(ISender sender, IExhibitionRequestConverter exhibitionRequestConverter)
        : base(sender)
    {
        _exhibitionRequestConverter = exhibitionRequestConverter;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var exhibitions = await sender.Send(new GetExhibitionsQuery(), cancellationToken);
        return Ok(exhibitions);
    }

    [HttpGet("{id:guid}/details")]
    public async Task<IActionResult> Describe(Guid id, CancellationToken cancellationToken)
    {
        var exhibition = await sender.Send(new GetExhibitionDetailsQuery(id), cancellationToken);
        return Ok(exhibition);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ExhibitionRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_exhibitionRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] ExhibitionRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_exhibitionRequestConverter.ToUpdateCommand(id, request), cancellationToken);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteExhibitionCommand(id), cancellationToken);
        return Ok();
    }
}
