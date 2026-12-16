using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Catalog.Products.Events;

public record ProductVariantUpdated(Guid ProductId, Sku Sku) : DomainEvent;
