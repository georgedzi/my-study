using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies.OrderCode;

namespace TechKnowledgeTester.Business.QuestionTypes;

public sealed class OrderCodeRule : CrossFieldRule<OrderCodeContent, OrderCodeAnswer>
{
    public override QuestionType Type => QuestionType.OrderCode;

    public override IEnumerable<ValidationError> Check(OrderCodeContent content, OrderCodeAnswer answer)
    {
        foreach (var error in ItemChecks.FindDuplicateIds(content.Items, "/content/items"))
        {
            yield return error;
        }

        var itemIds = content.Items.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        var ordered = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (index, id) in answer.Order.Index())
        {
            if (!itemIds.Contains(id))
            {
                yield return Error($"/answer/order/{index}", $"\"{id}\" is not an item id. Use each of these once: {ItemChecks.ListIds(content.Items)}.");
            }
            else if (!ordered.Add(id))
            {
                yield return Error($"/answer/order/{index}", $"\"{id}\" is already in the order. Use each id once.");
            }
        }

        var missing = itemIds.Except(ordered).ToList();
        if (missing.Count > 0)
        {
            yield return Error("/answer/order", $"The order must contain every item id. Missing: {string.Join(", ", missing)}.");
        }
    }

    private static ValidationError Error(string path, string message) => new(ErrorCodes.OrderMismatch, path, message);
}
