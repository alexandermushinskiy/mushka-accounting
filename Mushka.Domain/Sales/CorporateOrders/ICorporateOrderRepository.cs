using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Persistence;

namespace Mushka.Domain.Sales.CorporateOrders;

public interface ICorporateOrderRepository : IGenericRepository<CorporateOrder>
{
    Task<bool> ExistsAsync(OrderNumber orderNumber, CancellationToken cancellationToken = default);
}
