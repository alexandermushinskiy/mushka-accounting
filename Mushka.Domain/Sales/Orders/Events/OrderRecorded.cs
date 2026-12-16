using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders.Events;

/// <summary>
/// A new order was recorded: the goods on its lines left stock.
/// </summary>
public sealed record OrderRecorded(
    Guid OrderId,
    OrderNumber Number,
    IReadOnlyList<OrderLineSnapshot> Lines) : DomainEvent;
