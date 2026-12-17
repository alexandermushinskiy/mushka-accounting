using System;

namespace Mushka.Application.Orders.Queries.GetOrders;

public sealed record OrderListItemReadModel(
    Guid Id,
    DateTime OrderDate,
    string OrderNumber,
    decimal Cost,
    string? Address,
    string CustomerName,
    int ProductsCount,
    bool IsWholesale);
