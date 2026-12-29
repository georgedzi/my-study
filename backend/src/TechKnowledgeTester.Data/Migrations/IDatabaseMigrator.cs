namespace TechKnowledgeTester.Data.Migrations;

public interface IDatabaseMigrator
{
    /// <summary>Brings the database up to date, creating it if needed and backing it up before any change.</summary>
    Task MigrateAsync(CancellationToken cancellationToken);
}
