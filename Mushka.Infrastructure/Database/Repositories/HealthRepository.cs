using Mushka.Application.Abstractions;

namespace Mushka.Infrastructure.Database.Repositories;

internal class HealthRepository : GenericRepository, IHealthRepository
{
    public HealthRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }

    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default(CancellationToken))
    {
        return _dbContext.Database.CanConnectAsync(cancellationToken);
    }
}
