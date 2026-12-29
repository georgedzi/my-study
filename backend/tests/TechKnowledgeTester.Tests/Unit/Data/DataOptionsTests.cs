using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TechKnowledgeTester.Data;
using TechKnowledgeTester.Data.Options;

namespace TechKnowledgeTester.Tests.Unit.Data;

/// <summary>Where data lives, and how that is overridden (research R11).</summary>
public sealed class DataOptionsTests
{
    [Fact]
    public void DefaultsAreTheUsersFolderAndLocalDb()
    {
        var options = ReadOptions([]);

        Assert.Equal(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TechKnowledgeTester"),
            options.Directory);
        Assert.Equal(@"Server=(localdb)\MSSQLLocalDB;Database=TechKnowledgeTester;Trusted_Connection=True", options.ConnectionString);
    }

    [Fact]
    public void SettingsOverrideTheDefaults()
    {
        var options = ReadOptions(new() { ["Data:Directory"] = @"C:\Study", ["ConnectionStrings:App"] = "Server=other;Database=Study" });

        Assert.Equal(@"C:\Study", options.Directory);
        Assert.Equal("Server=other;Database=Study", options.ConnectionString);
    }

    [Theory]
    [InlineData("Data:Directory", "")]
    [InlineData("Data:Directory", @"relative\folder")]
    [InlineData("ConnectionStrings:App", "")]
    [InlineData("ConnectionStrings:App", "not a connection string")]
    [InlineData("ConnectionStrings:App", "Database=Study")]
    [InlineData("ConnectionStrings:App", "Server=other")]
    public void InvalidSettingsAreRefusedByName(string key, string value)
    {
        var exception = Assert.Throws<OptionsValidationException>(() => ReadOptions(new() { [key] = value }));

        Assert.Contains(key, exception.Message, StringComparison.Ordinal);
    }

    private static DataOptions ReadOptions(Dictionary<string, string?> settings)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        using var services = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddLogging()
            .AddDataServices()
            .BuildServiceProvider();
        return services.GetRequiredService<IOptions<DataOptions>>().Value;
    }
}
