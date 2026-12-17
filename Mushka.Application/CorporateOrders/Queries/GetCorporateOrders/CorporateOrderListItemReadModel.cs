using System;

namespace Mushka.Application.CorporateOrders.Queries.GetCorporateOrders;

public sealed record CorporateOrderListItemReadModel(
    Guid Id,
    DateTime CreatedOn,
    string OrderNumber,
    string CompanyName,
    string? Address);
