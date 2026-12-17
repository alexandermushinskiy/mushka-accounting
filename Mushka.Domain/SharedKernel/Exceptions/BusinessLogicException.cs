namespace Mushka.Domain.SharedKernel.Exceptions;

public class BusinessLogicException : DomainException
{
    public const string DefaultCode = "businessRuleViolation";

    public BusinessLogicException(string? message)
        : base(message, DefaultCode)
    {
    }

    public BusinessLogicException(Error error)
        : base(error)
    {
    }

    public static void ThrowIfNull<TObject>(TObject @object, string? message)
    {
        if (@object is null)
        {
            throw new BusinessLogicException(message);
        }
    }
}