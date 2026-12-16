using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.CorporateOrders.Queries.ValidateNumber;

public sealed class ValidateCorporateOrderNumberQueryHandler : IQueryHandler<ValidateCorporateOrderNumberQuery, bool>
{
    private readonly ICorporateOrderRepository _corporateOrderRepository;

    public ValidateCorporateOrderNumberQueryHandler(ICorporateOrderRepository corporateOrderRepository)
    {
        _corporateOrderRepository = corporateOrderRepository;
    }

    public async ValueTask<bool> Handle(
        ValidateCorporateOrderNumberQuery query,
        CancellationToken cancellationToken)
    {
        // A blank number can't be a number of an order.
        if (string.IsNullOrWhiteSpace(query.OrderNumber))
        {
            return false;
        }

        var exists = await _corporateOrderRepository.ExistsAsync(new OrderNumber(query.OrderNumber), cancellationToken);
        return !exists;
    }
}
