using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies.MultipleSelect;

namespace TechKnowledgeTester.Business.QuestionTypes;

public sealed class MultipleSelectRule : CrossFieldRule<MultipleSelectContent, MultipleSelectAnswer>
{
    public override QuestionType Type => QuestionType.MultipleSelect;

    public override IEnumerable<ValidationError> Check(MultipleSelectContent content, MultipleSelectAnswer answer) =>
    [
        .. ItemChecks.FindDuplicateIds(content.Options, "/content/options"),
        .. ItemChecks.FindDuplicateTexts(content.Options, "/content/options"),
        .. answer.OptionIds.Index().SelectMany(entry =>
            ItemChecks.FindUnknownOption(entry.Item, content.Options, $"/answer/optionIds/{entry.Index}")),
    ];
}
