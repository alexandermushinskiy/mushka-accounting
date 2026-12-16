using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Mushka.DataMigration;
using NewDb = Mushka.Infrastructure.Database.MushkaDbContext;
using OldDb = Mushka.Legacy.Infrastructure.DataAccess.Database.MushkaDbContext;

// Usage: dotnet run --project Mushka.DataMigration [-- --dry-run]
//   --dry-run   read and map the legacy data and report problems, write nothing
//
// Connection strings are hardcoded on purpose. Edit them here (do not commit real passwords).
const string SourceConnection =
    @"Server=(localdb)\MSSQLLocalDB;Database=Mushka;Trusted_Connection=True;TrustServerCertificate=True";   // legacy
const string TargetConnection =
    @"Server=(localdb)\MSSQLLocalDB;Database=NewMushka;Trusted_Connection=True;TrustServerCertificate=True"; // new

// Legacy data has Cyrillic text; the default console code page would print it as '?'.
Console.OutputEncoding = System.Text.Encoding.UTF8;

Options options;
try
{
    options = Options.Parse(args);
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 2;
}

var report = new Report();
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    report.Info($"Source: {Describe(SourceConnection)}");
    report.Info($"Target: {Describe(TargetConnection)}");

    if (IsSameDatabase(SourceConnection, TargetConnection))
    {
        throw new InvalidOperationException("Source and target are the same database. Refusing to continue.");
    }

    await using var oldDb = new OldDb(
        new DbContextOptionsBuilder<OldDb>().UseSqlServer(SourceConnection).Options);

    if (!await oldDb.Database.CanConnectAsync(cts.Token))
    {
        throw new InvalidOperationException("Cannot connect to the source database.");
    }

    Func<NewDb> newContext = () => new NewDb(
        new DbContextOptionsBuilder<NewDb>()
            .UseSqlServer(TargetConnection, o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            .Options);

    var loader = new Loader(newContext, report);

    if (!options.DryRun)
    {
        using (var dbContext = newContext())
        {
            var pendingMigrations = dbContext.Database.GetPendingMigrations();
            if (pendingMigrations.Any())
            {
                report.Info($"Applying {pendingMigrations.Count()} pending migration(s) to the target...");
                dbContext.Database.Migrate();
            }
        }

        report.Info("Deleting all rows from the target tables...");
        await loader.WipeAsync(cts.Token);
    }

    report.Info("Reading and mapping legacy data...");
    var mapper = new LegacyMapper(oldDb, new Conv(report), report);
    var data = await mapper.MapAllAsync(cts.Token);

    report.Info(
        $"Mapped: {data.Products.Count} products ({data.Products.Sum(p => p.Variants.Count)} variants), " +
        $"{data.StockItems.Count} stock items, {data.Suppliers.Count} suppliers, " +
        $"{data.Supplies.Count} supplies, {data.Orders.Count} orders, {data.CorporateOrders.Count} corporate orders, " +
        $"{data.Exhibitions.Count} exhibitions, {data.Expenses.Count} expenses");

    if (options.DryRun)
    {
        report.Info("Dry run: nothing was written.");
    }
    else
    {
        report.Info("Loading:");
        await loader.LoadAsync(data, cts.Token);
        await new Verifier(oldDb, newContext, data, report).VerifyAsync(cts.Token);
    }
}
catch (OperationCanceledException)
{
    report.Error("Run", "Cancelled.");
}
catch (Exception ex)
{
    report.Error("Run", ex.Message);
}

var text = report.Render();
Console.WriteLine();
Console.WriteLine(text.Substring(text.IndexOf("=== WARNINGS", StringComparison.Ordinal)));

var reportPath = Path.Combine(Directory.GetCurrentDirectory(), $"migration-report-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
await File.WriteAllTextAsync(reportPath, text, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
Console.WriteLine($"Full report: {reportPath}");

return report.HasErrors ? 1 : 0;

// ---------------------------------------------------------------------------------------------

// Server and database only: never print passwords.
static string Describe(string connectionString)
{
    var builder = new SqlConnectionStringBuilder(connectionString);
    return $"{builder.DataSource} / {builder.InitialCatalog}";
}

static bool IsSameDatabase(string a, string b)
{
    var left = new SqlConnectionStringBuilder(a);
    var right = new SqlConnectionStringBuilder(b);

    return string.Equals(left.DataSource, right.DataSource, StringComparison.OrdinalIgnoreCase)
           && string.Equals(left.InitialCatalog, right.InitialCatalog, StringComparison.OrdinalIgnoreCase);
}
