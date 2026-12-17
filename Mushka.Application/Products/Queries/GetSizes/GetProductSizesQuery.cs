using Mediator;
using System.Collections.Generic;

namespace Mushka.Application.Products.Queries.GetSizes;

public sealed record GetProductSizesQuery : IQuery<IEnumerable<ProductSizeReadModel>>;
