using System.Text.Json;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>A question type as the API describes it.</summary>
/// <param name="Type">The type in code.</param>
/// <param name="Name">The type's text value, such as multiple-choice.</param>
/// <param name="Schema">The JSON Schema, complete in itself.</param>
/// <param name="Example">A valid question.</param>
public sealed record QuestionTypeInfo(QuestionType Type, string Name, JsonElement Schema, JsonElement Example);
