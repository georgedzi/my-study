using Microsoft.AspNetCore.Http;
using TechKnowledgeTester.Api.ErrorHandling;
using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Tests.Unit.Api;

/// <summary>How an expected failure looks in a response (api.md "Conventions" and "Conflict codes").</summary>
public sealed class FailureResultsTests
{
    [Fact]
    public void NotFoundIs404()
    {
        var problem = Failure.NotFound("There is no such topic.").ToProblem();

        Assert.Equal(StatusCodes.Status404NotFound, problem.StatusCode);
        Assert.Equal("There is no such topic.", problem.ProblemDetails.Title);
        Assert.Equal("not-found", problem.ProblemDetails.Extensions["code"]);
        Assert.False(problem.ProblemDetails.Extensions.ContainsKey("errors"));
    }

    [Fact]
    public void AConflictKeepsItsCodeAndExtraFields()
    {
        var failure = Failure.Conflict(FailureCodes.AttemptInProgress, "An attempt is in progress.", new Dictionary<string, object> { ["attemptId"] = 7 });

        var problem = failure.ToProblem();

        Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
        Assert.Equal("attempt-in-progress", problem.ProblemDetails.Extensions["code"]);
        Assert.Equal(7, problem.ProblemDetails.Extensions["attemptId"]);
    }

    [Fact]
    public void InvalidContentIs422WithItsErrors()
    {
        ValidationError[] errors = [new(ErrorCodes.UnknownOption, "/answer/optionId", "Use one of: a, b.")];

        var problem = Failure.ContentInvalid(errors).ToProblem();

        Assert.Equal(StatusCodes.Status422UnprocessableEntity, problem.StatusCode);
        Assert.Equal("content-invalid", problem.ProblemDetails.Extensions["code"]);
        Assert.Equal(errors, problem.ProblemDetails.Extensions["errors"]);
    }
}
