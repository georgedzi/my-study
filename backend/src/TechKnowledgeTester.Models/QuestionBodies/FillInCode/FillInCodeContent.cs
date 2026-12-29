namespace TechKnowledgeTester.Models.QuestionBodies.FillInCode;

/// <summary>What the learner sees in a "Fill in the code" question.</summary>
public sealed record FillInCodeContent
{
    public required string Language { get; init; }

    /// <summary>Code in which each blank is written once, as ___1___, ___2___, and so on.</summary>
    public required string Template { get; init; }
}
