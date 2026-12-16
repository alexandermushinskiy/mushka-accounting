using Mediator;
using System.Collections.Generic;

namespace Mushka.Application.Customers.Queries.GetCustomersByName;

public sealed record GetCustomersByNameQuery(string CustomerName) : IQuery<IReadOnlyCollection<CustomerReadModel>>;
