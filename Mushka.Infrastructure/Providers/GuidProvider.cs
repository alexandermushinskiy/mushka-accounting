using Mushka.Domain.SharedKernel.Providers;

namespace Mushka.Infrastructure.Providers;

internal class GuidProvider : IGuidProvider
{
    public Guid NewGuid()
    {
        return Guid.CreateVersion7();
    }
}
