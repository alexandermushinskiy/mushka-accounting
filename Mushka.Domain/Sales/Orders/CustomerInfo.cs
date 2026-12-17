using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders;

/// <summary>
/// Who the order was made for: a snapshot of the customer details at the time of the order.
/// </summary>
public sealed class CustomerInfo : ValueObject
{
    public PersonName Name { get; }
    public PhoneNumber Phone { get; }
    public EmailAddress? Email { get; }

    public string FullName => Name.FullName;

    public CustomerInfo(PersonName name, PhoneNumber phone, EmailAddress? email = null)
    {
        DomainValidationException.ThrowIfNull(name);
        DomainValidationException.ThrowIfNull(phone);

        Name = name;
        Phone = phone;
        Email = email;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name;
        yield return Phone;
        yield return Email;
    }

#pragma warning disable CS8618
    // Required by EF Core
    private CustomerInfo()
#pragma warning restore CS8618
    {
    }
}
