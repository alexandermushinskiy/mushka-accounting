using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Catalog.Products.Events;

public record ProductVariantAdded(Guid ProductId, Sku Sku) : DomainEvent;
