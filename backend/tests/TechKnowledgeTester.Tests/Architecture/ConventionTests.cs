namespace TechKnowledgeTester.Tests.Architecture;

/// <summary>
/// Conventions from constitution Principles VII and X and the Technology Standards.
/// </summary>
public sealed class ConventionTests
{
    [Fact]
    public void EachFileHasAtMostOnePublicTypeNamedAfterTheFile()
    {
        var problems = BackendSource.HandWrittenSourceFiles(BackendSource.BackendDirectory)
            .SelectMany(path => ArchitectureRules.FindFileTypeProblems(
                Path.GetRelativePath(BackendSource.BackendDirectory, path),
                File.ReadAllText(path)));

        Assert.Empty(problems);
    }

    [Theory]
    [InlineData(BackendSource.Business)]
    [InlineData(BackendSource.Data)]
    public void AsyncInterfaceMethodsAcceptACancellationToken(string project)
    {
        var interfaces = BackendSource.LoadAssembly(project).GetExportedTypes().Where(type => type.IsInterface);

        Assert.Empty(ArchitectureRules.FindAsyncMethodsWithoutCancellationToken(interfaces));
    }

    [Fact]
    public void RepositoryInterfacesExposeNoQueryable()
    {
        var repositories = BackendSource.LoadAssembly(BackendSource.Data).GetExportedTypes()
            .Where(type => type.IsInterface && type.Name.EndsWith("Repository", StringComparison.Ordinal));

        Assert.Empty(ArchitectureRules.FindExposures(repositories, ArchitectureRules.IsQueryable));
    }
}
