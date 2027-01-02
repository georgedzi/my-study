using System.Text.Json;

namespace TechKnowledgeTester.Api.Contracts.QuestionTypes;

/// <param name="Name">The type's text value, such as multiple-choice.</param>
/// <param name="Schema">The JSON Schema of a question of this type, with an example.</param>
public sealed record QuestionTypeResponse(string Name, JsonElement Schema);
