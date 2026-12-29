using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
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

namespace TechKnowledgeTester.Tests.Unit.Models;

/// <summary>
/// The records must match the shapes in contracts/question-types/ and grading.md "Responses and grading".
/// Reading refuses unknown properties, so a field the record lacks fails the test.
/// </summary>
public sealed class QuestionBodyJsonTests
{
    private static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    /// <summary>Each shape with every property the schema allows.</summary>
    public static TheoryData<Type, string> FullShapes => new()
    {
        { typeof(MultipleChoiceContent), """{ "code": { "language": "java", "text": "int x;" }, "options": [{ "id": "a", "text": "const" }, { "id": "b", "text": "let" }] }""" },
        { typeof(MultipleChoiceAnswer), """{ "optionId": "a" }""" },
        { typeof(MultipleChoiceResponse), """{ "optionId": "a" }""" },
        { typeof(MultipleSelectContent), """{ "code": { "language": "java", "text": "int x;" }, "options": [{ "id": "a", "text": "int" }, { "id": "b", "text": "String" }] }""" },
        { typeof(MultipleSelectAnswer), """{ "optionIds": ["a", "c"] }""" },
        { typeof(MultipleSelectResponse), """{ "optionIds": ["a", "c"] }""" },
        { typeof(TrueFalseContent), """{ "code": { "language": "java", "text": "int x;" } }""" },
        { typeof(TrueFalseAnswer), """{ "value": true }""" },
        { typeof(TrueFalseResponse), """{ "value": false }""" },
        { typeof(FillInCodeContent), """{ "language": "typescript", "template": "const count = ___1___(0);" }""" },
        { typeof(FillInCodeAnswer), """{ "blanks": [{ "number": 1, "accepted": ["signal", "computed"] }] }""" },
        { typeof(FillInCodeResponse), """{ "blanks": [{ "number": 1, "text": "signal" }] }""" },
        { typeof(PredictOutputContent), """{ "language": "java", "code": "print(0);" }""" },
        { typeof(PredictOutputAnswer), """{ "output": "0\n1\n2" }""" },
        { typeof(PredictOutputResponse), """{ "output": "0\n1\n2" }""" },
        { typeof(SpotTheBugContent), """{ "language": "java", "code": "a[3] = 4;" }""" },
        { typeof(SpotTheBugAnswer), """{ "lines": [3] }""" },
        { typeof(SpotTheBugResponse), """{ "lines": [1, 3] }""" },
        { typeof(OrderCodeContent), """{ "language": "java", "items": [{ "id": "a", "text": "print(x);" }, { "id": "b", "text": "int x = 5;" }] }""" },
        { typeof(OrderCodeAnswer), """{ "order": ["b", "a"] }""" },
        { typeof(OrderCodeResponse), """{ "order": ["b", "a"] }""" },
        { typeof(MatchingContent), """{ "left": [{ "id": "l1", "text": "Pipe" }], "right": [{ "id": "r1", "text": "Controls navigation" }] }""" },
        { typeof(MatchingAnswer), """{ "pairs": [{ "leftId": "l1", "rightId": "r2" }] }""" },
        { typeof(MatchingResponse), """{ "pairs": [{ "leftId": "l1", "rightId": "r2" }] }""" },
        { typeof(ShortAnswerContent), """{ "code": { "language": "java", "text": "int x;" } }""" },
        { typeof(ShortAnswerAnswer), """{ "modelAnswer": "A pattern.", "keyPoints": ["Supplied from outside"] }""" },
        { typeof(ShortAnswerResponse), """{ "text": "A pattern." }""" },
        { typeof(FixCodeContent), """{ "language": "java", "code": "if (a == b) { }" }""" },
        { typeof(FixCodeAnswer), """{ "modelAnswer": "if (a.equals(b)) { }", "keyPoints": ["Compares with equals"] }""" },
        { typeof(FixCodeResponse), """{ "code": "if (a.equals(b)) { }" }""" },
    };

    /// <summary>
    /// Shapes with the optional properties left out. They must stay out when written, because the schemas reject null.
    /// </summary>
    public static TheoryData<Type, string> ShapesWithoutOptionalProperties => new()
    {
        { typeof(MultipleChoiceContent), """{ "options": [{ "id": "a", "text": "const" }] }""" },
        { typeof(MultipleSelectContent), """{ "options": [{ "id": "a", "text": "int" }] }""" },
        { typeof(TrueFalseContent), "{}" },
        { typeof(OrderCodeContent), """{ "items": [{ "id": "a", "text": "print(x);" }] }""" },
        { typeof(ShortAnswerContent), "{}" },
        { typeof(ShortAnswerAnswer), """{ "modelAnswer": "A pattern." }""" },
        { typeof(FixCodeAnswer), """{ "modelAnswer": "if (a.equals(b)) { }" }""" },
    };

    /// <summary>Types whose every property is optional, so an empty object is valid.</summary>
    private static readonly Type[] _allOptional = [typeof(TrueFalseContent), typeof(ShortAnswerContent)];

    public static TheoryData<Type> TypesWithRequiredProperties =>
        new(FullShapes.Select(row => row.Data.Item1).Except(_allOptional));

    [Theory]
    [MemberData(nameof(FullShapes))]
    [MemberData(nameof(ShapesWithoutOptionalProperties))]
    public void ShapeIsUnchangedAfterReadingAndWriting(Type type, string json)
    {
        var value = JsonSerializer.Deserialize(json, type, _options);
        var written = JsonSerializer.SerializeToNode(value, type, _options);

        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(json), written), $"Expected {json} but got {written?.ToJsonString()}");
    }

    [Theory]
    [MemberData(nameof(TypesWithRequiredProperties))]
    public void MissingRequiredPropertyIsRefused(Type type)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize("{}", type, _options));
    }
}
