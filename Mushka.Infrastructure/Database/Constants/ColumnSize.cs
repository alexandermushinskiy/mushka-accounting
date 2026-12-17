namespace Mushka.Infrastructure.Database.Constants;

/// <summary>
/// Standard text column sizes for the database schema (persistence only: the domain does not validate lengths).
/// Pick the smallest tier that fits the data; use <see cref="Max"/> for free text.
/// </summary>
public static class ColumnSize
{
    /// <summary>Codes, short labels, phone numbers, order numbers, enum names.</summary>
    public const int Tiny = 32;

    /// <summary>SKU, color name.</summary>
    public const int Small = 64;

    /// <summary>First and last names, city, region.</summary>
    public const int Medium = 128;

    /// <summary>Names, emails, web sites.</summary>
    public const int Large = 256;

    /// <summary>Addresses, purposes, short descriptions.</summary>
    public const int Huge = 512;

    /// <summary>Unlimited length (<c>nvarchar(max)</c>): notes and long descriptions.</summary>
    public const int Max = -1;
}
