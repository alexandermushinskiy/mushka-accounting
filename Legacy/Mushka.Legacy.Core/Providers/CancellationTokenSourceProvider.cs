using System.Threading;
using Mushka.Legacy.Core.Extensibility.Providers;

namespace Mushka.Legacy.Core.Providers
{
    internal class CancellationTokenSourceProvider : ICancellationTokenSourceProvider
    {
        public CancellationTokenSource Get() => new CancellationTokenSource();
    }
}