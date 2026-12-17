using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Inventory.StockItems.Events;

public record StockReceiptReversed(Sku Sku, Quantity Quantity) : DomainEvent;
