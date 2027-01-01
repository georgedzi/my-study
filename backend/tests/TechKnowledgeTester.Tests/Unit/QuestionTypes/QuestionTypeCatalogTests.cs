using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>What GET /question-types returns (api.md "Topics and question types").</summary>
public sealed class QuestionTypeCatalogTests(QuestionValidatorFixture fixture) : IClassFixture<QuestionValidatorFixture>
{
    [Fact]
    public void EveryTypeIsListedOnceUnderItsName()
    {
        Assert.Equal(Enum.GetValues<QuestionType>(), fixture.Catalog.All.Select(info => info.Type));
        Assert.All(fixture.Catalog.All, info =>
        {
            Assert.Equal(info.Name, info.Schema.GetProperty("properties").GetProperty("type").GetProperty("const").GetString());
            Assert.Equal(info.Name, info.Example.GetProperty("type").GetString());
            Assert.Same(info, fixture.Catalog.Find(info.Name));
        });
    }

    [Fact]
    public void AnUnknownNameIsNotFound() => Assert.Null(fixture.Catalog.Find("essay"));

    [Fact]
    public void SchemasDoNotReferToOtherFiles()
    {
        Assert.All(fixture.Catalog.All, info =>
        {
            Assert.DoesNotContain("common.schema.json", info.Schema.GetRawText(), StringComparison.Ordinal);
            Assert.True(info.Schema.GetProperty("$defs").TryGetProperty("envelope", out _));
        });
    }
}
