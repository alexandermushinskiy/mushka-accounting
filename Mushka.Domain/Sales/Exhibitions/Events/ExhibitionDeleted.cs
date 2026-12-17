using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Exhibitions.Events;

/// <summary>
/// The exhibition was deleted: the goods it sold go back to stock. Not raised if it had no sales.
/// </summary>
public sealed record ExhibitionDeleted(
    Guid ExhibitionId,
    string Name,
    IReadOnlyList<ExhibitionLineSnapshot> Lines) : DomainEvent;
