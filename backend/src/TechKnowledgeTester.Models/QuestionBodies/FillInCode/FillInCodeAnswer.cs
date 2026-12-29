namespace TechKnowledgeTester.Models.QuestionBodies.FillInCode;

/// <summary>The correct answer to a "Fill in the code" question, withheld until the attempt is submitted.</summary>
public sealed record FillInCodeAnswer
{
    public required IReadOnlyList<AcceptedBlank> Blanks { get; init; }
}
