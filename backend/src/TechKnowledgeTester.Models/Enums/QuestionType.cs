using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>The ten question types. Their shapes are in contracts/question-types/.</summary>
public enum QuestionType
{
    [JsonStringEnumMemberName("multiple-choice")]
    MultipleChoice,

    [JsonStringEnumMemberName("fill-in-code")]
    FillInCode,

    [JsonStringEnumMemberName("multiple-select")]
    MultipleSelect,

    [JsonStringEnumMemberName("true-false")]
    TrueFalse,

    [JsonStringEnumMemberName("predict-output")]
    PredictOutput,

    [JsonStringEnumMemberName("spot-the-bug")]
    SpotTheBug,

    [JsonStringEnumMemberName("order-code")]
    OrderCode,

    [JsonStringEnumMemberName("matching")]
    Matching,

    [JsonStringEnumMemberName("short-answer")]
    ShortAnswer,

    [JsonStringEnumMemberName("fix-code")]
    FixCode,
}
