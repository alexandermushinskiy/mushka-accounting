using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.CorporateOrders;

public sealed class CorporateOrder : AggregateRoot
{
    public OrderNumber Number { get; private set; }
    // legacy name: CreatedOn
    public DateTime OrderDate { get; private set; }
    public CorporateClient Client { get; private set; }
    // how the balance is paid (legacy CostMethod)
    public PaymentMethod PaymentMethod { get; private set; }
    public TaxRate Tax { get; private set; }
    public Payment? Prepayment { get; private set; }
    // legacy DeliveryCost + DeliveryCostMethod
    public Payment? DeliveryPayment { get; private set; }
    public DeliveryAddress? DeliveryAddress { get; private set; }
    public string? Notes { get; private set; }

    /// Amount invoiced: subtotal plus tax. (Legacy name: Cost.)
    public Money Total { get; private set; }

    // Subtotal minus production cost. Can be negative, so it is a plain decimal.
    public decimal Profit { get; private set; }

    public IReadOnlyCollection<CorporateOrderLine> Lines => _lines.AsReadOnly();

    // Computed, not persisted
    public Money Subtotal => _lines.Aggregate(Money.Zero(), (sum, l) => sum + l.Total);
    public Money TaxAmount => Tax.AmountOn(Subtotal);
    public Money BalanceDue => Prepayment is null ? Total : Total - Prepayment.Sum;

    private readonly List<CorporateOrderLine> _lines = [];

    public CorporateOrder(
        Guid id,
        OrderNumber number,
        DateTime orderDate,
        CorporateClient client,
        PaymentMethod paymentMethod,
        IReadOnlyCollection<CorporateOrderLineDraft> lines,
        TaxRate? tax = null,
        Payment? prepayment = null,
        Payment? deliveryPayment = null,
        DeliveryAddress? deliveryAddress = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(number);
        DomainValidationException.ThrowIfNull(client);
        DomainValidationException.ThrowIfNull(lines);
        ValidateLines(lines);

        var taxRate = tax ?? TaxRate.None;
        var totals = Calculate(lines, taxRate);
        EnsurePrepaymentDoesNotExceed(prepayment, totals.Total);

        Id = id;
        Number = number;
        OrderDate = orderDate;
        Client = client;
        PaymentMethod = paymentMethod;
        Tax = taxRate;
        Prepayment = prepayment;
        DeliveryPayment = deliveryPayment;
        DeliveryAddress = deliveryAddress;
        Notes = notes?.Trim();

        ReplaceLines(lines);

        Total = totals.Total;
        Profit = totals.Profit;
    }

    /// <summary>
    /// Corrects the recorded deal: replaces all editable data in one step and re-validates everything.
    /// </summary>
    public void Update(
        OrderNumber number,
        DateTime orderDate,
        CorporateClient client,
        PaymentMethod paymentMethod,
        IReadOnlyCollection<CorporateOrderLineDraft> lines,
        TaxRate? tax = null,
        Payment? prepayment = null,
        Payment? deliveryPayment = null,
        DeliveryAddress? deliveryAddress = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(number);
        DomainValidationException.ThrowIfNull(client);
        DomainValidationException.ThrowIfNull(lines);

        ValidateLines(lines);

        var taxRate = tax ?? TaxRate.None;
        var totals = Calculate(lines, taxRate);
        EnsurePrepaymentDoesNotExceed(prepayment, totals.Total);

        // All rules passed: apply.
        Number = number;
        OrderDate = orderDate;
        Client = client;
        PaymentMethod = paymentMethod;
        Tax = taxRate;
        Prepayment = prepayment;
        DeliveryPayment = deliveryPayment;
        DeliveryAddress = deliveryAddress;
        Notes = notes?.Trim();

        ReplaceLines(lines);

        Total = totals.Total;
        Profit = totals.Profit;
    }

    // The prepayment can cover the total but never exceed it, otherwise BalanceDue would be negative.
    private static void EnsurePrepaymentDoesNotExceed(Payment? prepayment, Money total)
    {
        DomainValidationException.ThrowIf(
            prepayment is not null && prepayment.Sum > total,
            "Prepayment cannot be greater than Total.");
    }

    private static void ValidateLines(IReadOnlyCollection<CorporateOrderLineDraft> lines)
    {
        if (lines.Count == 0)
        {
            throw new BusinessLogicException("A corporate order must have at least one line.");
        }

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line.Name))
            {
                throw new BusinessLogicException("Line name is required.");
            }

            if (line.Quantity.IsZero)
            {
                throw new BusinessLogicException("Line quantity must be greater than zero.");
            }
        }
    }

    // Lines are values: if they changed, replace them all; if not, leave the rows alone.
    private void ReplaceLines(IReadOnlyCollection<CorporateOrderLineDraft> drafts)
    {
        var lines = drafts
            .Select(d => new CorporateOrderLine(d.Name, d.Quantity, d.UnitPrice, d.CostPrice))
            .ToList();

        if (_lines.Count == lines.Count && _lines.SequenceEqual(lines))
        {
            return;
        }

        _lines.Clear();
        _lines.AddRange(lines);
    }

    private static Totals Calculate(IReadOnlyCollection<CorporateOrderLineDraft> lines, TaxRate tax)
    {
        var subtotal = lines.Aggregate(Money.Zero(), (sum, l) => sum + l.UnitPrice.Multiply(l.Quantity.Value));
        var productionCost = lines.Sum(l => l.CostPrice.Multiply(l.Quantity.Value).Value);

        var total = subtotal + tax.AmountOn(subtotal);
        return new Totals(total, subtotal.Value - productionCost);
    }

#pragma warning disable CS8618
    private CorporateOrder()
#pragma warning restore CS8618
    {
    }
}
