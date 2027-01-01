using System.Text.Json;
using Json.Schema;
using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>
/// Turns the schema library's findings into errors that name the right field and say how to fix it.
/// The library reports a missing field on its parent, does not list allowed values, and also reports
/// valid fields as unknown when another field is wrong.
/// </summary>
internal sealed class SchemaErrorTranslator(JsonElement schema, JsonElement question)
{
    // The library reports a field that is not allowed under an empty keyword.
    private const string NotAllowed = "";
    private const string Reference = "$ref";
    private const string NotBlankPattern = @"\S";

    private static readonly HashSet<string> _questionFields =
        ["/type", "/prompt", "/content", "/answer", "/explanation", "/difficulty"];

    public IEnumerable<ValidationError> Translate(EvaluationResults result)
    {
        if (result.Errors is null)
        {
            return [];
        }

        var path = result.InstanceLocation.ToString();
        var rules = FindRules(result.EvaluationPath.ToString());
        return result.Errors.SelectMany(error => Translate(error.Key, error.Value, path, rules, result.Errors));
    }

    private IEnumerable<ValidationError> Translate(
        string keyword,
        string libraryMessage,
        string path,
        JsonElement? rules,
        IReadOnlyDictionary<string, string> allErrors)
    {
        if (keyword == NotAllowed)
        {
            return _questionFields.Contains(path) ? [] : [Error(path, "This field is not allowed. Remove it.")];
        }

        if (rules is not { ValueKind: JsonValueKind.Object } found || !found.TryGetProperty(keyword, out var rule))
        {
            return [Error(path, libraryMessage)];
        }

        return keyword switch
        {
            "required" => FindMissing(rule, path),
            "enum" => [Error(path, $"Use one of: {string.Join(", ", rule.EnumerateArray())}.")],
            "uniqueItems" => [Error(path, "This must not contain the same entry twice.")],
            "const" => [Error(path, $"This must be \"{rule}\".")],

            // An empty text already breaks minLength, so its pattern adds nothing.
            "pattern" when rule.GetString() == NotBlankPattern => allErrors.ContainsKey("minLength") ? [] : [Error(path, "This must not be blank.")],
            "pattern" => [Error(path, DescribePattern(rule, found))],
            _ => [Error(path, $"{libraryMessage}.")],
        };
    }

    /// <summary>
    /// Finds the part of the schema that was broken. The evaluation path is used because the library's
    /// schema location is wrong inside lists. The path names "items" twice for the entries of a list.
    /// </summary>
    private JsonElement? FindRules(string evaluationPath)
    {
        var parts = evaluationPath.Replace("/items/items", "/items", StringComparison.Ordinal).Split($"/{Reference}");
        var rules = Find(schema, parts[0]);
        foreach (var part in parts.Skip(1))
        {
            if (rules is not { } referring || !referring.TryGetProperty(Reference, out var target))
            {
                return null;
            }

            rules = Find(schema, target.GetString()!.TrimStart('#') + part);
        }

        return rules;
    }

    private IEnumerable<ValidationError> FindMissing(JsonElement required, string path)
    {
        var parent = Find(question, path);
        return required.EnumerateArray()
            .Select(name => name.GetString()!)
            .Where(name => parent?.TryGetProperty(name, out _) == false)
            .Select(name => Error($"{path}/{name}", "This field is required."));
    }

    private static string DescribePattern(JsonElement pattern, JsonElement rules)
    {
        var message = $"This must match the pattern {pattern}.";
        return rules.TryGetProperty("description", out var description) ? $"{message} {description}" : message;
    }

    /// <summary>Follows a JSON Pointer. None of the names in the schemas or questions need its escapes.</summary>
    private static JsonElement? Find(JsonElement root, string pointer)
    {
        var current = root;
        foreach (var segment in pointer.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.ValueKind == JsonValueKind.Object && current.TryGetProperty(segment, out var property))
            {
                current = property;
            }
            else if (current.ValueKind == JsonValueKind.Array && int.TryParse(segment, out var index) && index < current.GetArrayLength())
            {
                current = current[index];
            }
            else
            {
                return null;
            }
        }

        return current;
    }

    private static ValidationError Error(string path, string message) => new(ErrorCodes.Schema, path, message);
}
