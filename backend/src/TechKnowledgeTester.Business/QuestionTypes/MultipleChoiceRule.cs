using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies.MultipleChoice;

namespace TechKnowledgeTester.Business.QuestionTypes;

public sealed class MultipleChoiceRule : CrossFieldRule<MultipleChoiceContent, MultipleChoiceAnswer>
{
    public override QuestionType Type => QuestionType.MultipleChoice;

    public override IEnumerable<ValidationError> Check(MultipleChoiceContent content, MultipleChoiceAnswer answer) =>
    [
        .. ItemChecks.FindDuplicateIds(content.Options, "/content/options"),
        .. ItemChecks.FindDuplicateTexts(content.Options, "/content/options"),
        .. ItemChecks.FindUnknownOption(answer.OptionId, content.Options, "/answer/optionId"),
    ];
}
