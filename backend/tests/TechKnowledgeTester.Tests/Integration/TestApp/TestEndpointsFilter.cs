using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>
/// Adds endpoints behind the app's own pipeline. A request that matches none of the app's endpoints has
/// passed every step of that pipeline by the time it gets here.
/// </summary>
internal sealed class TestEndpointsFilter(Action<IEndpointRouteBuilder> map) : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        next(app);
        app.UseRouting();
        app.UseEndpoints(map);
    };
}
