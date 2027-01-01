using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies.SpotTheBug;

namespace TechKnowledgeTester.Business.QuestionTypes;

public sealed class SpotTheBugRule : CrossFieldRule<SpotTheBugContent, SpotTheBugAnswer>
{
    public override QuestionType Type => QuestionType.SpotTheBug;

    public override IEnumerable<ValidationError> Check(SpotTheBugContent content, SpotTheBugAnswer answer)
    {
        var codeLines = content.Code.ReplaceLineEndings("\n").Split('\n');
        foreach (var (index, line) in answer.Lines.Index())
        {
            if (line < 1 || line > codeLines.Length)
            {
                yield return Error(index, $"There is no line {line}. Use a line from 1 to {codeLines.Length}.");
            }
            else if (string.IsNullOrWhiteSpace(codeLines[line - 1]))
            {
                yield return Error(index, $"Line {line} is blank. Use a line that contains code.");
            }
        }
    }

    private static ValidationError Error(int index, string message) => new(ErrorCodes.LineOutOfRange, $"/answer/lines/{index}", message);
}
