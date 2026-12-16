using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.CorporateOrders;

/// <summary>
/// The company a deal was made with, recorded ON the order (as in the legacy data), not a reference
/// to the Customers context. It is a snapshot: who the client was at the time of the deal.
/// </summary>
public sealed class CorporateClient : ValueObject
{
    public string CompanyName { get; }
    public string? ContactPerson { get; }
    public string? Email { get; }
    public string? Phone { get; }

    public CorporateClient(string companyName, string? contactPerson, string? email, string? phone)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(companyName);

        CompanyName = companyName;
        ContactPerson = contactPerson;
        Email = email;
        Phone = phone;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return CompanyName;
        yield return ContactPerson;
        yield return Email;
        yield return Phone;
    }

    public override string ToString() => CompanyName;
}
