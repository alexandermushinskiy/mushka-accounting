using System;
using System.Collections.Generic;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.CorporateOrders.Queries.GetCorporateOrderDetails;

public sealed record CorporateOrderDetailsReadModel(
    Guid Id,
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
    string? Region,
    string? City,
    string CompanyName,
    string? ContactPerson,
    string? Phone,
    string? Email,
    string? Notes,
    IEnumerable<CorporateOrderLineReadModel> Lines);

public sealed record CorporateOrderLineReadModel(
    string Name,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);
