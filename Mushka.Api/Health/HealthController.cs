using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Application.Health.Queries.Ping;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Api.Common;

namespace Mushka.Api.Health;

[Route("api/v1/health")]
public class HealthController : ApiControllerBase
{
    public HealthController(ISender sender)
        : base(sender)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new PingQuery(), cancellationToken);
        return Ok(result);
    }
}
