using Microsoft.EntityFrameworkCore;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.Sales.Orders;
using Mushka.Infrastructure.Database.Converters;

namespace Mushka.Infrastructure.Database;

public class MushkaDbContext : DbContext
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<CorporateOrder> CorporateOrders => Set<CorporateOrder>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<Exhibition> Exhibitions => Set<Exhibition>();
    public DbSet<Expense> Expenses => Set<Expense>();

    public MushkaDbContext(
        DbContextOptions<MushkaDbContext> options)
        : base(options)
    {
    }

    // All DateTime values are stored in UTC; mark them Kind=Utc when read (datetime2 doesn't keep Kind).
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MushkaDbContext).Assembly);
    }
}
