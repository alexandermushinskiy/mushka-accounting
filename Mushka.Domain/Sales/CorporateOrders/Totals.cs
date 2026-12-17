using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.CorporateOrders;

internal readonly record struct Totals(Money Total, decimal Profit);
