using System.Text.Json;
using System.Text.Json.Nodes;
using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies;
using TechKnowledgeTester.Models.QuestionBodies.TrueFalse;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>Question.Body holds content and answer only, as the records for the question's type (research R3).</summary>
public sealed class QuestionBodySerializerTests(QuestionValidatorFixture fixture) : IClassFixture<QuestionValidatorFixture>
{
    [Theory]
    [MemberData(nameof(SchemaValidationTests.AllTypes), MemberType = typeof(SchemaValidationTests))]
    public void ContentAndAnswerAreUnchangedAfterWritingAndReading(QuestionType type)
    {
        var question = fixture.Example(type);
        var expected = new JsonObject { ["content"] = question["content"]!.DeepClone(), ["answer"] = question["answer"]!.DeepClone() };

        var fromQuestion = QuestionBodySerializer.Read(type, JsonSerializer.SerializeToElement(question));
        var written = QuestionBodySerializer.Write(fromQuestion);
        var rewritten = QuestionBodySerializer.Write(QuestionBodySerializer.Read(type, written));

        Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(written)), written);
        Assert.Equal(written, rewritten);
    }

    [Fact]
    public void TheRecordsAreThoseOfTheType()
    {
        var body = QuestionBodySerializer.Read(QuestionType.TrueFalse, """{ "content": {}, "answer": { "value": true } }""");

        Assert.True(Assert.IsType<TypedQuestionBody<TrueFalseContent, TrueFalseAnswer>>(body).Answer.Value);
    }

    [Fact]
    public void CodeStaysReadableInTheDatabase()
    {
        const string body = """{"content":{"language":"java","code":"List<String> é = a && b;"},"answer":{"output":"'x'"}}""";

        Assert.Equal(body, QuestionBodySerializer.Write(QuestionBodySerializer.Read(QuestionType.PredictOutput, body)));
    }

    [Theory]
    [InlineData("""{ "content": {} }""")]
    [InlineData("""{ "content": {}, "answer": null }""")]
    [InlineData("""{ "content": { "language": null, "code": "x" }, "answer": { "output": "1" } }""")]
    public void MissingOrNullPartsAreRefused(string body)
    {
        Assert.Throws<JsonException>(() => QuestionBodySerializer.Read(QuestionType.PredictOutput, body));
    }
}
