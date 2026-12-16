using Microsoft.Extensions.DependencyInjection;
using Mushka.Application.Analytics.Providers;
using Mushka.Application.Exhibitions.Converters;
using Mushka.Application.Orders.Converters;
using Mushka.Application.Providers;
using Mushka.Application.Suppliers.Converters;
using Mushka.Application.Supplies.Converters;

namespace Mushka.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<IAnalyticsPeriodProvider, AnalyticsPeriodProvider>();
        services.AddTransient<IAnalyticsCatalogProvider, AnalyticsCatalogProvider>();

        services.AddTransient<IOrderListItemConverter, OrderListItemConverter>();
        services.AddTransient<IOrderDetailsConverter, OrderDetailsConverter>();

        services.AddTransient<ISupplierDetailsConverter, SupplierDetailsConverter>();

        services.AddTransient<IExhibitionDetailsConverter, ExhibitionDetailsConverter>();
        services.AddTransient<ICostPriceProvider, CostPriceProvider>();

        services.AddTransient<ISupplierListItemConverter, SupplierListItemConverter>();
        services.AddTransient<ISupplyDetailsConverter, SupplyDetailsConverter>();

        return services;
    }
}
