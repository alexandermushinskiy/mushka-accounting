using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Abstractions;

public interface IHealthRepository
{
    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);
}
