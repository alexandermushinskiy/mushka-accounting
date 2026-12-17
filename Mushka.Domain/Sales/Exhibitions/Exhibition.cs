using Mushka.Domain.Sales.Exhibitions.Events;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.Exhibitions;

/// <summary>
/// Aggregate root: a RECORD of an exhibition we took part in (or plan to): what it cost to be there and
/// what we sold. Like orders, it has no workflow or status: it is created, corrected and deleted.
///
/// ASSUMPTION: the lines are products SOLD at the exhibition (they carry a sale price and a cost price,
/// like order lines). Goods sold there leave stock, so the aggregate raises events and Inventory reacts.
/// Lines are optional: an exhibition can be recorded before or without sales.
///
/// Money rules (derived, so they can never disagree with the lines and costs):
///   Revenue  = sum of (sale price x quantity)
///   Profit   = Revenue - cost of the goods sold - participation - accommodation - fare
/// These formulas are ASSUMPTIONS about your legacy data. They live in one place, Calculate().
/// All amounts use one currency, stored on the exhibition.
/// </summary>
public sealed class Exhibition : AggregateRoot
{
    public string Name { get; private set; }
    public DateOnly FromDate { get; private set; }
    public DateOnly ToDate { get; private set; }
    public string? City { get; private set; }

    // Each cost is an amount together with how it was paid; null = there was no such cost.
    public Payment? ParticipationCost { get; private set; }
    public Payment? AccommodationCost { get; private set; }
    public Payment? FareCost { get; private set; }            // travel

    public string? Notes { get; private set; }

    // Sales total: sum of lines
    public Money Revenue { get; private set; }

    // Revenue minus goods cost and all costs of taking part. Can be negative, so a plain decimal
    public decimal Profit { get; private set; }

    public IReadOnlyCollection<ExhibitionLine> Lines => _lines.AsReadOnly();

    // Computed, not persisted
    public Money TotalExpenses => new (new[] { ParticipationCost, AccommodationCost, FareCost }.Sum(p => p?.Sum.Value ?? 0m));

    private readonly List<ExhibitionLine> _lines = new();

    public Exhibition(
        Guid id,
        string name,
        DateOnly fromDate,
        DateOnly toDate,
        string? city,
        IReadOnlyCollection<ExhibitionLine> lines,
        Payment? participationCost = null,
        Payment? accommodationCost = null,
        Payment? fareCost = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNull(lines);
        
        ValidateLines(lines);
        ValidateDates(fromDate, toDate);
        var totals = Calculate(lines, participationCost, accommodationCost, fareCost);

        Id = id;
        Name = name.Trim();
        FromDate = fromDate;
        ToDate = toDate;
        City = city?.Trim();
        ParticipationCost = participationCost;
        AccommodationCost = accommodationCost;
        FareCost = fareCost;
        Notes = notes?.Trim();

        ReplaceLines(lines);

        Revenue = totals.Revenue;
        Profit = totals.Profit;

        if (lines.Count > 0)
        {
            AddDomainEvent(new ExhibitionRecorded(Id, Name, SnapshotLines()));
        }
    }

    public void Update(
        string name,
        DateOnly fromDate,
        DateOnly toDate,
        string? city,
        IReadOnlyCollection<ExhibitionLine> lines,
        Payment? participationCost = null,
        Payment? accommodationCost = null,
        Payment? fareCost = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNull(lines);

        ValidateLines(lines);
        ValidateDates(fromDate, toDate);
        var totals = Calculate(lines, participationCost, accommodationCost, fareCost);
        var previous = SnapshotLines();

        Name = name.Trim();
        FromDate = fromDate;
        ToDate = toDate;
        City = city?.Trim();
        ParticipationCost = participationCost;
        AccommodationCost = accommodationCost;
        FareCost = fareCost;
        Notes = notes?.Trim();

        ReplaceLines(lines);

        Revenue = totals.Revenue;
        Profit = totals.Profit;

        var current = SnapshotLines();
        if (!SameQuantities(previous, current))
        {
            AddDomainEvent(new ExhibitionRevised(Id, Name, previous, current));
        }
    }

    public void Delete()
    {
        if (_lines.Count > 0)
        {
            AddDomainEvent(new ExhibitionDeleted(Id, Name, SnapshotLines()));
        }
    }

    private static void ValidateLines(IReadOnlyCollection<ExhibitionLine> lines)
    {
        if (lines.GroupBy(l => l.Sku).Any(g => g.Count() > 1))
        {
            throw new BusinessLogicException("Each SKU can appear only once in an exhibition.");
        }

        if (lines.Any(l => l.Quantity.IsZero))
        {
            throw new BusinessLogicException("Line quantity must be greater than zero.");
        }
    }

    private static void ValidateDates(DateOnly fromDate, DateOnly toDate)
    {
        if (toDate < fromDate)
        {
            throw new BusinessLogicException("The end date cannot be earlier than the start date.");
        }
    }

    // Lines are values: if they changed, replace them all; if not, leave the rows alone.
    private void ReplaceLines(IReadOnlyCollection<ExhibitionLine> lines)
    {
        if (_lines.Count == lines.Count && _lines.ToHashSet().SetEquals(lines))
        {
            return;
        }

        _lines.Clear();
        _lines.AddRange(lines);
    }

    private static Totals Calculate(
        IReadOnlyCollection<ExhibitionLine> lines,
        Payment? participation,
        Payment? accommodation,
        Payment? fare)
    {
        var revenue = lines.Aggregate(Money.Zero(), (sum, l) => sum + l.UnitPrice.Multiply(l.Quantity.Value));
        var goodsCost = lines.Sum(l => l.CostPrice.Multiply(l.Quantity.Value).Value);
        var expenses = new[] { participation, accommodation, fare }.Sum(p => p?.Sum.Value ?? 0m);

        return new Totals(revenue, revenue.Value - goodsCost - expenses);
    }

    // SKUs are unique within an exhibition, so comparing as sets of (sku, quantity) is enough
    private static bool SameQuantities(IReadOnlyCollection<ExhibitionLineSnapshot> a, IReadOnlyCollection<ExhibitionLineSnapshot> b) =>
        a.Count == b.Count && a.All(x => b.Any(y => y.Sku == x.Sku && y.Quantity == x.Quantity));

    private List<ExhibitionLineSnapshot> SnapshotLines() =>
        _lines.Select(l => new ExhibitionLineSnapshot(l.Sku, l.Quantity)).ToList();

#pragma warning disable CS8618
    // Required by EF Core
    private Exhibition()
#pragma warning restore CS8618
    {
    }
}
