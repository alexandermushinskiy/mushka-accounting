using System;
using System.Collections.Generic;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Orders.Queries.GetOrderDetails;

public sealed record OrderDetailsReadModel(
    Guid Id,
    string Number,
    DateTime OrderDate,
    decimal Cost,
    PaymentMethod CostMethod,
    int Discount,
    decimal Profit,
    string? Region,
    string? City,
    bool IsWholesale,
    string? Notes,
    OrderCustomerReadModel Customer,
    IReadOnlyList<OrderLineReadModel> Lines);

public sealed record OrderCustomerReadModel(
    string FirstName,
    string LastName,
    string Phone,
    string? Email);

public sealed record OrderLineReadModel(
    string Sku,
    string? Name,
    string? SizeName,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);
