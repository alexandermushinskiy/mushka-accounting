using System;
using System.Collections.Generic;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Exhibitions.Commands;

/// <summary>
/// Everything that describes an exhibition. Shared by the create and update commands.
/// </summary>
public sealed record ExhibitionDetails(
    string Name,
    DateOnly FromDate,
    DateOnly ToDate,
    string City,
    PaymentData ParticipationCost,
    PaymentData? AccommodationCost,
    PaymentData? FareCost,
    decimal Profit,
    string? Notes,
    IReadOnlyList<ExhibitionLineData> Lines);

/// <summary>
/// An amount together with how it was paid. A cost that did not exist is null.
/// </summary>
public sealed record PaymentData(decimal Amount, PaymentMethod Method);

/// <summary>
/// Represents a single exhibition line item with product identity, quantity, and pricing details.
/// </summary>
/// <remarks>Use consistent currency and precision for UnitPrice and CostPrice.</remarks>
/// Stock keeping unit that identifies the product.Number of units included in the line item.Selling price per unit.Cost per unit.
public sealed record ExhibitionLineData(
    string Sku,
    int Quantity,
    decimal UnitPrice,
    decimal CostPrice);
