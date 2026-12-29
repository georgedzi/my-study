using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using TechKnowledgeTester.Data.Migrations;
using TechKnowledgeTester.Data.Options;
using TechKnowledgeTester.Data.Repositories;

namespace TechKnowledgeTester.Data;

public static class DataServiceRegistration
{
    /// <summary>
    /// Registers the Data layer. Everything that uses the database is scoped, so one request shares one context.
    /// </summary>
    public static IServiceCollection AddDataServices(this IServiceCollection services)
    {
        services.AddSingleton<IValidateOptions<DataOptions>, DataOptionsValidator>();
        services.AddOptions<DataOptions>().Configure<IConfiguration>(ReadSettings).ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);

        services.AddDbContext<AppDbContext>((provider, builder) =>
            builder.UseAppDatabase(provider.GetRequiredService<IOptions<DataOptions>>().Value.ConnectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDatabaseMigrator, DatabaseMigrator>();
        services.AddScoped<ITopicRepository, TopicRepository>();
        services.AddScoped<ITestRepository, TestRepository>();
        return services;
    }

    /// <summary>A setting that is present but empty is kept, so that validation reports it.</summary>
    private static void ReadSettings(DataOptions options, IConfiguration configuration)
    {
        options.Directory = configuration[DataOptions.DirectoryKey] ?? options.Directory;
        options.ConnectionString = configuration.GetConnectionString(DataOptions.ConnectionStringName) ?? options.ConnectionString;
    }
}
