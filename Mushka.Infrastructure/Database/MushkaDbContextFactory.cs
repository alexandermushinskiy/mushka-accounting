using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Mushka.Infrastructure.Database;

/// <summary>
/// Design-time factory used by EF Core tooling (dotnet ef migrations ...).
/// Reads the "NewMushkaDb" connection string from the Mushka.Api appsettings files.
/// </summary>
public class MushkaDbContextFactory : IDesignTimeDbContextFactory<MushkaDbContext>
{
    private const string ConnectionStringName = "NewMushkaDb";

    public MushkaDbContext CreateDbContext(string[] args)
    {
        var basePath = ResolveApiDirectory();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not set in appsettings under '{basePath}'.");
        }

        var options = new DbContextOptionsBuilder<MushkaDbContext>()
            .UseSqlServer(
                connectionString,
                opts => opts.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            .Options;

        return new MushkaDbContext(options);
    }

    private static string ResolveApiDirectory()
    {
        var current = Directory.GetCurrentDirectory();
        if (File.Exists(Path.Combine(current, "appsettings.json")))
        {
            return current;
        }

        var sibling = Path.GetFullPath(Path.Combine(current, "..", "Mushka.Api"));
        return Directory.Exists(sibling) ? sibling : current;
    }
}
