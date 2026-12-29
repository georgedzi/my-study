using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.QuestionBodies.ShortAnswer;

/// <summary>The correct answer to a "Short answer" question, withheld until the attempt is submitted.</summary>
public sealed record ShortAnswerAnswer
{
    public required string ModelAnswer { get; init; }

    /// <summary>What a correct answer must mention.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? KeyPoints { get; init; }
}
