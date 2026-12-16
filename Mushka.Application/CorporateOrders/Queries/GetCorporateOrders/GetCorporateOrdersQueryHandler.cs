using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Domain.Sales.CorporateOrders;

namespace Mushka.Application.CorporateOrders.Queries.GetCorporateOrders;

public sealed class GetCorporateOrdersQueryHandler : IQueryHandler<GetCorporateOrdersQuery, IEnumerable<CorporateOrderListItemReadModel>>
{
    private readonly ICorporateOrderRepository _corporateOrderRepository;

    public GetCorporateOrdersQueryHandler(
        ICorporateOrderRepository corporateOrderRepository)
    {
        _corporateOrderRepository = corporateOrderRepository;
    }

    public async ValueTask<IEnumerable<CorporateOrderListItemReadModel>> Handle(GetCorporateOrdersQuery query, CancellationToken cancellationToken)
    {
        var corporateOrders = (await _corporateOrderRepository.GetListAsync(cancellationToken: cancellationToken))
            .OrderBy(order => order.OrderDate)
            .ToList();

        var readModels = corporateOrders.Select(ToReadModel).ToList();
        return readModels;
    }

    public static CorporateOrderListItemReadModel ToReadModel(CorporateOrder corporateOrder)
    {
        return new CorporateOrderListItemReadModel(
            corporateOrder.Id,
            corporateOrder.OrderDate,
            corporateOrder.Number.Value,
            corporateOrder.Client.CompanyName,
            // Same "Region, City" format as before
            corporateOrder.DeliveryAddress?.FullAddress);
    }
}
