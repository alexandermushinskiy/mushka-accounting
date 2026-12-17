using System.Collections.Generic;
using Mediator;

namespace Mushka.Application.Analytics.Queries.GetPopularCities;

public sealed record GetPopularCitiesQuery() : IQuery<IReadOnlyCollection<PopularCityReadModel>>;
