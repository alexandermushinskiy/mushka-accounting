using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Mushka.Infrastructure.Database.Converters;

/// <summary>Writes DateTime as UTC and reads it back with Kind=Utc.</summary>
public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(
            v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    {
    }
}
