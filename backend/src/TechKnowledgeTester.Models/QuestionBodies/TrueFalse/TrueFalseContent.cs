using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.QuestionBodies.TrueFalse;

/// <summary>What the learner sees in a "True / False" question.</summary>
public sealed record TrueFalseContent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CodeBlock? Code { get; init; }
}
