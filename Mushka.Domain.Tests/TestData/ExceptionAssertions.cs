using System;
using FluentAssertions;
using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Domain.Tests.TestData;

internal static class ExceptionAssertions
{
    /// <summary>Asserts that the action throws exactly <see cref="DomainValidationException"/> with the default code.</summary>
    public static DomainValidationException ShouldThrowValidation(this Action act)
    {
        var exception = act.Should().ThrowExactly<DomainValidationException>().Which;
        exception.Code.Should().Be(DomainValidationException.DefaultCode);
        return exception;
    }

    /// <summary>Asserts that the action throws exactly <see cref="BusinessLogicException"/> with the default code.</summary>
    public static BusinessLogicException ShouldThrowBusinessRule(this Action act)
    {
        var exception = act.Should().ThrowExactly<BusinessLogicException>().Which;
        exception.Code.Should().Be(BusinessLogicException.DefaultCode);
        return exception;
    }
}
