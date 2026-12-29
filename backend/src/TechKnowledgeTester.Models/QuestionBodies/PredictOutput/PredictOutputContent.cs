namespace TechKnowledgeTester.Models.QuestionBodies.PredictOutput;

/// <summary>What the learner sees in a "Predict the output" question.</summary>
public sealed record PredictOutputContent
{
    public required string Language { get; init; }

    public required string Code { get; init; }
}
