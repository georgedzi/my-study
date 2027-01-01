using System.Globalization;
using System.Text.RegularExpressions;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;
using TechKnowledgeTester.Models.QuestionBodies.FillInCode;

namespace TechKnowledgeTester.Business.QuestionTypes;

public sealed partial class FillInCodeRule : CrossFieldRule<FillInCodeContent, FillInCodeAnswer>
{
    public override QuestionType Type => QuestionType.FillInCode;

    public override IEnumerable<ValidationError> Check(FillInCodeContent content, FillInCodeAnswer answer)
    {
        var markers = Marker().Matches(content.Template)
            .Select(match => int.Parse(match.Groups["number"].Value, CultureInfo.InvariantCulture))
            .ToList();
        foreach (var repeated in markers.CountBy(number => number).Where(count => count.Value > 1))
        {
            yield return Error("/content/template", $"The marker ___{repeated.Key}___ appears {repeated.Value} times. Number each blank differently.");
        }

        var blanks = new HashSet<int>();
        foreach (var (index, blank) in answer.Blanks.Index())
        {
            var path = $"/answer/blanks/{index}/number";
            if (!blanks.Add(blank.Number))
            {
                yield return Error(path, $"Blank {blank.Number} is already listed. List each blank once.");
            }
            else if (!markers.Contains(blank.Number))
            {
                yield return Error(path, $"The code has no marker ___{blank.Number}___. Add it, or remove this blank.");
            }
        }

        foreach (var number in markers.Distinct().Where(number => !blanks.Contains(number)))
        {
            yield return Error("/answer/blanks", $"The marker ___{number}___ has no blank. Add one with number {number}.");
        }
    }

    private static ValidationError Error(string path, string message) => new(ErrorCodes.BlankMismatch, path, message);

    [GeneratedRegex("___(?<number>[1-9][0-9]?)___")]
    private static partial Regex Marker();
}
