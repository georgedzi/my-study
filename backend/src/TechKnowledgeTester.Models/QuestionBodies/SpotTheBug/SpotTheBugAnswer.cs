namespace TechKnowledgeTester.Models.QuestionBodies.SpotTheBug;

/// <summary>The correct answer to a "Spot the bug" question, withheld until the attempt is submitted.</summary>
public sealed record SpotTheBugAnswer
{
    /// <summary>Line numbers, counted from 1.</summary>
    public required IReadOnlyList<int> Lines { get; init; }
}
