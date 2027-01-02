using System.Net;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>Step 4: what happens when an endpoint throws.</summary>
public sealed class ExceptionHandlingTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private const string SlowPath = "/api/test/slow";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AnUnexpectedExceptionIsLoggedAndHidden()
    {
        await using var app = factory.WithService<IQuestionTypeCatalog>(new FailingCatalog());

        using var response = await app.CreateClient().GetAsync("/api/question-types", Cancellation);

        var problem = await ProblemAssert.IsProblemAsync(response, HttpStatusCode.InternalServerError, "unexpected");
        var text = problem.GetRawText();
        Assert.DoesNotContain("secret.txt", text, StringComparison.Ordinal);
        Assert.DoesNotContain(nameof(InvalidOperationException), text, StringComparison.Ordinal);
        Assert.DoesNotContain("   at ", text, StringComparison.Ordinal);

        var entry = Assert.Single(factory.Logs.ForTrace(problem.GetProperty("traceId").GetString()!), entry => entry.Level == LogLevel.Error);
        Assert.Equal(FailingCatalog.Message, entry.Exception?.Message);
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("Development")]
    public async Task AMalformedRequestKeepsItsStatusAndIsNotAnError(string environment)
    {
        await using var app = factory.WithEndpoints(
            endpoints => endpoints.MapPost("/api/test/sample", (SampleRequest request) => TypedResults.Ok(request)),
            environment);
        using var body = new StringContent("{ \"name\": ", Encoding.UTF8, "application/json");

        using var response = await app.CreateClient().PostAsync("/api/test/sample", body, Cancellation);

        var problem = await ProblemAssert.IsProblemAsync(response, HttpStatusCode.BadRequest, "invalid-input");
        Assert.DoesNotContain("Exception", problem.GetRawText(), StringComparison.Ordinal);
        Assert.DoesNotContain(
            factory.Logs.ForTrace(problem.GetProperty("traceId").GetString()!),
            entry => entry.Level >= LogLevel.Error);
    }

    [Fact]
    public async Task ARequestCancelledByTheClientIsNotAnError()
    {
        var started = new TaskCompletionSource();
        await using var app = factory.WithEndpoints(endpoints => endpoints.MapGet(
            SlowPath,
            async (CancellationToken cancellationToken) =>
            {
                started.SetResult();
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }));
        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(Cancellation);

        var request = app.CreateClient().GetAsync(SlowPath, cancel.Token);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(10), Cancellation);
        await cancel.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request);

        var entry = await factory.Logs.WaitForAsync(entry => entry.Values.GetValueOrDefault("Path")?.ToString() == SlowPath, Cancellation);
        Assert.Equal(StatusCodes.Status499ClientClosedRequest, entry.Values["StatusCode"]);
        Assert.DoesNotContain(factory.Logs.ForTrace(entry.TraceId!), other => other.Level >= LogLevel.Warning);
    }
}
