using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace TechKnowledgeTester.Api.Middleware;

/// <summary>
/// Refuses writes sent by other websites open in the user's browser. There is no sign-in, so this is what
/// keeps them away from the user's data (research R8).
/// </summary>
internal sealed class RequestGuardMiddleware(RequestDelegate next, IOptions<RequestGuardOptions> options)
{
    private const string MultipartForm = "multipart/form-data";

    public Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        if (IsReadOnly(request.Method))
        {
            return next(context);
        }

        if (!HasAllowedOrigin(request))
        {
            return RefuseAsync(context, StatusCodes.Status403Forbidden, "Requests from other websites are not allowed.");
        }

        if (HasBody(context) && !HasAllowedContentType(request))
        {
            return RefuseAsync(context, StatusCodes.Status415UnsupportedMediaType, "Send the request body as JSON or multipart form data.");
        }

        return next(context);
    }

    private static bool IsReadOnly(string method) =>
        HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);

    /// <summary>When the server cannot tell whether there is a body, the content type is checked.</summary>
    private static bool HasBody(HttpContext context) =>
        context.Features.Get<IHttpRequestBodyDetectionFeature>() is not { CanHaveBody: false };

    private static bool HasAllowedContentType(HttpRequest request) =>
        request.HasJsonContentType()
        || (MediaTypeHeaderValue.TryParse(request.ContentType, out var type)
            && type.MediaType.Equals(MultipartForm, StringComparison.OrdinalIgnoreCase));

    private static Task RefuseAsync(HttpContext context, int status, string title) =>
        TypedResults.Problem(title: title, statusCode: status).ExecuteAsync(context);

    /// <summary>Browsers send Origin with every cross-site write. Claude's curl calls send none.</summary>
    private bool HasAllowedOrigin(HttpRequest request)
    {
        var header = request.Headers.Origin;
        if (header.Count == 0)
        {
            return true;
        }

        // Host filtering has already limited the host to localhost, so the app's own origin can be trusted.
        var origin = header.ToString();
        var ownOrigin = $"{request.Scheme}://{request.Host}";
        return options.Value.AllowedOrigins.Append(ownOrigin).Contains(origin, StringComparer.OrdinalIgnoreCase);
    }
}
