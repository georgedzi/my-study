using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>
/// Runs the whole app in memory with its own folders and LocalDB database, which the app creates when it
/// starts (research R10). It runs as in production unless a test asks for something else.
/// </summary>
public sealed class TestAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string IndexPage = "<!doctype html><title>Test front end</title>";
    public const string ScriptName = "main.js";
    public const string Script = "console.log('test front end');";

    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"TechKnowledgeTester-{Guid.NewGuid():N}");

    public TestDatabase Database { get; } = new();

    public CapturedLogs Logs { get; } = new();

    private string WebRoot => Path.Combine(_directory, "wwwroot");

    public async ValueTask InitializeAsync()
    {
        Directory.CreateDirectory(WebRoot);
        await File.WriteAllTextAsync(Path.Combine(WebRoot, "index.html"), IndexPage);
        await File.WriteAllTextAsync(Path.Combine(WebRoot, ScriptName), Script);
        await TestDatabase.DropLeftoversOnceAsync();
    }

    /// <summary>The same app and database, with one service replaced.</summary>
    public WebApplicationFactory<Program> WithService<TService>(TService replacement)
        where TService : class =>
        WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.Replace(ServiceDescriptor.Singleton(replacement))));

    /// <summary>The same app and database, with endpoints that exist only in the test.</summary>
    public WebApplicationFactory<Program> WithEndpoints(Action<IEndpointRouteBuilder> map, string? environment = null) =>
        WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment ?? Environments.Production);
            builder.ConfigureTestServices(services => services.AddValidation().AddSingleton<IStartupFilter>(new TestEndpointsFilter(map)));
        });

    public WebApplicationFactory<Program> InDevelopment() =>
        WithWebHostBuilder(builder => builder.UseEnvironment(Environments.Development));

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await Database.DisposeAsync();
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Production);
        builder.UseWebRoot(WebRoot);
        builder.UseSetting("Data:Directory", Path.Combine(_directory, "data"));
        builder.UseSetting("ConnectionStrings:App", Database.ConnectionString);
        builder.ConfigureLogging(logging => logging.AddProvider(Logs));
    }
}
