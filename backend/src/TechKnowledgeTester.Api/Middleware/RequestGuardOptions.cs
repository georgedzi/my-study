namespace TechKnowledgeTester.Api.Middleware;

/// <summary>Settings of <see cref="RequestGuardMiddleware"/>.</summary>
public sealed class RequestGuardOptions
{
    public const string SectionName = "RequestGuard";

    /// <summary>Origins that may send writes, besides the app's own. Each is written as a browser sends it.</summary>
    public IReadOnlyList<string> AllowedOrigins { get; set; } = [];

    public bool HasValidOrigins() => AllowedOrigins.All(IsOrigin);

    /// <summary>An origin has a scheme, a host, and perhaps a port, but no path and no final slash.</summary>
    private static bool IsOrigin(string text) =>
        Uri.TryCreate(text, UriKind.Absolute, out var address)
        && (address.Scheme == Uri.UriSchemeHttp || address.Scheme == Uri.UriSchemeHttps)
        && string.Equals(address.GetLeftPart(UriPartial.Authority), text, StringComparison.OrdinalIgnoreCase);
}
