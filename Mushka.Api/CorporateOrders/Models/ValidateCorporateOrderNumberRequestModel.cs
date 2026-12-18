using System.ComponentModel.DataAnnotations;

namespace Mushka.Api.CorporateOrders.Models;

public class ValidateCorporateOrderNumberRequestModel
{
    [Required]
    public string OrderNumber { get; set; }
}
