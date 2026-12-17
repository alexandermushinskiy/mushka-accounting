using System;

namespace Mushka.Application.Exhibitions.Queries.GetExhibitions;

public sealed record ExhibitionListItemReadModel(
    Guid Id,
    string Name,
    DateOnly FromDate,
    DateOnly ToDate,
    string? City,
    decimal ParticipationCost,
    int ProductsCount);
