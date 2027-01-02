namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>The question types as other layers see them.</summary>
public interface IQuestionTypeCatalog
{
    IReadOnlyList<QuestionTypeInfo> All { get; }

    /// <summary>Finds a type by its text value, or returns null.</summary>
    QuestionTypeInfo? Find(string name);
}
