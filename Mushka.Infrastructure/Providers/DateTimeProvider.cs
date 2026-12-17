using Mushka.Domain.SharedKernel.Providers;

namespace Mushka.Infrastructure.Providers;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime GetNow() => DateTime.Now;
}
