using System.Net;
using System.Text.Json;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Tests.Integration.TestApp;

namespace TechKnowledgeTester.Tests.Integration.Endpoints;

/// <summary>GET /api/question-types and /api/question-types/{type} (api.md "Topics and question types").</summary>
public sealed class QuestionTypeEndpointsTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task EveryTypeIsListedWithItsNameAndSchema()
    {
        var types = (await GetAsync("/api/question-types")).EnumerateArray().ToList();

        Assert.Equal(Enum.GetValues<QuestionType>().Select(EnumText.Get), types.Select(type => type.GetProperty("name").GetString()));
        Assert.All(types, type => Assert.Equal(type.GetProperty("name").GetString(), TypeInSchema(type.GetProperty("schema"))));
    }

    [Fact]
    public async Task OneTypeReturnsItsSchemaWithAnExample()
    {
        var schema = await GetAsync("/api/question-types/spot-the-bug");

        Assert.Equal("spot-the-bug", TypeInSchema(schema));
        Assert.Equal("spot-the-bug", schema.GetProperty("examples")[0].GetProperty("type").GetString());
    }

    [Theory]
    [InlineData("essay")]
    [InlineData("SpotTheBug")]
    public async Task AnUnknownTypeIsNotFound(string type)
    {
        using var response = await factory.CreateClient().GetAsync($"/api/question-types/{type}", Cancellation);

        var problem = await ProblemAssert.IsProblemAsync(response, HttpStatusCode.NotFound, "not-found");
        Assert.Contains(type, problem.GetProperty("title").GetString(), StringComparison.Ordinal);
    }

    private static string? TypeInSchema(JsonElement schema) =>
        schema.GetProperty("properties").GetProperty("type").GetProperty("const").GetString();

    private async Task<JsonElement> GetAsync(string path)
    {
        using var response = await factory.CreateClient().GetAsync(path, Cancellation);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonElement.Parse(await response.Content.ReadAsStringAsync(Cancellation));
    }
}
