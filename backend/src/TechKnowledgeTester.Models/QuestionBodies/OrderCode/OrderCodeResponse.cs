namespace TechKnowledgeTester.Models.QuestionBodies.OrderCode;

/// <summary>The learner's response to an "Order the code" question.</summary>
public sealed record OrderCodeResponse
{
    /// <summary>Item ids, in the order the learner chose.</summary>
    public required IReadOnlyList<string> Order { get; init; }
}
