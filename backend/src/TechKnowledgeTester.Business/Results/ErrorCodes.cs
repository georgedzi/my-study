namespace TechKnowledgeTester.Business.Results;

/// <summary>Codes of a <see cref="ValidationError"/> (grading.md "Validation errors").</summary>
public static class ErrorCodes
{
    public const string Schema = "schema";
    public const string DuplicateId = "duplicate-id";
    public const string DuplicateText = "duplicate-text";
    public const string UnknownOption = "unknown-option";
    public const string BlankMismatch = "blank-mismatch";
    public const string LineOutOfRange = "line-out-of-range";
    public const string OrderMismatch = "order-mismatch";
    public const string PairMismatch = "pair-mismatch";

    /// <summary>A field outside a question, such as a name that is too long (api.md "Conventions").</summary>
    public const string InvalidValue = "invalid-value";

    // These three apply only to Claude's submissions.
    public const string Duplicate = "duplicate";
    public const string TypeNotRequested = "type-not-requested";
    public const string CountExceeded = "count-exceeded";
}
