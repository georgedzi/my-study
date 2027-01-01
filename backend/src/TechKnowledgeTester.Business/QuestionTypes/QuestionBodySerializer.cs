using System.Text.Encodings.Web;
using System.Text.Json;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies;
using TechKnowledgeTester.Models.QuestionBodies.FillInCode;
using TechKnowledgeTester.Models.QuestionBodies.FixCode;
using TechKnowledgeTester.Models.QuestionBodies.Matching;
using TechKnowledgeTester.Models.QuestionBodies.MultipleChoice;
using TechKnowledgeTester.Models.QuestionBodies.MultipleSelect;
using TechKnowledgeTester.Models.QuestionBodies.OrderCode;
using TechKnowledgeTester.Models.QuestionBodies.PredictOutput;
using TechKnowledgeTester.Models.QuestionBodies.ShortAnswer;
using TechKnowledgeTester.Models.QuestionBodies.SpotTheBug;
using TechKnowledgeTester.Models.QuestionBodies.TrueFalse;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>Reads and writes Question.Body as the records for the question's type (research R3).</summary>
public static class QuestionBodySerializer
{
    private static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,

        // The database holds plain text, not HTML, so code such as List<String> stays readable there.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly Dictionary<QuestionType, Type> _bodyTypes = new()
    {
        [QuestionType.MultipleChoice] = typeof(TypedQuestionBody<MultipleChoiceContent, MultipleChoiceAnswer>),
        [QuestionType.FillInCode] = typeof(TypedQuestionBody<FillInCodeContent, FillInCodeAnswer>),
        [QuestionType.MultipleSelect] = typeof(TypedQuestionBody<MultipleSelectContent, MultipleSelectAnswer>),
        [QuestionType.TrueFalse] = typeof(TypedQuestionBody<TrueFalseContent, TrueFalseAnswer>),
        [QuestionType.PredictOutput] = typeof(TypedQuestionBody<PredictOutputContent, PredictOutputAnswer>),
        [QuestionType.SpotTheBug] = typeof(TypedQuestionBody<SpotTheBugContent, SpotTheBugAnswer>),
        [QuestionType.OrderCode] = typeof(TypedQuestionBody<OrderCodeContent, OrderCodeAnswer>),
        [QuestionType.Matching] = typeof(TypedQuestionBody<MatchingContent, MatchingAnswer>),
        [QuestionType.ShortAnswer] = typeof(TypedQuestionBody<ShortAnswerContent, ShortAnswerAnswer>),
        [QuestionType.FixCode] = typeof(TypedQuestionBody<FixCodeContent, FixCodeAnswer>),
    };

    /// <summary>Reads a stored body.</summary>
    /// <exception cref="JsonException">The text does not have the shape for the type.</exception>
    public static QuestionBody Read(QuestionType type, string body) =>
        (QuestionBody?)JsonSerializer.Deserialize(body, _bodyTypes[type], _options) ?? throw new JsonException("The body is null.");

    /// <summary>Reads the content and answer of a whole question. Its other fields are ignored.</summary>
    /// <exception cref="JsonException">The question does not have the shape for the type.</exception>
    public static QuestionBody Read(QuestionType type, JsonElement question) =>
        (QuestionBody?)question.Deserialize(_bodyTypes[type], _options) ?? throw new JsonException("The question is null.");

    public static string Write(QuestionBody body) => JsonSerializer.Serialize(body, body.GetType(), _options);
}
