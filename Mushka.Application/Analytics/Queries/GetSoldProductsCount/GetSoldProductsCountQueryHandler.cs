using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Analytics.Providers;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Providers;

namespace Mushka.Application.Analytics.Queries.GetSoldProductsCount;

public sealed class GetSoldProductsCountQueryHandler : IQueryHandler<GetSoldProductsCountQuery, IReadOnlyCollection<SoldProductReadModel>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IAnalyticsCatalogProvider _catalogProvider;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IAnalyticsPeriodProvider _analyticsPeriodProvider;

    public GetSoldProductsCountQueryHandler(
        IOrderRepository orderRepository,
        IAnalyticsCatalogProvider catalogProvider,
        IDateTimeProvider dateTimeProvider,
        IAnalyticsPeriodProvider analyticsPeriodProvider)
    {
        _orderRepository = orderRepository;
        _catalogProvider = catalogProvider;
        _dateTimeProvider = dateTimeProvider;
        _analyticsPeriodProvider = analyticsPeriodProvider;
    }

    public async ValueTask<IReadOnlyCollection<SoldProductReadModel>> Handle(GetSoldProductsCountQuery query, CancellationToken cancellationToken)
    {
        var limitDate = _analyticsPeriodProvider.StartOfWindow(_dateTimeProvider.GetNow(), query.Period);
        var variants = await _catalogProvider.GetTrackedVariantsAsync(cancellationToken);
        var orders = await _orderRepository.GetListAsync(order => order.OrderDate > limitDate, cancellationToken);

        // Every month that has orders is reported, even when none of them contain tracked products (0).
        var items = orders
            .GroupBy(order => new { order.OrderDate.Year, order.OrderDate.Month })
            .Select(group =>
            {
                var createdOn = new DateTime(group.Key.Year, group.Key.Month, 1);
                var quantity = group
                    .SelectMany(order => order.Lines)
                    .Where(line => variants.ContainsKey(line.Sku.Value))
                    .Sum(line => line.Quantity.Value);
                return new SoldProductReadModel(CreatedOn: createdOn, Quantity: quantity);
            })
            .OrderBy(item => item.CreatedOn)
            .ToList();

        return items;
    }
}
