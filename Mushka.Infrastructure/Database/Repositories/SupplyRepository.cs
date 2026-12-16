using Mushka.Domain.Procurement.Supplies;

namespace Mushka.Infrastructure.Database.Repositories;

internal class SupplyRepository : GenericRepository<Supply>, ISupplyRepository
{
    public SupplyRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }
}
