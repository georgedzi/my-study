namespace TechKnowledgeTester.Api.Startup;

/// <summary>
/// Returns the front end's page for its own routes. Anything else that matched no endpoint, such as an unknown
/// /api path or a missing file, falls through to a 404 problem.
/// </summary>
internal static class FrontEndFallback
{
    private const string Page = "/index.html";

    /// <summary>
    /// This is not a fallback endpoint, because one would match every path, and a request to the API
    /// with an unsupported method would then get a 404 or this page instead of a 405.
    /// </summary>
    public static void UseFrontEndFallback(this WebApplication app) =>
        app.MapWhen(IsFrontEndRoute, branch =>
        {
            branch.Use((context, next) =>
            {
                context.Request.Path = Page;
                return next(context);
            });
            branch.UseStaticFiles();
        });

    private static bool IsFrontEndRoute(HttpContext context) =>
        context.GetEndpoint() is null
        && (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
        && !context.Request.Path.StartsWithSegments(EndpointMapping.ApiPrefix)
        && !Path.HasExtension(context.Request.Path);
}
