using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>One sitting of a test.</summary>
public sealed class Attempt
{
    public int Id { get; set; }

    public int TestId { get; set; }

    public required AttemptStatus Status { get; set; }

    /// <summary>Order of questions, options, and shuffled items, fixed at the start so resuming looks the same.</summary>
    public required string PresentationJson { get; set; }

    /// <summary>Where to resume.</summary>
    public required int CurrentPosition { get; set; }

    /// <summary>Time with the test open; excludes time the browser was closed.</summary>
    public int ActiveSeconds { get; set; }

    /// <summary>Points earned so far, unrounded; set on submission.</summary>
    public double? Score { get; set; }

    /// <summary>Answers still waiting to be marked. The score is provisional while this is above zero.</summary>
    public int PendingCount { get; set; }

    public required DateTime StartedAt { get; set; }

    /// <summary>Set on submission or abandonment.</summary>
    public DateTime? EndedAt { get; set; }

    public List<AttemptAnswer> Answers { get; } = [];
}
