using System.Collections.Generic;
using System.Linq;
using Mushka.Application.Orders.Queries.GetOrders;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.Orders.Converters;

public sealed class OrderListItemConverter : IOrderListItemConverter
{
    public IReadOnlyList<OrderListItemReadModel> ToItems(IEnumerable<Order>? orders)
    {
        return (orders ?? Enumerable.Empty<Order>())
            .Select(ToItem)
            .ToList();
    }

    private static OrderListItemReadModel ToItem(Order order) =>
        new OrderListItemReadModel(
            order.Id,
            order.OrderDate,
            order.Number.Value,
            order.Total.Value,
            order.DeliveryAddress?.FullAddress,
            order.Customer.FullName,
            order.Lines.Sum(line => line.Quantity.Value),
            order.Type == OrderType.Wholesale);
}
