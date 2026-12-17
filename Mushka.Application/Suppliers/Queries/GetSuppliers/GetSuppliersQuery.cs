using System.Collections.Generic;
using Mediator;

namespace Mushka.Application.Suppliers.Queries.GetSuppliers;

public sealed record GetSuppliersQuery : IQuery<IReadOnlyList<SupplierListItemReadModel>>;
