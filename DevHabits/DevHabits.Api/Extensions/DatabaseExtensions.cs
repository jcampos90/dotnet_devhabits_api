using DevHabits.Api.Database;
using Microsoft.EntityFrameworkCore;

namespace DevHabits.Api.Extensions;

public static class DatabaseExtensions
{
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        using IServiceScope scope = app.Services.CreateScope();
        await using AppDbContext context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            await context.Database.MigrateAsync();
            app.Logger.LogInformation("Database Migrated");
        }
        catch (Exception e)
        {
            app.Logger.LogError(e, "An error occurred while migrating the database");
            throw;
        }
    }
}
