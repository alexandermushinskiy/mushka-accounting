using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.Exhibitions;

/// <summary>
/// What and how many was sold: the minimum other contexts need about a line. No prices.
/// </summary>
public sealed record ExhibitionLineSnapshot(Sku Sku, Quantity Quantity);
