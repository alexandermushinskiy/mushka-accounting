using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Analytics.Providers;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.Analytics.Queries.GetPopularProducts;

public sealed class GetPopularProductsQueryHandler : IQueryHandler<GetPopularProductsQuery, IReadOnlyCollection<PopularProductReadModel>>
{
    private const int DefaultTopCount = 7;

    // A product is reported only when more than this many units were sold.
    private const int PopularityMinSoldCount = 15;

    private readonly IOrderRepository _orderRepository;
    private readonly IAnalyticsCatalogProvider _catalogProvider;

    public GetPopularProductsQueryHandler(IOrderRepository orderRepository, IAnalyticsCatalogProvider catalogProvider)
    {
        _orderRepository = orderRepository;
        _catalogProvider = catalogProvider;
    }

    public async ValueTask<IReadOnlyCollection<PopularProductReadModel>> Handle(
        GetPopularProductsQuery query,
        CancellationToken cancellationToken)
    {
        var variants = await _catalogProvider.GetTrackedVariantsAsync(cancellationToken);
        var orders = await _orderRepository.GetListAsync(cancellationToken: cancellationToken);

        var sold = orders
            .SelectMany(order => order.Lines)
            .Where(line => variants.ContainsKey(line.Sku.Value))
            .GroupBy(line => variants[line.Sku.Value])
            .Select(group => new PopularProductReadModel(
                group.Key.Name,
                group.Key.SizeName,
                group.Key.VendorCode,
                group.Sum(line => line.Quantity.Value)))
            .Where(product => product.Quantity > PopularityMinSoldCount);

        var ordered = query.Popularity == Popularity.Popular
            ? sold.OrderByDescending(product => product.Quantity)
            : sold.OrderBy(product => product.Quantity);

        return ordered
            .ThenBy(product => product.Name)
            .ThenBy(product => product.VendorCode)
            .Take(DefaultTopCount)
            .ToList();
    }
}
