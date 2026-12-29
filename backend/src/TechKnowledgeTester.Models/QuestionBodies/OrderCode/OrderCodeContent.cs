using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.QuestionBodies.OrderCode;

/// <summary>What the learner sees in an "Order the code" question.</summary>
public sealed record OrderCodeContent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Language { get; init; }

    public required IReadOnlyList<QuestionItem> Items { get; init; }
}
