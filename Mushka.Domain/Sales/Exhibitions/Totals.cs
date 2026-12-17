using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.Exhibitions;

internal readonly record struct Totals(Money Revenue, decimal Profit);
