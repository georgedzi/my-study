using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>Gives each rule the typed records of its own question type.</summary>
public abstract class CrossFieldRule<TContent, TAnswer> : ICrossFieldRule
{
    public abstract QuestionType Type { get; }

    public IEnumerable<ValidationError> Check(QuestionBody body)
    {
        var typed = (TypedQuestionBody<TContent, TAnswer>)body;
        return Check(typed.Content, typed.Answer);
    }

    public abstract IEnumerable<ValidationError> Check(TContent content, TAnswer answer);
}
