namespace TechKnowledgeTester.Models.QuestionBodies.PredictOutput;

/// <summary>The learner's response to a "Predict the output" question.</summary>
public sealed record PredictOutputResponse
{
    public required string Output { get; init; }
}
