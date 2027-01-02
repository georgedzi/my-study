namespace TechKnowledgeTester.Api.ErrorHandling;

/// <summary>Names of the fields that the app adds to the standard problem format.</summary>
internal static class ProblemFields
{
    public const string Code = "code";
    public const string TraceId = "traceId";
    public const string Errors = "errors";
}
