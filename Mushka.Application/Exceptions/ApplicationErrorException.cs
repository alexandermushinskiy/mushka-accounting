using System;
using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Exceptions;

/// <summary>
/// An expected application error. <see cref="Code"/> is a stable key the client can rely on;
/// <see cref="Exception.Message"/> is English text for logs and developers.
/// </summary>
public abstract class ApplicationErrorException : Exception
{
    protected ApplicationErrorException(string? message, string defaultCode)
        : base(message)
    {
        Code = defaultCode;
    }

    protected ApplicationErrorException(string? message, string defaultCode, Exception? innerException)
        : base(message, innerException)
    {
        Code = defaultCode;
    }

    protected ApplicationErrorException(Error error)
        : base(error.Message)
    {
        Code = error.Code;
    }

    protected ApplicationErrorException(Error error, Exception? innerException)
        : base(error.Message, innerException)
    {
        Code = error.Code;
    }

    public string Code { get; }
}