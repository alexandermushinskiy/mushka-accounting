using Microsoft.Extensions.DependencyInjection;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Infrastructure.Database.Extensions;
using Mushka.Infrastructure.Events;
using Mushka.Infrastructure.Providers;

namespace Mushka.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureNewInfrastructure(this IServiceCollection services, string? connectionString)
    {
        services.ConfigureDatabase(connectionString);
        services.AddTransient<IGuidProvider, GuidProvider>();
        services.AddTransient<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }
}
