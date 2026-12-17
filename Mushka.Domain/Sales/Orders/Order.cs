using Mushka.Domain.Sales.Orders.Events;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.Orders;

public class Order : AggregateRoot
{
    public OrderNumber Number { get; private set; }
    public DateTime OrderDate { get; private set; }
    public OrderType Type { get; private set; }
    public CustomerInfo Customer { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public Discount Discount { get; private set; }
    public DeliveryAddress? DeliveryAddress { get; private set; }
    public string? Notes { get; private set; }

    // Amount charged: sum of lines minus the discount. (Legacy name: Cost.)
    public Money Total { get; private set; }

    // Total minus the purchase cost of the goods. Can be negative, so it is a plain decimal.
    public decimal Profit { get; private set; }

    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    public Money Subtotal => _lines.Aggregate(Money.Zero(), (sum, l) => sum + l.Total);

    private readonly List<OrderLine> _lines = [];

    public Order(
        Guid id,
        OrderNumber number,
        CustomerInfo customer,
        OrderType type,
        DateTime orderDate,
        PaymentMethod paymentMethod,
        IReadOnlyCollection<OrderLine> lines,
        Discount? discount = null,
        DeliveryAddress? deliveryAddress = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(number);
        DomainValidationException.ThrowIfNull(customer);
        DomainValidationException.ThrowIfNull(lines);
        ValidateLines(lines);

        Id = id;
        Number = number;
        Customer = customer;
        Type = type;
        OrderDate = orderDate;
        PaymentMethod = paymentMethod;
        Discount = discount ?? Discount.None;
        DeliveryAddress = deliveryAddress;
        Notes = notes?.Trim();
        Total = Money.Zero();
        _lines = lines.ToList();
        
        Recalculate();
        AddDomainEvent(new OrderRecorded(Id, Number, SnapshotLines()));
    }

    public void Update(
        OrderNumber number,
        CustomerInfo customer,
        OrderType type,
        DateTime orderDate,
        PaymentMethod paymentMethod,
        IReadOnlyCollection<OrderLine> lines,
        Discount? discount = null,
        DeliveryAddress? deliveryAddress = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(number);
        DomainValidationException.ThrowIfNull(customer);
        DomainValidationException.ThrowIfNull(lines);
        ValidateLines(lines);

        var previous = SnapshotLines();

        Number = number;
        Customer = customer;
        Type = type;
        OrderDate = orderDate;
        PaymentMethod = paymentMethod;
        Discount = discount ?? Discount.None;
        DeliveryAddress = deliveryAddress;
        Notes = notes?.Trim();

        ReplaceLines(lines);
        Recalculate();

        var current = SnapshotLines();
        if (!IsSameQuantities(previous, current))
        {
            AddDomainEvent(new OrderRevised(Id, Number, previous, current));
        }
    }

    /// <summary>
    /// Call before removing the order from the repository, so the goods go back to stock.
    /// (Removing the row alone raises nothing: the aggregate has to say what happened.)
    /// </summary>
    public void Delete()
    {
        AddDomainEvent(new OrderDeleted(Id, Number, SnapshotLines()));
    }

    private void Recalculate()
    {
        Total = Discount.ApplyTo(Subtotal);
        Profit = Total.Value - _lines.Sum(l => l.CostTotal.Value);
    }

    // Lines are values: if they changed, replace them all; if not, leave the rows alone.
    private void ReplaceLines(IReadOnlyCollection<OrderLine> lines)
    {
        if (_lines.Count == lines.Count && _lines.ToHashSet().SetEquals(lines))
        {
            return;
        }

        _lines.Clear();
        _lines.AddRange(lines);
    }

    private List<OrderLineSnapshot> SnapshotLines()
    {
        return _lines.Select(l => new OrderLineSnapshot(l.Sku, l.Quantity)).ToList();
    }

    // SKUs are unique within an order, so comparing as sets of (sku, quantity) is enough
    private static bool IsSameQuantities(IReadOnlyCollection<OrderLineSnapshot> a, IReadOnlyCollection<OrderLineSnapshot> b)
    {
        return a.Count == b.Count 
            && a.All(x => b.Any(y => y.Sku == x.Sku && y.Quantity == x.Quantity));
    }

    private static void ValidateLines(IReadOnlyCollection<OrderLine> lines)
    {
        if (lines.Count == 0)
        {
            throw new BusinessLogicException("An order must have at least one line.");
        }

        if (lines.GroupBy(l => l.Sku).Any(g => g.Count() > 1))
        {
            throw new BusinessLogicException("Each SKU can appear only once in an order.");
        }

        if (lines.Any(l => l.Quantity.IsZero))
        {
            throw new BusinessLogicException("Line quantity must be greater than zero.");
        }
    }

#pragma warning disable CS8618
    private Order()
#pragma warning restore CS8618
    {
    }
}
