using Mushka.Domain.Procurement.Supplies.Events;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Procurement.Supplies;

/// <summary>
/// Aggregate root: a RECORD of goods received from a supplier. Like orders, it has no workflow or
/// status: it is created when the goods arrived, then corrected or deleted.
///
/// Money rules (derived, so they can never disagree with the lines):
///   Cost       = sum of line totals (invoice price x quantity)         (goods)
///   TotalCost  = Cost + DeliveryPayment + BankFee                      (everything we paid out)
///   BalanceDue = Cost - Prepayment
/// Prepayment and delivery have their own payment method; the bank fee is just an amount.
/// These formulas are ASSUMPTIONS about your legacy data. They live in one place, Calculate().
///
/// Events (Inventory reacts to them): SupplyRecorded, SupplyRevised (only when the goods changed),
/// SupplyDeleted (raised by Delete()).
/// </summary>
public sealed class Supply : AggregateRoot
{
    public Guid SupplierId { get; private set; }
    public string? Description { get; private set; }
    public DateTime RequestDate { get; private set; }
    public DateTime ReceivedDate { get; private set; }
    // legacy CostMethod
    public PaymentMethod PaymentMethod { get; private set; }
    public Payment? Prepayment { get; private set; }
    // legacy DeliveryCost + DeliveryCostMethod
    public Payment? DeliveryPayment { get; private set; }
    // zero when there was none
    public Money BankFee { get; private set; }
    public string? Notes { get; private set; }

    // Goods cost: sum of lines. (Legacy name: Cost.)
    public Money Cost { get; private set; }

    // Goods + delivery + bank fee.
    public Money TotalCost { get; private set; }

    public IReadOnlyCollection<SupplyLine> Lines => _lines.AsReadOnly();

    // Computed, not persisted
    public Money BalanceDue => Prepayment is null ? Cost : Cost - Prepayment.Sum;

    private readonly List<SupplyLine> _lines = [];

    public Supply(
        Guid id,
        Guid supplierId,
        string? description,
        DateTime requestDate,
        DateTime receivedDate,
        PaymentMethod paymentMethod,
        IReadOnlyCollection<SupplyLine> lines,
        Payment? prepayment = null,
        Payment? deliveryPayment = null,
        Money? bankFee = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(lines);
        ValidateLines(lines);

        var fee = bankFee ?? Money.Zero();
        var totals = Calculate(lines, deliveryPayment, fee);
        EnsurePrepaymentDoesNotExceed(prepayment, totals.Cost);

        Id = id;
        SupplierId = supplierId;
        Description = description?.Trim();
        RequestDate = requestDate;
        ReceivedDate = receivedDate;
        PaymentMethod = paymentMethod;
        Prepayment = prepayment;
        DeliveryPayment = deliveryPayment;
        BankFee = fee;
        Notes = notes?.Trim();

        ReplaceLines(lines);

        Cost = totals.Cost;
        TotalCost = totals.TotalCost;

        AddDomainEvent(new SupplyRecorded(id, SupplierId, SnapshotLines()));
    }

    public void Update(
        Guid supplierId,
        string? description,
        DateTime requestDate,
        DateTime receivedDate,
        PaymentMethod paymentMethod,
        IReadOnlyCollection<SupplyLine> lines,
        Payment? prepayment = null,
        Payment? deliveryPayment = null,
        Money? bankFee = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(lines);
        ValidateLines(lines);

        var fee = bankFee ?? Money.Zero();
        var totals = Calculate(lines, deliveryPayment, fee);
        EnsurePrepaymentDoesNotExceed(prepayment, totals.Cost);

        var previous = SnapshotLines();

        SupplierId = supplierId;
        Description = description?.Trim();
        RequestDate = requestDate;
        ReceivedDate = receivedDate;
        PaymentMethod = paymentMethod;
        Prepayment = prepayment;
        DeliveryPayment = deliveryPayment;
        BankFee = fee;
        Notes = notes?.Trim();

        ReplaceLines(lines);

        Cost = totals.Cost;
        TotalCost = totals.TotalCost;

        var current = SnapshotLines();
        if (!SameQuantities(previous, current))
        {
            AddDomainEvent(new SupplyRevised(Id, SupplierId, previous, current));
        }
    }

    /// <summary>
    /// Call before removing the supply from the repository, so the goods it added leave stock again.
    /// (Removing the row alone raises nothing: the aggregate has to say what happened.)
    /// </summary>
    public void Delete()
    {
        AddDomainEvent(new SupplyDeleted(Id, SupplierId, SnapshotLines()));
    }

    // Lines are values: if they changed, replace them all; if not, leave the rows alone.
    private void ReplaceLines(IReadOnlyCollection<SupplyLine> lines)
    {
        if (_lines.Count == lines.Count && _lines.ToHashSet().SetEquals(lines))
        {
            return;
        }

        _lines.Clear();
        _lines.AddRange(lines);
    }

    // The prepayment can cover the cost but never exceed it, otherwise BalanceDue would be negative.
    private static void EnsurePrepaymentDoesNotExceed(Payment? prepayment, Money cost)
    {
        DomainValidationException.ThrowIf(
            prepayment is not null && prepayment.Sum > cost,
            "Prepayment cannot be greater than Cost.");
    }

    private static void ValidateLines(IReadOnlyCollection<SupplyLine> lines)
    {
        if (lines.Count == 0)
        {
            throw new BusinessLogicException("A supply must have at least one line.");
        }

        if (lines.GroupBy(l => l.Sku).Any(g => g.Count() > 1))
        {
            throw new BusinessLogicException("Each SKU can appear only once in a supply.");
        }

        if (lines.Any(l => l.Quantity.IsZero))
        {
            throw new BusinessLogicException("Line quantity must be greater than zero.");
        }
    }

    // THE money formulas. If your legacy rows use different ones, change them here only.
    private static Totals Calculate(IReadOnlyCollection<SupplyLine> lines, Payment? delivery, Money bankFee)
    {
        var cost = lines.Aggregate(Money.Zero(), (sum, l) => sum + l.UnitPrice.Multiply(l.Quantity.Value));

        var total = cost + bankFee;
        if (delivery is not null)
        {
            total += delivery.Sum;
        }

        return new Totals(cost, total);
    }

    private List<SupplyLineSnapshot> SnapshotLines()
    {
        return _lines.Select(l => new SupplyLineSnapshot(l.Sku, l.Quantity)).ToList();
    }

    // SKUs are unique within a supply, so comparing as sets of (sku, quantity) is enough
    private static bool SameQuantities(
        IReadOnlyCollection<SupplyLineSnapshot> a,
        IReadOnlyCollection<SupplyLineSnapshot> b)
    {
        return a.Count == b.Count && a.All(x => b.Any(y => y.Sku == x.Sku && y.Quantity == x.Quantity));
    }

#pragma warning disable CS8618
    private Supply()
#pragma warning restore CS8618
    {
    }
}
