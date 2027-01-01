using System.Text.Json;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies;

namespace TechKnowledgeTester.Business.QuestionTypes;

public sealed class QuestionValidator(
    QuestionTypeCatalog catalog,
    SchemaChecker schemaChecker,
    IEnumerable<ICrossFieldRule> rules) : IQuestionValidator
{
    private const string TypePath = "/type";
    private const string PromptPath = "/prompt";
    private const int PromptLimit = 4000;

    private readonly Dictionary<QuestionType, ICrossFieldRule> _rules = rules.ToDictionary(rule => rule.Type);

    public IReadOnlyList<ValidationError> Validate(JsonElement question)
    {
        if (question.ValueKind != JsonValueKind.Object)
        {
            return [SchemaError(string.Empty, "A question must be a JSON object.")];
        }

        var broken = BrokenTextFinder.Find(question).ToList();
        if (broken.Count > 0)
        {
            return [.. broken.Select(path => SchemaError(path, "This contains a broken character. Type or paste the text again."))];
        }

        if (FindType(question) is not { } type)
        {
            return [SchemaError(TypePath, $"Use one of: {string.Join(", ", catalog.All.Select(info => info.Name))}.")];
        }

        var errors = schemaChecker.Check(type, question).ToList();
        if (IsPromptTooLongToStore(question) && errors.All(error => error.Path != PromptPath))
        {
            errors.Add(SchemaError(PromptPath, $"Value should be at most {PromptLimit} characters. An emoji counts as two or more."));
        }

        // The rule can still run when only fields outside the body are wrong, so all errors are reported at once.
        if (!errors.Any(error => IsInBody(error.Path)))
        {
            errors.AddRange(CheckBody(type, question));
        }

        return errors;
    }

    private static QuestionType? FindType(JsonElement question) =>
        question.TryGetProperty("type", out var name)
        && name.ValueKind == JsonValueKind.String
        && EnumText.TryParse<QuestionType>(name.GetString(), out var type)
            ? type
            : null;

    /// <summary>The schema counts an emoji as one character, but the database column does not.</summary>
    private static bool IsPromptTooLongToStore(JsonElement question) =>
        question.TryGetProperty("prompt", out var prompt)
        && prompt.ValueKind == JsonValueKind.String
        && prompt.GetString()!.Length > PromptLimit;

    private static bool IsInBody(string path) =>
        path.StartsWith("/content", StringComparison.Ordinal) || path.StartsWith("/answer", StringComparison.Ordinal);

    private IEnumerable<ValidationError> CheckBody(QuestionType type, JsonElement question)
    {
        QuestionBody body;
        try
        {
            body = QuestionBodySerializer.Read(type, question);
        }
        catch (JsonException exception)
        {
            // JSON Schema accepts whole numbers such as 3.0 or 99999999999, which cannot be read as an int.
            return [SchemaError(ToPointer(exception.Path), "This value cannot be read. Write whole numbers without a decimal point.")];
        }

        return _rules.TryGetValue(type, out var rule) ? rule.Check(body) : [];
    }

    /// <summary>Turns the serializer's $.answer.lines[0] into /answer/lines/0.</summary>
    private static string ToPointer(string? path) =>
        (path ?? string.Empty).TrimStart('$').Replace('.', '/').Replace('[', '/').Replace("]", string.Empty, StringComparison.Ordinal);

    private static ValidationError SchemaError(string path, string message) => new(ErrorCodes.Schema, path, message);
}
