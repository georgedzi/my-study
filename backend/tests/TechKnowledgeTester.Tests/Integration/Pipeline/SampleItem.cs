using System.ComponentModel.DataAnnotations;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

public sealed record SampleItem([property: Range(1, 100)] int ItemCount);
