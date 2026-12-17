using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Mushka.Domain.SharedKernel.Exceptions;

public class DomainValidationException : DomainException
{
    public const string DefaultCode = "validationError";

    public DomainValidationException(string? message)
        : base(message, DefaultCode)
    {
    }

    public DomainValidationException(Error error)
        : base(error)
    {
    }
    
    public static void ThrowIf(bool condition, string message)
    {
        if (condition)
        {
            throw new DomainValidationException(message);
        }
    }

    public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
    {
        if (argument is null)
        {
            throw new DomainValidationException($"Argument '{paramName}' cannot be null.");
        }
    }

    public static void ThrowIfNullOrWhiteSpace([NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
    {
        if (string.IsNullOrWhiteSpace(argument))
        {
            throw new DomainValidationException($"Argument '{paramName}' cannot be null or whitespace.");
        }
    }
}
