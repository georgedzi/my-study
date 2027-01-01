using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.QuestionBodies.FillInCode;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>grading.md "Cross-field rules" for fill-in-code.</summary>
public sealed class FillInCodeRulesTests
{
    [Fact]
    public void MarkersThatMatchTheBlanksAreValidInAnyOrder() => Assert.Empty(Check("___2___ = ___10___(___1___)", 1, 2, 10));

    [Fact]
    public void ADuplicateMarkerIsRefused() => AssertOneError(Check("___1___ + ___1___", 1), "/content/template");

    [Fact]
    public void AMarkerWithoutABlankIsRefused() => AssertOneError(Check("___1___ + ___2___", 1), "/answer/blanks");

    [Fact]
    public void ABlankWithoutAMarkerIsRefused() => AssertOneError(Check("___1___", 1, 2), "/answer/blanks/1/number");

    [Fact]
    public void ABlankNumberUsedTwiceIsRefused() => AssertOneError(Check("___1___", 1, 1), "/answer/blanks/1/number");

    private static void AssertOneError(List<ValidationError> errors, string path)
    {
        var error = Assert.Single(errors);
        Assert.Equal((ErrorCodes.BlankMismatch, path), (error.Code, error.Path));
    }

    private static List<ValidationError> Check(string template, params int[] blanks) =>
        new FillInCodeRule().Check(
            new FillInCodeContent { Language = "java", Template = template },
            new FillInCodeAnswer { Blanks = [.. blanks.Select(number => new AcceptedBlank { Number = number, Accepted = ["x"] })] }).ToList();
}
