using System.Collections.Generic;
using Mushka.Application.Orders.Queries.GetOrders;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.Orders.Converters;

public interface IOrderListItemConverter
{
    IReadOnlyList<OrderListItemReadModel> ToItems(IEnumerable<Order> orders);
}

