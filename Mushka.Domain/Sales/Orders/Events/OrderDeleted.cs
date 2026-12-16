using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders.Events;

/// <summary>
/// The order was deleted: the goods on its lines go back to stock.
/// </summary>
public sealed record OrderDeleted(
    Guid OrderId,
    OrderNumber Number,
    IReadOnlyList<OrderLineSnapshot> Lines) : DomainEvent;


