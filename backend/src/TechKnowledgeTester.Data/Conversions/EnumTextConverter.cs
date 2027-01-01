using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Data.Conversions;

/// <summary>Stores an enumeration as its text value, so the database and the API use the same values.</summary>
internal sealed class EnumTextConverter<TEnum>() : ValueConverter<TEnum, string>(value => EnumText.Get(value), text => EnumText.Parse<TEnum>(text))
    where TEnum : struct, Enum;
