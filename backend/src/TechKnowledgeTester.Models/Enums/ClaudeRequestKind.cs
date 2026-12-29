using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>What Claude is asked to do.</summary>
public enum ClaudeRequestKind
{
    [JsonStringEnumMemberName("generate-test")]
    GenerateTest,

    [JsonStringEnumMemberName("propose-questions")]
    ProposeQuestions,

    [JsonStringEnumMemberName("read-screenshots")]
    ReadScreenshots,

    [JsonStringEnumMemberName("grade-answers")]
    GradeAnswers,
}
