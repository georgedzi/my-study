# Contract: Importing Written Questions

What the app recognizes without Claude. "Clearly written questions" in the spec (FR-006, SC-003) means questions that follow these patterns.

## From source to text

| Source | Handling |
|---|---|
| Pasted text, `.txt` | Used as is; UTF-8, with or without a byte order mark |
| `.md` | Fenced code is kept with its language; other formatting is removed |
| `.docx` | Paragraphs and numbered or lettered lists, including automatic numbering; text in a fixed-width font is treated as code |
| `.pdf` | Text in reading order; scanned pages are reported as unreadable |
| Web page | Main content only, without menus or scripts; `<pre>` is kept as code |

At most 500,000 characters are read per source. If more was skipped, the source says so.

## Recognized patterns

Markers are not case-sensitive.

| Part | Recognized forms |
|---|---|
| Start of a question | `1.` `1)` `Q1.` `Q1:` `Question 1:` `Q:` |
| Options | `A.` `A)` `(A)` `- [ ]`, one per line |
| Answer | `Answer:` `Ans:` `Correct answer:` `Correct:`, then letters, option text, or free text; or a ticked option: `- [x]` or a trailing `*` or `(correct)` |
| Answer key | A heading `Answers` or `Answer key`, followed by numbered answers |
| Explanation | `Explanation:` `Why:` `Rationale:` |
| Difficulty | `Difficulty: easy`, `medium`, or `hard` |
| Code | Fenced blocks, or lines indented by 4 spaces or a tab |
| Type, to override detection | `Type: spot the bug`, or any other type name |

## Choosing a type

The first match wins:

1. A `Type:` line decides.
2. Options with more than one correct answer, or wording such as "choose all" or "select all that apply": multiple select.
3. Options that are only True and False, or an answer of only `True` or `False`: true / false.
4. Options: multiple choice.
5. Code containing `___` or numbered blanks: fill in the code. Blanks are renumbered, and answers are read in order, separated by `;` or line breaks.
6. Code with wording such as "what does this print", "output", or "return": predict the output.
7. Code with "which line" and a numeric answer: spot the bug.
8. Code with "fix", "correct", or "rewrite", and a code answer: fix the code.
9. Anything else: short answer.

Ordering and matching questions need a `Type:` line or the editor, because plain text rarely marks them clearly.

## Incomplete questions

A detected question with a missing part, usually the answer, is still listed for review with the problem shown. It cannot be accepted until it is complete.

If no questions are detected, the source is reported as readable but without questions, and the user is offered a Claude request to propose some.

## Measuring SC-003

The test fixtures include at least 50 questions that follow these patterns, spread over all five source formats. At least 90% must be detected with the right type and answer.
