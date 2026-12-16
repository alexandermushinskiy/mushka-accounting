using System;
using System.Collections.Generic;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Orders.Commands;

/// <summary>
/// Everything the user enters about the order: the order itself, its customer and its lines.
/// The total and the profit are not here: the order calculates them from its lines and the discount.
/// </summary>
public sealed record OrderData(
    string Number,
    DateTime OrderDate,
    PaymentMethod PaymentMethod,
    int? Discount,
    string Region,
    string City,
    bool IsWholesale,
    string Notes,
    OrderCustomerData Customer,
    IReadOnlyList<OrderLineData> Lines);

public sealed record OrderCustomerData(
    string FirstName,
    string LastName,
    string Phone,
    string? Email);

/// <summary>A line of the order: the goods are identified by SKU.</summary>
public sealed record OrderLineData(
    string Sku,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);

