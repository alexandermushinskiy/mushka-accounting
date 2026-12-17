using System;
using Mediator;

namespace Mushka.Application.Exhibitions.Queries.GetExhibitionDetails;

public sealed record GetExhibitionDetailsQuery(Guid ExhibitionId) : IQuery<ExhibitionDetailsReadModel>;
