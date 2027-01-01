using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace TechKnowledgeTester.Models.Enums;

/// <summary>
/// Converts enumerations to and from the text values given by <see cref="JsonStringEnumMemberNameAttribute"/>.
/// </summary>
public static class EnumText
{
    public static string Get<TEnum>(TEnum value)
        where TEnum : struct, Enum => Map<TEnum>.Texts[value];

    public static TEnum Parse<TEnum>(string text)
        where TEnum : struct, Enum =>
        TryParse<TEnum>(text, out var value) ? value : throw new FormatException($"\"{text}\" is not a {typeof(TEnum).Name}.");

    public static bool TryParse<TEnum>([NotNullWhen(true)] string? text, out TEnum value)
        where TEnum : struct, Enum
    {
        value = default;
        return text is not null && Map<TEnum>.Values.TryGetValue(text, out value);
    }

    /// <summary>Read by reflection once for each enumeration.</summary>
    private static class Map<TEnum>
        where TEnum : struct, Enum
    {
        public static readonly Dictionary<TEnum, string> Texts = Enum.GetValues<TEnum>().ToDictionary(value => value, ReadText);

        public static readonly Dictionary<string, TEnum> Values = Texts.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);

        private static string ReadText(TEnum value) =>
            typeof(TEnum).GetField(value.ToString())?.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name
            ?? throw new InvalidOperationException($"{typeof(TEnum).Name}.{value} has no text value.");
    }
}
