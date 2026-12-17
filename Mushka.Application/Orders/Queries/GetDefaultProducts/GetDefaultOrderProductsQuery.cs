using Mediator;
using System.Collections;
using System.Collections.Generic;

namespace Mushka.Application.Orders.Queries.GetDefaultProducts;

public sealed record GetDefaultOrderProductsQuery : IQuery<IReadOnlyCollection<DefaultOrderProductReadModel>>;
