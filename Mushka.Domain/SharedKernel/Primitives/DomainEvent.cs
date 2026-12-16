using Mediator;

namespace Mushka.Domain.SharedKernel.Primitives;

/// <summary>
/// Base for all domain events. Implements <see cref="INotification"/> so handlers are plain
/// <c>INotificationHandler&lt;TEvent&gt;</c> implementations.
/// </summary>
public abstract record DomainEvent : INotification
{
    public Guid EventId { get; init; } = Guid.CreateVersion7();

    public DateTime EventDate { get; init; } = DateTime.Now;
}
