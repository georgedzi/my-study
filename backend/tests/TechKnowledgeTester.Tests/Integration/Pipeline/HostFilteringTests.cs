using System.Net;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>
/// Step 1. The framework's plain response is the departure recorded in plan.md "Complexity Tracking".
/// </summary>
public sealed class HostFilteringTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("example.com")]
    [InlineData("127.0.0.1")]
    [InlineData("localhost.example.com")]
    public async Task AnotherHostGetsThePlainResponse(string host)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
        request.Headers.Host = host;

        using var response = await factory.CreateClient().SendAsync(request, Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotEqual("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.False(response.Headers.Contains("Content-Security-Policy"));
    }

    [Theory]
    [InlineData("localhost")]
    [InlineData("localhost:5123")]
    public async Task LocalhostIsAllowed(string host)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
        request.Headers.Host = host;

        using var response = await factory.CreateClient().SendAsync(request, Cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
