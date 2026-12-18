using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.Common.Filters;

namespace Mushka.Api.Common;

[TypeFilter(typeof(ModelStateValidationFilterAttribute))]
public abstract class ApiControllerBase : Controller
{
    protected readonly ISender sender;

    protected ApiControllerBase(ISender sender)
    {
        this.sender = sender;
    }
}
