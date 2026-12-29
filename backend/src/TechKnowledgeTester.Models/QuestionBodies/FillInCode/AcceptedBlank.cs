namespace TechKnowledgeTester.Models.QuestionBodies.FillInCode;

/// <summary>The texts accepted for one numbered blank.</summary>
public sealed record AcceptedBlank
{
    public required int Number { get; init; }

    public required IReadOnlyList<string> Accepted { get; init; }
}
