using System.Text.Json;
using System.Text.Json.Serialization;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Tests.Unit.Models;

/// <summary>
/// The text values in data-model.md are stored in the database and sent through the API,
/// so each must stay the same even if a member is renamed.
/// </summary>
public sealed class EnumTextTests
{
    private static readonly JsonSerializerOptions _options = new() { Converters = { new JsonStringEnumConverter() } };

    public static TheoryData<Type, string[]> TextValues => new()
    {
        {
            typeof(QuestionType),
            [
                "multiple-choice", "fill-in-code", "multiple-select", "true-false", "predict-output",
                "spot-the-bug", "order-code", "matching", "short-answer", "fix-code",
            ]
        },
        { typeof(Difficulty), ["easy", "medium", "hard"] },
        { typeof(SourceKind), ["text", "file", "url", "image", "ai", "manual", "starter"] },
        { typeof(SourceStatus), ["ready", "failed"] },
        { typeof(TestOrigin), ["bank", "ai"] },
        { typeof(AttemptStatus), ["in-progress", "submitted", "abandoned"] },
        { typeof(GradedBy), ["auto", "self", "claude"] },
        { typeof(ImportStatus), ["in-review", "completed", "discarded"] },
        { typeof(ClaudeRequestKind), ["generate-test", "propose-questions", "read-screenshots", "grade-answers"] },
        { typeof(ClaudeRequestStatus), ["waiting", "completed", "cancelled"] },
    };

    [Theory]
    [MemberData(nameof(TextValues))]
    public void MembersHaveTheTextValuesInTheDataModel(Type enumType, string[] expected)
    {
        var actual = Enum.GetValues(enumType).Cast<object>()
            .Select(value => JsonSerializer.SerializeToElement(value, enumType, _options).GetString());

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(TextValues))]
    public void TextValuesReadBackAsTheSameMember(Type enumType, string[] texts)
    {
        var actual = texts.Select(text => JsonSerializer.Deserialize(JsonSerializer.Serialize(text), enumType, _options));

        Assert.Equal(Enum.GetValues(enumType).Cast<object>(), actual);
    }
}
