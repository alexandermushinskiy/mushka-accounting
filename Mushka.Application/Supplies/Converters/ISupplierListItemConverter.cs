using System.Collections.Generic;
using Mushka.Application.Supplies.Queries.GetSupplies;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;

namespace Mushka.Application.Supplies.Converters;

public interface ISupplierListItemConverter
{
    IReadOnlyList<SupplyListItemReadModel> ToReadModel(IEnumerable<Supply> supplies, IEnumerable<Supplier> suppliers, int totalCount);
}
