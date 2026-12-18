namespace Mushka.Api.Common.Models;

/// <summary>
/// One error returned to the client. <see cref="Code"/> is stable and safe to branch on or translate;
/// <see cref="Message"/> is English text that may change.
/// </summary>
public class ErrorModel
{
    public string Code { get; set; }

    public string Message { get; set; }
}