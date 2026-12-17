using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Exceptions;

public sealed class ConflictException : ApplicationErrorException
{
    public const string DefaultCode = "conflict";

    public ConflictException(string message)
        : base(message, DefaultCode)
    {
    }

    public ConflictException(string message, System.Exception innerException)
        : base(message, DefaultCode, innerException)
    {
    }

    public ConflictException(Error error)
        : base(error)
    {
    }

    public ConflictException(Error error, System.Exception innerException)
        : base(error, innerException)
    {
    }
}