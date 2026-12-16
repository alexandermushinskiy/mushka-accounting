using Mediator;
using System;
using System.Collections.Generic;

namespace Mushka.Application.Orders.Queries.GetOrders;

public sealed record GetOrdersQuery(
    string? CustomerName,
    DateTime? OrderDateFrom,
    DateTime? OrderDateTo,
    int CurrentPage,
    int PageSize,
    string? SortKey,
    string? SortOrder) : IQuery<IReadOnlyCollection<OrderListItemReadModel>>;
