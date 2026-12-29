using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>Where questions came from.</summary>
public enum SourceKind
{
    [JsonStringEnumMemberName("text")]
    Text,

    [JsonStringEnumMemberName("file")]
    File,

    [JsonStringEnumMemberName("url")]
    Url,

    [JsonStringEnumMemberName("image")]
    Image,

    [JsonStringEnumMemberName("ai")]
    Ai,

    [JsonStringEnumMemberName("manual")]
    Manual,

    [JsonStringEnumMemberName("starter")]
    Starter,
}
