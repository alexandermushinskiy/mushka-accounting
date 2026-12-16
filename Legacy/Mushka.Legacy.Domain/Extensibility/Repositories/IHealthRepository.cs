using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Legacy.Domain.Extensibility.Repositories
{
    public interface IHealthRepository : IRepositoryBase
    {
        Task<bool> CanConnectAsync(CancellationToken cancellationToken = default(CancellationToken));
    }
}
