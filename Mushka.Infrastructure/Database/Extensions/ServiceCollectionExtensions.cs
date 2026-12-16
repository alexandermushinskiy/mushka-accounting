using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mushka.Application.Abstractions;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.Sales.Orders;
using Mushka.Infrastructure.Database.Repositories;

namespace Mushka.Infrastructure.Database.Extensions;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureDatabase(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext(connectionString);
        services.AddScoped<IHealthRepository, HealthRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICorporateOrderRepository, CorporateOrderRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IStockItemRepository, StockItemRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<ISupplyRepository, SupplyRepository>();
        services.AddScoped<IExhibitionRepository, ExhibitionRepository>();
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    private static IServiceCollection AddDbContext(this IServiceCollection services, string? connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentException("Database connection string is empty", nameof(connectionString));
        }
        _ = services.AddDbContext<MushkaDbContext>(
                builder =>
                {
                    builder.UseSqlServer(
                        connectionString,
                        opts => opts.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
                },
                ServiceLifetime.Scoped);
        return services;
    }
}
