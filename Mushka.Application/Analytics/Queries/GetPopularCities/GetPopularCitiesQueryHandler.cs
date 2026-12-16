using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.Analytics.Queries.GetPopularCities;

public sealed class GetPopularCitiesQueryHandler : IQueryHandler<GetPopularCitiesQuery, IReadOnlyCollection<PopularCityReadModel>>
{
    private const int DefaultTopCount = 7;

    private readonly IOrderRepository _orderRepository;

    public GetPopularCitiesQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async ValueTask<IReadOnlyCollection<PopularCityReadModel>> Handle(GetPopularCitiesQuery query, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetListAsync(cancellationToken: cancellationToken);

        var cities = orders
            .Where(order => order.DeliveryAddress?.City is not null)
            .GroupBy(order => order.DeliveryAddress!.City!)
            .Select(group => new PopularCityReadModel(City: group.Key, Quantity: group.Count()))
            .OrderByDescending(city => city.Quantity)
            .ThenBy(city => city.City)
            .Take(DefaultTopCount)
            .ToList();

        return cities;
    }
}
