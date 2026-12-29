namespace TechKnowledgeTester.Models.QuestionBodies.TrueFalse;

/// <summary>The correct answer to a "True / False" question, withheld until the attempt is submitted.</summary>
public sealed record TrueFalseAnswer
{
    public required bool Value { get; init; }
}
