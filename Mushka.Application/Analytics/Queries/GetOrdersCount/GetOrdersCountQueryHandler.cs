using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Analytics.Providers;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Providers;

namespace Mushka.Application.Analytics.Queries.GetOrdersCount;

public sealed class GetOrdersCountQueryHandler : IQueryHandler<GetOrdersCountQuery, IReadOnlyCollection<OrdersCountItemReadModel>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IAnalyticsPeriodProvider _analyticsPeriodProvider;

    public GetOrdersCountQueryHandler(
        IOrderRepository orderRepository,
        IDateTimeProvider dateTimeProvider,
        IAnalyticsPeriodProvider analyticsPeriodProvider)
    {
        _orderRepository = orderRepository;
        _dateTimeProvider = dateTimeProvider;
        _analyticsPeriodProvider = analyticsPeriodProvider;
    }

    public async ValueTask<IReadOnlyCollection<OrdersCountItemReadModel>> Handle(GetOrdersCountQuery query, CancellationToken cancellationToken)
    {
        var limitDate = _analyticsPeriodProvider.StartOfWindow(_dateTimeProvider.GetNow(), query.Period);
        var orders = await _orderRepository.GetListAsync(order => order.OrderDate > limitDate, cancellationToken);

        var items = orders
            .GroupBy(order => new { order.OrderDate.Year, order.OrderDate.Month })
            .Select(group => 
            {
                var createdOn = new System.DateTime(group.Key.Year, group.Key.Month, 1);
                var quantity = group.Count();
                return new OrdersCountItemReadModel(createdOn, quantity);
            })
            .OrderBy(item => item.CreatedOn)
            .ToList();

        return items;
    }
}
