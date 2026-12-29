using Microsoft.EntityFrameworkCore;
using TechKnowledgeTester.Data.Conversions;
using TechKnowledgeTester.Models.Entities;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Data;

/// <summary>The app's database. Lazy loading is off, because its proxies are never added.</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Topic> Topics => Set<Topic>();

    public DbSet<Source> Sources => Set<Source>();

    public DbSet<Question> Questions => Set<Question>();

    public DbSet<Test> Tests => Set<Test>();

    public DbSet<TestQuestion> TestQuestions => Set<TestQuestion>();

    public DbSet<Attempt> Attempts => Set<Attempt>();

    public DbSet<AttemptAnswer> AttemptAnswers => Set<AttemptAnswer>();

    public DbSet<Import> Imports => Set<Import>();

    public DbSet<DraftQuestion> DraftQuestions => Set<DraftQuestion>();

    public DbSet<ClaudeRequest> ClaudeRequests => Set<ClaudeRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();

        foreach (var type in typeof(QuestionType).Assembly.GetExportedTypes().Where(type => type.IsEnum))
        {
            configurationBuilder.Properties(type).HaveConversion(typeof(EnumTextConverter<>).MakeGenericType(type));
        }
    }
}
