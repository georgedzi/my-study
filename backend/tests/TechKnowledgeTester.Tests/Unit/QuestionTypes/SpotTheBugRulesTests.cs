using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.QuestionBodies.SpotTheBug;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>grading.md "Cross-field rules" for spot-the-bug.</summary>
public sealed class SpotTheBugRulesTests
{
    [Theory]
    [InlineData("a\nb\nc")]
    [InlineData("a\r\nb\r\nc")]
    public void LinesInTheCodeAreValid(string code) => Assert.Empty(Check(code, 1, 3));

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void ALineOutsideTheCodeIsRefused(int line) => AssertSecondLineRefused(Check("a\nb\nc", 1, line));

    [Fact]
    public void ABlankLineIsRefused() => AssertSecondLineRefused(Check("a\n  \nc", 1, 2));

    private static void AssertSecondLineRefused(List<ValidationError> errors)
    {
        var error = Assert.Single(errors);
        Assert.Equal((ErrorCodes.LineOutOfRange, "/answer/lines/1"), (error.Code, error.Path));
    }

    private static List<ValidationError> Check(string code, params int[] lines) =>
        new SpotTheBugRule().Check(
            new SpotTheBugContent { Language = "java", Code = code },
            new SpotTheBugAnswer { Lines = lines }).ToList();
}
