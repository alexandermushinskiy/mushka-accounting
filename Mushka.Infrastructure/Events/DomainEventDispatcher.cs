using Mediator;
using Microsoft.Extensions.Logging;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Infrastructure.Events;

internal class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IMediator _mediator;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(
        IMediator mediator,
        ILogger<DomainEventDispatcher> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<DomainEvent> events, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in events)
        {
            _logger.LogDebug("Dispatching domain event {EventType}", domainEvent.GetType().Name);

            // Publish(object) resolves handlers by the runtime type of the event.
            await _mediator.Publish((object)domainEvent, cancellationToken);
        }
    }
}
