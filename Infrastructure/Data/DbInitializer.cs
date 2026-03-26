using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace BlazorOrderApp.Infrastructure.Data;

public static class DbInitializer
{
    /// <summary>
    /// Creates the schema and seeds data.
    /// • If pending EF migrations exist  → applies them via MigrateAsync.
    /// • If no migrations exist at all   → falls back to EnsureCreatedAsync,
    ///   which generates the schema directly from the current model.
    /// Either path is safe to call on every startup.
    /// </summary>
    public static async Task InitialiseAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            // Check whether any EF migrations have been added to the project
            var hasMigrations = (await db.Database
                .GetPendingMigrationsAsync()).Any()
                || db.Database.GetAppliedMigrations().Any();

            if (hasMigrations)
            {
                logger.LogInformation("Applying pending EF Core migrations…");
                await db.Database.MigrateAsync();
                logger.LogInformation("Migrations applied.");
            }
            else
            {
                // No migration files present — create schema directly from model.
                // This is the normal path when dotnet ef migrations add has NOT been run yet.
                logger.LogInformation("No migrations found. Running EnsureCreated…");
                await db.Database.EnsureCreatedAsync();
                logger.LogInformation("Database schema ensured.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }
}
