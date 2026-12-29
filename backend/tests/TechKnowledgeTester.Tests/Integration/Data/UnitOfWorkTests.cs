using Microsoft.EntityFrameworkCore;
using TechKnowledgeTester.Data;
using TechKnowledgeTester.Models.Entities;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Data;

/// <summary>One operation is one transaction, and a status cannot change unseen (Principle X, research R17).</summary>
public sealed class UnitOfWorkTests(TestDatabase database) : DatabaseTest(database)
{
    private static readonly TimeSpan _blockedTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task ASuccessfulOperationSavesAllItsChanges()
    {
        await SaveAsync(SampleData.Topic("Old"));

        await RunAsync(async (context, token) =>
        {
            await context.Topics.ExecuteDeleteAsync(token);
            context.Add(SampleData.Topic("New"));
        });

        Assert.Equal(["New"], await TopicNamesAsync());
    }

    [Fact]
    public async Task AnExceptionUndoesEverything()
    {
        await SaveAsync(SampleData.Topic("Old"));

        await Assert.ThrowsAsync<InvalidTimeZoneException>(() => RunAsync(async (context, token) =>
        {
            await context.Topics.ExecuteDeleteAsync(token);
            context.Add(SampleData.Topic("New"));
            throw new InvalidTimeZoneException();
        }));

        Assert.Equal(["Old"], await TopicNamesAsync());
    }

    [Fact]
    public async Task AFailedResultUndoesEverythingAndIsReturned()
    {
        await SaveAsync(SampleData.Topic("Old"));
        await using var context = CreateContext();

        var result = await new UnitOfWork(context).RunAsync(
            async token =>
            {
                await context.Topics.ExecuteDeleteAsync(token);
                context.Add(SampleData.Topic("New"));
                return "failed";
            },
            outcome => outcome != "failed",
            Cancellation);

        Assert.Equal("failed", result);
        Assert.Equal(["Old"], await TopicNamesAsync());
    }

    [Fact]
    public async Task ChangesLeftByAFailedOperationAreNotSavedByTheNext()
    {
        await using var context = CreateContext();
        var unitOfWork = new UnitOfWork(context);
        await Assert.ThrowsAsync<InvalidTimeZoneException>(() => unitOfWork.RunAsync(
            _ =>
            {
                context.Add(SampleData.Topic("Failed"));
                throw new InvalidTimeZoneException();
            },
            Cancellation));

        await unitOfWork.RunAsync(
            _ =>
            {
                context.Add(SampleData.Topic("Saved"));
                return Task.CompletedTask;
            },
            Cancellation);

        Assert.Equal(["Saved"], await TopicNamesAsync());
    }

    [Fact]
    public async Task ASecondWriterWaitsAndThenSeesTheNewStatus()
    {
        var attemptId = await SaveAttemptAsync();
        var firstHasRead = new TaskCompletionSource();
        var letFirstFinish = new TaskCompletionSource();

        var first = RunAsync(async (context, token) =>
        {
            var attempt = await context.FindForUpdateAsync<Attempt>(attemptId, token);
            firstHasRead.SetResult();
            await letFirstFinish.Task.WaitAsync(token);
            attempt!.Status = AttemptStatus.Submitted;
        });
        await firstHasRead.Task.WaitAsync(_blockedTimeout, Cancellation);

        AttemptStatus? seenBySecond = null;
        var second = RunAsync(async (context, token) =>
            seenBySecond = (await context.FindForUpdateAsync<Attempt>(attemptId, token))!.Status);
        await WaitUntilAWriterIsBlockedAsync();
        Assert.False(second.IsCompleted);

        letFirstFinish.SetResult();
        await Task.WhenAll(first, second);

        Assert.Equal(AttemptStatus.Submitted, seenBySecond);
    }

    [Fact]
    public async Task ReadingForUpdateReturnsNullWhenThereIsNoRow()
    {
        await RunAsync(async (context, token) => Assert.Null(await context.FindForUpdateAsync<Attempt>(1, token)));
    }

    [Fact]
    public async Task ReadingForUpdateNeedsATransaction()
    {
        await using var context = CreateContext();

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.FindForUpdateAsync<Attempt>(1, Cancellation));
    }

    [Fact]
    public async Task DatesComeBackAsUtcAndSortCorrectly()
    {
        var early = SampleData.Topic("Early");
        var late = SampleData.Topic("Late");
        late.CreatedAt = early.CreatedAt.AddTicks(1);
        await SaveAsync(late, early);
        await using var context = CreateContext();

        var topics = await context.Topics.AsNoTracking().OrderBy(topic => topic.CreatedAt).ToListAsync(Cancellation);

        Assert.Equal(["Early", "Late"], topics.Select(topic => topic.Name));
        Assert.Equal([early.CreatedAt, late.CreatedAt], topics.Select(topic => topic.CreatedAt));
        Assert.All(topics, topic => Assert.Equal(DateTimeKind.Utc, topic.CreatedAt.Kind));
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public async Task DatesThatAreNotUtcAreRefused(DateTimeKind kind)
    {
        var topic = SampleData.Topic();
        topic.CreatedAt = DateTime.SpecifyKind(topic.CreatedAt, kind);

        var exception = await Record.ExceptionAsync(() => SaveAsync(topic));

        Assert.IsType<ArgumentException>(exception?.GetBaseException());
    }

    private async Task RunAsync(Func<AppDbContext, CancellationToken, Task> operation)
    {
        await using var context = CreateContext();
        await new UnitOfWork(context).RunAsync(token => operation(context, token), Cancellation);
    }

    private async Task<List<string>> TopicNamesAsync()
    {
        await using var context = CreateContext();
        return await context.Topics.Select(topic => topic.Name).ToListAsync(Cancellation);
    }

    private async Task<int> SaveAttemptAsync()
    {
        var topic = SampleData.Topic();
        await SaveAsync(topic);
        var test = SampleData.Test(topic.Id);
        await SaveAsync(test);
        var attempt = SampleData.Attempt(test.Id);
        await SaveAsync(attempt);
        return attempt.Id;
    }

    /// <summary>Asks SQL Server, so the test does not have to guess how long a wait takes to begin.</summary>
    private async Task WaitUntilAWriterIsBlockedAsync()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(Cancellation);
        timeout.CancelAfter(_blockedTimeout);
        await using var context = CreateContext();
        while (await context.Database
            .SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.dm_exec_requests WHERE blocking_session_id <> 0 AND database_id = DB_ID()")
            .SingleAsync(timeout.Token) == 0)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(20), timeout.Token);
        }
    }
}
