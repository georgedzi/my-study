namespace TechKnowledgeTester.Models.Entities;

/// <summary>A technology the user studies.</summary>
public sealed class Topic
{
    public int Id { get; set; }

    public required string Name { get; set; }

    /// <summary>Upper-cased name, so names that differ only in letter case clash.</summary>
    public required string NameKey { get; set; }

    public string? Description { get; set; }

    public required DateTime CreatedAt { get; set; }

    public List<Source> Sources { get; } = [];

    public List<Question> Questions { get; } = [];
}
