using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Procurement.Supplies;

internal readonly record struct Totals(Money Cost, Money TotalCost);
