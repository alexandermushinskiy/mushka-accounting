using Mushka.Domain.Procurement.Suppliers;

namespace Mushka.Infrastructure.Database.Repositories;

internal class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }
}
