using System.Threading;
using System.Threading.Tasks;
using Mushka.Legacy.Domain.Extensibility.Repositories;
using Mushka.Legacy.Infrastructure.DataAccess.Database;

namespace Mushka.Legacy.Infrastructure.DataAccess.Repositories
{
    internal class HealthRepository : RepositoryBase, IHealthRepository
    {
        public HealthRepository(MushkaDbContext context)
            : base(context)
        {
        }

        public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default(CancellationToken)) =>
            Context.Database.CanConnectAsync(cancellationToken);
    }
}
