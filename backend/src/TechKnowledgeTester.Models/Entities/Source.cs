using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>Where questions came from.</summary>
public sealed class Source
{
    public int Id { get; set; }

    public int TopicId { get; set; }

    /// <summary>Set for imported material.</summary>
    public int? ImportId { get; set; }

    public required SourceKind Kind { get; set; }

    /// <summary>File name, image name, or web address.</summary>
    public string? Reference { get; set; }

    /// <summary>Generated name in the uploads folder; never the user's file name.</summary>
    public string? StoredFile { get; set; }

    /// <summary>Kept so Claude can use it as material.</summary>
    public string? ExtractedText { get; set; }

    public required SourceStatus Status { get; set; }

    /// <summary>Why reading failed, or that content was skipped.</summary>
    public string? Message { get; set; }

    public required DateTime CreatedAt { get; set; }
}
