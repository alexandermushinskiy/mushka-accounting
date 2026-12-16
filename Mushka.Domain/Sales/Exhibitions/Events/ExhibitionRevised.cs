using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Exhibitions.Events;

/// <summary>
/// The goods sold changed (SKUs added or removed, quantities changed). Carries the lines BEFORE and AFTER,
/// so each consumer can work out its own difference. Not raised when only prices, costs, dates or notes changed.
/// </summary>
public sealed record ExhibitionRevised(
    Guid ExhibitionId,
    string Name,
    IReadOnlyList<ExhibitionLineSnapshot> Previous,
    IReadOnlyList<ExhibitionLineSnapshot> Current) : DomainEvent;
