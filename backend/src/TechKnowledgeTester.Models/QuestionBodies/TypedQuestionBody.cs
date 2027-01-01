namespace TechKnowledgeTester.Models.QuestionBodies;

/// <summary>What Question.Body holds for one question type.</summary>
public sealed record TypedQuestionBody<TContent, TAnswer> : QuestionBody
{
    public required TContent Content { get; init; }

    public required TAnswer Answer { get; init; }
}
