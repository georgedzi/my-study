using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.QuestionBodies;
using TechKnowledgeTester.Models.QuestionBodies.Matching;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>grading.md "Cross-field rules" for matching.</summary>
public sealed class MatchingRulesTests
{
    [Fact]
    public void EachLeftItemPairedOnceIsValidEvenWithSpareRightItems() => Assert.Empty(Check(["l1", "l2"], ["r1", "r2", "r3"], ("l1", "r2"), ("l2", "r1")));

    [Fact]
    public void AnIdMayBeUsedOnBothSides() => Assert.Empty(Check(["1", "2"], ["1", "2"], ("1", "2"), ("2", "1")));

    [Fact]
    public void DuplicateIdsAreRefusedOnEachSide()
    {
        var errors = Check(["l1", "l1"], ["r1", "r1"], ("l1", "r1"));

        Assert.Equal(
            [(ErrorCodes.DuplicateId, "/content/left/1/id"), (ErrorCodes.DuplicateId, "/content/right/1/id")],
            errors.Select(error => (error.Code, error.Path)));
    }

    [Fact]
    public void ALeftItemInNoPairIsRefused() => AssertOnePairError(Check(["l1", "l2"], ["r1", "r2"], ("l1", "r1")), "/answer/pairs");

    [Fact]
    public void ALeftItemInTwoPairsIsRefused() =>
        AssertOnePairError(Check(["l1", "l2"], ["r1", "r2", "r3"], ("l1", "r1"), ("l2", "r2"), ("l1", "r3")), "/answer/pairs/2/leftId");

    [Fact]
    public void ARightItemUsedTwiceIsRefused() =>
        AssertOnePairError(Check(["l1", "l2"], ["r1", "r2"], ("l1", "r1"), ("l2", "r1")), "/answer/pairs/1/rightId");

    [Fact]
    public void AnUnknownIdIsRefused() =>
        AssertOnePairError(Check(["l1", "l2"], ["r1", "r2"], ("l1", "r1"), ("l2", "z")), "/answer/pairs/1/rightId");

    [Fact]
    public void DuplicateRightTextsAreRefused()
    {
        var content = Content(["l1", "l2"], ["r1", "r2"]);
        content = content with { Right = [content.Right[0], content.Right[1] with { Text = content.Right[0].Text }] };

        var error = Assert.Single(new MatchingRule().Check(content, Answer(("l1", "r1"), ("l2", "r2"))));

        Assert.Equal((ErrorCodes.DuplicateText, "/content/right/1/text"), (error.Code, error.Path));
    }

    private static void AssertOnePairError(List<ValidationError> errors, string path)
    {
        var error = Assert.Single(errors);
        Assert.Equal((ErrorCodes.PairMismatch, path), (error.Code, error.Path));
    }

    private static List<ValidationError> Check(string[] left, string[] right, params (string Left, string Right)[] pairs) =>
        new MatchingRule().Check(Content(left, right), Answer(pairs)).ToList();

    private static MatchingContent Content(string[] left, string[] right) => new() { Left = Items(left), Right = Items(right) };

    private static MatchingAnswer Answer(params (string Left, string Right)[] pairs) =>
        new() { Pairs = [.. pairs.Select(pair => new MatchingPair { LeftId = pair.Left, RightId = pair.Right })] };

    /// <summary>Texts differ by position, so tests about ids do not also have duplicate texts.</summary>
    private static List<QuestionItem> Items(string[] ids) => ids.Select((id, index) => new QuestionItem { Id = id, Text = $"Text {index}" }).ToList();
}
