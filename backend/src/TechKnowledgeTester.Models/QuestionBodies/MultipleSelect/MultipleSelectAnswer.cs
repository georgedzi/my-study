namespace TechKnowledgeTester.Models.QuestionBodies.MultipleSelect;

/// <summary>The correct answer to a "Multiple select" question, withheld until the attempt is submitted.</summary>
public sealed record MultipleSelectAnswer
{
    public required IReadOnlyList<string> OptionIds { get; init; }
}
