using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Mushka.Infrastructure.Database.Extensions;

public static class ServiceScopeExtensions
{
    public static IServiceScope MigrateDatabase(this IServiceScope scope)
    {
        MushkaDbContext dbContext = scope.ServiceProvider.GetRequiredService<MushkaDbContext>();
        IEnumerable<string> pendingMigrations = dbContext.Database.GetPendingMigrations();
        if (pendingMigrations.Any())
        {
            dbContext.Database.Migrate();
        }
        return scope;
    }
}
