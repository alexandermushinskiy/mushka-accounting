using System.Collections.Generic;
using System.Linq;
using Mushka.Application.Supplies.Queries.GetSupplies;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;

namespace Mushka.Application.Supplies.Converters;

public sealed class SupplierListItemConverter : ISupplierListItemConverter
{
    public IReadOnlyList<SupplyListItemReadModel> ToReadModel(IEnumerable<Supply> supplies, IEnumerable<Supplier> suppliers, int totalCount)
    {
        var supplierNames = (suppliers ?? Enumerable.Empty<Supplier>())
            .ToDictionary(supplier => supplier.Id, supplier => supplier.Name);

        return supplies.Select(supply => ToItem(supply, supplierNames)).ToList();
    }

    private static SupplyListItemReadModel ToItem(Supply supply, IReadOnlyDictionary<System.Guid, string> supplierNames) =>
        new SupplyListItemReadModel(
            supply.Id,
            supply.ReceivedDate,
            supply.Description,
            supplierNames.GetValueOrDefault(supply.SupplierId),
            supply.Lines.Sum(line => line.Quantity.Value),
            supply.Cost.Value,
            supply.TotalCost.Value);
}
