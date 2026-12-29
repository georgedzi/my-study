namespace TechKnowledgeTester.Models.QuestionBodies.MultipleChoice;

/// <summary>The correct answer to a "Multiple choice" question, withheld until the attempt is submitted.</summary>
public sealed record MultipleChoiceAnswer
{
    public required string OptionId { get; init; }
}
