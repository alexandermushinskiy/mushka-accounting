using Mediator;
using System.Collections.Generic;

namespace Mushka.Application.CorporateOrders.Queries.GetCorporateOrders;

public sealed record GetCorporateOrdersQuery : IQuery<IEnumerable<CorporateOrderListItemReadModel>>;
