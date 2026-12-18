using System.Collections.Generic;

namespace Mushka.Api.Common.Models;

public class ErrorResponseModel
{
    public IEnumerable<ErrorModel> Errors { get; set; }
}