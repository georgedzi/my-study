# Contract: REST API

Base address: `http://localhost:5123/api`. Requests and responses are JSON unless noted. There is no sign-in. Endpoints for Claude are in [claude-requests.md](./claude-requests.md).

## Conventions

- Errors use the standard problem format: `{ "title", "status", "detail", "code", "traceId", "errors" }`. `errors` is present for 400 and 422 when fields are at fault, and lists items in the form given in [grading.md](./grading.md). Invalid fields outside a question use the item code `invalid-value`.
- `traceId` matches the entry in the app's log.
- Status codes: 400 invalid input, 403 request from another website, 404 not found, 405 method not allowed, 409 conflict with current state, 413 too large, 415 wrong content type, 422 content failed validation, 500 unexpected error.
- `code` says which case occurred. General codes are `invalid-input`, `foreign-origin`, `not-found`, `method-not-allowed`, `conflict`, `too-large`, `unsupported-content-type`, `content-invalid`, and `unexpected`. Conflicts use a specific code where one is listed below.
- Requests with a body must be JSON or multipart. An unknown path under `/api` returns a 404 problem, not the app's page.
- In development, the OpenAPI description is at `http://localhost:5123/openapi/v1.json`.
- Long lists accept `page` and `pageSize` (default 50, maximum 200) and return `{ items, total }`.

### Conflict codes

| Code | Where | Extra fields |
|---|---|---|
| `name-taken` | Creating or renaming a topic | |
| `not-enough-questions` | Building a test | `available` |
| `attempt-in-progress` | Starting an attempt | `attemptId` |
| `unanswered-questions` | Submitting without confirmation | `positions` |
| `attempt-closed` | Changing, submitting, or abandoning an attempt that has ended | |
| `attempt-not-submitted` | Reading results or marking too early | |
| `import-closed` | Changing an import that is completed or discarded | |
| `request-closed` | Changing or submitting to a request that is completed or cancelled | |

## Topics and question types

| Method and path | Purpose | Notes |
|---|---|---|
| GET `/topics` | List topics | Includes question count, test count |
| POST `/topics` | Create | `{ name, description? }`; 409 if the name exists in any letter case |
| PATCH `/topics/{id}` | Rename or describe | 409 as above |
| DELETE `/topics/{id}` | Delete with all its contents | |
| GET `/topics/{id}/availability` | Question count per type | Optional `difficulty` |
| GET `/question-types` | All types with name and schema | |
| GET `/question-types/{type}` | One schema | |

## Question bank

| Method and path | Purpose | Notes |
|---|---|---|
| GET `/topics/{id}/questions` | Browse | Filters: `type`, `difficulty`, `sourceKind`, `sourceId`, `search` |
| GET `/topics/{id}/sources` | Sources, for the filter | |
| POST `/topics/{id}/questions` | Add by hand | Question shape from grading.md; 422 if invalid |
| GET `/questions/{id}` | One question with its answer | |
| PUT `/questions/{id}` | Replace | 422 if invalid; saved tests are unaffected |
| DELETE `/questions/{id}` | Delete | Saved tests are unaffected |

## Imports

| Method and path | Purpose | Notes |
|---|---|---|
| POST `/topics/{id}/imports` | Submit material | Multipart: `text`, `urls` (up to 10), `files` (20 MB each, up to 10 images); 210 MB in total |
| GET `/imports?status=in-review` | Unfinished reviews | |
| GET `/imports/{id}` | Sources with their status, and draft questions | |
| PUT `/imports/{id}/drafts/{draftId}` | Edit, including changing type | Saves even if incomplete, and returns the remaining problems |
| DELETE `/imports/{id}/drafts/{draftId}` | Discard one | |
| POST `/imports/{id}/accept` | Accept drafts | `{ draftIds }` or `{ all: true }`; returns what was accepted and what was not, with reasons |
| POST `/imports/{id}/propose` | Ask Claude to propose questions | `{ sourceIds }`; creates a request |
| DELETE `/imports/{id}` | Discard everything left | |

The POST processes text, documents, and web pages before responding. Each source is reported separately, so one failure does not block the others. Images create a `read-screenshots` request automatically. If every source fails, the response is 422 with a reason for each one, and nothing is kept.

`accept` with `all: true` skips drafts flagged as duplicates or incomplete, and lists them in the response.

## Tests

| Method and path | Purpose | Notes |
|---|---|---|
| GET `/topics/{id}/tests` | Saved tests | Name, date, question count, types, attempt count, best and latest score, any in-progress attempt |
| POST `/topics/{id}/tests` | Build from the bank | Body below |
| GET `/tests/{id}` | Summary | Never includes questions or answers |
| PATCH `/tests/{id}` | Rename | |
| DELETE `/tests/{id}` | Delete with its attempts | |
| GET `/tests/{id}/attempts` | Attempt history | Date, active time, status, score |

```json
{
  "name": "Java, 19 Dec 2026",
  "counts": { "multiple-choice": 5, "predict-output": 3 },
  "difficulty": "medium",
  "preferUnseen": true
}
```

Counts must total 1 to 100. If the bank is short, the response is 409 with what is available, and nothing is created:

```json
{ "title": "Not enough questions", "status": 409, "code": "not-enough-questions", "available": { "predict-output": 1 } }
```

`preferUnseen` picks never-seen questions first, then the least recently seen, at random within each group.

## Attempts

| Method and path | Purpose | Notes |
|---|---|---|
| POST `/tests/{id}/attempts` | Start | `{ shuffleQuestions, shuffleOptions }`; 409 with the existing attempt's id if one is in progress |
| GET `/attempts/{id}` | Resume | Questions without answers or explanations, saved responses, current position |
| PUT `/attempts/{id}/answers/{testQuestionId}` | Save an answer | `{ response, currentPosition, activeSeconds }`; a null response clears it |
| POST `/attempts/{id}/submit` | Submit | 409 listing unanswered positions unless `{ "confirmUnanswered": true }` |
| POST `/attempts/{id}/abandon` | Abandon | |
| GET `/attempts/{id}/results` | Results | 409 until submitted; includes score, pending count, breakdown by type, and every question with response, answer, status, explanation, and reason |
| PUT `/attempts/{id}/answers/{testQuestionId}/mark` | Mark or override | `{ "correct": true }`; free-text types only |
| POST `/attempts/{id}/claude-grading` | Ask Claude to grade | Covers answered free-text questions not yet marked |

## Claude requests, as the user sees them

| Method and path | Purpose | Notes |
|---|---|---|
| GET `/requests` | List | Filters: `status`, `topicId`; shows requested and accepted counts |
| POST `/topics/{id}/requests/generate-test` | Request a test | Same body as building a test, plus `useBank`: when true, bank questions are used first and only the shortfall is requested |
| GET `/requests/{id}` | Status and note | |
| POST `/requests/{id}/finish` | Take the shorter test | `generate-test` only; needs at least one question; returns the test id |
| POST `/requests/{id}/cancel` | Cancel | |

While requests are waiting, the front end refreshes this list every 5 seconds.

## Health

GET `/health` returns `{ "status": "ok", "app": "tech-knowledge-tester" }`. Scripts and the Claude skill use it to check that the app is running.
