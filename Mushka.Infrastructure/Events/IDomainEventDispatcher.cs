using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Infrastructure.Events;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<DomainEvent> events, CancellationToken cancellationToken);
}
