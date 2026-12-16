using Mushka.Domain.Sales.Exhibitions;

namespace Mushka.Infrastructure.Database.Repositories;

internal class ExhibitionRepository : GenericRepository<Exhibition>, IExhibitionRepository
{
    public ExhibitionRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }
}
