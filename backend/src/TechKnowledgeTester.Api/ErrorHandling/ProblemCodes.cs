using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Api.ErrorHandling;

/// <summary>
/// General codes of a problem response (api.md "Conventions"). Codes of expected failures are in <see cref="FailureCodes"/>.
/// </summary>
public static class ProblemCodes
{
    public const string InvalidInput = "invalid-input";
    public const string ForeignOrigin = "foreign-origin";
    public const string MethodNotAllowed = "method-not-allowed";
    public const string Conflict = "conflict";
    public const string TooLarge = "too-large";
    public const string UnsupportedContentType = "unsupported-content-type";
    public const string Unexpected = "unexpected";

    /// <summary>The code of a problem that was not given a more specific one.</summary>
    public static string ForStatus(int? status) => status switch
    {
        StatusCodes.Status403Forbidden => ForeignOrigin,
        StatusCodes.Status404NotFound => FailureCodes.NotFound,
        StatusCodes.Status405MethodNotAllowed => MethodNotAllowed,
        StatusCodes.Status409Conflict => Conflict,
        StatusCodes.Status413PayloadTooLarge => TooLarge,
        StatusCodes.Status415UnsupportedMediaType => UnsupportedContentType,
        StatusCodes.Status422UnprocessableEntity => FailureCodes.ContentInvalid,
        >= StatusCodes.Status400BadRequest and < StatusCodes.Status500InternalServerError => InvalidInput,
        _ => Unexpected,
    };
}
