using System.Text.RegularExpressions;

namespace TechKnowledgeTester.Tests.Architecture;

/// <summary>
/// Constitution Principle I: the layer table, checked on project files, compiled assemblies, and source.
/// </summary>
public sealed partial class LayerReferenceTests
{
    private const string EntityFrameworkCore = "Microsoft.EntityFrameworkCore";

    public static TheoryData<string, string[]> AllowedReferences => new()
    {
        { BackendSource.Api, [BackendSource.Business, BackendSource.Data, BackendSource.Models] },
        { BackendSource.Business, [BackendSource.Data, BackendSource.Models] },
        { BackendSource.Data, [BackendSource.Models] },
        { BackendSource.Models, [] },
    };

    [Theory]
    [MemberData(nameof(AllowedReferences))]
    public void ProjectReferencesMatchTheLayerTable(string project, string[] allowed)
    {
        var references = BackendSource.ProjectReferences(project).Order().ToArray();

        Assert.Equal(allowed.Order().ToArray(), references);
    }

    [Theory]
    [InlineData(BackendSource.Api)]
    [InlineData(BackendSource.Business)]
    [InlineData(BackendSource.Models)]
    public void OnlyDataUsesEntityFrameworkCore(string project)
    {
        var packages = BackendSource.PackageReferences(project).Where(name => name.StartsWith(EntityFrameworkCore, StringComparison.Ordinal));
        var assemblies = BackendSource.LoadAssembly(project).GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => name.StartsWith(EntityFrameworkCore, StringComparison.Ordinal));

        Assert.Empty(packages);
        Assert.Empty(assemblies);
    }

    [Fact]
    public void ModelsReferencesNothing()
    {
        Assert.Empty(BackendSource.ProjectReferences(BackendSource.Models));
        Assert.Empty(BackendSource.PackageReferences(BackendSource.Models));
    }

    [Fact]
    public void ApiUsesTheDataNamespaceOnlyInStartup()
    {
        var apiDirectory = BackendSource.ProjectDirectory(BackendSource.Api);
        var startupDirectory = Path.Combine(apiDirectory, "Startup") + Path.DirectorySeparatorChar;

        var offenders = BackendSource.HandWrittenSourceFiles(apiDirectory)
            .Where(path => !path.StartsWith(startupDirectory, StringComparison.OrdinalIgnoreCase))
            .Where(path => DataNamespace().IsMatch(File.ReadAllText(path)))
            .Select(path => Path.GetRelativePath(apiDirectory, path));

        Assert.Empty(offenders);
    }

    [Fact]
    public void ContractsDoNotExposeEntities()
    {
        var contracts = BackendSource.LoadAssembly(BackendSource.Api).GetTypes()
            .Where(type => type.Namespace?.StartsWith($"{BackendSource.Api}.Contracts", StringComparison.Ordinal) == true);

        var problems = ArchitectureRules.FindExposures(
            contracts,
            type => type.Namespace?.StartsWith($"{BackendSource.Models}.Entities", StringComparison.Ordinal) == true);

        Assert.Empty(problems);
    }

    [GeneratedRegex(@"\bTechKnowledgeTester\.Data\b")]
    private static partial Regex DataNamespace();
}
