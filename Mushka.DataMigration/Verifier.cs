using Microsoft.EntityFrameworkCore;
using NewDb = Mushka.Infrastructure.Database.MushkaDbContext;
using Old = Mushka.Legacy.Domain.Entities;
using OldDb = Mushka.Legacy.Infrastructure.DataAccess.Database.MushkaDbContext;

namespace Mushka.DataMigration;

/// <summary>Compares the new database with the legacy one (row counts and money/quantity totals) and re-reads it through the new model.</summary>
internal sealed class Verifier(OldDb oldDb, Func<NewDb> newContextFactory, MappedData mapped, Report report)
{
    public async Task VerifyAsync(CancellationToken ct)
    {
        report.Info("Verifying:");

        await using var target = newContextFactory();

        // Row counts
        await Count("Products (grouped)", mapped.Products.Count, "Products", target, ct);
        await Count("ProductVariants", await oldDb.Products.CountAsync(ct), "ProductVariants", target, ct);
        await Count("StockItems", await oldDb.Products.CountAsync(ct), "StockItems", target, ct);
        await Count("Suppliers", await oldDb.Suppliers.CountAsync(ct), "Suppliers", target, ct);
        await Count("ContactPersons", await oldDb.Set<Old.ContactPerson>().CountAsync(ct), "SupplierContactPersons", target, ct);
        await Count("PaymentCards", await oldDb.Set<Old.PaymentCard>().CountAsync(ct), "PaymentCards", target, ct);
        await Count("Supplies", await oldDb.Supplies.CountAsync(ct), "Supplies", target, ct);
        await Count("SupplyLines", await oldDb.Set<Old.SupplyProduct>().CountAsync(ct), "SupplyLines", target, ct);
        await Count("Orders", await oldDb.Orders.CountAsync(ct), "Orders", target, ct);
        await Count("OrderLines", await oldDb.Set<Old.OrderProduct>().CountAsync(ct), "OrderLines", target, ct);
        await Count("CorporateOrders", await oldDb.CorporateOrders.CountAsync(ct), "CorporateOrders", target, ct);
        await Count("CorporateOrderLines", await oldDb.Set<Old.CorporateOrderProduct>().CountAsync(ct), "CorporateOrderLines", target, ct);
        await Count("Exhibitions", await oldDb.Exhibitions.CountAsync(ct), "Exhibitions", target, ct);
        await Count("ExhibitionLines", await oldDb.Set<Old.ExhibitionProduct>().CountAsync(ct), "ExhibitionLines", target, ct);
        await Count("Expenses", await oldDb.Expenses.CountAsync(ct), "Expenses", target, ct);

        // Totals (tolerance: legacy columns are SQL "money" (4 decimals), the new ones are decimal(18,2))
        await Sum("Orders.Total", await oldDb.Orders.SumAsync(o => o.Cost, ct), "Orders", "Total", target, ct);
        await Sum("Orders.Profit", await oldDb.Orders.SumAsync(o => o.Profit, ct), "Orders", "Profit", target, ct);
        await Sum("Supplies.Cost", await oldDb.Supplies.SumAsync(s => s.Cost, ct), "Supplies", "Cost", target, ct);
        await Sum("Supplies.TotalCost", await oldDb.Supplies.SumAsync(s => s.TotalCost, ct), "Supplies", "TotalCost", target, ct);
        await Sum("CorporateOrders.Total", await oldDb.CorporateOrders.SumAsync(o => o.Cost, ct), "CorporateOrders", "Total", target, ct);
        await Sum("CorporateOrders.Profit", await oldDb.CorporateOrders.SumAsync(o => o.Profit, ct), "CorporateOrders", "Profit", target, ct);
        await Sum("Exhibitions.Profit", await oldDb.Exhibitions.SumAsync(e => e.Profit, ct), "Exhibitions", "Profit", target, ct);
        await Sum("Expenses.Amount", await oldDb.Expenses.SumAsync(e => e.Cost, ct), "Expenses", "Amount", target, ct);
        await Sum("StockItems.OnHand (units)", await oldDb.Products.SumAsync(p => (decimal)p.Quantity, ct), "StockItems", "OnHand", target, ct);
        await Sum("OrderLines units", await oldDb.Set<Old.OrderProduct>().SumAsync(l => (decimal)l.Quantity, ct), "OrderLines", "Quantity", target, ct);
        await Sum("OrderLines value", await oldDb.Set<Old.OrderProduct>().SumAsync(l => l.UnitPrice * l.Quantity, ct), "OrderLines", "UnitPrice * Quantity", target, ct);
        await Sum("SupplyLines units", await oldDb.Set<Old.SupplyProduct>().SumAsync(l => (decimal)l.Quantity, ct), "SupplyLines", "Quantity", target, ct);
        await Sum("SupplyLines value", await oldDb.Set<Old.SupplyProduct>().SumAsync(l => l.UnitPrice * l.Quantity, ct), "SupplyLines", "UnitPrice * Quantity", target, ct);
        await Sum("ExhibitionLines units", await oldDb.Set<Old.ExhibitionProduct>().SumAsync(l => (decimal)l.Quantity, ct), "ExhibitionLines", "Quantity", target, ct);

        await ReadBackAsync(ct);
    }

    // Reads every aggregate through the new model. The new EF converters re-run the domain constructors
    // (Money, Quantity, Sku, CardNumber, ...), so this finds rows the new application could not load.
    private async Task ReadBackAsync(CancellationToken ct)
    {
        await ReadBack("Products", c => c.Products.AsNoTracking().ToListAsync(ct));
        await ReadBack("StockItems", c => c.StockItems.AsNoTracking().ToListAsync(ct));
        await ReadBack("Suppliers", c => c.Suppliers.AsNoTracking().ToListAsync(ct));
        await ReadBack("Supplies", c => c.Supplies.AsNoTracking().ToListAsync(ct));
        await ReadBack("Orders", c => c.Orders.AsNoTracking().ToListAsync(ct));
        await ReadBack("CorporateOrders", c => c.CorporateOrders.AsNoTracking().ToListAsync(ct));
        await ReadBack("Exhibitions", c => c.Exhibitions.AsNoTracking().ToListAsync(ct));
        await ReadBack("Expenses", c => c.Expenses.AsNoTracking().ToListAsync(ct));
    }

    private async Task ReadBack<T>(string name, Func<NewDb, Task<List<T>>> read)
    {
        try
        {
            await using var context = newContextFactory();
            var rows = await read(context);
            report.Info($"  read back {name,-16} {rows.Count} rows OK");
        }
        catch (Exception ex)
        {
            report.Error($"Read back through the new model failed: {name}", Root(ex));
        }
    }

    private async Task Count(string label, int expected, string table, NewDb target, CancellationToken ct)
    {
        try
        {
            var actual = await target.Database
                .SqlQueryRaw<int>($"SELECT COUNT(*) AS [Value] FROM [{table}]")
                .SingleAsync(ct);

            Compare(label, expected, actual, tolerance: 0m);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            report.Error("Verification check failed to run", $"{label}: {Root(ex)}");
        }
    }

    private async Task Sum(string label, decimal expected, string table, string expression, NewDb target, CancellationToken ct)
    {
        try
        {
            var column = expression.Contains(' ') ? expression : $"[{expression}]";

            // CAST: SUM over an int column (quantities) returns int, which EF can't read as decimal.
            var actual = await target.Database
                .SqlQueryRaw<decimal>($"SELECT CAST(ISNULL(SUM({column}), 0) AS decimal(38, 4)) AS [Value] FROM [{table}]")
                .SingleAsync(ct);

            var rows = await target.Database
                .SqlQueryRaw<int>($"SELECT COUNT(*) AS [Value] FROM [{table}]")
                .SingleAsync(ct);

            Compare(label, expected, actual, tolerance: 0.01m + rows * 0.005m);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            report.Error("Verification check failed to run", $"{label}: {Root(ex)}");
        }
    }

    private void Compare(string label, decimal expected, decimal actual, decimal tolerance)
    {
        if (Math.Abs(expected - actual) <= tolerance)
        {
            report.Info($"  OK    {label,-28} {expected,16:N2}");
        }
        else
        {
            report.Info($"  DIFF  {label,-28} legacy {expected:N2} vs new {actual:N2}");
            report.Error("Verification mismatch", $"{label}: legacy {expected:N2}, new {actual:N2}");
        }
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
