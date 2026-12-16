using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Procurement.Supplies.Services;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Providers;

/// <summary>Loads the supplies and the stock level of a SKU; the calculation itself is <see cref="CostPriceCalculator"/>.</summary>
public sealed class CostPriceProvider : ICostPriceProvider
{
    private readonly ISupplyRepository _supplyRepository;
    private readonly IStockItemRepository _stockItemRepository;

    public CostPriceProvider(ISupplyRepository supplyRepository, IStockItemRepository stockItemRepository)
    {
        _supplyRepository = supplyRepository;
        _stockItemRepository = stockItemRepository;
    }

    public async Task<decimal> CalculateAsync(Sku sku, int unitsCount, CancellationToken cancellationToken = default)
    {
        var supplies = await _supplyRepository.GetListAsync(
            supply => supply.Lines.Any(line => line.Sku == sku),
            cancellationToken);

        var lines = supplies
            .OrderBy(supply => supply.ReceivedDate)
            .Select(supply => supply.Lines.Single(line => line.Sku == sku))
            .ToList();

        var stockItem = await _stockItemRepository.GetBySkuAsync(sku, cancellationToken);
        var onHand = stockItem?.OnHand ?? Quantity.Zero;

        return CostPriceCalculator.Calculate(lines, onHand, unitsCount).Value;
    }
}
