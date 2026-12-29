using TechKnowledgeTester.Data;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>
/// Base for tests that use a real database. Each test class has its own, and each test starts with empty tables.
/// </summary>
public abstract class DatabaseTest(TestDatabase database) : IClassFixture<TestDatabase>, IAsyncLifetime
{
    protected static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    protected TestDatabase Database { get; } = database;

    public async ValueTask InitializeAsync() => await Database.ResetAsync(Cancellation);

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }

    protected AppDbContext CreateContext() => Database.CreateContext();

    /// <summary>Saves entities in their own context, so later reads come from the database.</summary>
    protected async Task SaveAsync(params object[] entities)
    {
        await using var context = CreateContext();
        context.AddRange(entities);
        await context.SaveChangesAsync(Cancellation);
    }
}
