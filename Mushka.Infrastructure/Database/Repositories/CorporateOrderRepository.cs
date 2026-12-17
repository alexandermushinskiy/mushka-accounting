using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Infrastructure.Database.Repositories;

internal class CorporateOrderRepository : GenericRepository<CorporateOrder>, ICorporateOrderRepository
{
    public CorporateOrderRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }

    public Task<bool> ExistsAsync(OrderNumber orderNumber, CancellationToken cancellationToken = default) =>
        AnyAsync(o => o.Number == orderNumber, cancellationToken);
}
