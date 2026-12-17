using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Exceptions;
using Mushka.Domain.Sales.CorporateOrders;

namespace Mushka.Application.CorporateOrders.Queries.GetCorporateOrderDetails;

public sealed class GetCorporateOrderDetailsHandler : IQueryHandler<GetCorporateOrderDetailsQuery, CorporateOrderDetailsReadModel>
{
    private readonly ICorporateOrderRepository _corporateOrderRepository;

    public GetCorporateOrderDetailsHandler(
        ICorporateOrderRepository corporateOrderRepository)
    {
        _corporateOrderRepository = corporateOrderRepository;
    }

    public async ValueTask<CorporateOrderDetailsReadModel> Handle(GetCorporateOrderDetailsQuery query, CancellationToken cancellationToken)
    {
        var corporateOrder = await GetCorporateOrder(query.Id, cancellationToken);
        var readModel = ToReadModel(corporateOrder);
        return readModel;
    }

    private async Task<CorporateOrder> GetCorporateOrder(Guid orderId, CancellationToken cancellationToken)
    {
        var corporateOrder = await _corporateOrderRepository.GetByIdAsync(orderId, cancellationToken);
        // Same error key as before, so the API response stays the same.
        EntityNotFoundException.ThrowIfNull(corporateOrder, CorporateOrderErrors.CorporateOrderNotFound);

        return corporateOrder!;
    }

    private CorporateOrderDetailsReadModel ToReadModel(CorporateOrder corporateOrder) =>
        new CorporateOrderDetailsReadModel(
            corporateOrder.Id,
            corporateOrder.OrderDate,
            corporateOrder.Number.Value,
            corporateOrder.Total.Value,
            corporateOrder.PaymentMethod,
            corporateOrder.Prepayment?.Sum.Value,
            corporateOrder.Prepayment?.Method,
            corporateOrder.DeliveryPayment?.Sum.Value,
            corporateOrder.DeliveryPayment?.Method,
            corporateOrder.Tax.IsNone ? null : corporateOrder.Tax.Percent,
            corporateOrder.Profit,
            corporateOrder.DeliveryAddress?.Region,
            corporateOrder.DeliveryAddress?.City,
            corporateOrder.Client.CompanyName,
            corporateOrder.Client.ContactPerson,
            corporateOrder.Client.Phone,
            corporateOrder.Client.Email,
            corporateOrder.Notes,
            corporateOrder.Lines.Select(ToLine).ToList());

    private static CorporateOrderLineReadModel ToLine(CorporateOrderLine line) =>
        new CorporateOrderLineReadModel(
            line.Name,
            line.Quantity.Value,
            line.UnitPrice.Value,
            line.CostPrice.Value);
}
