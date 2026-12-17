using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Orders.Converters;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.Orders.Queries.GetOrders;

public sealed class GetOrdersQueryHandler : IQueryHandler<GetOrdersQuery, IReadOnlyCollection<OrderListItemReadModel>>
{
    private const string Ascending = "ASC";

    private readonly IOrderRepository _orderRepository;
    private readonly IOrderListItemConverter _converter;

    public GetOrdersQueryHandler(
        IOrderRepository orderRepository,
        IOrderListItemConverter converter)
    {
        _orderRepository = orderRepository;
        _converter = converter;
    }

    public async ValueTask<IReadOnlyCollection<OrderListItemReadModel>> Handle(GetOrdersQuery query, CancellationToken cancellationToken)
    {
        var dateFrom = query.OrderDateFrom;
        var dateTo = query.OrderDateTo;

        // Customer name filter: "first last" contains the text, ignoring case.
        var term = query.CustomerName?.Trim().ToLower();
        var filterByName = !string.IsNullOrEmpty(term);

        var orders = (await _orderRepository.GetListAsync(
                order => (dateFrom == null || order.OrderDate >= dateFrom)
                      && (dateTo == null || order.OrderDate <= dateTo)
                      && (!filterByName
                          || (order.Customer.Name.FirstName + " " + order.Customer.Name.LastName).ToLower().Contains(term!)),
                cancellationToken))
            .ToList();

        var items = Sort(_converter.ToItems(orders), query.SortKey, query.SortOrder);
        var page = items
            .Skip(query.CurrentPage * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        return page;
    }

    private static List<OrderListItemReadModel> Sort(IEnumerable<OrderListItemReadModel> items, string? sortKey, string? sortOrder)
    {
        var ascending = string.Equals(sortOrder, Ascending, StringComparison.OrdinalIgnoreCase);

        Func<OrderListItemReadModel, object> keySelector = (sortKey ?? string.Empty).ToLowerInvariant() switch
        {
            "ordernumber" => item => item.OrderNumber,
            "cost" => item => item.Cost,
            "address" => item => item.Address ?? string.Empty,
            "customername" => item => item.CustomerName,
            "productscount" => item => item.ProductsCount,
            "iswholesale" => item => item.IsWholesale,
            _ => item => item.OrderDate
        };

        return (ascending ? items.OrderBy(keySelector) : items.OrderByDescending(keySelector)).ToList();
    }
}
