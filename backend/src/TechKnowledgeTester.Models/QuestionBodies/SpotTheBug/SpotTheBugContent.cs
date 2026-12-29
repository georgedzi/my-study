namespace TechKnowledgeTester.Models.QuestionBodies.SpotTheBug;

/// <summary>What the learner sees in a "Spot the bug" question.</summary>
public sealed record SpotTheBugContent
{
    public required string Language { get; init; }

    public required string Code { get; init; }
}
