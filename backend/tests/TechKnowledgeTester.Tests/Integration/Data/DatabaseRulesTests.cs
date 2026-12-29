using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TechKnowledgeTester.Data;
using TechKnowledgeTester.Data.Repositories;
using TechKnowledgeTester.Models.Entities;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Data;

/// <summary>
/// Every row of both tables in data-model.md "Rules enforced by the database".
/// </summary>
public sealed class DatabaseRulesTests(TestDatabase database) : DatabaseTest(database)
{
    private const int UniqueIndexViolation = 2601;
    private const int ConstraintViolation = 547;
    private const int TextTooLong = 2628;

    [Fact]
    public async Task TopicNamesAreUniqueInAnyLetterCase()
    {
        await SaveAsync(SampleData.Topic("Java"));

        await AssertRefusedAsync(UniqueIndexViolation, SampleData.Topic("java"));
    }

    [Fact]
    public async Task ATestHasOneInProgressAttempt()
    {
        var saved = await SaveTopicAsync();
        await SaveAsync(
            SampleData.Attempt(saved.Test.Id, AttemptStatus.Submitted),
            SampleData.Attempt(saved.Test.Id, AttemptStatus.Submitted),
            SampleData.Attempt(saved.Test.Id, AttemptStatus.Abandoned));

        // SaveTopicAsync has already added one attempt in progress.
        await AssertRefusedAsync(UniqueIndexViolation, SampleData.Attempt(saved.Test.Id));
    }

    [Fact]
    public async Task PositionsAreUniqueWithinATestOnly()
    {
        var saved = await SaveTopicAsync();
        var otherTest = SampleData.Test(saved.Topic.Id);
        otherTest.Questions.Add(SampleData.TestQuestion(1));
        await SaveAsync(otherTest);

        var duplicate = SampleData.TestQuestion(1);
        duplicate.TestId = saved.Test.Id;
        await AssertRefusedAsync(UniqueIndexViolation, duplicate);
    }

    [Fact]
    public async Task AQuestionHasOneAnswerPerAttempt()
    {
        var saved = await SaveTopicAsync();

        await AssertRefusedAsync(
            UniqueIndexViolation,
            new AttemptAnswer { AttemptId = saved.Attempt.Id, TestQuestionId = saved.Test.Questions[0].Id });
    }

    [Fact]
    public async Task ADraftBelongsToAnImportOrARequest()
    {
        var saved = await SaveTopicAsync();
        var fromRequest = SampleData.Draft();
        fromRequest.RequestId = saved.GenerateRequest.Id;
        await SaveAsync(fromRequest);

        await AssertRefusedAsync(ConstraintViolation, SampleData.Draft());
    }

    [Fact]
    public async Task TextLongerThanItsLimitIsRefused()
    {
        await AssertRefusedAsync(TextTooLong, SampleData.Topic(new string('a', 101)));
    }

    [Fact]
    public async Task ADraftKeepsAPromptThatIsTooLongForTheBank()
    {
        var saved = await SaveTopicAsync();
        var draft = SampleData.Draft();
        draft.ImportId = saved.Import.Id;
        draft.Prompt = new string('a', 4001);

        await SaveAsync(draft);

        await using var context = CreateContext();
        Assert.Equal(draft.Prompt, (await context.DraftQuestions.SingleAsync(item => item.Id == draft.Id, Cancellation)).Prompt);
    }

    [Fact]
    public async Task EnumerationsAreStoredAsTheirTextValues()
    {
        var saved = await SaveTopicAsync();
        await using var context = CreateContext();

        var attemptStatus = await context.Database.SqlQuery<string>($"SELECT [Status] AS [Value] FROM [Attempts]").SingleAsync(Cancellation);
        var difficulties = await context.Database.SqlQuery<string?>($"SELECT [Difficulty] AS [Value] FROM [Questions]").ToListAsync(Cancellation);
        var question = await context.Questions.AsNoTracking().SingleAsync(item => item.Id == saved.Question.Id, Cancellation);

        Assert.Equal("in-progress", attemptStatus);
        Assert.Equal(["hard"], difficulties);
        Assert.Equal(Difficulty.Hard, question.Difficulty);
    }

    [Fact]
    public async Task DeletingATopicDeletesEverythingBelowItAndNothingElse()
    {
        var deleted = await SaveTopicAsync();
        var kept = await SaveTopicAsync("Angular");

        await InUnitOfWorkAsync(async (context, token) =>
            Assert.True(await new TopicRepository(context).DeleteAsync(deleted.Topic.Id, token)));

        await using var context = CreateContext();
        Assert.Equal(kept.Topic.Id, (await context.Topics.SingleAsync(Cancellation)).Id);
        Assert.Equal(kept.Source.Id, (await context.Sources.SingleAsync(Cancellation)).Id);
        Assert.Equal(kept.Question.Id, (await context.Questions.SingleAsync(Cancellation)).Id);
        Assert.Equal(kept.Import.Id, (await context.Imports.SingleAsync(Cancellation)).Id);
        Assert.Equal(kept.Draft.Id, (await context.DraftQuestions.SingleAsync(Cancellation)).Id);
        Assert.Equal(kept.Test.Id, (await context.Tests.SingleAsync(Cancellation)).Id);
        Assert.Equal(kept.Test.Id, (await context.TestQuestions.SingleAsync(Cancellation)).TestId);
        Assert.Equal(kept.Attempt.Id, (await context.Attempts.SingleAsync(Cancellation)).Id);
        Assert.Equal(kept.Attempt.Id, (await context.AttemptAnswers.SingleAsync(Cancellation)).AttemptId);
        Assert.All(await context.ClaudeRequests.ToListAsync(Cancellation), request => Assert.Equal(kept.Topic.Id, request.TopicId));
    }

    [Fact]
    public async Task DeletingAQuestionClearsLinksToIt()
    {
        var saved = await SaveTopicAsync();
        await using var context = CreateContext();

        await context.Questions.Where(question => question.Id == saved.Question.Id).ExecuteDeleteAsync(Cancellation);

        Assert.Null((await context.TestQuestions.SingleAsync(Cancellation)).QuestionId);
        Assert.Null((await context.DraftQuestions.SingleAsync(Cancellation)).DuplicateOfId);
    }

    [Fact]
    public async Task DeletingATestDeletesItsQuestionsAndAttemptsAndClearsTheRequest()
    {
        var saved = await SaveTopicAsync();

        await InUnitOfWorkAsync(async (context, token) =>
            Assert.True(await new TestRepository(context).DeleteAsync(saved.Test.Id, token)));

        await using var context = CreateContext();
        Assert.Empty(await context.TestQuestions.ToListAsync(Cancellation));
        Assert.Empty(await context.Attempts.ToListAsync(Cancellation));
        Assert.Empty(await context.AttemptAnswers.ToListAsync(Cancellation));
        Assert.Single(await context.Questions.ToListAsync(Cancellation));

        // The grade-answers request went with its attempt; the generate-test request stays.
        var request = await context.ClaudeRequests.SingleAsync(Cancellation);
        Assert.Equal(saved.GenerateRequest.Id, request.Id);
        Assert.Null(request.TestId);
    }

    [Fact]
    public async Task DeletingAnAttemptDeletesItsAnswersAndGradingRequests()
    {
        var saved = await SaveTopicAsync();
        await using var context = CreateContext();

        await context.Attempts.Where(attempt => attempt.Id == saved.Attempt.Id).ExecuteDeleteAsync(Cancellation);

        Assert.Empty(await context.AttemptAnswers.ToListAsync(Cancellation));
        Assert.Equal(saved.GenerateRequest.Id, (await context.ClaudeRequests.SingleAsync(Cancellation)).Id);
        Assert.Single(await context.Tests.ToListAsync(Cancellation));
    }

    [Fact]
    public async Task DeletingSomethingThatDoesNotExistReportsIt()
    {
        await InUnitOfWorkAsync(async (context, token) =>
        {
            Assert.False(await new TopicRepository(context).DeleteAsync(1, token));
            Assert.False(await new TestRepository(context).DeleteAsync(1, token));
        });
    }

    [Fact]
    public async Task DeletesThatTakeSeveralStepsNeedATransaction()
    {
        await using var context = CreateContext();

        await Assert.ThrowsAsync<InvalidOperationException>(() => new TopicRepository(context).DeleteAsync(1, Cancellation));
        await Assert.ThrowsAsync<InvalidOperationException>(() => new TestRepository(context).DeleteAsync(1, Cancellation));
    }

    private async Task AssertRefusedAsync(int errorNumber, object entity)
    {
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(entity));
        Assert.Equal(errorNumber, Assert.IsType<SqlException>(exception.InnerException).Number);
    }

    private async Task InUnitOfWorkAsync(Func<AppDbContext, CancellationToken, Task> operation)
    {
        await using var context = CreateContext();
        await new UnitOfWork(context).RunAsync(token => operation(context, token), Cancellation);
    }

    /// <summary>Saves a topic with at least one row in every table and every optional link set.</summary>
    private async Task<SavedTopic> SaveTopicAsync(string name = "Java")
    {
        await using var context = CreateContext();
        var topic = SampleData.Topic(name);
        var source = SampleData.Source();
        var question = SampleData.Question(source);
        question.Difficulty = Difficulty.Hard;
        topic.Sources.Add(source);
        topic.Questions.Add(question);
        context.Add(topic);
        await context.SaveChangesAsync(Cancellation);

        var import = SampleData.Import(topic.Id);
        context.Add(import);
        await context.SaveChangesAsync(Cancellation);
        source.ImportId = import.Id;

        var draft = SampleData.Draft();
        draft.SourceId = source.Id;
        draft.DuplicateOfId = question.Id;
        import.Drafts.Add(draft);

        var test = SampleData.Test(topic.Id);
        test.Questions.Add(SampleData.TestQuestion(1, question.Id));
        context.Add(test);
        await context.SaveChangesAsync(Cancellation);

        var attempt = SampleData.Attempt(test.Id);
        attempt.Answers.Add(new AttemptAnswer { TestQuestionId = test.Questions[0].Id });
        context.Add(attempt);
        await context.SaveChangesAsync(Cancellation);

        var generate = SampleData.Request(topic.Id, ClaudeRequestKind.GenerateTest);
        generate.TestId = test.Id;
        var grade = SampleData.Request(topic.Id, ClaudeRequestKind.GradeAnswers);
        grade.AttemptId = attempt.Id;
        context.AddRange(generate, grade);
        await context.SaveChangesAsync(Cancellation);

        return new SavedTopic(topic, source, question, import, draft, test, attempt, generate);
    }

    private sealed record SavedTopic(
        Topic Topic,
        Source Source,
        Question Question,
        Import Import,
        DraftQuestion Draft,
        Test Test,
        Attempt Attempt,
        ClaudeRequest GenerateRequest);
}
