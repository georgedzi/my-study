using Microsoft.AspNetCore.Http.HttpResults;
using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Api.ErrorHandling;

/// <summary>Turns an expected failure from the Business layer into a problem response.</summary>
public static class FailureResults
{
    public static ProblemHttpResult ToProblem(this Failure failure)
    {
        var extensions = failure.ExtraFields.ToDictionary(field => field.Key, object? (field) => field.Value);
        extensions[ProblemFields.Code] = failure.Code;
        if (failure.Errors.Count > 0)
        {
            extensions[ProblemFields.Errors] = failure.Errors;
        }

        return TypedResults.Problem(title: failure.Message, statusCode: StatusFor(failure.Kind), extensions: extensions);
    }

    private static int StatusFor(FailureKind kind) => kind switch
    {
        FailureKind.NotFound => StatusCodes.Status404NotFound,
        FailureKind.Conflict => StatusCodes.Status409Conflict,
        FailureKind.ContentInvalid => StatusCodes.Status422UnprocessableEntity,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "This kind of failure has no status code."),
    };
}
