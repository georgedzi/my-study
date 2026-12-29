namespace TechKnowledgeTester.Models.QuestionBodies;

/// <summary>Code shown with a question, with the language used for highlighting.</summary>
public sealed record CodeBlock
{
    public required string Language { get; init; }

    public required string Text { get; init; }
}
