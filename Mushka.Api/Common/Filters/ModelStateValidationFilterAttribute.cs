using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Mushka.Api.Common.Models;

namespace Mushka.Api.Common.Filters;

public class ModelStateValidationFilterAttribute : ActionFilterAttribute
{
    private const string ValidationErrorCode = "validationError";

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ModelState.IsValid)
        {
            return;
        }

        var errors = context.ModelState
            .SelectMany(entry => entry.Value.Errors.Select(error => new
            {
                Field = entry.Key,
                Message = string.IsNullOrEmpty(error.ErrorMessage) ? error.Exception?.Message : error.ErrorMessage
            }))
            .Where(error => !string.IsNullOrEmpty(error.Message))
            .Select(error => new ErrorModel
            {
                Code = ValidationErrorCode,
                Message = string.IsNullOrEmpty(error.Field) ? error.Message : $"{error.Field}: {error.Message}"
            })
            .ToArray();

        context.Result = new BadRequestObjectResult(new ErrorResponseModel { Errors = errors });
    }
}