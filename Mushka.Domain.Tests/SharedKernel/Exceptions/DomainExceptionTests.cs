using System;
using FluentAssertions;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.SharedKernel.Exceptions;

public class DomainExceptionTests
{
    [Fact]
    public void DomainValidationException_FromMessage_UsesDefaultCode()
    {
        var exception = new DomainValidationException("bad input");

        exception.Message.Should().Be("bad input");
        exception.Code.Should().Be("validationError");
        exception.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void DomainValidationException_FromError_UsesErrorCodeAndMessage()
    {
        var exception = new DomainValidationException(new Error("product.sizeTaken", "Size is taken."));

        exception.Code.Should().Be("product.sizeTaken");
        exception.Message.Should().Be("Size is taken.");
    }

    [Fact]
    public void BusinessLogicException_FromMessage_UsesDefaultCode()
    {
        var exception = new BusinessLogicException("rule broken");

        exception.Message.Should().Be("rule broken");
        exception.Code.Should().Be("businessRuleViolation");
        exception.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void BusinessLogicException_FromError_UsesErrorCodeAndMessage()
    {
        var exception = new BusinessLogicException(new Error("order.numberExists", "Number exists."));

        exception.Code.Should().Be("order.numberExists");
        exception.Message.Should().Be("Number exists.");
    }

    [Fact]
    public void ThrowIf_WhenConditionIsTrue_ThrowsWithMessage()
    {
        Action act = () => DomainValidationException.ThrowIf(true, "boom");

        act.ShouldThrowValidation().Message.Should().Be("boom");
    }

    [Fact]
    public void ThrowIf_WhenConditionIsFalse_DoesNotThrow()
    {
        Action act = () => DomainValidationException.ThrowIf(false, "boom");

        act.Should().NotThrow();
    }

    [Fact]
    public void ThrowIfNull_WhenNull_ThrowsNamingTheArgument()
    {
        object? customer = null;

        Action act = () => DomainValidationException.ThrowIfNull(customer);

        act.ShouldThrowValidation().Message.Should().Contain("'customer'");
    }

    [Fact]
    public void ThrowIfNull_WhenNotNull_DoesNotThrow()
    {
        Action act = () => DomainValidationException.ThrowIfNull(new object());

        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    public void ThrowIfNullOrWhiteSpace_WhenBlank_ThrowsNamingTheArgument(string? name)
    {
        Action act = () => DomainValidationException.ThrowIfNullOrWhiteSpace(name);

        act.ShouldThrowValidation().Message.Should().Contain("'name'");
    }

    [Fact]
    public void ThrowIfNullOrWhiteSpace_WhenText_DoesNotThrow()
    {
        Action act = () => DomainValidationException.ThrowIfNullOrWhiteSpace("text");

        act.Should().NotThrow();
    }

    [Fact]
    public void BusinessLogicException_ThrowIfNull_WhenNull_ThrowsWithMessage()
    {
        Action act = () => BusinessLogicException.ThrowIfNull<object?>(null, "not found");

        act.ShouldThrowBusinessRule().Message.Should().Be("not found");
    }

    [Fact]
    public void BusinessLogicException_ThrowIfNull_WhenNotNull_DoesNotThrow()
    {
        Action act = () => BusinessLogicException.ThrowIfNull(new object(), "not found");

        act.Should().NotThrow();
    }
}
