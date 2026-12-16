using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Inventory.StockItems.Events;

public record StockReceived(Sku Sku, Quantity Quantity) : DomainEvent;
