using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>A question that is not in the bank yet. At least one of ImportId and RequestId is set.</summary>
public sealed class DraftQuestion
{
    public int Id { get; set; }

    /// <summary>Set for questions under review.</summary>
    public int? ImportId { get; set; }

    /// <summary>Set when Claude submitted it.</summary>
    public int? RequestId { get; set; }

    /// <summary>Set for imports.</summary>
    public int? SourceId { get; set; }

    public required QuestionType Type { get; set; }

    /// <summary>Empty when none was found.</summary>
    public required string Prompt { get; set; }

    /// <summary>JSON holding "content" and "answer". May be incomplete until the draft is accepted.</summary>
    public required string Body { get; set; }

    public string? Explanation { get; set; }

    public Difficulty? Difficulty { get; set; }

    public required bool AiGenerated { get; set; }

    /// <summary>What must be fixed before the draft can be accepted.</summary>
    public required string ProblemsJson { get; set; }

    /// <summary>Likely duplicate in the bank.</summary>
    public int? DuplicateOfId { get; set; }

    public Source? Source { get; set; }
}
