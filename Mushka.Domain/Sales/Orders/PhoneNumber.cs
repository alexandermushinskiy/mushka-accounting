using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Sales.Orders;

/// <summary>
/// A phone number in one canonical form, so the same number typed differently is recognized as the same
/// ("050 123-45-67", "0501234567" and "+380501234567" all become "+380501234567").
///
/// ASSUMPTION: Ukrainian numbers. A leading 0 followed by 9 digits, or 380 followed by 9 digits, is turned
/// into +380.... Any other number is kept as typed (digits, with a leading + if present).
/// </summary>
public sealed class PhoneNumber : ValueObject
{
    public const int MinDigits = 7;
    public const int MaxDigits = 15;   // E.164

    public string Value { get; }

    public PhoneNumber(string value)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(value);

        Value = Normalize(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    private static string Normalize(string value)
    {
        var text = value.Trim();
        var hasPlus = text.StartsWith('+');
        var digits = new string(text.Where(char.IsAsciiDigit).ToArray());

        DomainValidationException.ThrowIf(
            digits.Length < MinDigits || digits.Length > MaxDigits,
            $"Phone number must have between {MinDigits} and {MaxDigits} digits.");

        string normalized;
        if (!hasPlus && digits.Length == 10 && digits[0] == '0')
        {
            // 0501234567  -> +380501234567
            normalized = "+38" + digits;
        }
        else if (!hasPlus && digits.Length == 12 && digits.StartsWith("380"))
        {
            // 380501234567 -> +380501234567
            normalized = "+" + digits;
        }
        else if (!hasPlus && digits.Length == 11 && digits.StartsWith("80"))
        {
            // 80501234567 (old trunk prefix 8 + 0XXXXXXXXX) -> +380501234567
            normalized = "+3" + digits;
        }
        else if (!hasPlus && digits.Length is > 10 and <= MaxDigits && digits[0] != '0')
        {
            // 4915731596291 -> +4915731596291 (foreign number typed with its country code but no "+")
            normalized = "+" + digits;
        }
        else
        {
            normalized = (hasPlus ? "+" : "") + digits;
        }

        return normalized;
    }
}
