using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Inventory.StockItems.Events;

/// <summary>
/// Represents a domain event raised when a stock item's available quantity reaches the low-stock threshold.
/// </summary>
public record LowStockReached(Sku Sku, Quantity Quantity) : DomainEvent;
