namespace TechKnowledgeTester.Models.QuestionBodies.OrderCode;

/// <summary>The correct answer to an "Order the code" question, withheld until the attempt is submitted.</summary>
public sealed record OrderCodeAnswer
{
    /// <summary>Every item id, in the correct order.</summary>
    public required IReadOnlyList<string> Order { get; init; }
}
