namespace Mushka.Domain.SharedKernel.Exceptions;

/// <summary>
/// A request broke a rule of the model. <see cref="Code"/> is a stable key the client can rely on
/// (translate it, show it next to a field, branch on it); <see cref="Exception.Message"/> is English text for logs and developers.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string? message, string errorCode)
        : base(message)
    {
        Code = errorCode;
    }

    protected DomainException(Error error)
        : this(error.Message, error.Code)
    {
    }

    public string Code { get; }
}