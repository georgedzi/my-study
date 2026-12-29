using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.QuestionBodies.ShortAnswer;

/// <summary>What the learner sees in a "Short answer" question.</summary>
public sealed record ShortAnswerContent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CodeBlock? Code { get; init; }
}
