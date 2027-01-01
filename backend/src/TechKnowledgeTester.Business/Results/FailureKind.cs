namespace TechKnowledgeTester.Business.Results;

/// <summary>The kinds of expected failure. The API gives each its own status code.</summary>
public enum FailureKind
{
    NotFound,
    Conflict,
    ContentInvalid,
}
