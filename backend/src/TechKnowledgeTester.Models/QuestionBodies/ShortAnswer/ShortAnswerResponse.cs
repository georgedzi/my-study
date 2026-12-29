namespace TechKnowledgeTester.Models.QuestionBodies.ShortAnswer;

/// <summary>The learner's response to a "Short answer" question.</summary>
public sealed record ShortAnswerResponse
{
    public required string Text { get; init; }
}
