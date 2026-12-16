using System.Threading;
using System.Threading.Tasks;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Providers;

public interface ICostPriceProvider
{
    Task<decimal> CalculateAsync(Sku sku, int unitsCount, CancellationToken cancellationToken = default);
}