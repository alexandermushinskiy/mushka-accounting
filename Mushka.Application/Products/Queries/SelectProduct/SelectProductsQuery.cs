using Mediator;
using System.Collections.Generic;

namespace Mushka.Application.Products.Queries.SelectProduct;

public sealed record SelectProductsQuery(bool InStock) : IQuery<IEnumerable<SelectProductReadModel>>;
