namespace Mushka.Application.Customers.Queries.GetCustomersByName;

public sealed record CustomerReadModel(
    string FirstName,
    string LastName,
    string Phone,
    string? Email);
