using System;
using System.ComponentModel.DataAnnotations;
using Mushka.Api.Common.Filters;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.Expenses.Models;

public class UpdateExpenseRequestModel
{
    [RequireNonDefault]
    public DateTime ExpenseDate { get; set; }

    [RequireNonDefault]
    public ExpenseCategory Category { get; set; }

    [Required]
    public string Purpose { get; set; }

    [RequireNonDefault]
    public decimal Amount { get; set; }

    [RequireNonDefault]
    public PaymentMethod PaymentMethod { get; set; }

    [Required]
    public string SupplierName { get; set; }

    public string Notes { get; set; }
}
