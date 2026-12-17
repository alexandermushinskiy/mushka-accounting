using System;
using Mediator;

namespace Mushka.Application.Supplies.Queries.GetSupplyDetails;

public sealed record GetSupplyDetailsQuery(Guid SupplyId) : IQuery<SupplyDetailsReadModel>;
