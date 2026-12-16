using System;
using System.Collections.Generic;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.CorporateOrders.Commands;

public sealed record CorporateOrderData(
    DateTime CreatedOn,
    string OrderNumber,
    decimal Cost,
    PaymentMethod CostMethod,
    decimal? Prepayment,
    PaymentMethod? PrepaymentMethod,
    decimal? DeliveryCost,
    PaymentMethod? DeliveryCostMethod,
    int? Tax,
    decimal Profit,
    string Region,
    string City,
    string CompanyName,
    string ContactPerson,
    string Phone,
    string Email,
    string Notes,
    IReadOnlyCollection<CorporateOrderLineData> Lines);

public sealed record CorporateOrderLineData(
    string Name,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);
