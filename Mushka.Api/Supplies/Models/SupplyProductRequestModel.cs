using System.ComponentModel.DataAnnotations;
using Mushka.Api.Common.Filters;

namespace Mushka.Api.Supplies.Models;

public class SupplyProductRequestModel
{
    [Required]
    public string Sku { get; set; }

    [RequireNonDefault]
    public int Quantity { get; set; }

    [RequireNonDefault]
    public decimal UnitPrice { get; set; }

    [RequireNonDefault]
    public decimal CostPrice { get; set; }
}
