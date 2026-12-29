using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>A test's own copy of a question, so later changes to the bank do not affect the test.</summary>
public sealed class TestQuestion
{
    public int Id { get; set; }

    public int TestId { get; set; }

    /// <summary>Counted from 1.</summary>
    public required int Position { get; set; }

    /// <summary>Used only to prefer questions not seen recently, never to display or grade.</summary>
    public int? QuestionId { get; set; }

    public required QuestionType Type { get; set; }

    public required string Prompt { get; set; }

    /// <summary>JSON holding "content" and "answer", in the shape for the type.</summary>
    public required string Body { get; set; }

    public string? Explanation { get; set; }

    public Difficulty? Difficulty { get; set; }

    public Question? Question { get; set; }
}
