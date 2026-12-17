using System.Collections.Generic;
using Mediator;

namespace Mushka.Application.Analytics.Queries.GetPopularProducts;

public sealed record GetPopularProductsQuery(Popularity Popularity) : IQuery<IReadOnlyCollection<PopularProductReadModel>>;
