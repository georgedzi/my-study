using Microsoft.AspNetCore.Http.HttpResults;
using TechKnowledgeTester.Api.Contracts.Health;

namespace TechKnowledgeTester.Api.Endpoints;

/// <summary>Lets scripts and the Claude skill check that this app, and not another, is running (api.md "Health").</summary>
internal static class HealthEndpoints
{
    private const string Healthy = "ok";
    private const string AppName = "tech-knowledge-tester";

    public static void MapHealthEndpoints(this IEndpointRouteBuilder api) =>
        api.MapGet("/health", Get).WithTags("Health");

    private static Ok<HealthResponse> Get() => TypedResults.Ok(new HealthResponse(Healthy, AppName));
}
