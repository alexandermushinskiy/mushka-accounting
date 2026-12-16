using Mediator;
using System.Collections.Generic;

namespace Mushka.Application.Exhibitions.Queries.GetExhibitions;

public sealed record GetExhibitionsQuery() : IQuery<IReadOnlyCollection<ExhibitionListItemReadModel>>;
