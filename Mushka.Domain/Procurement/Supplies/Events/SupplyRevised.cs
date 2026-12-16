using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Procurement.Supplies.Events;

/// <summary>
/// The received goods changed (SKUs added or removed, quantities changed). Carries the lines
/// BEFORE and AFTER, so each consumer can work out its own difference. Not raised when only
/// prices, dates, payments or notes changed.
/// </summary>
public sealed record SupplyRevised(
    Guid SupplyId,
    Guid SupplierId,
    IReadOnlyList<SupplyLineSnapshot> Previous,
    IReadOnlyList<SupplyLineSnapshot> Current) : DomainEvent;
