using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>An import is under review until it is completed or discarded.</summary>
public enum ImportStatus
{
    [JsonStringEnumMemberName("in-review")]
    InReview,

    [JsonStringEnumMemberName("completed")]
    Completed,

    [JsonStringEnumMemberName("discarded")]
    Discarded,
}
