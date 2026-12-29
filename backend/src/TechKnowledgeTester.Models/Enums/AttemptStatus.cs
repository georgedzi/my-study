using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>An attempt starts in progress and ends either submitted or abandoned.</summary>
public enum AttemptStatus
{
    [JsonStringEnumMemberName("in-progress")]
    InProgress,

    [JsonStringEnumMemberName("submitted")]
    Submitted,

    [JsonStringEnumMemberName("abandoned")]
    Abandoned,
}
