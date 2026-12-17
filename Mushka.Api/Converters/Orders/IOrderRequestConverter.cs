using System;
using Mushka.Api.ClientModels.Order;
using Mushka.Application.Orders.Commands;
using Mushka.Application.Orders.Queries.GetOrders;

namespace Mushka.Api.Converters.Orders;

public interface IOrderRequestConverter
{
    GetOrdersQuery ToGetOrdersQuery(GetOrderRequestModel request);

    CreateOrderCommand ToCreateCommand(OrderRequestModel request);

    UpdateOrderCommand ToUpdateCommand(Guid id, OrderRequestModel request);
}
