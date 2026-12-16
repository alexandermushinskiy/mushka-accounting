using System;
using Mushka.Legacy.Core.Extensibility.Providers;

namespace Mushka.Legacy.Core.Providers
{
    internal class GuidProvider : IGuidProvider
    {
        public Guid NewGuid()
        {
            return Guid.NewGuid();
        }
    }
}