# Data Model: Tech Knowledge Tester

SQL Server Express LocalDB through EF Core (research R19). Ids are integers. Dates are stored in UTC as `datetime2`. Enumerations are stored as text. Text is `nvarchar`, with the stated limit as its length, or `nvarchar(max)` where none is stated; indexed text columns always have a length. Columns ending in `Json`, and `Body`, hold JSON text in `nvarchar(max)`.

```text
Topic ─┬─< Source ──< Question
       ├─< Import ──< DraftQuestion
       ├─< Test ─┬─< TestQuestion
       │         └─< Attempt ──< AttemptAnswer
       └─< ClaudeRequest ──< DraftQuestion
```

## Topic

| Field | Type | Rules |
|---|---|---|
| Id | integer | |
| Name | text | 1 to 100 characters, trimmed |
| NameKey | text | Upper-cased name, up to 100 characters; **unique**, so "java" and "Java" clash (FR-002) |
| Description | text, optional | Up to 1,000 characters |
| CreatedAt | date | |

Deleting a topic deletes everything below it, including uploaded files (FR-027). "Angular" and "Java" are created on first run with at least one starter question of each type. They are not recreated if the user deletes them.

## Source

Where questions came from (FR-010).

| Field | Type | Rules |
|---|---|---|
| Id, TopicId | integer | |
| ImportId | integer, optional | Set for imported material |
| Kind | text | `text`, `file`, `url`, `image`, `ai`, `manual`, `starter` |
| Reference | text, optional | File name, image name, or web address |
| StoredFile | text, optional | Generated name under `uploads\`; never the user's file name |
| ExtractedText | text, optional | Kept so Claude can use it as material |
| Status | text | `ready` or `failed` |
| Message | text, optional | Why it failed, or that content was skipped |
| CreatedAt | date | |

Each topic has one shared `manual` source. Each completed generation request has one `ai` source. Questions that Claude proposes from imported material keep the source of that material.

## Question

| Field | Type | Rules |
|---|---|---|
| Id, TopicId, SourceId | integer | |
| Type | text | One of the ten type names below |
| Prompt | text | 1 to 4,000 characters |
| Body | JSON | `{ content, answer }`, valid against the type's schema |
| Explanation | text, optional | |
| Difficulty | text, optional | `easy`, `medium`, `hard` |
| AiGenerated | boolean | True when Claude wrote it (FR-017); false when Claude only read it from a screenshot |
| Fingerprint | text | Hash of type, normalized prompt, and code, up to 64 characters; used for duplicates |
| CreatedAt, UpdatedAt | date | |

Type names: `multiple-choice`, `fill-in-code`, `multiple-select`, `true-false`, `predict-output`, `spot-the-bug`, `order-code`, `matching`, `short-answer`, `fix-code`. Their shapes are in [contracts/question-types](./contracts/question-types/).

Index: `(TopicId, Type)` and `(TopicId, Fingerprint)`.

**Duplicates** (FR-009): two questions in a topic are duplicates when their fingerprints match, or when they have the same type and code and at least 85% of the words in their prompts overlap.

## Test

| Field | Type | Rules |
|---|---|---|
| Id, TopicId | integer | |
| Name | text | Defaults to topic and date; editable; up to 200 characters |
| Origin | text | `bank` or `ai` (`ai` when any question was generated for it) |
| CreatedAt | date | |

A test has 1 to 100 questions, and they never change after creation. Deleting a test deletes its attempts but not bank questions (FR-025).

## TestQuestion

The test's own copy of a question (FR-032).

| Field | Type | Rules |
|---|---|---|
| Id, TestId | integer | |
| Position | integer | From 1; unique within the test |
| QuestionId | integer, optional | Link to the bank; cleared if that question is deleted |
| Type, Prompt, Body, Explanation, Difficulty | | Copied from the question when the test is created |

`QuestionId` is used only to prefer questions not seen recently (FR-013). It is never used to display or grade.

## Attempt

| Field | Type | Rules |
|---|---|---|
| Id, TestId | integer | |
| Status | text | `in-progress`, `submitted`, `abandoned` |
| PresentationJson | JSON | Order of questions, options, and shuffled items, fixed at the start so resuming looks the same |
| CurrentPosition | integer | Where to resume |
| ActiveSeconds | integer | Time with the test open; excludes time the browser was closed |
| Score | number, optional | Points earned so far; set on submission |
| PendingCount | integer | Answers still waiting to be marked |
| StartedAt | date | |
| EndedAt | date, optional | Set on submission or abandonment |

```text
in-progress ──submit──> submitted
     └───────abandon──> abandoned
```

A test has at most one in-progress attempt. The score is provisional while `PendingCount` is above zero. Best and latest scores in lists use submitted attempts with nothing pending. Maximum score is the number of questions in the test.

## AttemptAnswer

| Field | Type | Rules |
|---|---|---|
| Id, AttemptId, TestQuestionId | integer | One row per question per attempt |
| ResponseJson | JSON, optional | Shape per type in [grading.md](./contracts/grading.md); empty when skipped |
| Score | number, optional | 0 to 1; empty while waiting to be marked |
| GradedBy | text, optional | `auto`, `self`, `claude` |
| GradedAt | date, optional | |
| Reason | text, optional | Claude's short reason |
| DetailJson | JSON, optional | Which blanks, pairs, or positions were right |

Answers are saved as the learner works, so closing the browser loses nothing (FR-020).

## Import

One submission on the upload screen, and its review list.

| Field | Type | Rules |
|---|---|---|
| Id, TopicId | integer | |
| Status | text | `in-review`, `completed`, `discarded` |
| CreatedAt, CompletedAt | date | |

```text
in-review ──all drafts accepted or discarded──> completed
    └──────────────user discards──────────────> discarded
```

An import stays `in-review` while a Claude request for it is waiting. An import whose every source failed is not kept. Uploaded files are deleted when the import ends, unless a waiting request still needs them.

## DraftQuestion

A question that is not in the bank yet.

| Field | Type | Rules |
|---|---|---|
| Id | integer | |
| ImportId | integer, optional | Set for questions under review |
| RequestId | integer, optional | Set when Claude submitted it |
| SourceId | integer, optional | Set for imports |
| Type, Prompt, Body, Explanation, Difficulty | | May be incomplete for imports. Prompt has no length limit here, so one that is too long is kept and reported in `ProblemsJson` |
| AiGenerated | boolean | |
| ProblemsJson | JSON | What must be fixed before it can be accepted |
| DuplicateOfId | integer, optional | Likely duplicate in the bank |

At least one of `ImportId` and `RequestId` is set. Drafts from rule-based extraction may be incomplete, for example with no answer found. They can only be accepted once they pass validation. Accepting moves a draft to `Question` and deletes the draft.

## ClaudeRequest

| Field | Type | Rules |
|---|---|---|
| Id, TopicId | integer | |
| Kind | text | `generate-test`, `propose-questions`, `read-screenshots`, `grade-answers` |
| Status | text | `waiting`, `completed`, `cancelled` |
| DetailsJson | JSON | Depends on kind; see below |
| ImportId | integer, optional | For `propose-questions` and `read-screenshots` |
| AttemptId | integer, optional | For `grade-answers` |
| TestId | integer, optional | The test created by `generate-test` |
| Note | text, optional | Claude's message to the user |
| CreatedAt, EndedAt | date | |

| Kind | Details |
|---|---|
| `generate-test` | Test name, count per type, optional difficulty, and copies of any bank questions already chosen when only the shortfall is requested |
| `propose-questions` | Source ids |
| `read-screenshots` | Source ids |
| `grade-answers` | Attempt answer ids |

```text
waiting ──results complete, or user takes a shorter test──> completed
   └────────────────────user cancels──────────────────────> cancelled
```

Cancelling deletes drafts held for a `generate-test` request. Drafts already under review for an import are kept.

## Rules enforced by the database

These back up the checks in the Business layer. Each is set in the entity's configuration class.

| Rule | How |
|---|---|
| Topic names are unique in any letter case | Unique index on `Topic.NameKey` |
| One in-progress attempt per test | Unique index on `Attempt.TestId`, limited to rows with status `in-progress` |
| Positions are unique within a test | Unique index on `TestQuestion (TestId, Position)` |
| One answer per question per attempt | Unique index on `AttemptAnswer (AttemptId, TestQuestionId)` |
| A draft belongs to an import or a request | Check constraint on `DraftQuestion` |

| When this is deleted | These are deleted | These links are cleared |
|---|---|---|
| Topic | Everything below it | |
| Question | | `TestQuestion.QuestionId`, `DraftQuestion.DuplicateOfId` |
| Test | Its questions and attempts | `ClaudeRequest.TestId` |
| Attempt | Its answers and `grade-answers` requests | |

SQL Server refuses foreign keys that reach a table by more than one cascading path, such as `TestQuestion`, which is reached from Topic through both Test and Question. Where that happens, the extra path is `NO ACTION` in the database, and the repository's delete removes or clears those rows itself, in the same transaction, before deleting the parent. The table above describes the result either way, and the database rules tests check every row of it.

Uploaded files are deleted after the transaction succeeds, so a failed delete never loses a file that is still in use.
