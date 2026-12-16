using System.Collections.Generic;
using Mediator;

namespace Mushka.Application.Products.Queries.GetProducts;

public sealed record GetProductsQuery : IQuery<IReadOnlyList<ProductListItemReadModel>>;
