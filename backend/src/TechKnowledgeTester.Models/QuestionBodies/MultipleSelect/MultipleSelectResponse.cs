namespace TechKnowledgeTester.Models.QuestionBodies.MultipleSelect;

/// <summary>The learner's response to a "Multiple select" question.</summary>
public sealed record MultipleSelectResponse
{
    public required IReadOnlyList<string> OptionIds { get; init; }
}
