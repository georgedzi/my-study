using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.QuestionBodies;
using TechKnowledgeTester.Models.QuestionBodies.MultipleSelect;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>grading.md "Cross-field rules" for multiple-select.</summary>
public sealed class MultipleSelectRulesTests
{
    [Fact]
    public void DistinctOptionsAndKnownAnswersAreValid() => Assert.Empty(Check(["a", "b"], ("a", "int"), ("b", "boolean")));

    [Fact]
    public void DuplicateIdsAndTextsAreRefused()
    {
        var errors = Check(["a"], ("a", "int"), ("a", "boolean"), ("b", "int"));

        Assert.Equal(
            [(ErrorCodes.DuplicateId, "/content/options/1/id"), (ErrorCodes.DuplicateText, "/content/options/2/text")],
            errors.Select(error => (error.Code, error.Path)));
    }

    [Fact]
    public void EveryUnknownOptionIsReported()
    {
        var errors = Check(["x", "a", "y"], ("a", "int"), ("b", "boolean"));

        Assert.Equal(
            [(ErrorCodes.UnknownOption, "/answer/optionIds/0"), (ErrorCodes.UnknownOption, "/answer/optionIds/2")],
            errors.Select(error => (error.Code, error.Path)));
    }

    private static List<ValidationError> Check(string[] answers, params (string Id, string Text)[] options) =>
        new MultipleSelectRule().Check(
            new MultipleSelectContent { Options = [.. options.Select(option => new QuestionItem { Id = option.Id, Text = option.Text })] },
            new MultipleSelectAnswer { OptionIds = answers }).ToList();
}
