using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>One submission of material, and the review of the questions found in it.</summary>
public sealed class Import
{
    public int Id { get; set; }

    public int TopicId { get; set; }

    public required ImportStatus Status { get; set; }

    public required DateTime CreatedAt { get; set; }

    /// <summary>Empty while the import is under review.</summary>
    public DateTime? CompletedAt { get; set; }

    public List<Source> Sources { get; } = [];

    public List<DraftQuestion> Drafts { get; } = [];
}
