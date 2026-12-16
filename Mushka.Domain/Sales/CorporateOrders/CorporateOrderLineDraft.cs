using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.CorporateOrders;

/// <summary>
/// Input for one line of a corporate order. Lines have no identity: when the order is changed,
/// the whole line list is replaced.
/// </summary>
public sealed record CorporateOrderLineDraft(
    string Name,
    Quantity Quantity,
    Money UnitPrice,
    Money CostPrice);
