using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies;
using TechKnowledgeTester.Models.QuestionBodies.Matching;

namespace TechKnowledgeTester.Business.QuestionTypes;

public sealed class MatchingRule : CrossFieldRule<MatchingContent, MatchingAnswer>
{
    public override QuestionType Type => QuestionType.Matching;

    public override IEnumerable<ValidationError> Check(MatchingContent content, MatchingAnswer answer) =>
    [
        .. ItemChecks.FindDuplicateIds(content.Left, "/content/left"),
        .. ItemChecks.FindDuplicateIds(content.Right, "/content/right"),
        .. ItemChecks.FindDuplicateTexts(content.Right, "/content/right"),
        .. CheckSide(content.Left, answer.Pairs.Select(pair => pair.LeftId), "leftId"),
        .. CheckSide(content.Right, answer.Pairs.Select(pair => pair.RightId), "rightId"),
        .. FindUnpaired(content.Left, answer.Pairs),
    ];

    /// <summary>Each id in the pairs must exist on its side, and be used once.</summary>
    private static IEnumerable<ValidationError> CheckSide(IReadOnlyList<QuestionItem> items, IEnumerable<string> pairedIds, string field)
    {
        var used = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (index, id) in pairedIds.Index())
        {
            var path = $"/answer/pairs/{index}/{field}";
            if (items.All(item => item.Id != id))
            {
                yield return Error(path, $"\"{id}\" is not an item id on this side. Use one of: {ItemChecks.ListIds(items)}.");
            }
            else if (!used.Add(id))
            {
                yield return Error(path, $"\"{id}\" is already in a pair. Use each item once.");
            }
        }
    }

    private static IEnumerable<ValidationError> FindUnpaired(IReadOnlyList<QuestionItem> left, IReadOnlyList<MatchingPair> pairs)
    {
        var unpaired = left.Select(item => item.Id).Except(pairs.Select(pair => pair.LeftId)).ToList();
        if (unpaired.Count > 0)
        {
            yield return Error("/answer/pairs", $"Every left item needs a pair. Missing: {string.Join(", ", unpaired)}.");
        }
    }

    private static ValidationError Error(string path, string message) => new(ErrorCodes.PairMismatch, path, message);
}
