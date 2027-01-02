using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;
using TechKnowledgeTester.Api.Contracts.QuestionTypes;
using TechKnowledgeTester.Api.ErrorHandling;
using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Api.Endpoints;

/// <summary>The question types and their schemas (api.md "Topics and question types").</summary>
internal static class QuestionTypeEndpoints
{
    public static void MapQuestionTypeEndpoints(this IEndpointRouteBuilder api)
    {
        var group = api.MapGroup("/question-types").WithTags("Question types");
        group.MapGet("/", List);
        group.MapGet("/{type}", GetSchema).ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Ok<List<QuestionTypeResponse>> List(IQuestionTypeCatalog catalog) =>
        TypedResults.Ok(catalog.All.Select(info => new QuestionTypeResponse(info.Name, info.Schema)).ToList());

    private static Results<Ok<JsonElement>, ProblemHttpResult> GetSchema(string type, IQuestionTypeCatalog catalog) =>
        catalog.Find(type) is { } info
            ? TypedResults.Ok(info.Schema)
            : Failure.NotFound($"There is no question type named \"{type}\".").ToProblem();
}
