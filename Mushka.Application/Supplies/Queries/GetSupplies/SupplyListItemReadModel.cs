using System;

namespace Mushka.Application.Supplies.Queries.GetSupplies;

public sealed record SupplyListItemReadModel(
    Guid Id,
    DateTime ReceivedDate,
    string? Description,
    string? SupplierName,
    int ProductsAmount,
    decimal Cost,
    decimal TotalCost);
