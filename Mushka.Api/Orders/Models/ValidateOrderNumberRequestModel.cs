using System.ComponentModel.DataAnnotations;

namespace Mushka.Api.Orders.Models;

public class ValidateOrderNumberRequestModel
{
    [Required]
    public string OrderNumber { get; set; }
}
