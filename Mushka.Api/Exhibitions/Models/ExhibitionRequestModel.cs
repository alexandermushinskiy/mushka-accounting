using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Mushka.Api.Common.Filters;

namespace Mushka.Api.Exhibitions.Models;

public class ExhibitionRequestModel
{
    [Required]
    public string Name { get; set; }

    [Required]
    public DateOnly FromDate { get; set; }

    [Required]
    public DateOnly ToDate { get; set; }

    [Required]
    public string City { get; set; }

    [Required]
    public PaymentRequestModel ParticipationCost { get; set; }

    public PaymentRequestModel AccommodationCost { get; set; }

    public PaymentRequestModel FareCost { get; set; }

    [RequireNonDefault]
    public decimal Profit { get; set; }

    public string Notes { get; set; }

    [Required]
    [MinLength(1)]
    public IEnumerable<ExhibitionLineRequestModel> Lines { get; set; }
}
