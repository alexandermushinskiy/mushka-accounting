using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Exhibitions.Events;

/// <summary>
/// An exhibition was recorded with sales: the goods left stock. Not raised if it has no sales.
/// </summary>
public sealed record ExhibitionRecorded(
    Guid ExhibitionId,
    string Name,
    IReadOnlyList<ExhibitionLineSnapshot> Lines) : DomainEvent;
