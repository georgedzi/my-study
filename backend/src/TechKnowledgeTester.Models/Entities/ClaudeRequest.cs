using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>Work recorded by the app for Claude Code to fulfil.</summary>
public sealed class ClaudeRequest
{
    public int Id { get; set; }

    public int TopicId { get; set; }

    public required ClaudeRequestKind Kind { get; set; }

    public required ClaudeRequestStatus Status { get; set; }

    /// <summary>Shape depends on the kind.</summary>
    public required string DetailsJson { get; set; }

    /// <summary>Set for propose-questions and read-screenshots.</summary>
    public int? ImportId { get; set; }

    /// <summary>Set for grade-answers.</summary>
    public int? AttemptId { get; set; }

    /// <summary>The test created by generate-test.</summary>
    public int? TestId { get; set; }

    /// <summary>Claude's message to the user.</summary>
    public string? Note { get; set; }

    public required DateTime CreatedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public Import? Import { get; set; }

    public Test? Test { get; set; }
}
