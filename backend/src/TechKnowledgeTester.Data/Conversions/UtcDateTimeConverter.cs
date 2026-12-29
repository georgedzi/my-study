using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TechKnowledgeTester.Data.Conversions;

/// <summary>
/// datetime2 does not record the time zone, so only UTC is accepted, and dates are marked as UTC when read.
/// </summary>
internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => RequireUtc(value),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
{
    private static DateTime RequireUtc(DateTime value) =>
        value.Kind == DateTimeKind.Utc
            ? value
            : throw new ArgumentException($"Dates are stored in UTC, but this one is {value.Kind}.", nameof(value));
}
