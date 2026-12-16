using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Procurement.Suppliers;

public sealed class CardNumber : ValueObject
{
    public const int MinLength = 13;
    public const int MaxLength = 19;

    // The full number, digits only.
    public string Value { get; }

    public CardNumber(string value)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(value);
        var digits = DigitsOf(value);
        ValidateDigits(digits);

        // Separators the user typed (spaces, dashes) are dropped, so "4111 1111..." equals "41111111...".
        Value = digits;
    }

    // "•••• 1234": safe to show in lists and logs.
    public string Masked => $"•••• {Value[^Math.Min(4, Value.Length)..]}";

    public override string ToString() => Masked;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    private static string DigitsOf(string value) => new(value.Where(char.IsAsciiDigit).ToArray());

    private static void ValidateDigits(string digits)
    {
        if (digits.Length is < MinLength or > MaxLength)
        {
            throw new BusinessLogicException($"Card number must have {MinLength} to {MaxLength} digits.");
        }
    }
}
