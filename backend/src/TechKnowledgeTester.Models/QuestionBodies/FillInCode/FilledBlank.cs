namespace TechKnowledgeTester.Models.QuestionBodies.FillInCode;

/// <summary>What the learner typed in one numbered blank.</summary>
public sealed record FilledBlank
{
    public required int Number { get; init; }

    public required string Text { get; init; }
}
