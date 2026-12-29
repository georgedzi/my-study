using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.QuestionBodies.FixCode;

/// <summary>The correct answer to a "Fix the code" question, withheld until the attempt is submitted.</summary>
public sealed record FixCodeAnswer
{
    public required string ModelAnswer { get; init; }

    /// <summary>What a correct fix must do.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? KeyPoints { get; init; }
}
