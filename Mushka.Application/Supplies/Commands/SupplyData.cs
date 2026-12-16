using System;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Supplies.Commands;

/// <summary>
/// Everything the caller decides about a supply. Cost and TotalCost are not here: the domain derives them from the lines.
/// A prepayment, delivery cost or bank fee that did not exist is null (or zero).
/// </summary>
public sealed record SupplyData(
    Guid SupplierId,
    DateTime RequestDate,
    DateTime ReceivedDate,
    string? Description,
    decimal? Prepayment,
    PaymentMethod? PrepaymentMethod,
    PaymentMethod CostMethod,
    decimal? DeliveryCost,
    PaymentMethod? DeliveryCostMethod,
    decimal? BankFee,
    string? Notes);

/// <summary>A supply line: the received SKU, how many units, the invoice unit price and the recorded cost price.</summary>
public sealed record SupplyLineData(
    string Sku,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);
