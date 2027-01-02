using System.Net;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>Steps 6 to 8: the built front end, and what happens to paths that match nothing.</summary>
public sealed class StaticFilesAndFallbackTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ABuiltFileIsServed()
    {
        using var response = await factory.CreateClient().GetAsync($"/{TestAppFactory.ScriptName}", Cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/javascript", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(TestAppFactory.Script, await response.Content.ReadAsStringAsync(Cancellation));
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/topics/5/questions")]
    [InlineData("/apiary")]
    public async Task AFrontEndRouteReturnsThePage(string path)
    {
        using var response = await factory.CreateClient().GetAsync(path, Cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(TestAppFactory.IndexPage, await response.Content.ReadAsStringAsync(Cancellation));
    }

    [Theory]
    [InlineData("/api")]
    [InlineData("/api/nothing")]
    [InlineData("/api/nothing.json")]
    [InlineData("/API/nothing")]
    [InlineData("/missing.js")]
    public async Task AnUnknownApiPathOrFileIsNotFound(string path)
    {
        using var response = await factory.CreateClient().GetAsync(path, Cancellation);

        await ProblemAssert.IsProblemAsync(response, HttpStatusCode.NotFound, "not-found");
    }
}
