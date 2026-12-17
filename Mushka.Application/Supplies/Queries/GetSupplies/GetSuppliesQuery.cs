using Mediator;
using System;
using System.Collections.Generic;

namespace Mushka.Application.Supplies.Queries.GetSupplies;

public sealed record GetSuppliesQuery(string? SearchKey, Guid? ProductId) : IQuery<IReadOnlyList<SupplyListItemReadModel>>;
