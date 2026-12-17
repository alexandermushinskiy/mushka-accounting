using System;

namespace Mushka.Legacy.Core.Extensibility.Providers
{
    public interface IGuidProvider
    {
        Guid NewGuid();
    }
}