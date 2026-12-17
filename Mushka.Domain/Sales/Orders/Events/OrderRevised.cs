using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders.Events;

/// <summary>
/// The goods on an order changed (SKUs added or removed, quantities changed). Carries the lines
/// BEFORE and AFTER, so each consumer can work out its own difference. Not raised when only prices,
/// customer, notes, etc. changed.
/// </summary>
public sealed record OrderRevised(
    Guid OrderId,
    OrderNumber Number,
    IReadOnlyList<OrderLineSnapshot> Previous,
    IReadOnlyList<OrderLineSnapshot> Current) : DomainEvent;
