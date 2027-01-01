using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Tests.Unit.Results;

public sealed class ResultTests
{
    [Fact]
    public void AValueIsASuccess()
    {
        Result<int> result = 5;

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value);
        Assert.Null(result.Failure);
    }

    [Fact]
    public void AFailureHasNoValue()
    {
        Result<int> result = Failure.NotFound("There is no topic 5.");

        Assert.False(result.IsSuccess);
        Assert.Equal(FailureCodes.NotFound, result.Failure.Code);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public void AConflictCarriesItsExtraFields()
    {
        var failure = Failure.Conflict(FailureCodes.AttemptInProgress, "Finish the other attempt first.", new Dictionary<string, object> { ["attemptId"] = 7 });

        Assert.Equal(FailureKind.Conflict, failure.Kind);
        Assert.Equal(7, failure.ExtraFields["attemptId"]);
    }

    [Fact]
    public void InvalidContentCarriesItsErrors()
    {
        var error = new ValidationError(ErrorCodes.Schema, "/prompt", "This is required.");

        var failure = Failure.ContentInvalid([error]);

        Assert.Equal((FailureKind.ContentInvalid, FailureCodes.ContentInvalid), (failure.Kind, failure.Code));
        Assert.Equal([error], failure.Errors);
    }
}
