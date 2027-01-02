using System.Net;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Endpoints;

/// <summary>The API description is published in development only (Principle IX, research R16).</summary>
public sealed class OpenApiTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private const string DocumentPath = "/openapi/v1.json";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ItDescribesTheApiInDevelopment()
    {
        await using var app = factory.InDevelopment();

        var document = await app.CreateClient().GetStringAsync(DocumentPath, Cancellation);

        Assert.Contains("/api/question-types/{type}", document, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ItIsNotPublishedOtherwise()
    {
        using var response = await factory.CreateClient().GetAsync(DocumentPath, Cancellation);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
