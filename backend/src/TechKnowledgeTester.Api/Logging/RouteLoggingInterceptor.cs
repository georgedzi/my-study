using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.HttpLogging;

namespace TechKnowledgeTester.Api.Logging;

/// <summary>Adds the matched route to the framework's request log.</summary>
internal sealed class RouteLoggingInterceptor : IHttpLoggingInterceptor
{
    private const string RouteField = "Route";

    public ValueTask OnRequestAsync(HttpLoggingInterceptorContext logContext) => ValueTask.CompletedTask;

    public ValueTask OnResponseAsync(HttpLoggingInterceptorContext logContext)
    {
        if (FindEndpoint(logContext.HttpContext) is RouteEndpoint endpoint)
        {
            logContext.AddParameter(RouteField, endpoint.RoutePattern.RawText);
        }

        return ValueTask.CompletedTask;
    }

    /// <summary>The exception handler clears the endpoint, but remembers the one that failed.</summary>
    private static Endpoint? FindEndpoint(HttpContext context) =>
        context.GetEndpoint() ?? context.Features.Get<IExceptionHandlerFeature>()?.Endpoint;
}
