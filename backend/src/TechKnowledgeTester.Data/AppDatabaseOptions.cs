using Microsoft.EntityFrameworkCore;

namespace TechKnowledgeTester.Data;

/// <summary>The SQL Server settings shared by the app, its tests, and the migration tool.</summary>
public static class AppDatabaseOptions
{
    // SQL Server 2019, the LocalDB minimum in scripts/check-prerequisites.ps1 (research R19).
    private const int CompatibilityLevel = 150;

    public static TBuilder UseAppDatabase<TBuilder>(this TBuilder builder, string connectionString)
        where TBuilder : DbContextOptionsBuilder
    {
        builder.UseSqlServer(connectionString, sqlServer => sqlServer.UseCompatibilityLevel(CompatibilityLevel));
        return builder;
    }
}
