using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>Who marked an answer.</summary>
public enum GradedBy
{
    [JsonStringEnumMemberName("auto")]
    Auto,

    [JsonStringEnumMemberName("self")]
    Self,

    [JsonStringEnumMemberName("claude")]
    Claude,
}
