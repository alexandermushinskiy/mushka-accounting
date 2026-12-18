using System.ComponentModel.DataAnnotations;
using Mushka.Api.Common.Filters;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.Exhibitions.Models;

public class PaymentRequestModel
{
    [RequireNonDefault]
    public decimal Amount { get; set; }

    [RequireNonDefault]
    public PaymentMethod Method { get; set; }
}
