using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Application.Customers.Queries.GetCustomersByName;
using Mushka.Api.Common;

namespace Mushka.Api.Customers;

[Route("api/v1/customers")]
public class CustomersController : ApiControllerBase
{
    public CustomersController(ISender sender)
        : base(sender)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Get(string name, CancellationToken cancellationToken)
    {
        var customers = await sender.Send(new GetCustomersByNameQuery(name), cancellationToken);
        return Ok(customers);
    }
}
