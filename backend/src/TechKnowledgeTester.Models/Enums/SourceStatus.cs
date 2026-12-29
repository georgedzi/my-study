using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>Whether a source could be read.</summary>
public enum SourceStatus
{
    [JsonStringEnumMemberName("ready")]
    Ready,

    [JsonStringEnumMemberName("failed")]
    Failed,
}
