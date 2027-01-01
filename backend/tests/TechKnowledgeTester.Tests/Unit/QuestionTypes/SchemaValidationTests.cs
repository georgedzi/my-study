using System.Text.Json;
using System.Text.Json.Nodes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>What every question type has in common, checked through the validator (grading.md "Validation errors").</summary>
public sealed class SchemaValidationTests(QuestionValidatorFixture fixture) : IClassFixture<QuestionValidatorFixture>
{
    public static TheoryData<QuestionType> AllTypes => new(Enum.GetValues<QuestionType>());

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void TheSchemasOwnExampleIsValid(QuestionType type)
    {
        Assert.Empty(fixture.Validate(fixture.Example(type)));
    }

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void AMissingAnswerIsReportedAtItsOwnPath(QuestionType type)
    {
        var question = fixture.Example(type);
        question.Remove("answer");

        AssertOneSchemaError(question, "/answer");
    }

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void AnEmptyPromptIsRefused(QuestionType type) => AssertPromptRefused(type, string.Empty);

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void AWhitespacePromptIsRefused(QuestionType type) => AssertPromptRefused(type, " \t\n");

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void APromptMayHave4000CharactersButNot4001(QuestionType type)
    {
        var question = fixture.Example(type);
        question["prompt"] = new string('a', 4000);
        Assert.Empty(fixture.Validate(question));

        AssertPromptRefused(type, new string('a', 4001));
    }

    [Fact]
    public void ThePromptLimitCountsCharactersAsTheDatabaseDoes()
    {
        // Each emoji takes two of the 4,000 places in nvarchar(4000).
        AssertPromptRefused(QuestionType.TrueFalse, string.Concat(Enumerable.Repeat("\U0001F600", 2001)));
    }

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void AnUnknownDifficultyIsRefusedAndTheChoicesAreListed(QuestionType type)
    {
        var question = fixture.Example(type);
        question["difficulty"] = "brutal";

        var error = AssertOneSchemaError(question, "/difficulty");
        Assert.Contains("easy, medium, hard", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnUnknownFieldIsRefusedWithoutBlamingOthers()
    {
        var question = fixture.Example(QuestionType.TrueFalse);
        question["hint"] = "Think.";
        question["difficulty"] = "brutal";

        Assert.Equal(["/difficulty", "/hint"], fixture.Validate(question).Select(error => error.Path).Order());
    }

    [Fact]
    public void AnUnknownNestedFieldIsRefused()
    {
        var question = fixture.Example(QuestionType.TrueFalse);
        question["answer"]!["reason"] = "Because.";

        AssertOneSchemaError(question, "/answer/reason");
    }

    [Theory]
    [InlineData("""{ "prompt": "Is it?" }""")]
    [InlineData("""{ "type": null }""")]
    [InlineData("""{ "type": 1 }""")]
    [InlineData("""{ "type": "essay" }""")]
    [InlineData("""{ "type": "TrueFalse" }""")]
    public void AMissingOrUnknownTypeIsRefusedAndTheChoicesAreListed(string json)
    {
        var error = AssertOneSchemaError(JsonNode.Parse(json)!, "/type");
        Assert.Contains("multiple-choice", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("\"text\"")]
    public void AQuestionThatIsNotAnObjectIsRefused(string json) => AssertOneSchemaError(JsonNode.Parse(json)!, string.Empty);

    [Fact]
    public void ErrorsFromTheSchemaAndTheRuleAreReturnedTogether()
    {
        var question = fixture.Example(QuestionType.MultipleChoice);
        question["prompt"] = string.Empty;
        question["answer"]!["optionId"] = "z";

        var errors = fixture.Validate(question);

        Assert.Equal(
            [(ErrorCodes.Schema, "/prompt"), (ErrorCodes.UnknownOption, "/answer/optionId")],
            errors.Select(error => (error.Code, error.Path)));
    }

    [Theory]
    [InlineData("3.0")]
    [InlineData("99999999999")]
    public void AWholeNumberThatCannotBeReadIsAnErrorNotAnException(string number)
    {
        // JSON Schema calls both of these integers, but neither can be read as an int.
        var question = fixture.Example(QuestionType.SpotTheBug);
        question["answer"] = JsonNode.Parse($$"""{ "lines": [{{number}}] }""");

        AssertOneSchemaError(question, "/answer/lines/0");
    }

    [Theory]
    [InlineData("""{ "accepted": ["x"] }""", "/answer/blanks/0/number")]
    [InlineData("""{ "number": 1, "accepted": ["x", "x"] }""", "/answer/blanks/0/accepted")]
    [InlineData("""{ "number": 1, "accepted": [" "] }""", "/answer/blanks/0/accepted/0")]
    public void ErrorsInsideAListAreExplainedLikeAnyOther(string blank, string path)
    {
        var question = fixture.Example(QuestionType.FillInCode);
        question["answer"] = JsonNode.Parse($$"""{ "blanks": [{{blank}}] }""");

        var error = AssertOneSchemaError(question, path);
        Assert.StartsWith("This ", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("""{ "type": "true-false", "prompt": "\ud800", "content": {}, "answer": { "value": true } }""", "/prompt")]
    [InlineData("""{ "type": "\udc00" }""", "/type")]
    [InlineData("""{ "type": "multiple-choice", "content": { "options": [{ "id": "a", "text": "\ud800" }] } }""", "/content/options/0/text")]
    [InlineData("""{ "type": "true-false", "content": { "\ud800": 1 } }""", "/content")]
    public void ABrokenCharacterIsAnErrorNotAnException(string json, string path)
    {
        // Half of an emoji, as left behind when text is cut in the middle of one.
        using var question = JsonDocument.Parse(json);

        var error = Assert.Single(fixture.Validate(question.RootElement));

        Assert.Equal((ErrorCodes.Schema, path), (error.Code, error.Path));
    }

    [Fact]
    public void TheValidatorCanBeSharedBetweenThreads()
    {
        var invalid = fixture.Example(QuestionType.Matching);
        invalid.Remove("answer");
        var valid = fixture.Example(QuestionType.Matching).ToJsonString();
        var broken = invalid.ToJsonString();

        Parallel.For(0, 200, index =>
        {
            var expected = index % 2;
            Assert.Equal(expected, fixture.Validate(JsonNode.Parse(expected == 0 ? valid : broken)!).Count);
        });
    }

    private void AssertPromptRefused(QuestionType type, string prompt)
    {
        var question = fixture.Example(type);
        question["prompt"] = prompt;
        AssertOneSchemaError(question, "/prompt");
    }

    private ValidationError AssertOneSchemaError(JsonNode question, string path)
    {
        var error = Assert.Single(fixture.Validate(question));
        Assert.Equal(ErrorCodes.Schema, error.Code);
        Assert.Equal(path, error.Path);
        Assert.NotEmpty(error.Message);
        return error;
    }
}
