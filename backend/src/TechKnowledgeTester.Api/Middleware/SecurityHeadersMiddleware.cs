namespace TechKnowledgeTester.Api.Middleware;

/// <summary>
/// Tells the browser to load only the app's own content. The headers are set when the response starts,
/// because the exception handler clears any that were set before it (research R15).
/// </summary>
internal sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    private const string ReferrerPolicyHeader = "Referrer-Policy";
    private const string ReferrerPolicy = "no-referrer";
    private const string NoSniff = "nosniff";
    private const string DenyFrames = "DENY";

    // Angular and CodeMirror add inline styles at run time.
    private const string ContentPolicy =
        "default-src 'self'; style-src 'self' 'unsafe-inline'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    public Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers.ContentSecurityPolicy = ContentPolicy;
            headers.XContentTypeOptions = NoSniff;
            headers.XFrameOptions = DenyFrames;
            headers[ReferrerPolicyHeader] = ReferrerPolicy;
            return Task.CompletedTask;
        });

        return next(context);
    }
}
