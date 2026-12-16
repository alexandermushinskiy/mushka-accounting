using Microsoft.EntityFrameworkCore;
using NewDb = Mushka.Infrastructure.Database.MushkaDbContext;

namespace Mushka.DataMigration;

/// <summary>Writes mapped aggregates to the new database in batches; a failing batch is retried row by row.</summary>
internal sealed class Loader(Func<NewDb> contextFactory, Report report)
{
    private const int BatchSize = 100;

    // Tables of the new schema, children first, for --wipe.
    private static readonly string[] TablesChildrenFirst =
    [
        "OrderLines",
        "Orders",
        "CorporateOrderLines",
        "CorporateOrders",
        "ExhibitionLines",
        "Exhibitions",
        "SupplyLines",
        "Supplies",
        "SupplierContactPersons",
        "PaymentCards",
        "Suppliers",
        "StockItems",
        "ProductVariants",
        "Products",
        "Expenses"
    ];

    public async Task LoadAsync(MappedData data, CancellationToken ct)
    {
        await SaveAsync("Products", data.Products, ct);
        await SaveAsync("StockItems", data.StockItems, ct);
        await SaveAsync("Suppliers", data.Suppliers, ct);
        await SaveAsync("Supplies", data.Supplies, ct);
        await SaveAsync("Orders", data.Orders, ct);
        await SaveAsync("CorporateOrders", data.CorporateOrders, ct);
        await SaveAsync("Exhibitions", data.Exhibitions, ct);
        await SaveAsync("Expenses", data.Expenses, ct);
    }

    /// <summary>Deletes all rows from the target tables.</summary>
    public async Task WipeAsync(CancellationToken ct)
    {
        await using var context = contextFactory();

        foreach (var table in TablesChildrenFirst)
        {
            // Table names come from the constant list above, never from input.
#pragma warning disable EF1002
            await context.Database.ExecuteSqlRawAsync($"DELETE FROM [{table}]", ct);
#pragma warning restore EF1002
        }
    }

    private async Task SaveAsync<T>(string name, IReadOnlyList<T> items, CancellationToken ct) where T : class
    {
        var saved = 0;

        foreach (var batch in items.Chunk(BatchSize))
        {
            try
            {
                await using var context = contextFactory();
                context.AddRange(batch);
                await context.SaveChangesAsync(ct);
                saved += batch.Length;
            }
            catch (Exception) when (batch.Length > 1)
            {
                saved += await SaveOneByOneAsync(name, batch, ct);
            }
            catch (Exception ex)
            {
                report.Error($"{name}: row not migrated", $"{Describe(batch[0])}: {Root(ex)}");
            }
        }

        report.Info($"  {name,-16} {saved}/{items.Count} migrated");
    }

    private async Task<int> SaveOneByOneAsync<T>(string name, IEnumerable<T> batch, CancellationToken ct) where T : class
    {
        var saved = 0;

        foreach (var item in batch)
        {
            try
            {
                await using var context = contextFactory();
                context.Add(item);
                await context.SaveChangesAsync(ct);
                saved++;
            }
            catch (Exception ex)
            {
                report.Error($"{name}: row not migrated", $"{Describe(item)}: {Root(ex)}");
            }
        }

        return saved;
    }

    private static string Describe(object entity)
    {
        var id = entity.GetType().GetProperty("Id")?.GetValue(entity);
        return $"{entity.GetType().Name} {id}";
    }

    private static string Root(Exception ex)
    {
        while (ex.InnerException is not null)
        {
            ex = ex.InnerException;
        }

        return ex.Message.ReplaceLineEndings(" ");
    }
}
