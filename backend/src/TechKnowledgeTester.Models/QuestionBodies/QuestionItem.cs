namespace TechKnowledgeTester.Models.QuestionBodies;

/// <summary>An option, line, or matching entry that answers refer to by its id.</summary>
public sealed record QuestionItem
{
    public required string Id { get; init; }

    public required string Text { get; init; }
}
