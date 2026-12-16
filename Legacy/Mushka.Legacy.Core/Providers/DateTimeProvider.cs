using System;
using Mushka.Legacy.Core.Extensibility.Providers;

namespace Mushka.Legacy.Core.Providers
{
    internal class DateTimeProvider : IDateTimeProvider
    {
        public DateTime GetUtcNow() => DateTime.UtcNow;

        public DateTime GetNow() => DateTime.Now;
    }
}