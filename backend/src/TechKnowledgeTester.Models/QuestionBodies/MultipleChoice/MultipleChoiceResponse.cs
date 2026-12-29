namespace TechKnowledgeTester.Models.QuestionBodies.MultipleChoice;

/// <summary>The learner's response to a "Multiple choice" question.</summary>
public sealed record MultipleChoiceResponse
{
    public required string OptionId { get; init; }
}
