using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.ClientModels.Supply;

/// <summary>Cost and TotalCost are not sent: the domain calculates them from the lines.</summary>
public class SupplyRequestModel
{
    public Guid SupplierId { get; set; }

    [Required]
    public DateTime RequestDate { get; set; }

    [Required]
    public DateTime ReceivedDate { get; set; }

    [Required]
    public string Description { get; set; }

    public decimal? Prepayment { get; set; }

    public PaymentMethod? PrepaymentMethod { get; set; }

    public PaymentMethod CostMethod { get; set; }

    public decimal? DeliveryCost { get; set; }

    public PaymentMethod? DeliveryCostMethod { get; set; }

    public decimal? BankFee { get; set; }

    public string Notes { get; set; }

    [Required]
    [MinLength(1)]
    public IEnumerable<SupplyProductRequestModel> Products { get; set; }
}
