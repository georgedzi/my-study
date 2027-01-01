using System.Text.Json;
using TechKnowledgeTester.Business.Results;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>The one check that every question passes before it is stored, wherever it came from.</summary>
public interface IQuestionValidator
{
    /// <summary>Returns every error found in a question of the shape in grading.md, or an empty list.</summary>
    IReadOnlyList<ValidationError> Validate(JsonElement question);
}
