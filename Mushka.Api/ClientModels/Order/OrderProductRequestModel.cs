using System.ComponentModel.DataAnnotations;
using Mushka.Api.Filters;

namespace Mushka.Api.ClientModels.Order;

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
