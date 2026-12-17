using System;
using System.Collections.Generic;

namespace Mushka.Application.Suppliers.Queries.GetSuppliers;

public sealed record SupplierListItemReadModel(
    Guid Id,
    string Name,
    string? Address,
    string? Email,
    string? WebSite,
    string? Service,
    int SuppliesCount,
    IEnumerable<ContactPersonReadModel> ContactPersons);

public sealed record ContactPersonReadModel(
    string Name,
    string? Email,
    string? Phones);
