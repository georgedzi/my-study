using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.QuestionBodies.MultipleSelect;

/// <summary>What the learner sees in a "Multiple select" question.</summary>
public sealed record MultipleSelectContent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CodeBlock? Code { get; init; }

    public required IReadOnlyList<QuestionItem> Options { get; init; }
}
