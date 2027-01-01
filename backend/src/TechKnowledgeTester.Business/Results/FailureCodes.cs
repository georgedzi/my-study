namespace TechKnowledgeTester.Business.Results;

/// <summary>Codes of a <see cref="Failure"/> (api.md "Conventions" and "Conflict codes").</summary>
public static class FailureCodes
{
    public const string NotFound = "not-found";
    public const string ContentInvalid = "content-invalid";

    public const string NameTaken = "name-taken";
    public const string NotEnoughQuestions = "not-enough-questions";
    public const string AttemptInProgress = "attempt-in-progress";
    public const string UnansweredQuestions = "unanswered-questions";
    public const string AttemptClosed = "attempt-closed";
    public const string AttemptNotSubmitted = "attempt-not-submitted";
    public const string ImportClosed = "import-closed";
    public const string RequestClosed = "request-closed";
}
