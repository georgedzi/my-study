using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TechKnowledgeTester.Data.Conversions;

/// <summary>
/// Stores an enumeration as the text given by <see cref="JsonStringEnumMemberNameAttribute"/>,
/// so the database and the API use the same values.
/// </summary>
internal sealed class EnumTextConverter<TEnum>() : ValueConverter<TEnum, string>(value => ToText(value), text => FromText(text))
    where TEnum : struct, Enum
{
    private static readonly Dictionary<TEnum, string> _texts = Enum.GetValues<TEnum>().ToDictionary(value => value, ReadText);
    private static readonly Dictionary<string, TEnum> _values = _texts.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);

    private static string ToText(TEnum value) => _texts[value];

    private static TEnum FromText(string text) => _values[text];

    private static string ReadText(TEnum value) =>
        typeof(TEnum).GetField(value.ToString())?.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name
        ?? throw new InvalidOperationException($"{typeof(TEnum).Name}.{value} has no text value.");
}
