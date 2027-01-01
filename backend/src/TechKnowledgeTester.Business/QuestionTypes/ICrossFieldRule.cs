using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies;

namespace TechKnowledgeTester.Business.QuestionTypes;

/// <summary>Checks that a JSON Schema cannot express, for one question type (grading.md "Cross-field rules").</summary>
public interface ICrossFieldRule
{
    QuestionType Type { get; }

    IEnumerable<ValidationError> Check(QuestionBody body);
}
