using System.Net;
using System.Text;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>
/// Step 5. The requests go to a path that does not exist, so a 404 means that the guard let them through.
/// </summary>
public sealed class RequestGuardTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private const string UnknownPath = "/api/nothing";
    private const string AngularDevServer = "http://localhost:4200";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("POST", "http://example.com")]
    [InlineData("PUT", "http://example.com")]
    [InlineData("PATCH", "http://example.com")]
    [InlineData("DELETE", "http://example.com")]
    [InlineData("POST", "null")]
    [InlineData("POST", "http://localhost:3000")]
    [InlineData("POST", "https://localhost")]
    [InlineData("POST", AngularDevServer)]
    public async Task AWriteFromAnotherOriginIsRefused(string method, string origin)
    {
        using var response = await SendAsync(factory.CreateClient(), method, origin);

        await ProblemAssert.IsProblemAsync(response, HttpStatusCode.Forbidden, "foreign-origin");
    }

    [Theory]
    [InlineData("POST", null)]
    [InlineData("DELETE", null)]
    [InlineData("POST", "http://localhost")]
    [InlineData("GET", "http://example.com")]
    public async Task OtherOriginsAreAllowed(string method, string? origin)
    {
        using var response = await SendAsync(factory.CreateClient(), method, origin);

        await ProblemAssert.IsProblemAsync(response, HttpStatusCode.NotFound, "not-found");
    }

    [Fact]
    public async Task TheAngularDevServerIsAllowedInDevelopment()
    {
        await using var app = factory.InDevelopment();

        using var allowed = await SendAsync(app.CreateClient(), "POST", AngularDevServer);
        using var refused = await SendAsync(app.CreateClient(), "POST", "http://example.com");

        Assert.Equal(HttpStatusCode.NotFound, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
    }

    [Theory]
    [InlineData("text/plain")]
    [InlineData("application/x-www-form-urlencoded")]
    [InlineData("application/xml")]
    [InlineData(null)]
    public async Task ABodyOfAnotherTypeIsRefused(string? contentType)
    {
        using var response = await SendBodyAsync(contentType);

        await ProblemAssert.IsProblemAsync(response, HttpStatusCode.UnsupportedMediaType, "unsupported-content-type");
    }

    [Theory]
    [InlineData("application/json")]
    [InlineData("application/json; charset=utf-8")]
    [InlineData("multipart/form-data; boundary=x")]
    public async Task JsonAndMultipartBodiesAreAllowed(string contentType)
    {
        using var response = await SendBodyAsync(contentType);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string? origin)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), UnknownPath);
        if (origin is not null)
        {
            request.Headers.Add("Origin", origin);
        }

        return await client.SendAsync(request, Cancellation);
    }

    private async Task<HttpResponseMessage> SendBodyAsync(string? contentType)
    {
        using var content = new ByteArrayContent(Encoding.UTF8.GetBytes("{}"));
        if (contentType is not null)
        {
            content.Headers.Add("Content-Type", contentType);
        }

        return await factory.CreateClient().PostAsync(UnknownPath, content, Cancellation);
    }
}
