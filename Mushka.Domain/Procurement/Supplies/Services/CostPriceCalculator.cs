using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Procurement.Supplies.Services;

/// <summary>
/// Cost price of the units we hold, assuming the oldest goods are sold first (FIFO).
/// Pure calculation, no I/O: the caller supplies the supply lines of ONE sku and the stock level.
///
/// Units already gone = everything ever received - what is on hand now. Those are taken from the oldest
/// supplies, so what is left of the supplies is the stock. The cost price of the next
/// <c>unitsNeeded</c> units is the average cost of the oldest remaining units.
/// </summary>
public static class CostPriceCalculator
{
    /// <param name="supplyLines">Lines of one SKU, ordered by the date the goods were received (oldest first).</param>
    /// <param name="onHand">Units in stock now.</param>
    /// <param name="unitsNeeded">How many units the price is calculated for.</param>
    /// <returns>Zero if there are no units to price.</returns>
    public static Money Calculate(IEnumerable<SupplyLine> supplyLines, Quantity onHand, int unitsNeeded)
    {
        DomainValidationException.ThrowIfNull(supplyLines);
        DomainValidationException.ThrowIfNull(onHand);

        var lines = supplyLines.ToList();
        var toSkip = Math.Max(0, lines.Sum(l => l.Quantity.Value) - onHand.Value);
        var remaining = unitsNeeded;
        var counted = 0;
        var sum = 0m;

        foreach (var line in lines)
        {
            if (remaining <= 0)
            {
                break;
            }

            var available = line.Quantity.Value;

            var skipped = Math.Min(toSkip, available);
            available -= skipped;
            toSkip -= skipped;

            var take = Math.Min(available, remaining);
            sum += take * line.CostPrice.Value;
            counted += take;
            remaining -= take;
        }

        return counted == 0 ? Money.Zero() : new Money(sum / counted);
    }
}
