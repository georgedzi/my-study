using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Models.Entities;

/// <summary>A saved set of questions that can be taken more than once.</summary>
public sealed class Test
{
    public int Id { get; set; }

    public int TopicId { get; set; }

    public required string Name { get; set; }

    public required TestOrigin Origin { get; set; }

    public required DateTime CreatedAt { get; set; }

    public List<TestQuestion> Questions { get; } = [];
}
