using System;
using Mediator;

namespace Mushka.Application.CorporateOrders.Queries.GetCorporateOrderDetails;

public sealed record GetCorporateOrderDetailsQuery(Guid Id) : IQuery<CorporateOrderDetailsReadModel>;
