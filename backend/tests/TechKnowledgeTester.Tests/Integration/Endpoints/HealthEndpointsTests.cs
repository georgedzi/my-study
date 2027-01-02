using System.Net;
using System.Text.Json;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Endpoints;

/// <summary>GET /api/health (api.md "Health").</summary>
public sealed class HealthEndpointsTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TheAppIdentifiesItself()
    {
        using var response = await factory.CreateClient().GetAsync("/api/health", Cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonElement.Parse(await response.Content.ReadAsStringAsync(Cancellation));
        Assert.Equal("ok", body.GetProperty("status").GetString());
        Assert.Equal("tech-knowledge-tester", body.GetProperty("app").GetString());
    }
}
