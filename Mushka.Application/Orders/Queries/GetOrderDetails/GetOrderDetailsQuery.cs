using System;
using Mediator;

namespace Mushka.Application.Orders.Queries.GetOrderDetails;

public sealed record GetOrderDetailsQuery(Guid OrderId) : IQuery<OrderDetailsReadModel>;
