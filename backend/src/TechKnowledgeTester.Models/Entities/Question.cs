using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>A question in a topic's bank.</summary>
public sealed class Question
{
    public int Id { get; set; }

    public int TopicId { get; set; }

    public int SourceId { get; set; }

    public required QuestionType Type { get; set; }

    public required string Prompt { get; set; }

    /// <summary>JSON holding "content" and "answer", in the shape for the type.</summary>
    public required string Body { get; set; }

    public string? Explanation { get; set; }

    public Difficulty? Difficulty { get; set; }

    /// <summary>True when Claude wrote it; false when Claude only read it from a screenshot.</summary>
    public required bool AiGenerated { get; set; }

    /// <summary>Hash of type, normalized prompt, and code, used to find duplicates.</summary>
    public required string Fingerprint { get; set; }

    public required DateTime CreatedAt { get; set; }

    public required DateTime UpdatedAt { get; set; }

    public Source? Source { get; set; }
}
