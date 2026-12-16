using System.Threading;

namespace Mushka.Legacy.Core.Extensibility.Providers
{
    public interface ICancellationTokenSourceProvider
    {
        CancellationTokenSource Get();
    }
}