using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Exceptions;

public class ApplicationValidationException : ApplicationErrorException
{
    public const string DefaultCode = "validationError";

    public ApplicationValidationException(string message)
        : base(message, DefaultCode)
    {
    }

    public ApplicationValidationException(Error error)
        : base(error)
    {
    }

    public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
    {
        if (argument is null)
        {
            throw new ApplicationValidationException($"Argument '{paramName}' cannot be null.");
        }
    }

    public static void ThrowIfNullOrWhiteSpace([NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
    {
        if (string.IsNullOrWhiteSpace(argument))
        {
            throw new ApplicationValidationException($"Argument '{paramName}' cannot be null or whitespace.");
        }
    }
}
