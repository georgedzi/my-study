using System.Diagnostics;
using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TechKnowledgeTester.Data;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>
/// A LocalDB database for one test class, created by the migrations and dropped afterwards (research R10).
/// </summary>
public sealed class TestDatabase : IAsyncLifetime
{
    private const string Server = @"(localdb)\MSSQLLocalDB";
    private const string NamePrefix = "TechKnowledgeTester_Test_";

    // Shared by all test classes, so the clean-up runs once per test run.
    private static readonly Lazy<Task> _leftoversDropped = new(DropLeftoversAsync);

    // The process id shows whether the run that made a database is still going.
    private readonly string _name = $"{NamePrefix}{Environment.ProcessId}_{Guid.NewGuid():N}";

    public string ConnectionString => ConnectionStringFor(_name);

    /// <summary>Returns the connection string of a new database name, without creating the database.</summary>
    public static string NewConnectionString() =>
        ConnectionStringFor($"{NamePrefix}{Environment.ProcessId}_{Guid.NewGuid():N}");

    public static AppDbContext CreateContext(string connectionString) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseAppDatabase(connectionString).Options);

    /// <summary>Waits until test databases left behind by an aborted run are gone.</summary>
    public static Task DropLeftoversOnceAsync() => _leftoversDropped.Value;

    public AppDbContext CreateContext() => CreateContext(ConnectionString);

    public async ValueTask InitializeAsync()
    {
        await DropLeftoversOnceAsync();
        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    /// <summary>Empties every table. Rows that a topic's own delete does not cascade to go first.</summary>
    public async Task ResetAsync(CancellationToken cancellationToken)
    {
        await using var context = CreateContext();
        await context.DraftQuestions.ExecuteDeleteAsync(cancellationToken);
        await context.ClaudeRequests.ExecuteDeleteAsync(cancellationToken);
        await context.Tests.ExecuteDeleteAsync(cancellationToken);
        await context.Topics.ExecuteDeleteAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await using var context = CreateContext();
        await context.Database.EnsureDeletedAsync();
    }

    private static string ConnectionStringFor(string database) =>
        new SqlConnectionStringBuilder { DataSource = Server, InitialCatalog = database, IntegratedSecurity = true }.ConnectionString;

    private static async Task DropLeftoversAsync()
    {
        foreach (var name in await FindTestDatabasesAsync())
        {
            if (!IsRunning(name))
            {
                await using var context = CreateContext(ConnectionStringFor(name));
                await context.Database.EnsureDeletedAsync();
            }
        }
    }

    private static async Task<List<string>> FindTestDatabasesAsync()
    {
        await using var connection = new SqlConnection(ConnectionStringFor("master"));
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT name FROM sys.databases WHERE LEFT(name, LEN(@prefix)) = @prefix", connection);
        command.Parameters.AddWithValue("@prefix", NamePrefix);
        await using var reader = await command.ExecuteReaderAsync();
        var names = new List<string>();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private static bool IsRunning(string databaseName)
    {
        var processId = databaseName[NamePrefix.Length..].Split('_')[0];
        return int.TryParse(processId, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            && Process.GetProcesses().Any(process => process.Id == id);
    }
}
