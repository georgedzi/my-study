namespace TechKnowledgeTester.Models.QuestionBodies.FillInCode;

/// <summary>The learner's response to a "Fill in the code" question.</summary>
public sealed record FillInCodeResponse
{
    public required IReadOnlyList<FilledBlank> Blanks { get; init; }
}
