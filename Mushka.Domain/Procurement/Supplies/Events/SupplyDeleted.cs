using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Procurement.Supplies.Events;

/// <summary>
/// The supply record was deleted: the goods it added leave stock again.
/// </summary>
public sealed record SupplyDeleted(
    Guid SupplyId,
    Guid SupplierId,
    IReadOnlyList<SupplyLineSnapshot> Lines) : DomainEvent;
