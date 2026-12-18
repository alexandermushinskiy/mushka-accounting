using Microsoft.Extensions.DependencyInjection;
using Mushka.Api.CorporateOrders.Converters;
using Mushka.Api.Exhibitions.Converters;
using Mushka.Api.Expenses.Converters;
using Mushka.Api.Orders.Converters;
using Mushka.Api.Products.Converters;
using Mushka.Api.Suppliers.Converters;
using Mushka.Api.Supplies.Converters;

namespace Mushka.Api.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddTransient<IExpenseRequestConverter, ExpenseRequestConverter>();
        services.AddTransient<IOrderRequestConverter, OrderRequestConverter>();
        services.AddTransient<ICorporateOrderRequestConverter, CorporateOrderRequestConverter>();
        services.AddTransient<ISupplierRequestConverter, SupplierRequestConverter>();
        services.AddTransient<IExhibitionRequestConverter, ExhibitionRequestConverter>();
        services.AddTransient<IProductRequestConverter, ProductRequestConverter>();
        services.AddTransient<ISupplyRequestConverter, SupplyRequestConverter>();

        return services;
    }
}
