using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TechKnowledgeTester.Data;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Migrations;

/// <summary>
/// Migrations work on an empty database and on one with existing data (Principle VI, research R17).
/// </summary>
public sealed class MigrationTests : IAsyncLifetime
{
    /// <summary>One entry for each migration after the first. Add one whenever a migration is added.</summary>
    private static readonly MigrationScenario[] _scenarios = [];

    private readonly AppDbContext _context = TestDatabase.CreateContext(TestDatabase.NewConnectionString());

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public static TheoryData<string> LaterMigrations => new(_scenarios.Select(scenario => scenario.Migration));

    public async ValueTask InitializeAsync() => await TestDatabase.DropLeftoversOnceAsync();

    public async ValueTask DisposeAsync()
    {
        await _context.Database.EnsureDeletedAsync();
        await _context.DisposeAsync();
    }

    [Fact]
    public async Task AllMigrationsApplyToAnEmptyDatabase()
    {
        await _context.Database.MigrateAsync(Cancellation);

        Assert.NotEmpty(await _context.Database.GetAppliedMigrationsAsync(Cancellation));
        Assert.Empty(await _context.Database.GetPendingMigrationsAsync(Cancellation));
        Assert.Empty(await _context.Topics.ToListAsync(Cancellation));
    }

    [Fact]
    public void MigrationsMatchTheEntityConfigurations()
    {
        Assert.False(_context.Database.HasPendingModelChanges(), "Add a migration: the entities or their configurations have changed.");
    }

    [Fact]
    public void EveryMigrationAfterTheFirstIsTestedWithExistingData()
    {
        Assert.Equal(_context.Database.GetMigrations().Skip(1), _scenarios.Select(scenario => scenario.Migration));
    }

    [Theory(SkipTestWithoutData = true)]
    [MemberData(nameof(LaterMigrations))]
    public async Task ExistingDataSurvivesTheMigration(string migration)
    {
        var scenario = _scenarios.Single(item => item.Migration == migration);
        var previous = _context.Database.GetMigrations().TakeWhile(name => name != migration).Last();
        var migrator = _context.GetService<IMigrator>();
        await migrator.MigrateAsync(previous, Cancellation);
        await using var connection = new SqlConnection(_context.Database.GetConnectionString());
        await connection.OpenAsync(Cancellation);
        await using var fill = new SqlCommand(scenario.FillSql, connection);
        await fill.ExecuteNonQueryAsync(Cancellation);

        await migrator.MigrateAsync(migration, Cancellation);

        await scenario.CheckAsync(connection, Cancellation);
    }
}
