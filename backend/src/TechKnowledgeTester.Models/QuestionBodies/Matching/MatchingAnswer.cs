namespace TechKnowledgeTester.Models.QuestionBodies.Matching;

/// <summary>The correct answer to a "Matching" question, withheld until the attempt is submitted.</summary>
public sealed record MatchingAnswer
{
    public required IReadOnlyList<MatchingPair> Pairs { get; init; }
}
