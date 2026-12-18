using System;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Mushka.Api.Common.Models;
using Mushka.Application.Exceptions;
using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Api.Common.Filters;

/// <summary>
/// Turns exceptions into HTTP responses. Expected errors (domain rules, validation, not found, conflicts)
/// return their code and message to the client; anything else is logged and returns 500.
/// Database errors are translated into <see cref="ConflictException"/> by the unit of work, so the API
/// does not depend on EF Core.
/// </summary>
public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    // Non-standard but widely used (nginx): the client closed the request before the response was ready.
    private const int ClientClosedRequestStatusCode = 499;
    private const string DefaultErrorMessage = "Unhandled error occurred.";

    private readonly ILogger<ApiExceptionFilterAttribute> _logger;

    public ApiExceptionFilterAttribute(ILogger<ApiExceptionFilterAttribute> logger)
    {
        _logger = logger;
    }

    // Only OnException is overridden: the base OnExceptionAsync already calls it,
    // so overriding both would handle (and log) every exception twice.
    public override void OnException(ExceptionContext context)
    {
        var exception = context.Exception;

        if (exception is OperationCanceledException && context.HttpContext.RequestAborted.IsCancellationRequested)
        {
            context.Result = new StatusCodeResult(ClientClosedRequestStatusCode);
            context.ExceptionHandled = true;
            return;
        }

        var statusCode = exception switch
        {
            // Domain: the request broke a rule of the model
            DomainValidationException => HttpStatusCode.BadRequest,
            BusinessLogicException => HttpStatusCode.BadRequest,
            DomainException => HttpStatusCode.BadRequest,

            // Application
            EntityNotFoundException => HttpStatusCode.NotFound,
            ConflictException => HttpStatusCode.Conflict,
            ApplicationValidationException => HttpStatusCode.BadRequest,
            ApplicationErrorException => HttpStatusCode.BadRequest,

            _ => (HttpStatusCode?)null
        };

        if (statusCode is not null)
        {
            var code = exception switch
            {
                DomainException domainException => domainException.Code,
                ApplicationErrorException applicationException => applicationException.Code,
                _ => null
            };

            _logger.LogInformation("Request failed with {StatusCode} {Code}: {Message}", (int)statusCode, code, exception.Message);
            context.Result = Error(statusCode.Value, code, exception.Message);
            context.ExceptionHandled = true;
            return;
        }

        _logger.LogError(exception, DefaultErrorMessage);
#if DEBUG
        var response = new ApiExceptionResponse(DefaultErrorMessage, exception.ToString());
#else
        var response = new ApiExceptionResponse(DefaultErrorMessage);
#endif
        context.Result = new JsonResult(response) { StatusCode = (int)HttpStatusCode.InternalServerError };
        context.ExceptionHandled = true;
    }

    private static JsonResult Error(HttpStatusCode statusCode, string code, string message) =>
        new JsonResult(new ErrorResponseModel { Errors = new[] { new ErrorModel { Code = code, Message = message } } })
        {
            StatusCode = (int)statusCode
        };
}
