using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TechKnowledgeTester.Data;
using TechKnowledgeTester.Data.Migrations;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Data;

/// <summary>
/// The database is backed up before pending migrations run (research R11, Principle X).
/// Services come from AddDataServices, so its registrations are tested too.
/// </summary>
public sealed class StartupMigrationTests : IAsyncLifetime
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"TechKnowledgeTester-{Guid.NewGuid():N}");
    private readonly string _connectionString = TestDatabase.NewConnectionString();
    private readonly ServiceProvider _services;

    public StartupMigrationTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Data:Directory"] = _directory,
                ["ConnectionStrings:App"] = _connectionString,
            })
            .Build();
        _services = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddLogging()
            .AddDataServices()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private string BackupDirectory => Path.Combine(_directory, "backups");

    public async ValueTask InitializeAsync() => await TestDatabase.DropLeftoversOnceAsync();

    public async ValueTask DisposeAsync()
    {
        await _services.DisposeAsync();
        await using var context = TestDatabase.CreateContext(_connectionString);
        await context.Database.EnsureDeletedAsync();
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public async Task ANewDatabaseIsCreatedWithoutABackup()
    {
        await MigrateAsync();

        Assert.Empty(await PendingMigrationsAsync());
        Assert.Empty(Backups());
    }

    [Fact]
    public async Task AnExistingDatabaseIsBackedUpAndThenMigrated()
    {
        await CreateEmptyDatabaseAsync();

        await MigrateAsync();

        Assert.Empty(await PendingMigrationsAsync());
        var backup = Assert.Single(Backups());
        await ExecuteAsync($"RESTORE VERIFYONLY FROM DISK = '{backup}'");
    }

    [Fact]
    public async Task TheBackupExistsEvenWhenTheMigrationFails()
    {
        await CreateEmptyDatabaseAsync();
        await ExecuteAsync("CREATE TABLE [Topics] ([Id] int)");

        await Assert.ThrowsAsync<SqlException>(MigrateAsync);

        Assert.Single(Backups());
    }

    [Fact]
    public async Task NothingIsBackedUpWhenNoMigrationIsPending()
    {
        await MigrateAsync();

        await MigrateAsync();

        Assert.Empty(Backups());
    }

    private async Task MigrateAsync()
    {
        await using var scope = _services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IDatabaseMigrator>().MigrateAsync(Cancellation);
    }

    private async Task<IEnumerable<string>> PendingMigrationsAsync()
    {
        await using var context = TestDatabase.CreateContext(_connectionString);
        return await context.Database.GetPendingMigrationsAsync(Cancellation);
    }

    private string[] Backups() => Directory.Exists(BackupDirectory) ? Directory.GetFiles(BackupDirectory, "*.bak") : [];

    private async Task CreateEmptyDatabaseAsync()
    {
        await using var context = TestDatabase.CreateContext(_connectionString);
        await context.GetService<IRelationalDatabaseCreator>().CreateAsync(Cancellation);
    }

    private async Task ExecuteAsync(string sql)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(Cancellation);
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(Cancellation);
    }
}
