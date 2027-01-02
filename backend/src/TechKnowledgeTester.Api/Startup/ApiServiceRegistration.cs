using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TechKnowledgeTester.Api.ErrorHandling;
using TechKnowledgeTester.Api.Logging;
using TechKnowledgeTester.Api.Middleware;

namespace TechKnowledgeTester.Api.Startup;

internal static class ApiServiceRegistration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddValidation();
        services.AddOpenApi();
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower, allowIntegerValues: false)));
        return services.AddErrorHandling().AddRequestLogging().AddRequestGuard();
    }

    private static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsSetup.Customize);

        // A malformed request is the sender's mistake: it keeps its 4xx status and is not logged as an error.
        return services.Configure<ExceptionHandlerOptions>(options =>
        {
            options.StatusCodeSelector = exception =>
                exception is BadHttpRequestException badRequest ? badRequest.StatusCode : StatusCodes.Status500InternalServerError;
            options.SuppressDiagnosticsCallback = context => context.Exception is BadHttpRequestException;
        });
    }

    /// <summary>Headers, query strings, and bodies can hold the user's content, so they are left out (Principle VIII).</summary>
    private static IServiceCollection AddRequestLogging(this IServiceCollection services)
    {
        services.AddHttpLogging(options =>
        {
            options.CombineLogs = true;
            options.LoggingFields = HttpLoggingFields.RequestMethod
                | HttpLoggingFields.RequestPath
                | HttpLoggingFields.ResponseStatusCode
                | HttpLoggingFields.Duration;
        });
        return services.AddHttpLoggingInterceptor<RouteLoggingInterceptor>();
    }

    private static IServiceCollection AddRequestGuard(this IServiceCollection services)
    {
        services.AddOptions<RequestGuardOptions>()
            .BindConfiguration(RequestGuardOptions.SectionName)
            .Validate(
                options => options.HasValidOrigins(),
                $"{RequestGuardOptions.SectionName}:{nameof(RequestGuardOptions.AllowedOrigins)} must list origins such as http://localhost:4200, without a path or a final slash.")
            .ValidateOnStart();
        return services;
    }
}
