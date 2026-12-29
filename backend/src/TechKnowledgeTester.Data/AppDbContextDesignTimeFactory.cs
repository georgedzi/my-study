using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TechKnowledgeTester.Data.Options;

namespace TechKnowledgeTester.Data;

/// <summary>Lets dotnet-ef create migrations without starting the app.</summary>
internal sealed class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseAppDatabase(DataOptions.DefaultConnectionString).Options);
}
