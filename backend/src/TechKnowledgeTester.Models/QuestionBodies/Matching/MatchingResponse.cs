namespace TechKnowledgeTester.Models.QuestionBodies.Matching;

/// <summary>The learner's response to a "Matching" question.</summary>
public sealed record MatchingResponse
{
    public required IReadOnlyList<MatchingPair> Pairs { get; init; }
}
