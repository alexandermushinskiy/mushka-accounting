using System.Collections.Generic;
using Mushka.Legacy.Core.Validation;
using Mushka.Legacy.Core.Validation.Enums;

namespace Mushka.Legacy.Core.Extensibility.Validation
{
    public interface IValidationResult
    {
        string Message { get; }

        ValidationStatusType Status { get; }

        IEnumerable<FieldError> Errors { get; }

        bool IsValid();
    }
}