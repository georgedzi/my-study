using System.Net;
using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Pipeline;

/// <summary>Step 3: every response has the headers, including errors written by the exception handler.</summary>
public sealed class SecurityHeadersTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/api/health", HttpStatusCode.OK)]
    [InlineData("/", HttpStatusCode.OK)]
    [InlineData("/main.js", HttpStatusCode.OK)]
    [InlineData("/api/nothing", HttpStatusCode.NotFound)]
    [InlineData("/api/question-types", HttpStatusCode.InternalServerError)]
    public async Task HeadersArePresent(string path, HttpStatusCode status)
    {
        await using var app = factory.WithService<IQuestionTypeCatalog>(new FailingCatalog());

        using var response = await app.CreateClient().GetAsync(path, Cancellation);

        Assert.Equal(status, response.StatusCode);
        Assert.Equal("nosniff", Header(response, "X-Content-Type-Options"));
        Assert.Equal("DENY", Header(response, "X-Frame-Options"));
        Assert.Equal("no-referrer", Header(response, "Referrer-Policy"));
        var policy = Header(response, "Content-Security-Policy").Split("; ");
        Assert.Contains("default-src 'self'", policy);
        Assert.Contains("style-src 'self' 'unsafe-inline'", policy);
        Assert.Contains("frame-ancestors 'none'", policy);
    }

    private static string Header(HttpResponseMessage response, string name) => Assert.Single(response.Headers.GetValues(name));
}
