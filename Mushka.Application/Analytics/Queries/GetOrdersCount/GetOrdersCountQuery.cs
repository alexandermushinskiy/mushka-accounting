using System.Collections.Generic;
using Mediator;

namespace Mushka.Application.Analytics.Queries.GetOrdersCount;

public sealed record GetOrdersCountQuery(int Period) : IQuery<IReadOnlyCollection<OrdersCountItemReadModel>>;
