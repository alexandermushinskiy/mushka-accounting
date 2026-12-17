using System;
using System.Collections.Generic;

namespace Mushka.Application.Suppliers.Queries.Describe;

public sealed record SupplierDetailsReadModel(
    Guid Id,
    string Name,
    string? Address,
    string? Email,
    string? WebSite,
    string? Notes,
    string? Service,
    int SuppliesCount,
    IEnumerable<ContactPersonReadModel> ContactPersons,
    IEnumerable<PaymentCardReadModel> PaymentCards);

public sealed record ContactPersonReadModel(
    string Name,
    string? Email,
    string? Phones);

public sealed record PaymentCardReadModel(
    string Number,
    string Owner);
