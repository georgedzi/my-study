# Contract: Validation, Grading, and Scoring

A question is stored only if it passes both its [JSON Schema](./question-types/) and the cross-field rules below. The same validator handles manual entry, accepted imports, and Claude's submissions.

## Question shape

```json
{
  "type": "true-false",
  "prompt": "A Java interface can contain default methods.",
  "content": {},
  "answer": { "value": true },
  "explanation": "Default methods were added in Java 8.",
  "difficulty": "easy"
}
```

`content` is what the learner sees. `answer` is withheld until the attempt is submitted. Each schema file includes a valid example.

## Cross-field rules

| Type | Rules beyond the schema |
|---|---|
| `multiple-choice` | Option ids are unique, option texts are unique, and `optionId` exists |
| `multiple-select` | Same as above, for every entry in `optionIds` |
| `fill-in-code` | Markers are unique, and markers and `blanks` numbers match one to one |
| `spot-the-bug` | Every line number exists in the code and is not blank |
| `order-code` | Item ids are unique, and `order` contains every id exactly once |
| `matching` | Ids are unique within each side; every left item is in exactly one pair; no right item is used twice; right texts are unique |
| Others | None |

## Validation errors

```json
{
  "code": "unknown-option",
  "path": "/answer/optionId",
  "message": "\"d\" is not an option id. Use one of: a, b, c."
}
```

`path` is a JSON Pointer into the submitted question. A missing field is reported at its own path, such as `/answer`. All errors are returned together, with two exceptions: the cross-field rules run only when `content` and `answer` match the schema, and text with a broken character is reported before anything else is checked. Codes are `schema`, `duplicate-id`, `duplicate-text`, `unknown-option`, `blank-mismatch`, `line-out-of-range`, `order-mismatch`, `pair-mismatch`, `duplicate`, `type-not-requested`, and `count-exceeded`. The last three apply only to Claude's submissions.

## Responses and grading

Line endings are normalized to `\n` before any comparison. Text comparison is case-sensitive. An unanswered question scores 0, including free-text types.

| Type | Learner's response | Score |
|---|---|---|
| `multiple-choice` | `{ "optionId": "a" }` | 1 if equal, otherwise 0 |
| `multiple-select` | `{ "optionIds": ["a", "c"] }` | 1 if the sets are equal, otherwise 0. Correct and missed choices are shown |
| `true-false` | `{ "value": true }` | 1 if equal, otherwise 0 |
| `fill-in-code` | `{ "blanks": [{ "number": 1, "text": "signal" }] }` | Correct blanks ÷ all blanks. Text is trimmed before comparing |
| `predict-output` | `{ "output": "0\n1\n2" }` | 1 if equal after removing trailing spaces on each line and trailing blank lines, otherwise 0 |
| `spot-the-bug` | `{ "lines": [3] }` | 1 if the sets are equal, otherwise 0 |
| `order-code` | `{ "order": ["b", "a"] }` | 1 if the order is right, otherwise 0. Items with identical text are interchangeable. Wrong positions are shown |
| `matching` | `{ "pairs": [{ "leftId": "l1", "rightId": "r2" }] }` | Correct pairs ÷ left items |
| `short-answer` | `{ "text": "…" }` | 1 or 0, marked by the learner or Claude |
| `fix-code` | `{ "code": "…" }` | 1 or 0, marked by the learner or Claude |

## Presentation

- `order-code` items and the right-hand list in `matching` are always shuffled, because their stored order could reveal the answer. If an `order-code` shuffle happens to be correct, it is shuffled again.
- Question order, and option order in choice questions, are shuffled only if the learner asks.

## Totals

- Each question is worth 1 point. The total is the sum of question scores.
- Scores are stored unrounded and shown with at most 2 decimals. Percentages are shown with no decimals.
- Status is *correct* at 1, *incorrect* at 0, *partly correct* in between, and *waiting to be marked* when there is no score yet.
- The breakdown by type uses the same points.

## Marking free text

1. On submission, answered free-text questions have no score, and the total is marked provisional.
2. The learner can mark each one, or request Claude's grading for the attempt.
3. Claude's grade is ignored for any answer the learner marked after that request was created.
4. The learner can change either kind of mark at any time, and the total updates (FR-034).

Automatically graded types cannot be overridden.
