using Microsoft.Extensions.DependencyInjection;
using Mushka.Legacy.Core.Extensibility.Logging;
using Mushka.Legacy.Core.Extensibility.Providers;
using Mushka.Legacy.Core.Logging;
using Mushka.Legacy.Core.Providers;

namespace Mushka.Legacy.Core.Extentions
{
    public static class ServiceCollectionExtention
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddTransient<ILoggerFactory, LoggerFactory>();
            services.AddTransient<ICancellationTokenSourceProvider, CancellationTokenSourceProvider>();
            services.AddTransient<IGuidProvider, GuidProvider>();
            services.AddTransient<IDateTimeProvider, DateTimeProvider>();

            return services;
        }
    }
}
