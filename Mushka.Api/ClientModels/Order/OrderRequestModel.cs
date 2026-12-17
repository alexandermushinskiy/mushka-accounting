using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Mushka.Api.Filters;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.ClientModels.Order;

public class OrderRequestModel
{
    [Required]
    public string Number { get; set; }

    [RequireNonDefault]
    public DateTime OrderDate { get; set; }

    [RequireNonDefault]
    public PaymentMethod CostMethod { get; set; }

    public int? Discount { get; set; }

    [Required]
    public string Region { get; set; }

    [Required]
    public string City { get; set; }

    public bool IsWholesale { get; set; }

    public string Notes { get; set; }

    [Required]
    public OrderCustomerRequestModel Customer { get; set; }

    [Required]
    [MinLength(1)]
    public IEnumerable<OrderProductRequestModel> Products { get; set; }
}

