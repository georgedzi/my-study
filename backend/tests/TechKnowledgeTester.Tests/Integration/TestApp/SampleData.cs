using TechKnowledgeTester.Models.Entities;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>Valid entities for tests that care about only one or two of their fields.</summary>
internal static class SampleData
{
    public static readonly DateTime Now = new(2026, 12, 29, 10, 30, 0, DateTimeKind.Utc);

    private const string Body = """{"content":{},"answer":{"value":true}}""";

    public static Topic Topic(string name = "Java") =>
        new() { Name = name, NameKey = name.ToUpperInvariant(), CreatedAt = Now };

    public static Source Source(int topicId = 0) =>
        new() { TopicId = topicId, Kind = SourceKind.Manual, Status = SourceStatus.Ready, CreatedAt = Now };

    public static Question Question(Source source, int topicId = 0) => new()
    {
        TopicId = topicId,
        Source = source,
        Type = QuestionType.TrueFalse,
        Prompt = "Is this true?",
        Body = Body,
        AiGenerated = false,
        Fingerprint = "fingerprint",
        CreatedAt = Now,
        UpdatedAt = Now,
    };

    public static Test Test(int topicId) =>
        new() { TopicId = topicId, Name = "Java test", Origin = TestOrigin.Bank, CreatedAt = Now };

    public static TestQuestion TestQuestion(int position, int? questionId = null) => new()
    {
        Position = position,
        QuestionId = questionId,
        Type = QuestionType.TrueFalse,
        Prompt = "Is this true?",
        Body = Body,
    };

    public static Attempt Attempt(int testId, AttemptStatus status = AttemptStatus.InProgress) => new()
    {
        TestId = testId,
        Status = status,
        PresentationJson = "{}",
        CurrentPosition = 1,
        StartedAt = Now,
    };

    public static Import Import(int topicId) => new() { TopicId = topicId, Status = ImportStatus.InReview, CreatedAt = Now };

    public static DraftQuestion Draft() => new()
    {
        Type = QuestionType.TrueFalse,
        Prompt = "Is this true?",
        Body = Body,
        AiGenerated = false,
        ProblemsJson = "[]",
    };

    public static ClaudeRequest Request(int topicId, ClaudeRequestKind kind) => new()
    {
        TopicId = topicId,
        Kind = kind,
        Status = ClaudeRequestStatus.Waiting,
        DetailsJson = "{}",
        CreatedAt = Now,
    };
}
