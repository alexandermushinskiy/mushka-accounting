using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Procurement.Supplies;

/// <summary>
/// What and how many was received: the minimum other contexts need about a line. No prices.
/// </summary>
public sealed record SupplyLineSnapshot(Sku Sku, Quantity Quantity);