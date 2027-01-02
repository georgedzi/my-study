using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Api.ErrorHandling;

/// <summary>Gives every problem response the one format in api.md "Conventions", whatever produced it.</summary>
internal static class ProblemDetailsSetup
{
    private static readonly char[] _pathSeparators = ['.', '[', ']'];

    public static void Customize(ProblemDetailsContext context)
    {
        if (context.ProblemDetails is HttpValidationProblemDetails validation)
        {
            context.ProblemDetails = ListErrors(validation);
        }

        var extensions = context.ProblemDetails.Extensions;
        extensions.TryAdd(ProblemFields.Code, ProblemCodes.ForStatus(context.ProblemDetails.Status));

        // The framework writes the whole activity id here. The log shows only the trace id, and the two must match.
        extensions[ProblemFields.TraceId] = Activity.Current?.TraceId.ToString() ?? context.HttpContext.TraceIdentifier;
    }

    /// <summary>Turns the framework's errors, grouped by field, into the list that questions also use (research R16).</summary>
    private static ProblemDetails ListErrors(HttpValidationProblemDetails validation)
    {
        var errors = validation.Errors
            .SelectMany(field => field.Value.Select(message => new ValidationError(ErrorCodes.InvalidValue, ToPointer(field.Key), message)))
            .ToList();

        return new ProblemDetails
        {
            Type = validation.Type,
            Title = validation.Title,
            Status = validation.Status,
            Detail = validation.Detail,
            Instance = validation.Instance,
            Extensions = new Dictionary<string, object?>(validation.Extensions) { [ProblemFields.Errors] = errors },
        };
    }

    /// <summary>Turns Items[0].ItemCount into /items/0/itemCount.</summary>
    private static string ToPointer(string field) =>
        string.Concat(field
            .Split(_pathSeparators, StringSplitOptions.RemoveEmptyEntries)
            .Select(part => $"/{JsonNamingPolicy.CamelCase.ConvertName(part)}"));
}
