using System;
using System.Collections.Generic;

namespace Mushka.Application.Suppliers.Commands;

public sealed record SupplierData(
    string Name,
    string? Address,
    string? Email,
    string? WebSite,
    string? Service,
    string? Notes,
    IReadOnlyList<ContactPersonData>? ContactPersons,
    IReadOnlyList<PaymentCardData>? PaymentCards);

public sealed record ContactPersonData(string Name, string? Email, string? Phones);

public sealed record PaymentCardData(string Number, string Owner);
