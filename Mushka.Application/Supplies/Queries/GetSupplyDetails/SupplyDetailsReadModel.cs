using System;
using System.Collections.Generic;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Supplies.Queries.GetSupplyDetails;

public sealed record SupplyDetailsReadModel(
    Guid Id,
    DateTime RequestDate,
    DateTime ReceivedDate,
    string? Description,
    decimal Cost,
    PaymentMethod CostMethod,
    decimal? Prepayment,
    PaymentMethod? PrepaymentMethod,
    decimal? DeliveryCost,
    PaymentMethod? DeliveryCostMethod,
    decimal BankFee,
    decimal TotalCost,
    int ProductsAmount,
    string? Notes,
    SupplierInfoReadModel SupplierInfo,
    IEnumerable<SupplyLineReadModel> Lines);

public sealed record SupplierInfoReadModel(
    Guid Id,
    string? Name);

public sealed record SupplyLineReadModel(
    string Sku,
    string? Name,
    string? SizeName,
    decimal UnitPrice,
    int Quantity,
    decimal CostPrice);
