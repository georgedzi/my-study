using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.QuestionBodies;
using TechKnowledgeTester.Models.QuestionBodies.OrderCode;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>grading.md "Cross-field rules" for order-code.</summary>
public sealed class OrderCodeRulesTests
{
    [Fact]
    public void AnOrderWithEveryIdOnceIsValid() => Assert.Empty(Check(["a", "b", "c"], "c", "a", "b"));

    [Fact]
    public void DuplicateIdsAreRefused() => AssertOneError(Check(["a", "b", "b"], "a", "b"), ErrorCodes.DuplicateId, "/content/items/2/id");

    [Fact]
    public void AMissingIdIsRefused() => AssertOneError(Check(["a", "b"], "a"), ErrorCodes.OrderMismatch, "/answer/order");

    [Fact]
    public void ARepeatedIdIsRefused() => AssertOneError(Check(["a", "b"], "a", "b", "a"), ErrorCodes.OrderMismatch, "/answer/order/2");

    [Fact]
    public void AnUnknownIdIsRefused() => AssertOneError(Check(["a", "b"], "a", "b", "z"), ErrorCodes.OrderMismatch, "/answer/order/2");

    private static void AssertOneError(List<ValidationError> errors, string code, string path)
    {
        var error = Assert.Single(errors);
        Assert.Equal((code, path), (error.Code, error.Path));
    }

    /// <summary>All items have the same text, because identical lines are allowed.</summary>
    private static List<ValidationError> Check(string[] ids, params string[] order) =>
        new OrderCodeRule().Check(
            new OrderCodeContent { Items = [.. ids.Select(id => new QuestionItem { Id = id, Text = "}" })] },
            new OrderCodeAnswer { Order = order }).ToList();
}
