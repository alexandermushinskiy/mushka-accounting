using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;
using Mushka.Api.Common.Models;
using Mushka.Api.Common.Filters;
using Mushka.Application.Exceptions;
using Mushka.Domain.SharedKernel.Exceptions;
using Xunit;

namespace Mushka.Api.Tests.Common.Filters;

public class ApiExceptionFilterAttributeTests
{
    private readonly ApiExceptionFilterAttribute _filter = new(NullLogger<ApiExceptionFilterAttribute>.Instance);

    [Fact]
    public void OnException_WithErrorBasedException_ReturnsItsCodeAndMessage()
    {
        var context = Handle(new EntityNotFoundException(new Error("orderNotFound", "The order is not found.")));

        var result = context.Result.Should().BeOfType<JsonResult>().Subject;
        result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var error = result.Value.Should().BeOfType<ErrorResponseModel>().Subject.Errors.Should().ContainSingle().Subject;
        error.Code.Should().Be("orderNotFound");
        error.Message.Should().Be("The order is not found.");
    }

    [Theory]
    [MemberData(nameof(MessageOnlyExceptions))]
    public void OnException_WithMessageOnlyException_ReturnsDefaultCode(Exception exception, int statusCode, string code)
    {
        var context = Handle(exception);

        var result = context.Result.Should().BeOfType<JsonResult>().Subject;
        result.StatusCode.Should().Be(statusCode);
        var error = ((ErrorResponseModel)result.Value!).Errors.Single();
        error.Code.Should().Be(code);
        error.Message.Should().Be("boom");
    }

    public static TheoryData<Exception, int, string> MessageOnlyExceptions => new()
    {
        { new DomainValidationException("boom"), StatusCodes.Status400BadRequest, "validationError" },
        { new BusinessLogicException("boom"), StatusCodes.Status400BadRequest, "businessRuleViolation" },
        { new EntityNotFoundException("boom"), StatusCodes.Status404NotFound, "notFound" },
        { new ConflictException("boom"), StatusCodes.Status409Conflict, "conflict" },
        { new ApplicationValidationException("boom"), StatusCodes.Status400BadRequest, "validationError" }
    };

    [Fact]
    public void OnException_WithUnexpectedException_Returns500WithoutErrorCodes()
    {
        var context = Handle(new InvalidOperationException("boom"));

        var result = context.Result.Should().BeOfType<JsonResult>().Subject;
        result.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        result.Value.Should().NotBeOfType<ErrorResponseModel>();
    }

    private ExceptionContext Handle(Exception exception)
    {
        var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor());
        var context = new ExceptionContext(actionContext, new List<IFilterMetadata>()) { Exception = exception };

        _filter.OnException(context);

        context.ExceptionHandled.Should().BeTrue();
        return context;
    }
}