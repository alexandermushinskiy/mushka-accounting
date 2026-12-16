using Mediator;
using Mushka.Domain.Sales.Orders;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Customers.Queries.GetCustomersByName;

public sealed class GetCustomersByNameQueryHandler : IQueryHandler<GetCustomersByNameQuery, IReadOnlyCollection<CustomerReadModel>>
{
    private readonly IOrderRepository _orderRepository;

    public GetCustomersByNameQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async ValueTask<IReadOnlyCollection<CustomerReadModel>> Handle(GetCustomersByNameQuery query, CancellationToken cancellationToken)
    {
        var customers = await _orderRepository.GetByNameAsync(query.CustomerName, cancellationToken);
        return customers.Select(ToReadModel).ToList();
    }

    private static CustomerReadModel ToReadModel(CustomerInfo customer) =>
        new CustomerReadModel(
            customer.Name.FirstName,
            customer.Name.LastName,
            customer.Phone.Value,
            customer.Email?.Value);
}
