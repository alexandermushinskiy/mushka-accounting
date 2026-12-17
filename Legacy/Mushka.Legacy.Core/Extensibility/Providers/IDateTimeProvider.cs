using System;

namespace Mushka.Legacy.Core.Extensibility.Providers
{
    public interface IDateTimeProvider
    {
        DateTime GetUtcNow();

        DateTime GetNow();
    }
}