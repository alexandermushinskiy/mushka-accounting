using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.SharedKernel.ValueObjects;

public sealed class DeliveryAddress : ValueObject
{
    public string City { get; }
    public string Region { get; }

    public string FullAddress => $"{City}, {Region}";

    public DeliveryAddress(string city, string region)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(city);
        DomainValidationException.ThrowIfNullOrWhiteSpace(region);

        City = Normalize(city);
        Region = Normalize(region);
    }

    public override string ToString() => FullAddress;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return City;
        yield return Region;
    }

    private static string Normalize(string value)
    {
        var trimmed = value.Trim();
        return trimmed;
    }
}
