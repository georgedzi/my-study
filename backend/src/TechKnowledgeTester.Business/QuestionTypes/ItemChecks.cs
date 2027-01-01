using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.QuestionBodies;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>Checks on options and other listed items, shared by several rules.</summary>
internal static class ItemChecks
{
    public static IEnumerable<ValidationError> FindDuplicateIds(IReadOnlyList<QuestionItem> items, string path) =>
        FindRepeats(items.Select(item => item.Id)).Select(repeat => new ValidationError(
            ErrorCodes.DuplicateId,
            $"{path}/{repeat.Index}/id",
            $"The id \"{repeat.Text}\" is already used. Give each item its own id."));

    /// <summary>Spaces at the ends are ignored, because the learner cannot see them.</summary>
    public static IEnumerable<ValidationError> FindDuplicateTexts(IReadOnlyList<QuestionItem> items, string path) =>
        FindRepeats(items.Select(item => item.Text.Trim())).Select(repeat => new ValidationError(
            ErrorCodes.DuplicateText,
            $"{path}/{repeat.Index}/text",
            $"The text \"{repeat.Text}\" is already used. Give each item a different text."));

    public static IEnumerable<ValidationError> FindUnknownOption(string optionId, IReadOnlyList<QuestionItem> options, string path)
    {
        if (options.All(option => option.Id != optionId))
        {
            yield return new ValidationError(
                ErrorCodes.UnknownOption,
                path,
                $"\"{optionId}\" is not an option id. Use one of: {ListIds(options)}.");
        }
    }

    public static string ListIds(IEnumerable<QuestionItem> items) => string.Join(", ", items.Select(item => item.Id).Distinct());

    /// <summary>Finds each text that has appeared earlier in the list.</summary>
    private static IEnumerable<(int Index, string Text)> FindRepeats(IEnumerable<string> texts)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        return texts.Index().Where(entry => !seen.Add(entry.Item)).ToList();
    }
}
