namespace TechKnowledgeTester.Models.QuestionBodies.PredictOutput;

/// <summary>The correct answer to a "Predict the output" question, withheld until the attempt is submitted.</summary>
public sealed record PredictOutputAnswer
{
    public required string Output { get; init; }
}
