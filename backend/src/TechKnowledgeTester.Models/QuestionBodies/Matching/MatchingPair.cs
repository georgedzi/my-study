namespace TechKnowledgeTester.Models.QuestionBodies.Matching;

/// <summary>One left item joined to one right item.</summary>
public sealed record MatchingPair
{
    public required string LeftId { get; init; }

    public required string RightId { get; init; }
}
