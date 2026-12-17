using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.Orders.Queries.ValidateNumber;

public sealed class ValidateOrderNumberQueryHandler : IQueryHandler<ValidateOrderNumberQuery, bool>
{
    private readonly IOrderRepository _orderRepository;

    public ValidateOrderNumberQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async ValueTask<bool> Handle(ValidateOrderNumberQuery query, CancellationToken cancellationToken)
    {
        // A blank number can't be a number of an order.
        if (string.IsNullOrWhiteSpace(query.OrderNumber))
        {
            return false;
        }

        var exists = await _orderRepository.ExistsAsync(new OrderNumber(query.OrderNumber), cancellationToken);
        return !exists;
    }
}
