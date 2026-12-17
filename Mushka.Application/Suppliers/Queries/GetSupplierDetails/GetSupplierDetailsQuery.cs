using System;
using Mediator;

namespace Mushka.Application.Suppliers.Queries.Describe;

public sealed record GetSupplierDetailsQuery(Guid SupplierId) : IQuery<SupplierDetailsReadModel>;
