using System.ComponentModel.DataAnnotations;
using Mushka.Api.Filters;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.ClientModels.Exhibition;

public class PaymentRequestModel
{
    [RequireNonDefault]
    public decimal Amount { get; set; }

    [RequireNonDefault]
    public PaymentMethod Method { get; set; }
}
