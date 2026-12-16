using System;

namespace Mushka.Application.Analytics.Queries.GetOrdersCount;

public sealed record OrdersCountItemReadModel(DateTime CreatedOn, int Quantity);
