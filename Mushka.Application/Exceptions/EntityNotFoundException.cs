using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Exceptions;

public class EntityNotFoundException : ApplicationErrorException
{
    public const string DefaultCode = "notFound";

    public EntityNotFoundException(string? message)
        : base(message, DefaultCode)
    {
    }

    public EntityNotFoundException(Error error)
        : base(error)
    {
    }

    public static void ThrowIfNull(object? entity, string? message = null)
    {
        if (entity is null)
        {
            throw new EntityNotFoundException(message);
        }
    }

    public static void ThrowIfNull(object? entity, Error error)
    {
        if (entity is null)
        {
            throw new EntityNotFoundException(error);
        }
    }
}