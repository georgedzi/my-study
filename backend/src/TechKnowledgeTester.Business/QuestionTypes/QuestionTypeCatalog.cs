using System.Text.Json;
using System.Text.Json.Nodes;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>Every question type with its schema and example, read once from the embedded schema files.</summary>
public sealed class QuestionTypeCatalog
{
    private const string CommonFile = "common.schema.json";
    private const string Definitions = "$defs";

    private readonly Dictionary<QuestionType, QuestionTypeInfo> _byType;

    public QuestionTypeCatalog()
    {
        var definitions = JsonNode.Parse(ReadFile(CommonFile))![Definitions]!;
        All = [.. Enum.GetValues<QuestionType>().Select(type => Load(type, definitions))];
        _byType = All.ToDictionary(info => info.Type);
    }

    public IReadOnlyList<QuestionTypeInfo> All { get; }

    public QuestionTypeInfo Get(QuestionType type) => _byType[type];

    /// <summary>Finds a type by its text value, or returns null.</summary>
    public QuestionTypeInfo? Find(string name) => EnumText.TryParse<QuestionType>(name, out var type) ? Get(type) : null;

    /// <summary>
    /// Copies the shared definitions into the schema, so that whoever receives it, such as Claude,
    /// does not need a second file.
    /// </summary>
    private static QuestionTypeInfo Load(QuestionType type, JsonNode definitions)
    {
        var name = EnumText.Get(type);
        var text = ReadFile($"{name}.schema.json").Replace($"{CommonFile}#/", "#/", StringComparison.Ordinal);
        var node = JsonNode.Parse(text)!;
        node[Definitions] = definitions.DeepClone();
        var schema = JsonSerializer.SerializeToElement(node);
        return new QuestionTypeInfo(type, name, schema, schema.GetProperty("examples")[0]);
    }

    private static string ReadFile(string fileName)
    {
        using var stream = typeof(QuestionTypeCatalog).Assembly.GetManifestResourceStream(fileName)
            ?? throw new InvalidOperationException($"{fileName} is not embedded in the assembly.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
