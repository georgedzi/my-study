using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>The learner's answer to one question in an attempt.</summary>
public sealed class AttemptAnswer
{
    public int Id { get; set; }

    public int AttemptId { get; set; }

    public int TestQuestionId { get; set; }

    /// <summary>Empty when the question was skipped.</summary>
    public string? ResponseJson { get; set; }

    /// <summary>0 to 1; empty while waiting to be marked.</summary>
    public double? Score { get; set; }

    public GradedBy? GradedBy { get; set; }

    public DateTime? GradedAt { get; set; }

    /// <summary>Claude's short reason for its grade.</summary>
    public string? Reason { get; set; }

    /// <summary>Which blanks, pairs, or positions were right.</summary>
    public string? DetailJson { get; set; }
}
