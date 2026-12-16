using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Procurement.Supplies.Events;

/// <summary>
/// A supply was recorded: its goods arrived in stock.
/// </summary>
public sealed record SupplyRecorded(
    Guid SupplyId,
    Guid SupplierId,
    IReadOnlyList<SupplyLineSnapshot> Lines) : DomainEvent;
