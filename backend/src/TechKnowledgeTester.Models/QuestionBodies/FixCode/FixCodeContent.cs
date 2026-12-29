namespace TechKnowledgeTester.Models.QuestionBodies.FixCode;

/// <summary>What the learner sees in a "Fix the code" question.</summary>
public sealed record FixCodeContent
{
    public required string Language { get; init; }

    public required string Code { get; init; }
}
