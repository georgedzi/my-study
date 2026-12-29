using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.QuestionBodies.MultipleChoice;

/// <summary>What the learner sees in a "Multiple choice" question.</summary>
public sealed record MultipleChoiceContent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CodeBlock? Code { get; init; }

    public required IReadOnlyList<QuestionItem> Options { get; init; }
}
