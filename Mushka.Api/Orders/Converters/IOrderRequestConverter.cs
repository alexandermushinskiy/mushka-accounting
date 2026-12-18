using System;
using Mushka.Api.Orders.Models;
using Mushka.Application.Orders.Commands;
using Mushka.Application.Orders.Queries.GetOrders;

namespace Mushka.Api.Orders.Converters;

public interface IOrderRequestConverter
{
    GetOrdersQuery ToGetOrdersQuery(GetOrderRequestModel request);

    CreateOrderCommand ToCreateCommand(OrderRequestModel request);

    UpdateOrderCommand ToUpdateCommand(Guid id, OrderRequestModel request);
}
