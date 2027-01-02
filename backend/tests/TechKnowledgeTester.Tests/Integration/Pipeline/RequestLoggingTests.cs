using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>Step 2: one entry per request, with nothing private in it.</summary>
public sealed class RequestLoggingTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private const string Secret = "private-text";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ARequestIsLoggedOnceWithItsRouteStatusAndDuration()
    {
        var entry = await SendAsync(factory.CreateClient(), HttpMethod.Get, "/api/question-types/matching");

        Assert.Equal(LogLevel.Information, entry.Level);
        Assert.Equal("GET", entry.Values["Method"]);
        Assert.Equal("/api/question-types/matching", entry.Values["Path"]?.ToString());
        Assert.Equal("/api/question-types/{type}", entry.Values["Route"]);
        Assert.Equal(200, entry.Values["StatusCode"]);
        Assert.True(Convert.ToDouble(entry.Values["Duration"], null) >= 0);
    }

    [Fact]
    public async Task HeadersQueryStringAndBodyAreNotLogged()
    {
        var entry = await SendAsync(
            factory.CreateClient(),
            HttpMethod.Post,
            $"/api/nothing?search={Secret}",
            request =>
            {
                request.Headers.Add("X-Test", Secret);
                request.Content = JsonContent.Create(new { text = Secret });
            });

        Assert.Equal(404, entry.Values["StatusCode"]);
        Assert.DoesNotContain(Secret, entry.Message, StringComparison.Ordinal);
        Assert.All(
            entry.Values.Values.Concat(entry.Scopes.Values),
            value => Assert.DoesNotContain(Secret, value?.ToString() ?? string.Empty, StringComparison.Ordinal));
    }

    [Fact]
    public async Task AnUnexpectedErrorIsLoggedWithItsFinalStatusAndFailingRoute()
    {
        await using var app = factory.WithService<IQuestionTypeCatalog>(new FailingCatalog());

        var entry = await SendAsync(app.CreateClient(), HttpMethod.Get, "/api/question-types/matching");

        Assert.Equal(500, entry.Values["StatusCode"]);
        Assert.Equal("/api/question-types/{type}", entry.Values["Route"]);
    }

    /// <summary>Sends a request with its own trace id, and returns the one request log entry that has it.</summary>
    private async Task<CapturedLogEntry> SendAsync(HttpClient client, HttpMethod method, string path, Action<HttpRequestMessage>? prepare = null)
    {
        var traceId = Guid.NewGuid().ToString("N");
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Add("traceparent", $"00-{traceId}-00000000000000aa-01");
        prepare?.Invoke(request);

        using var response = await client.SendAsync(request, Cancellation);

        await factory.Logs.WaitForAsync(entry => entry.TraceId == traceId && IsRequestLog(entry), Cancellation);
        return Assert.Single(factory.Logs.ForTrace(traceId), entry => entry.Level == LogLevel.Information);
    }

    private static bool IsRequestLog(CapturedLogEntry entry) =>
        entry.Category.StartsWith("Microsoft.AspNetCore.HttpLogging", StringComparison.Ordinal);
}
