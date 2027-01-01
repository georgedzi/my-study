using System.Text.Json;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>
/// Finds text containing half of a character, such as an emoji cut in two. It is valid JSON, but reading it throws.
/// </summary>
internal static class BrokenTextFinder
{
    /// <summary>Returns the JSON Pointer of each broken text, or of the object that has a broken field name.</summary>
    public static IEnumerable<string> Find(JsonElement element, string path = "") => element.ValueKind switch
    {
        JsonValueKind.String => CanRead(element.GetString) ? [] : [path],
        JsonValueKind.Array => element.EnumerateArray().Index().SelectMany(entry => Find(entry.Item, $"{path}/{entry.Index}")),
        JsonValueKind.Object => element.EnumerateObject().SelectMany(property =>
            CanRead(() => property.Name) ? Find(property.Value, $"{path}/{property.Name}") : [path]),
        _ => [],
    };

    private static bool CanRead(Func<string?> read)
    {
        try
        {
            read();
            return true;
        }
        catch (InvalidOperationException)
        {
            // System.Text.Json has no other way to ask.
            return false;
        }
    }
}
