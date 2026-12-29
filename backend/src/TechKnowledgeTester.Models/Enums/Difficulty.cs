using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>How hard a question is.</summary>
public enum Difficulty
{
    [JsonStringEnumMemberName("easy")]
    Easy,

    [JsonStringEnumMemberName("medium")]
    Medium,

    [JsonStringEnumMemberName("hard")]
    Hard,
}
