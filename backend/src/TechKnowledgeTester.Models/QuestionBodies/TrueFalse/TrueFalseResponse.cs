namespace TechKnowledgeTester.Models.QuestionBodies.TrueFalse;

/// <summary>The learner's response to a "True / False" question.</summary>
public sealed record TrueFalseResponse
{
    public required bool Value { get; init; }
}
