using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>A request waits until it is completed or cancelled.</summary>
public enum ClaudeRequestStatus
{
    [JsonStringEnumMemberName("waiting")]
    Waiting,

    [JsonStringEnumMemberName("completed")]
    Completed,

    [JsonStringEnumMemberName("cancelled")]
    Cancelled,
}
