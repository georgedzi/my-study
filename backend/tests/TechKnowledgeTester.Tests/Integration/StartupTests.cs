using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration;

/// <summary>What the app does before it answers its first request.</summary>
public sealed class StartupTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    [Fact]
    public async Task TheDatabaseIsCreatedAndUpToDate()
    {
        factory.CreateClient();

        await using var context = factory.Database.CreateContext();
        Assert.Empty(await context.Database.GetPendingMigrationsAsync(TestContext.Current.CancellationToken));
        Assert.NotEmpty(await context.Database.GetAppliedMigrationsAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public void TheOnlyAddressIsOnLocalhost()
    {
        var endpoint = Assert.Single(factory.Services.GetRequiredService<IConfiguration>().GetSection("Kestrel:Endpoints").GetChildren());

        Assert.Equal("http://localhost:5123", endpoint["Url"]);
    }

    [Theory]
    [InlineData("localhost:4200")]
    [InlineData("http://localhost:4200/")]
    [InlineData("*")]
    public void AnInvalidAllowedOriginStopsTheApp(string origin)
    {
        using var app = factory.WithWebHostBuilder(builder => builder.UseSetting("RequestGuard:AllowedOrigins:0", origin));

        var exception = Assert.Throws<OptionsValidationException>(app.CreateClient);

        Assert.Contains("RequestGuard:AllowedOrigins", exception.Message, StringComparison.Ordinal);
    }
}
