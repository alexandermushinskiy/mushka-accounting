using System.Collections.Generic;
using Mushka.Application.Supplies.Queries.GetSupplyDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;

namespace Mushka.Application.Supplies.Converters;

public interface ISupplyDetailsConverter
{
    SupplyDetailsReadModel ToReadModel(Supply supply, Supplier? supplier, IEnumerable<Product> products);
}
