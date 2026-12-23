namespace TechKnowledgeTester.Tests.Architecture;

/// <summary>
/// Shows that each rule catches a violation. While the layers are still empty, the
/// architecture tests would otherwise pass without proving anything.
/// </summary>
public sealed class ArchitectureRulesTests
{
    [Theory]
    [InlineData("Topic.cs", "namespace N;\n\npublic sealed class Topic\n{\n    public class Nested;\n}\n")]
    [InlineData("Result.cs", "namespace N;\n\n[Serializable]\npublic readonly record struct Result<T>(T Value);\n")]
    [InlineData("Helpers.cs", "namespace N;\n\ninternal static class Helpers;\ninternal sealed class Other;\n")]
    [InlineData("20261223120000_InitialCreate.cs", "namespace N;\n\npublic partial class InitialCreate;\n")]
    [InlineData("Program.cs", "var app = 1;\n\npublic partial class Program;\n")]
    public void FileRuleAcceptsOnePublicTypeNamedAfterTheFile(string fileName, string source)
    {
        Assert.Empty(ArchitectureRules.FindFileTypeProblems(fileName, source));
    }

    [Theory]
    [InlineData("Topic.cs", "namespace N;\n\npublic sealed class Topic;\npublic enum TopicKind { A }\n")]
    [InlineData("Topic.cs", "namespace N;\n\npublic interface ITopicRepository;\n")]
    [InlineData("Handler.cs", "namespace N;\n\npublic delegate Task Callback(int value);\n")]
    public void FileRuleRejectsExtraOrMisnamedPublicTypes(string fileName, string source)
    {
        Assert.Single(ArchitectureRules.FindFileTypeProblems(fileName, source));
    }

    [Fact]
    public void CancellationRuleFindsAsyncMethodsWithoutAToken()
    {
        var problems = ArchitectureRules.FindAsyncMethodsWithoutCancellationToken([typeof(ISampleService)]);

        Assert.Equal(3, problems.Count);
        Assert.All(problems, problem => Assert.DoesNotContain(nameof(ISampleService.WithTokenAsync), problem, StringComparison.Ordinal));
        Assert.All(problems, problem => Assert.DoesNotContain(nameof(ISampleService.NotAsync), problem, StringComparison.Ordinal));
    }

    [Fact]
    public void ExposureRuleFindsQueryableInsideGenericsAndArrays()
    {
        var problems = ArchitectureRules.FindExposures([typeof(ISampleRepository)], ArchitectureRules.IsQueryable);

        Assert.Equal(2, problems.Count);
    }

    [Fact]
    public void ExposureRuleFindsForbiddenTypesInPropertiesConstructorsAndBaseTypes()
    {
        var problems = ArchitectureRules.FindExposures(
            [typeof(SampleContract), typeof(SampleDerivedContract)],
            type => type == typeof(Uri) || type == typeof(SampleUriBase));

        Assert.Equal(2, problems.Count);
    }

    private interface ISampleService
    {
        Task WithoutTokenAsync();

        ValueTask<int> CountAsync(string name);

        IAsyncEnumerable<string> StreamAsync();

        Task WithTokenAsync(CancellationToken cancellationToken);

        int NotAsync();
    }

    private interface ISampleRepository
    {
        Task<IQueryable<string>> FindAsync(CancellationToken cancellationToken);

        IQueryable<int>[] All { get; }

        Task<IReadOnlyList<string>> ListAsync(CancellationToken cancellationToken);
    }

    private record SampleContract(IReadOnlyList<Uri?> Links);

    private sealed record SampleDerivedContract(string Name) : SampleUriBase;

    private record SampleUriBase;
}
