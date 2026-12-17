using Mushka.Domain.Inventory.StockItems.Events;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Inventory.StockItems;

public sealed class StockItem : AggregateRoot
{
    public Sku Sku { get; private set; }
    /// <summary>
    /// The actual number of units physically in stock
    /// </summary>
    public Quantity OnHand { get; private set; }

    /// <summary>
    /// The threshold: when stock falls to that number, it’s time to order more.
    /// </summary>
    private static readonly Quantity ReorderLevel = new(10);

    // Computed, not persisted
    public bool IsOversold => OnHand.IsNegative;

    public StockItem(Guid id, Sku sku)
    {
        DomainValidationException.ThrowIfNull(sku);

        Id = id;
        Sku = sku;
        OnHand = Quantity.Zero;
    }

    /// <summary>
    /// Goods arrived (supplier delivery, return, production).
    /// </summary>
    public void Receive(Quantity quantity)
    {
        EnsureNotZero(quantity);

        OnHand += quantity;
        AddDomainEvent(new StockReceived(Sku, quantity));
    }

    /// <summary>
    /// The units physically leave: OnHand decreases.
    /// </summary>
    public void Sell(Quantity quantity)
    {
        EnsureNotZero(quantity);

        if (quantity > OnHand)
        {
            throw new BusinessLogicException(
                $"Insufficient stock for {Sku}: requested {quantity}, available {OnHand}.");
        }

        OnHand -= quantity;
        AddDomainEvent(new StockShipped(Sku, quantity));

        if (OnHand <= ReorderLevel)
        {
            AddDomainEvent(new LowStockReached(Sku, OnHand));
        }
    }

    /// <summary>
    /// A receipt is corrected or cancelled (supply decreased or deleted): the units never really arrived,
    /// so they leave OnHand without counting as a sale.
    /// </summary>
    public void ReverseReceipt(Quantity quantity)
    {
        EnsureNotZero(quantity);

        if (quantity > OnHand)
        {
            throw new BusinessLogicException(
                $"Cannot remove {quantity} of {Sku} from stock: only {OnHand} on hand, the rest has already left stock.");
        }

        OnHand -= quantity;
        AddDomainEvent(new StockReceiptReversed(Sku, quantity));
    }

    public void Return(Quantity quantity)
    {
        EnsureNotZero(quantity);
        OnHand += quantity;
    }

    private static void EnsureNotZero(Quantity quantity)
    {
        DomainValidationException.ThrowIfNull(quantity);

        if (quantity.IsZero)
        {
            throw new BusinessLogicException("Quantity must be greater than zero.");
        }
    }

#pragma warning disable CS8618
    private StockItem()
#pragma warning restore CS8618
    {
    }
}
