using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Exhibitions;

/// <summary>
/// Error codes the client relies on (camelCase).
/// </summary>
public static class ExhibitionErrors
{
    public static readonly Error ExhibitionNotFound = new("exhibitionNotFound", "The exhibition is not found.");
}