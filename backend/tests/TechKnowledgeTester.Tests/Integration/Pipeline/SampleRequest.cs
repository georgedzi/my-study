using System.ComponentModel.DataAnnotations;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>A request type with rules, for endpoints that exist only in tests.</summary>
public sealed record SampleRequest([property: Required, StringLength(5)] string? Name, IReadOnlyList<SampleItem>? Items);
