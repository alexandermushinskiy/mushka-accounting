using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Procurement.Suppliers;

/// <summary>
/// A way to reach the supplier. It has no identity of its own: two contacts with the same data are the same contact,
/// and the supplier simply holds the current list.
/// </summary>
public sealed class ContactPerson : ValueObject
{
    public string Name { get; }
    public string? Email { get; }

    // One or several phone numbers as text (as in the legacy data).
    public string? Phones { get; }

    public ContactPerson(
        string name,
        string? email,
        string? phones)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Email = email?.Trim();
        Phones = phones?.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name;
        yield return Email;
        yield return Phones;
    }

    // Required by EF Core (owned type materialization).
#pragma warning disable CS8618
    private ContactPerson()
#pragma warning restore CS8618
    {
    }
}
