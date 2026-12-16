using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Abstractions;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Forgets everything loaded or changed in this scope, so the next load reads fresh data.
    /// Used before retrying a command after a concurrency conflict.
    /// </summary>
    void DiscardPendingChanges();
}
