using System.ComponentModel.DataAnnotations;
using Mushka.Api.Common.Filters;

namespace Mushka.Api.CorporateOrders.Models;

public class CorporateOrderProductRequestModel
{
    [Required]
    public string Name { get; set; }

    [RequireNonDefault]
    public int Quantity { get; set; }

    [RequireNonDefault]
    public decimal UnitPrice { get; set; }

    [RequireNonDefault]
    public decimal CostPrice { get; set; }
}
