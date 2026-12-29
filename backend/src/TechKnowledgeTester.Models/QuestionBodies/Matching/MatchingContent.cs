namespace TechKnowledgeTester.Models.QuestionBodies.Matching;

/// <summary>What the learner sees in a "Matching" question.</summary>
public sealed record MatchingContent
{
    public required IReadOnlyList<QuestionItem> Left { get; init; }

    /// <summary>May hold extra items that match nothing.</summary>
    public required IReadOnlyList<QuestionItem> Right { get; init; }
}
