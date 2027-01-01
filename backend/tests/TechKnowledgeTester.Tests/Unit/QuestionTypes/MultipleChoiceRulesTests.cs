using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.QuestionBodies;
using TechKnowledgeTester.Models.QuestionBodies.MultipleChoice;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>grading.md "Cross-field rules" for multiple-choice.</summary>
public sealed class MultipleChoiceRulesTests
{
    [Fact]
    public void DistinctOptionsAndAKnownAnswerAreValid() => Assert.Empty(Check("a", ("a", "const"), ("b", "Const")));

    [Fact]
    public void DuplicateIdsAreRefused()
    {
        var error = Assert.Single(Check("a", ("a", "const"), ("a", "let")));

        Assert.Equal((ErrorCodes.DuplicateId, "/content/options/1/id"), (error.Code, error.Path));
    }

    [Theory]
    [InlineData("const")]
    [InlineData(" const ")]
    public void DuplicateTextsAreRefused(string text)
    {
        var error = Assert.Single(Check("a", ("a", "const"), ("b", text)));

        Assert.Equal((ErrorCodes.DuplicateText, "/content/options/1/text"), (error.Code, error.Path));
    }

    [Fact]
    public void AnUnknownOptionIsRefusedAndTheChoicesAreListed()
    {
        var error = Assert.Single(Check("d", ("a", "const"), ("b", "let"), ("c", "var")));

        Assert.Equal(
            new ValidationError(ErrorCodes.UnknownOption, "/answer/optionId", "\"d\" is not an option id. Use one of: a, b, c."),
            error);
    }

    private static List<ValidationError> Check(string answer, params (string Id, string Text)[] options) =>
        new MultipleChoiceRule().Check(
            new MultipleChoiceContent { Options = [.. options.Select(option => new QuestionItem { Id = option.Id, Text = option.Text })] },
            new MultipleChoiceAnswer { OptionId = answer }).ToList();
}
