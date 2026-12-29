using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>Bank when every question came from the bank; Ai when any was generated for the test.</summary>
public enum TestOrigin
{
    [JsonStringEnumMemberName("bank")]
    Bank,

    [JsonStringEnumMemberName("ai")]
    Ai,
}
