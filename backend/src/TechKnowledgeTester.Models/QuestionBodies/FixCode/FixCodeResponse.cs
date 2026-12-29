namespace TechKnowledgeTester.Models.QuestionBodies.FixCode;

/// <summary>The learner's response to a "Fix the code" question.</summary>
public sealed record FixCodeResponse
{
    public required string Code { get; init; }
}
