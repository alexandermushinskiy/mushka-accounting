using Mushka.Domain.SharedKernel.Persistence;

namespace Mushka.Domain.Sales.Orders;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<bool> ExistsAsync(OrderNumber orderNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the distinct customers of orders whose first or last name starts with <paramref name="name"/>.
    /// </summary>
    Task<IReadOnlyList<CustomerInfo>> GetByNameAsync(string name, CancellationToken cancellationToken);
}
