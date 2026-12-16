using System;
using System.Collections.Generic;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Exhibitions.Queries.GetExhibitionDetails;

public sealed record ExhibitionDetailsReadModel(
    Guid Id,
    string Name,
    DateOnly FromDate,
    DateOnly ToDate,
    string? City,
    ExhibitionPaymentReadModel? ParticipationCost,
    ExhibitionPaymentReadModel? AccommodationCost,
    ExhibitionPaymentReadModel? FareCost,
    decimal Profit,
    string? Notes,
    IEnumerable<ExhibitionLineReadModel> Lines);

public sealed record ExhibitionPaymentReadModel(
    decimal Amount,
    PaymentMethod Method);

public sealed record ExhibitionLineReadModel(
    string Sku,
    string? Name,
    string? SizeName,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);