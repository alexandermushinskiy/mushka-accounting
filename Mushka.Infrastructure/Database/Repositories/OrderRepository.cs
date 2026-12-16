using Microsoft.EntityFrameworkCore;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Infrastructure.Database.Repositories;

internal class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }

    public Task<bool> ExistsAsync(OrderNumber orderNumber, CancellationToken cancellationToken = default) =>
        AnyAsync(o => o.Number == orderNumber, cancellationToken);

    public async Task<IReadOnlyList<CustomerInfo>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return [];
        }

        var term = name.Trim();

        var rows = await _dbSet
            .AsNoTracking()
            .Where(o => o.Customer.Name.FirstName.StartsWith(term) || o.Customer.Name.LastName.StartsWith(term))
            .Select(o => new
            {
                o.Customer.Name.FirstName,
                o.Customer.Name.LastName,
                o.Customer.Phone,
                o.Customer.Email
            })
            .Distinct()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync(cancellationToken);

        return rows
            .Select(c => new CustomerInfo(new PersonName(c.FirstName, c.LastName), c.Phone, c.Email))
            .ToList();
    }}
