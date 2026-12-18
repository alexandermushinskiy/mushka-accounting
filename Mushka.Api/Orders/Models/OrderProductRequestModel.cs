using System.ComponentModel.DataAnnotations;
using Mushka.Api.Common.Filters;

namespace Mushka.Api.Orders.Models;

public class OrderProductRequestModel
{
    [Required]
    public string Sku { get; set; }

    [RequireNonDefault]
    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    [RequireNonDefault]
    public decimal CostPrice { get; set; }
}
