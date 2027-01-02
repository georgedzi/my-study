using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>Every error has the one format in api.md "Conventions". ProblemAssert checks code and traceId.</summary>
public sealed class ProblemFormatTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private const string SamplePath = "/api/test/sample";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task InvalidFieldsAreListedWithTheirPaths()
    {
        await using var app = factory.WithEndpoints(
            endpoints => endpoints.MapPost(SamplePath, (SampleRequest request) => TypedResults.Ok(request)));
        var body = new { name = "too long", items = new[] { new { itemCount = 5 }, new { itemCount = 0 } } };

        using var response = await app.CreateClient().PostAsJsonAsync(SamplePath, body, Cancellation);

        var problem = await ProblemAssert.IsProblemAsync(response, HttpStatusCode.BadRequest, "invalid-input");
        var errors = problem.GetProperty("errors").EnumerateArray().ToList();
        Assert.Equal(["/items/1/itemCount", "/name"], errors.Select(error => error.GetProperty("path").GetString()).Order(StringComparer.Ordinal));
        Assert.All(errors, error =>
        {
            Assert.Equal("invalid-value", error.GetProperty("code").GetString());
            Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("message").GetString()));
        });
    }

    [Fact]
    public async Task AValidRequestReachesTheEndpoint()
    {
        await using var app = factory.WithEndpoints(
            endpoints => endpoints.MapPost(SamplePath, (SampleRequest request) => TypedResults.Ok(request)));

        using var response = await app.CreateClient().PostAsJsonAsync(SamplePath, new { name = "ok" }, Cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("DELETE")]
    public async Task AnUnsupportedMethodIsReported(string method)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), "/api/health");

        using var response = await factory.CreateClient().SendAsync(request, Cancellation);

        await ProblemAssert.IsProblemAsync(response, HttpStatusCode.MethodNotAllowed, "method-not-allowed");
        Assert.Equal(["GET"], response.Content.Headers.Allow);
    }
}
