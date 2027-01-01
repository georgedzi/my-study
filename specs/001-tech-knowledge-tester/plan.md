# Implementation Plan: Tech Knowledge Tester

**Branch**: `001-tech-knowledge-tester` | **Date**: 2026-12-19 | **Spec**: [spec.md](./spec.md)

## Summary

A single-user study app that runs on the user's own Windows machine. An Angular front end talks to an ASP.NET Core API that stores topics, questions, tests, and attempts in SQL Server Express LocalDB. Questions come from manual entry, rule-based imports, or Claude. The app never calls an AI service: it records requests, and Claude Code fulfils them through the same local API. One JSON Schema per question type is the contract for every route by which a question can enter the system.

## Technical Context

**Language/Version**: C# on .NET 10 LTS (SDK 10.0.100 or later 10.0.x); TypeScript 6.0 on Node.js 24.15 or later (22.22.3+ and 26 also accepted); Windows PowerShell 5.1 for scripts

**Primary Dependencies**: ASP.NET Core 10 with Microsoft.AspNetCore.OpenApi, EF Core 10 with SQL Server, JsonSchema.Net 8.0.5, PdfPig, Open XML SDK, AngleSharp, Markdig; Angular 22 with SCSS, Angular CDK, highlight.js, CodeMirror 6. Versions and licences are in [research.md](./research.md).

**Storage**: LocalDB database `TechKnowledgeTester` on `(localdb)\MSSQLLocalDB`; uploads and backups under `%LOCALAPPDATA%\TechKnowledgeTester` (both configurable; research R11, R19)

**Testing**: xUnit v3 for unit, architecture, API integration, pipeline, and migration tests (real LocalDB databases); Vitest for Angular; Playwright using the installed Microsoft Edge for end-to-end tests

**Target Platform**: Windows 10 and 11, current desktop browsers. Microsoft officially supports .NET 10 on Windows 10 only for LTSC and Enterprise editions; see research R2.

**Project Type**: Web application (front end and back end) run locally

**Performance Goals**: results within 2 seconds of submission (SC-005); first question within 30 seconds and 5 interactions of opening the app (SC-001)

**Constraints**: listens on localhost only; no sign-in; no AI calls or keys; only the .NET SDK and Node.js are required installs; works offline after setup except for web page imports and Claude requests

**Scale/Scope**: one user; designed for thousands of questions, 100 questions per test, 10 question types, about 8 screens

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Checked against [constitution 1.2.0](../../.specify/memory/constitution.md). The plan was revised to comply with the rules added in 1.1.0. Version 1.2.0 replaced the fixed line limits in Principle IV with splitting by responsibility, which needs no change to the design.

| Principle | Before research | After design | How the design complies |
|---|---|---|---|
| I. Layered backend | Pass | Pass | Four projects: Api, Business, Data, Models. Only Data uses EF Core. `Program.cs` only calls extension methods. One grader and one extractor class per kind |
| II. Dependency injection | Pass | Pass | Each layer has one registration method; graders and extractors are injected by type |
| III. Feature modules | Pass | Pass | Eight lazy-loaded feature folders, plus `core/`, `shared/`, and `question-types/` |
| IV. Small components | Pass | Pass | One folder per component; one answer and one editor component per question type; typed reactive forms with a shared field-error component |
| V. SCSS | Pass | Pass | Variables and mixins in `src/styles/` |
| VI. Tests | Pass | Pass | Unit, integration, pipeline, migration, architecture, component, and end-to-end tests |
| VII. Simplicity | Pass | Pass | No mediator, message queue, or mapping library; one process in normal use |
| VIII. Request pipeline | Pass | Departure | Eight steps in the required order, two custom middleware classes; see Request Pipeline. Refused hosts are the one departure, in Complexity Tracking |
| IX. API design | Pass | Pass | One error format with a `code`, built-in validation, paging, and OpenAPI in development; see [api.md](./contracts/api.md) |
| X. Data access | Pass | Pass | Rules enforced by the database, one transaction per operation, and tested migrations; see [data-model.md](./data-model.md) and research R17 |
| XI. Front-end services | Pass | Pass | Interceptor, error handler, notifications, unsaved-changes guard, and API services in `core/` |
| Standards and gates | Pass | Pass | Lint, formatting, strict settings, bundle budgets, and the request pipeline are set up in the foundation stage |

One departure, justified in [Complexity Tracking](#complexity-tracking).

## Project Structure

### Documentation (this feature)

```text
specs/001-tech-knowledge-tester/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── api.md                      # REST API used by the front end
│   ├── claude-requests.md          # Claude workflow, endpoints, and skill
│   ├── grading.md                  # Grading, scoring, and cross-field rules
│   ├── import-format.md            # What rule-based extraction recognizes
│   ├── prerequisites-script.md     # Behaviour of check-prerequisites.ps1
│   └── question-types/             # One JSON Schema per type, plus common
└── tasks.md                        # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
global.json                         # Pins the .NET SDK
.claude/skills/fulfill-requests/
└── SKILL.md
scripts/
├── check-prerequisites.ps1         # First thing built
├── dev.ps1                         # Runs API and Angular dev server together
└── start.ps1                       # Builds if needed, then runs the single process
backend/
├── TechKnowledgeTester.slnx
├── Directory.Build.props                   # Nullable on, warnings as errors, for every project
├── src/
│   ├── TechKnowledgeTester.Api/            # Presentation layer
│   │   ├── Program.cs                      # Calls the extension methods below, nothing else
│   │   ├── Startup/                        # AddApiServices(), UseRequestPipeline(), MapApiEndpoints()
│   │   ├── Middleware/                     # SecurityHeadersMiddleware, RequestGuardMiddleware
│   │   ├── Endpoints/                      # One file per area: topics, questions, tests, and so on
│   │   ├── Contracts/                      # Request and response types
│   │   ├── ErrorHandling/                  # Problem format: codes, trace id, validation errors
│   │   ├── Logging/                        # Adds the route to the framework's request log
│   │   └── wwwroot/                        # Built Angular files (generated, not committed)
│   ├── TechKnowledgeTester.Business/       # Business layer
│   │   ├── Topics/  Questions/  Tests/  Attempts/  ClaudeRequests/
│   │   ├── Imports/                        # One extractor per source, shared question parser
│   │   ├── QuestionTypes/                  # Schemas (embedded), validator, cross-field rules
│   │   ├── Grading/                        # One grader per automatically graded type
│   │   ├── Results/                        # Expected failures and validation errors, with their codes
│   │   └── BusinessServiceRegistration.cs
│   ├── TechKnowledgeTester.Data/           # Data layer
│   │   ├── AppDbContext.cs
│   │   ├── Configurations/                 # One per entity
│   │   ├── Repositories/                   # One per aggregate, with its interface
│   │   ├── UnitOfWork.cs                   # One transaction per business operation, with its interface
│   │   ├── Files/                          # Uploaded file storage
│   │   ├── Migrations/
│   │   ├── StarterQuestions/
│   │   └── DataServiceRegistration.cs
│   └── TechKnowledgeTester.Models/         # Model layer, no dependencies
│       ├── Entities/
│       ├── Enums/
│       └── QuestionBodies/                 # Content, answer, and response types per question type
└── tests/TechKnowledgeTester.Tests/
    ├── Architecture/                       # Checks the layer references
    ├── Unit/                               # Grading, scoring, schemas, parsing, services
    ├── Integration/                        # API against a real LocalDB database, through the real pipeline
    │   ├── Pipeline/                       # One test class per pipeline step
    │   └── Migrations/                     # Empty database, and one with existing data
    └── Fixtures/                           # Sample documents, pages, and images
frontend/
├── package.json                    # "engines" pins Node.js; CLI is a local dev dependency
├── proxy.conf.json                 # Sends /api to the backend in development
├── eslint.config.js, .stylelintrc.json, .prettierrc
├── src/styles/
│   ├── _variables.scss                     # Colours, spacing, type sizes, breakpoints
│   ├── _mixins.scss
│   ├── _base.scss
│   └── main.scss
├── src/app/
│   ├── core/                               # One instance each, used by the whole app
│   │   ├── api/                            # One typed service per API area, base address, ApiError type
│   │   ├── errors/                         # HTTP error interceptor, global error handler
│   │   ├── notifications/                  # Notification service and its display component
│   │   ├── guards/                         # Unsaved-changes guard
│   │   ├── shell/                          # Header, navigation, page frame
│   │   └── core.providers.ts               # Registers all of the above
│   ├── shared/                             # Reused by any feature
│   │   ├── components/                     # button, dialog, code-display, code-editor, empty-state, field-errors, ...
│   │   ├── directives/
│   │   ├── pipes/
│   │   └── models/
│   ├── question-types/                     # Used by take-test, results, import, and question-bank
│   │   ├── registry.ts                     # Maps a type name to its components
│   │   └── multiple-choice/                # Same layout for all ten types
│   │       ├── answer/
│   │       └── editor/
│   └── features/                           # Each lazy-loaded, with its own routes file
│       ├── topics/
│       ├── question-bank/
│       ├── import/
│       ├── test-setup/
│       ├── take-test/
│       ├── results/
│       ├── saved-tests/
│       └── claude-requests/
└── e2e/                            # Playwright tests
```

Inside a feature, every component has its own folder. For example:

```text
features/take-test/
├── take-test.routes.ts
├── take-test.store.ts                      # State in signals; calls the API service
├── pages/take-test-page/
│   ├── take-test-page.ts
│   ├── take-test-page.html                 # Arranges the components below
│   ├── take-test-page.scss
│   └── take-test-page.spec.ts
└── components/
    ├── question-card/                      # .ts, .html, .scss, .spec.ts in each folder
    ├── progress-bar/
    ├── question-navigation/
    └── submit-confirmation/
```

**Structure Decision**: Web application with a layered backend and a front end divided into features. A request passes through Api, then Business, then Data; Models is shared by all three. The schemas in `contracts/question-types/` are copied into the Business project when it is created; from then on that copy is the live one, and it is served at `/api/question-types`.

## Request Pipeline

Defined once in `UseRequestPipeline()`. Reasons and settings are in [research.md](./research.md), R15.

| Order | Step | Implementation |
|---|---|---|
| 1 | Host filtering | Built in; added automatically, `AllowedHosts` set to `localhost` |
| 2 | Request logging | Built-in HTTP logging, plus a small interceptor that adds the route |
| 3 | Security headers | `SecurityHeadersMiddleware` |
| 4 | Exception handling | Built-in exception handler, problem details, and status code pages |
| 5 | Request guard | `RequestGuardMiddleware` |
| 6 | Static files | Built in |
| 7 | Routing and endpoints | Built in, with `UseRouting()` called explicitly at this point |
| 8 | Fallback | 404 problem for unknown `/api` paths, otherwise `index.html` |

## Build Order

1. **Prerequisites**: `check-prerequisites.ps1`, `global.json`, and `engines`. The script must work before anything else exists in the repository.
2. **Foundation**: the four backend projects with their registration methods and the architecture test; the request pipeline with its tests, the problem format, and OpenAPI; the Angular project with SCSS variables, app shell, `core/` services, and first shared components; lint and formatting rules, and bundle budgets; database, unit of work, and migrations with their tests; the ten schemas with their validator; and the two run scripts.
3. **User Story 1**: starter questions for Angular and Java covering all ten types, building a test from the bank, taking it, grading, results, and resume. Self-marking is included here. This is the first usable version.
4. **User Story 2, without Claude**: text, document, and web page imports with the review step.
5. **User Story 3**: Claude requests, the Claude endpoints, the skill, and test generation. Then screenshots, proposed questions, and Claude grading, which complete the Claude-dependent parts of Stories 1 and 2.
6. **User Story 4**: saved-test list, retakes, renaming, and deletion.
7. **User Story 5**: question bank management and the ten editors. The review step in stage 4 needs these editors, so they are built there and reused here.

Until stage 5 is done, the interface hides options that need Claude.

## Requirement Coverage

| Requirements | Where designed |
|---|---|
| FR-001, 002, 004, 010, 016, 020, 023, 031, 032 | [data-model.md](./data-model.md) |
| FR-003, 021, 022, 033, 034 | [contracts/grading.md](./contracts/grading.md), [question-types](./contracts/question-types/) |
| FR-005, 006, 008, 009, 011 | [contracts/import-format.md](./contracts/import-format.md), [contracts/api.md](./contracts/api.md) |
| FR-012 to 014, 018, 019, 024 to 027 | [contracts/api.md](./contracts/api.md) |
| FR-007, 015, 017, 028, 035 to 037 | [contracts/claude-requests.md](./contracts/claude-requests.md) |
| FR-029, 030 | Technical Context and Build Order above |
| FR-038 to 042 | [contracts/prerequisites-script.md](./contracts/prerequisites-script.md), [quickstart.md](./quickstart.md) |

## Complexity Tracking

| Departure | Why needed | Simpler option rejected |
|---|---|---|
| VIII: a request refused by host filtering gets the framework's plain 400 response, without the problem format, security headers, trace id, or an entry in the request log | The framework runs host filtering before everything else, as step 1 requires. No genuine use of the app sends another host name | Writing our own host check after the headers step would replace tested security code and break the required order |
