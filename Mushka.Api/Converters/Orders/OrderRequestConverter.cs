using System;
using System.Collections.Generic;
using System.Linq;
using Mushka.Api.ClientModels.Order;
using Mushka.Application.Orders.Commands;
using Mushka.Application.Orders.Queries.GetOrders;

namespace Mushka.Api.Converters.Orders;

public sealed class OrderRequestConverter : IOrderRequestConverter
{
    public GetOrdersQuery ToGetOrdersQuery(GetOrderRequestModel request) =>
        new GetOrdersQuery(
            request.CustomerName,
            request.OrderDateFrom,
            request.OrderDateTo,
            request.Page,
            request.PageSize,
            request.SortBy,
            request.SortDirection == SortDirection.Asc ? "asc" : "desc");

    public CreateOrderCommand ToCreateCommand(OrderRequestModel request) =>
        new CreateOrderCommand(ToOrder(request));

    public UpdateOrderCommand ToUpdateCommand(Guid id, OrderRequestModel request) =>
        new UpdateOrderCommand(id, ToOrder(request));

    private static OrderData ToOrder(OrderRequestModel request) =>
        new OrderData(
            request.Number,
            request.OrderDate,
            request.CostMethod,
            request.Discount,
            request.Region,
            request.City,
            request.IsWholesale,
            request.Notes,
            ToCustomer(request.Customer),
            ToLines(request.Products));

    private static OrderCustomerData ToCustomer(OrderCustomerRequestModel customer) =>
        new OrderCustomerData(
            customer.FirstName,
            customer.LastName,
            customer.Phone,
            customer.Email);

    private static IReadOnlyList<OrderLineData> ToLines(IEnumerable<OrderProductRequestModel> products) =>
        (products ?? Enumerable.Empty<OrderProductRequestModel>())
            .Select(product => new OrderLineData(
                product.Sku,
                product.Quantity,
                product.UnitPrice,
                product.CostPrice))
            .ToList();
}


