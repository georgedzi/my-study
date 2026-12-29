namespace TechKnowledgeTester.Models.QuestionBodies.SpotTheBug;

/// <summary>The learner's response to a "Spot the bug" question.</summary>
public sealed record SpotTheBugResponse
{
    /// <summary>Line numbers, counted from 1.</summary>
    public required IReadOnlyList<int> Lines { get; init; }
}
