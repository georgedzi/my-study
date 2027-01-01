using System.Collections.ObjectModel;

namespace TechKnowledgeTester.Business.Results;

/// <summary>An expected failure, returned instead of thrown (constitution Technology Standards).</summary>
public sealed record Failure
{
    private Failure(FailureKind kind, string code, string message)
    {
        Kind = kind;
        Code = code;
        Message = message;
    }

    public FailureKind Kind { get; }

    /// <summary>One of <see cref="FailureCodes"/>.</summary>
    public string Code { get; }

    public string Message { get; }

    /// <summary>What is wrong with the content, when that is the failure.</summary>
    public IReadOnlyList<ValidationError> Errors { get; private init; } = [];

    /// <summary>Values the API adds to its response, such as the id of the attempt in progress.</summary>
    public IReadOnlyDictionary<string, object> ExtraFields { get; private init; } = ReadOnlyDictionary<string, object>.Empty;

    public static Failure NotFound(string message) => new(FailureKind.NotFound, FailureCodes.NotFound, message);

    public static Failure Conflict(string code, string message, IReadOnlyDictionary<string, object>? extraFields = null) =>
        new(FailureKind.Conflict, code, message) { ExtraFields = extraFields ?? ReadOnlyDictionary<string, object>.Empty };

    public static Failure ContentInvalid(IReadOnlyList<ValidationError> errors) =>
        new(FailureKind.ContentInvalid, FailureCodes.ContentInvalid, "The content is not valid.") { Errors = errors };
}
