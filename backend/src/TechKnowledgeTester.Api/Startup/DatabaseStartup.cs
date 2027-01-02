using TechKnowledgeTester.Data;
using TechKnowledgeTester.Data.Migrations;

namespace TechKnowledgeTester.Api.Startup;

/// <summary>The only place where Api uses the Data layer (constitution Principle I).</summary>
internal static class DatabaseStartup
{
    public static IServiceCollection AddDatabase(this IServiceCollection services) => services.AddDataServices();

    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IDatabaseMigrator>().MigrateAsync(app.Lifetime.ApplicationStopping);
    }
}
