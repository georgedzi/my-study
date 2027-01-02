using Microsoft.Extensions.Logging;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>One log entry, with the values of its message and of the scopes around it.</summary>
public sealed record CapturedLogEntry(
    string Category,
    LogLevel Level,
    string Message,
    IReadOnlyDictionary<string, object?> Values,
    IReadOnlyDictionary<string, object?> Scopes,
    Exception? Exception)
{
    public string? TraceId => Scopes.GetValueOrDefault("TraceId")?.ToString();
}
