using Mushka.Application.Suppliers.Queries.Describe;
using Mushka.Domain.Procurement.Suppliers;

namespace Mushka.Application.Suppliers.Converters;

public interface ISupplierDetailsConverter
{
    SupplierDetailsReadModel ToReadModel(Supplier supplier, int suppliesCount);
}
