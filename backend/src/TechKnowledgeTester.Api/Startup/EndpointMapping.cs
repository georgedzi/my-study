using TechKnowledgeTester.Api.Endpoints;

namespace TechKnowledgeTester.Api.Startup;

internal static class EndpointMapping
{
    public const string ApiPrefix = "/api";

    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        var api = app.MapGroup(ApiPrefix);
        api.MapHealthEndpoints();
        api.MapQuestionTypeEndpoints();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        return app;
    }
}
