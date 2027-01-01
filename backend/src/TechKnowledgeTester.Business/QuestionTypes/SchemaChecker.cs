using System.Text.Json;
using Json.Schema;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>Checks a question against the schema of its type.</summary>
public sealed class SchemaChecker(QuestionTypeCatalog catalog)
{
    private static readonly EvaluationOptions _evaluationOptions = new() { OutputFormat = OutputFormat.List };

    private readonly Dictionary<QuestionType, JsonSchema> _schemas = catalog.All.ToDictionary(info => info.Type, Build);

    public IReadOnlyList<ValidationError> Check(QuestionType type, JsonElement question)
    {
        var results = _schemas[type].Evaluate(question, _evaluationOptions);
        if (results.IsValid)
        {
            return [];
        }

        var translator = new SchemaErrorTranslator(catalog.Get(type).Schema, question);
        return [.. (results.Details ?? []).Prepend(results).SelectMany(translator.Translate).Distinct()];
    }

    /// <summary>Each schema gets its own registry, because the library's default one is shared by the whole process.</summary>
    private static JsonSchema Build(QuestionTypeInfo info) =>
        JsonSchema.Build(info.Schema, new BuildOptions { SchemaRegistry = new SchemaRegistry() });
}
