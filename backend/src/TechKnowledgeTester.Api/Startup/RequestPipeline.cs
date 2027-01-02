using TechKnowledgeTester.Api.Middleware;

namespace TechKnowledgeTester.Api.Startup;

/// <summary>
/// Everything that happens to a request, in the order of constitution Principle VIII. Host filtering is
/// step 1: the framework adds it before all of these, from the AllowedHosts setting.
/// </summary>
internal static class RequestPipeline
{
    public static WebApplication UseRequestPipeline(this WebApplication app)
    {
        // 2. Request logging
        app.UseHttpLogging();

        // 3. Security headers
        app.UseMiddleware<SecurityHeadersMiddleware>();

        // 4. Exception handling. Status code pages give empty errors, such as 405, the problem format.
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        // 5. Request guard
        app.UseMiddleware<RequestGuardMiddleware>();

        // 6. Static files
        app.UseStaticFiles();

        // 7. Routing. The framework would put it first if this call were missing. Endpoints run after step 8.
        app.UseRouting();

        // 8. Fallback, for requests that matched no endpoint
        app.UseFrontEndFallback();
        return app;
    }
}
