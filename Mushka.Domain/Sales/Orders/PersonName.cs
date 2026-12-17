using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders;

/// <summary>
/// First and last name. Equality ignores case, so "anna" and "Anna" are the same name.
/// </summary>
public sealed class PersonName : ValueObject
{
    public string FirstName { get; }
    public string LastName { get; }

    public string FullName => $"{FirstName} {LastName}";

    public PersonName(string firstName, string lastName)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(firstName);
        DomainValidationException.ThrowIfNullOrWhiteSpace(lastName);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }

    public override string ToString() => FullName;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return FirstName.ToUpperInvariant();
        yield return LastName.ToUpperInvariant();
    }
}
