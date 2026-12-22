---

description: "Task list for the Tech Knowledge Tester"
---

# Tasks: Tech Knowledge Tester

**Input**: Design documents from `specs/001-tech-knowledge-tester/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md), [data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md), and [constitution 1.1.0](../../.specify/memory/constitution.md)

**Tests**: Required by constitution Principle VI. Every phase has test tasks, listed before the code they cover. Write each test first and see it fail before writing the code.

**Organization**: Phases follow the plan's Build Order. Story 2 is split as the plan does: the parts that need Claude are in Story 3. The ten question editors are built in Story 2 and reused in Story 5.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel: different files, and no dependency on an unfinished task in the same phase
- **[Story]**: The user story from spec.md (US1 to US5)
- Each task names its files and cites the design text it implements. Tasks cite the design documents rather than repeating them.

## Path Conventions

| Short form | Full path |
|---|---|
| `Api/` | `backend/src/TechKnowledgeTester.Api/` |
| `Business/` | `backend/src/TechKnowledgeTester.Business/` |
| `Data/` | `backend/src/TechKnowledgeTester.Data/` |
| `Models/` | `backend/src/TechKnowledgeTester.Models/` |
| `Tests/` | `backend/tests/TechKnowledgeTester.Tests/` |
| `app/` | `frontend/src/app/` |

Every Angular component is a folder with `.ts`, `.html`, `.scss`, and `.spec.ts` files (Principle IV). A task that names a component folder covers all four files.

## Checkpoint Commands

Each phase ends with a checkpoint task that runs these from the repository root and updates any document the phase affected:

```powershell
dotnet build backend -warnaserror
dotnet test backend
npm.cmd --prefix frontend run lint
npm.cmd --prefix frontend test
npm.cmd --prefix frontend run e2e
```

Until a command's project exists, the checkpoint skips it.

---

## Phase 1: Setup: Prerequisites and Version Pins

**Purpose**: Build Order stage 1. The prerequisite check must work on a fresh machine before anything else exists in the repository (FR-038 to FR-042).

- [X] T001 Write Pester tests for the version rules in scripts/tests/check-prerequisites.Tests.ps1, using only the Pester 3.4 syntax that ships with Windows PowerShell 5.1. Cover .NET SDK list parsing (10.0.100 and 10.0.405 OK; only 9.x too old; only 11.x not accepted; a runtime but no SDK counts as missing) and Node.js ranges (22.22.2 too old, 22.22.3 OK, 23.x unsupported, 24.14.x too old, 24.15.0 OK, 25.x unsupported, 26.0.0 OK, 27.x unsupported), plus unreadable output, per contracts/prerequisites-script.md "What is checked" and "Verification"
- [X] T002 Add a test to scripts/tests/check-prerequisites.Tests.ps1 that the minimums at the top of the script match global.json and the "engines" field in frontend/package.json (prerequisites-script.md "What is checked")
- [X] T003 Write the version rule functions and the single block of minimums in scripts/check-prerequisites.ps1: plain ASCII, Windows PowerShell 5.1, no modules (prerequisites-script.md "Constraints", research R1)
- [X] T004 Add tool detection, the report, the Windows 10 notice, and exit codes 0, 1, and 2 to scripts/check-prerequisites.ps1 (prerequisites-script.md "Report", research R2)
- [X] T005 Add the `-Install` flow to scripts/check-prerequisites.ps1: show the winget command, warn before replacing Node.js, ask `[y/N]`, skip when no one can answer, report winget failures with the manual link, reload PATH from the registry, and check again (prerequisites-script.md "With -Install")
- [X] T006 [P] Create global.json requesting SDK 10.0.100 with `rollForward: latestFeature` (research R1 "Pinning")
- [X] T007 [P] Create frontend/package.json with only `name`, `private`, and `"engines": { "node": "^22.22.3 || ^24.15.0 || ^26.0.0" }`; the Angular scaffold merges into it later (research R1)
- [X] T008 [P] Create .gitignore at the repository root, ignoring build output, `node_modules`, `.angular`, test results, and `Api/wwwroot`; app data is outside the project folder (research R11; constitution Security)
- [X] T008a Add SQL Server Express LocalDB 2019 or later as a required tool (found in the registry, manual install steps because winget has no LocalDB package) and SSMS as an optional tool (found in the uninstall entries, winget `Microsoft.SQLServerManagementStudio.22`) to scripts/check-prerequisites.ps1, with Pester tests in scripts/tests/check-prerequisites.Tests.ps1 (prerequisites-script.md "What is checked", research R19)
- [X] T009 Checkpoint: run `Invoke-Pester scripts/tests`; run the script twice without `-Install` and compare the output; run quickstart scenario 1 (PATH reduced to the Windows folders, expect exit code 1 and every required tool missing); confirm the script file is ASCII; update quickstart.md sections 1 and 2 if the output differs

**Checkpoint**: The prerequisite check runs on a fresh machine, and the version pins exist.

---

## Phase 2: Foundational

**Purpose**: Build Order stage 2. Everything every story depends on: the four backend projects, the database and migrations, the ten schemas and their validator, the request pipeline, the Angular project with styling, `core/` services, and quality rules.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

### Backend solution and quality rules

- [ ] T010 Create backend/TechKnowledgeTester.slnx with the four projects under backend/src/ and backend/tests/TechKnowledgeTester.Tests/, all targeting net10.0, with project references exactly as in the constitution's Principle I table (plan "Project Structure", research R13)
- [ ] T011 Create backend/Directory.Build.props: nullable on, warnings as errors, implicit usings, latest analysis level, code style enforced in the build, and `RestorePackagesWithLockFile` so each project has a committed packages.lock.json (constitution Technology Standards and Security)
- [ ] T012 [P] Create .editorconfig at the repository root with C# style and naming rules reported as build warnings, and indentation that matches Prettier for front-end files (constitution Development Workflow)
- [ ] T013 Add packages: Microsoft.EntityFrameworkCore.SqlServer and .Design 10.0.x to Data, JsonSchema.Net exactly 8.0.5 to Business, Microsoft.AspNetCore.OpenApi 10.0.x to Api, and xunit.v3 with Microsoft.AspNetCore.Mvc.Testing 10.0.x to Tests; add a local tool manifest backend/.config/dotnet-tools.json for dotnet-ef 10.0.x (research R1, R4, R10, R16, R19)
- [ ] T014 [P] Write layer tests in Tests/Architecture/LayerReferenceTests.cs: project references match Principle I; only Data uses EF Core; Api uses the Data namespace only in Api/Startup/; Models references nothing; no type in Api/Contracts/ exposes a type from Models/Entities/ (Principle I, VI; research R13)
- [ ] T015 [P] Write size tests in Tests/Architecture/FileSizeTests.cs: C# classes at most 300 lines and methods at most 40, not counting blank lines, tests, or generated migrations (Principle IV). The plan names no tool for this; see report gap G1
- [ ] T016 [P] Write convention tests in Tests/Architecture/ConventionTests.cs: one public type per file, named after the file (Principle VII); public async methods on Business and Data interfaces accept a CancellationToken (constitution Technology Standards); repository interfaces expose no `IQueryable` (Principle X)

### Models layer

- [ ] T017 [P] Create the enumerations in Models/Enums/, one file each, with the text values defined for data-model.md Question.Type, Question.Difficulty, Source.Kind, Source.Status, Test.Origin, Attempt.Status, AttemptAnswer.GradedBy, Import.Status, ClaudeRequest.Kind, and ClaudeRequest.Status
- [ ] T018 [P] Create Models/Entities/Topic.cs, Source.cs, and Question.cs with the fields in data-model.md "Topic", "Source", and "Question"
- [ ] T019 [P] Create Models/Entities/Test.cs, TestQuestion.cs, Attempt.cs, and AttemptAnswer.cs with the fields in data-model.md "Test", "TestQuestion", "Attempt", and "AttemptAnswer"
- [ ] T020 [P] Create Models/Entities/Import.cs, DraftQuestion.cs, and ClaudeRequest.cs with the fields in data-model.md "Import", "DraftQuestion", and "ClaudeRequest"
- [ ] T021 [P] Create Models/QuestionBodies/MultipleChoice/ with content, answer, and response records matching contracts/question-types/multiple-choice.schema.json and the response shape in grading.md "Responses and grading"
- [ ] T022 [P] Create Models/QuestionBodies/MultipleSelect/ the same way, from multiple-select.schema.json and grading.md
- [ ] T023 [P] Create Models/QuestionBodies/TrueFalse/ the same way, from true-false.schema.json and grading.md
- [ ] T024 [P] Create Models/QuestionBodies/FillInCode/ the same way, from fill-in-code.schema.json and grading.md
- [ ] T025 [P] Create Models/QuestionBodies/PredictOutput/ the same way, from predict-output.schema.json and grading.md
- [ ] T026 [P] Create Models/QuestionBodies/SpotTheBug/ the same way, from spot-the-bug.schema.json and grading.md
- [ ] T027 [P] Create Models/QuestionBodies/OrderCode/ the same way, from order-code.schema.json and grading.md
- [ ] T028 [P] Create Models/QuestionBodies/Matching/ the same way, from matching.schema.json and grading.md
- [ ] T029 [P] Create Models/QuestionBodies/ShortAnswer/ the same way, from short-answer.schema.json and grading.md
- [ ] T030 [P] Create Models/QuestionBodies/FixCode/ the same way, from fix-code.schema.json and grading.md

### Data layer and migrations

- [ ] T031 [P] Create Tests/Integration/TestApp/TestDatabase.cs, which gives each test class its own uniquely named LocalDB database created by the migrations, empties the tables before each test, drops the database afterwards, and drops test databases left by an aborted run (research R10, R19)
- [ ] T032 Write Tests/Integration/Data/DatabaseRulesTests.cs covering every row of both tables in data-model.md "Rules enforced by the database", including data-model.md Topic.NameKey uniqueness, one in-progress Attempt per Test, unique TestQuestion.Position per test, one AttemptAnswer per question per attempt, the DraftQuestion.ImportId or DraftQuestion.RequestId check, and the delete and clear behaviour (Principle X)
- [ ] T033 Write Tests/Integration/Data/UnitOfWorkTests.cs: one transaction per operation; nothing saved when the operation fails; a second writer that changes a status waits and then sees the first writer's status; dates round-trip as UTC and sort correctly (Principle X, research R17)
- [ ] T034 [P] Create Data/Configurations/TopicConfiguration.cs, SourceConfiguration.cs, and QuestionConfiguration.cs for data-model.md Topic.Name, Topic.NameKey, Topic.Description, Source.Kind, Source.Reference, Source.ImportId, Source.StoredFile, Source.Status, Question.Type, Question.Prompt, Question.Body, Question.Difficulty, Question.Explanation, Question.AiGenerated, Question.SourceId, and Question.Fingerprint, with the indexes in data-model.md "Question"
- [ ] T035 [P] Create Data/Configurations/TestConfiguration.cs, TestQuestionConfiguration.cs, AttemptConfiguration.cs, and AttemptAnswerConfiguration.cs for data-model.md Test.Name, Test.Origin, TestQuestion.Position, TestQuestion.QuestionId, TestQuestion.Type, TestQuestion.Prompt, TestQuestion.Body, TestQuestion.Explanation, TestQuestion.Difficulty, Attempt.Status, Attempt.PresentationJson, Attempt.Score, Attempt.PendingCount, AttemptAnswer.Score, AttemptAnswer.GradedBy, AttemptAnswer.Reason, AttemptAnswer.DetailJson, AttemptAnswer.TestQuestionId, and AttemptAnswer.ResponseJson
- [ ] T036 [P] Create Data/Configurations/ImportConfiguration.cs, DraftQuestionConfiguration.cs, and ClaudeRequestConfiguration.cs for data-model.md Import.Status, DraftQuestion.ImportId, DraftQuestion.RequestId, DraftQuestion.SourceId, DraftQuestion.Type, DraftQuestion.Prompt, DraftQuestion.Body, DraftQuestion.Explanation, DraftQuestion.Difficulty, DraftQuestion.AiGenerated, DraftQuestion.ProblemsJson, DraftQuestion.DuplicateOfId, ClaudeRequest.Kind, ClaudeRequest.Status, ClaudeRequest.DetailsJson, ClaudeRequest.TestId, and ClaudeRequest.AttemptId
- [ ] T037 Create Data/AppDbContext.cs: apply every configuration class; store enumerations as the data-model's text values; store dates as UTC `DateTime` in `datetime2`; call `UseCompatibilityLevel(150)` to match the LocalDB minimum in scripts/check-prerequisites.ps1; lazy loading off (data-model.md introduction, Principle X, research R17, R19)
- [ ] T038 Create Data/Options/DataOptions.cs for the `Data:Directory` setting, defaulting to `%LOCALAPPDATA%\TechKnowledgeTester`, and the `ConnectionStrings:App` connection string, defaulting to `Server=(localdb)\MSSQLLocalDB;Database=TechKnowledgeTester;Trusted_Connection=True`, both validated at startup (research R11; constitution Technology Standards)
- [ ] T039 Create Data/IUnitOfWork.cs and Data/UnitOfWork.cs: an operation runs in one transaction opened before any status is read, status reads take `UPDLOCK, ROWLOCK`, and repositories never save (research R17, Principle X)
- [ ] T040 Write Tests/Integration/Migrations/MigrationTests.cs: all migrations apply to an empty database; a harness fills a database at the previous migration, upgrades it, and checks the data, for each migration after the first (Principle VI, research R17)
- [ ] T041 Generate the initial migration in Data/Migrations/ with `dotnet tool run dotnet-ef migrations add InitialCreate`
- [ ] T042 Write Tests/Integration/Data/StartupMigrationTests.cs: when migrations are pending, `BACKUP DATABASE` writes a `.bak` file to the backups folder first and then the database is migrated; when none are pending, no backup is made (research R11, Principle X)
- [ ] T043 Create Data/Migrations/DatabaseMigrator.cs with its interface, which backs up and then migrates at startup, and Data/DataServiceRegistration.cs with `AddDataServices()` (Principle II, research R11)

### Question schemas and validation

- [ ] T044 Copy contracts/question-types/*.schema.json into Business/QuestionTypes/Schemas/ as embedded resources; from now on this copy is the live one (plan "Structure Decision")
- [ ] T045 Create Business/Results/ValidationError.cs with `code`, `path`, and `message`, and Business/Results/ErrorCodes.cs with the codes in grading.md "Validation errors"
- [ ] T046 Create Business/Results/Result.cs and Business/Results/Failure.cs so expected failures are returned with a code from api.md "Conventions" and "Conflict codes" rather than thrown (constitution Technology Standards). The plan does not name this folder; see report gap G3
- [ ] T047 Write Tests/Unit/QuestionTypes/SchemaValidationTests.cs: each schema's own example is valid; for each type, a missing answer, an empty or whitespace prompt, a prompt of 4,001 characters, and an unknown difficulty each return code `schema` with a JSON Pointer path (grading.md "Validation errors", common.schema.json)
- [ ] T048 [P] Write Tests/Unit/QuestionTypes/MultipleChoiceRulesTests.cs for duplicate ids, duplicate texts, and an unknown option (grading.md "Cross-field rules")
- [ ] T049 [P] Write Tests/Unit/QuestionTypes/MultipleSelectRulesTests.cs for the same rules applied to every entry in `optionIds` (grading.md "Cross-field rules")
- [ ] T050 [P] Write Tests/Unit/QuestionTypes/FillInCodeRulesTests.cs for duplicate markers, and markers that do not match `blanks` one to one (grading.md "Cross-field rules")
- [ ] T051 [P] Write Tests/Unit/QuestionTypes/SpotTheBugRulesTests.cs for line 0, a line past the end, and a blank line (grading.md "Cross-field rules")
- [ ] T052 [P] Write Tests/Unit/QuestionTypes/OrderCodeRulesTests.cs for duplicate ids and an `order` that misses or repeats an id (grading.md "Cross-field rules")
- [ ] T053 [P] Write Tests/Unit/QuestionTypes/MatchingRulesTests.cs for duplicate ids per side, a left item in no pair or two pairs, a right item used twice, and duplicate right texts (grading.md "Cross-field rules")
- [ ] T054 Create Business/QuestionTypes/ICrossFieldRule.cs and one rule class per type with rules: MultipleChoiceRule.cs, MultipleSelectRule.cs, FillInCodeRule.cs, SpotTheBugRule.cs, OrderCodeRule.cs, and MatchingRule.cs (grading.md "Cross-field rules", Principle I)
- [ ] T055 Create Business/QuestionTypes/QuestionBodySerializer.cs, which reads and writes data-model.md Question.Body as the typed records for its type (research R3)
- [ ] T056 Create Business/QuestionTypes/IQuestionValidator.cs and QuestionValidator.cs: validate against the schema, then the type's rule, and return every error found (grading.md introduction, research R4)
- [ ] T057 Create Business/QuestionTypes/QuestionTypeCatalog.cs, which lists each type's name, schema, and example, and Business/BusinessServiceRegistration.cs with `AddBusinessServices()` (api.md "Topics and question types", Principle II)

### API request pipeline

- [ ] T058 Create Tests/Integration/TestApp/TestAppFactory.cs: a WebApplicationFactory that uses a temporary data folder and its own LocalDB database, captures log entries, and lets a test replace a service (research R10)
- [ ] T059 [P] Write Tests/Integration/Pipeline/HostFilteringTests.cs: a request for any host other than localhost gets the framework's plain 400 response; this records the departure in plan.md "Complexity Tracking" (research R8)
- [ ] T060 [P] Write Tests/Integration/Pipeline/RequestLoggingTests.cs: one entry per request with method, path, route, status, duration, and trace id; no headers, query string, or body (Principle VIII, research R15)
- [ ] T061 [P] Write Tests/Integration/Pipeline/SecurityHeadersTests.cs: the content security policy, `nosniff`, frame, and referrer headers are present on a success, a 404, and a 500 (Principle VIII, research R15)
- [ ] T062 [P] Write Tests/Integration/Pipeline/ExceptionHandlingTests.cs: an unexpected exception from a replaced service gives a 500 problem with code `unexpected` and a trace id that matches the log, and no stack trace or path; a malformed request keeps its 4xx status; a request cancelled by the client is not logged as an error (Principle VIII, research R15)
- [ ] T063 [P] Write Tests/Integration/Pipeline/RequestGuardTests.cs: 403 `foreign-origin` for another website's origin; 415 `unsupported-content-type` for a body that is not JSON or multipart; requests with no Origin header are allowed; `http://localhost:4200` is allowed only in development (research R8, R15)
- [ ] T064 [P] Write Tests/Integration/Pipeline/StaticFilesAndFallbackTests.cs: a built file is served; a front-end route returns index.html; an unknown `/api` path returns a 404 problem (Principle VIII, research R15)
- [ ] T065 [P] Write Tests/Integration/Pipeline/ProblemFormatTests.cs: a failed request validation gives 400 with code `invalid-input` and an `errors` list using item code `invalid-value`; an unsupported method gives a 405 problem; every problem has `code` and `traceId` (api.md "Conventions", research R16)
- [ ] T066 Create Api/appsettings.json and Api/appsettings.Development.json: Kestrel on `http://localhost:5123` only, `AllowedHosts` set to `localhost`, `Microsoft.AspNetCore.HttpLogging` at Information, log scopes on, and allowed origins with `http://localhost:4200` added in development (research R8, R15)
- [ ] T067 Create Api/ErrorHandling/ProblemCodes.cs and Api/ErrorHandling/ProblemDetailsSetup.cs, which add `code` and the trace id to every problem and turn grouped validation errors into the `errors` list (api.md "Conventions", research R16)
- [ ] T068 Create Api/ErrorHandling/FailureResults.cs, which turns a Business `Failure` into a problem response with its status, code, and extra fields (api.md "Conflict codes")
- [ ] T069 [P] Create Api/Logging/RouteLoggingInterceptor.cs, which adds the matched route to the request log, falling back to the failing endpoint after an exception (research R15)
- [ ] T070 [P] Create Api/Middleware/SecurityHeadersMiddleware.cs, which sets its headers when the response starts so they survive the exception handler (research R15)
- [ ] T071 [P] Create Api/Middleware/RequestGuardMiddleware.cs and Api/Middleware/RequestGuardOptions.cs (research R8, R15)
- [ ] T072 Create Api/Startup/ApiServiceRegistration.cs with `AddApiServices()`: problem details, built-in validation, OpenAPI, HTTP logging in one combined entry, JSON with camel-case names and kebab-case enumerations, `TimeProvider`, options validated at startup, and an exception handler that keeps 4xx statuses (research R15, R16; Principle II)
- [ ] T073 Create Api/Startup/RequestPipeline.cs with `UseRequestPipeline()`, following plan.md "Request Pipeline" in order, with `UseRouting()` called explicitly after static files (Principle VIII, research R15)
- [ ] T074 Create Api/Startup/EndpointMapping.cs with `MapApiEndpoints()`: an `/api` group, the 404 problem for unknown `/api` paths, the fallback to index.html, and OpenAPI in development only (research R15, R16)
- [ ] T075 Write Api/Program.cs so it only calls the registration methods of each layer, runs the database migrator, and calls `UseRequestPipeline()` and `MapApiEndpoints()` (Principle I)
- [ ] T076 [P] Write Tests/Integration/Endpoints/HealthEndpointsTests.cs for GET `/api/health` (api.md "Health")
- [ ] T077 Create Api/Endpoints/HealthEndpoints.cs (api.md "Health")
- [ ] T078 [P] Write Tests/Integration/Endpoints/QuestionTypeEndpointsTests.cs for GET `/question-types` and GET `/question-types/{type}`, including 404 for an unknown type (api.md "Topics and question types")
- [ ] T079 Create Api/Contracts/QuestionTypes/ and Api/Endpoints/QuestionTypeEndpoints.cs (api.md "Topics and question types")

### Front-end project, styling, and quality rules

- [ ] T080 Generate an Angular 22 workspace with SCSS, routing, strict mode, and Vitest in a temporary folder using `npx @angular/cli@22`, then merge it into frontend/, keeping "engines" and adding the CLI as a local dev dependency; commit frontend/package-lock.json (research R1, R10, R14)
- [ ] T081 Configure frontend/angular.json and frontend/tsconfig.json: build output to Api/wwwroot; a production budget that fails above 1 MB initial size; critical CSS inlining off; strict TypeScript and strict templates; and frontend/proxy.conf.json sending `/api` to port 5123 (research R15, R18; constitution Front end)
- [ ] T082 Create frontend/eslint.config.js with angular-eslint: no `any`; OnPush change detection; no inline templates or styles; functions at most 40 lines; component classes at most 200; no import from inside another feature; no `HttpClient` in components or pages (Principles II, III, IV; research R14)
- [ ] T083 [P] Create frontend/.stylelintrc.json: nesting at most 3 levels; no `!important`, `::ng-deep`, or `@import`; no literal colours, spacing, type sizes, or radii outside src/styles/ (Principle V, research R14)
- [ ] T084 [P] Create frontend/.prettierrc (research R14)
- [ ] T085 Create frontend/tools/check-file-sizes.mjs, which fails when a component template exceeds 120 lines or a style file exceeds 150, not counting blank lines, and run it from the `lint` script in frontend/package.json (Principle IV). See report gap G1
- [ ] T086 Create frontend/src/styles/_variables.scss, _mixins.scss, _base.scss, and main.scss with colours that meet WCAG 2.2 AA contrast, spacing, type sizes, radii, shadows, breakpoints, and a visible focus style (Principle V; constitution Front end)

### Front-end core services and shared components

- [ ] T087 [P] Create app/core/api/api-error.ts with the `ApiError` kinds in research R18, and app/core/api/api-config.ts with the API base address
- [ ] T088 Write app/core/errors/http-error.interceptor.spec.ts: each status becomes the right `ApiError` kind, keeping `code`, `errors`, and `traceId`; no connection becomes `offline` (research R18)
- [ ] T089 Create app/core/errors/http-error.interceptor.ts (research R18, Principle XI)
- [ ] T090 Write app/core/notifications/notification.service.spec.ts, then create app/core/notifications/notification.service.ts and the component folder app/core/notifications/notification-list/, which announces messages through a live region (research R18, Principle XI)
- [ ] T091 Write app/core/errors/global-error-handler.spec.ts, then create app/core/errors/global-error-handler.ts, which logs to the console and shows a notification with the trace id when there is one (research R18)
- [ ] T092 Write app/core/guards/unsaved-changes.guard.spec.ts, then create app/core/guards/unsaved-changes.guard.ts as a function guard for components that report unsaved changes (research R18, Principle XI)
- [ ] T093 Create the component folder app/core/shell/app-shell/ with a header, navigation, skip link, and page frame, all usable by keyboard (plan "Project Structure"; constitution Front end)
- [ ] T094 Create app/core/core.providers.ts, app/app.config.ts, and app/app.routes.ts: the HTTP client with the interceptor, the global error handler, and lazy-loaded feature routes (Principles III, XI)
- [ ] T095 [P] Create the component folder app/shared/components/button/
- [ ] T096 [P] Create the component folder app/shared/components/dialog/ using Angular CDK, with focus trapping and Escape to close (research R9)
- [ ] T097 [P] Create the component folders app/shared/components/loading-state/, empty-state/, and error-state/ for screens that load data (constitution Front end)
- [ ] T098 [P] Create the component folder app/shared/components/field-errors/, which shows a form control's errors, including errors from the server matched by path (Principle IV)
- [ ] T099 [P] Create the question types in app/shared/models/, one file per question type, mirroring contracts/question-types/ and grading.md "Responses and grading"

### Run scripts and end-to-end harness

- [ ] T100 Create scripts/dev.ps1, which runs the API and the Angular dev server together using `npm.cmd` and stops both on Ctrl+C (research R12)
- [ ] T101 Create scripts/start.ps1, which installs packages and builds when needed, then runs one process at `http://localhost:5123`, and names the process using the port when it is busy (research R12, quickstart.md "Problems")
- [ ] T102 Create frontend/playwright.config.ts using the `msedge` channel against the built app with a temporary `Data:Directory` and its own LocalDB database, and frontend/e2e/smoke.spec.ts, which checks that the app loads and the shell works by keyboard (research R10)
- [ ] T103 Checkpoint: run every checkpoint command; confirm with `curl.exe` that the app answers on localhost:5123 only; update quickstart.md "For developers" if any command changed

**Checkpoint**: The foundation is ready. Stories can begin.

---

## Phase 3: User Story 1 - Take a test on a topic from saved questions (Priority: P1) 🎯 MVP

**Goal**: Starter questions for Angular and Java covering all ten types; build a test from the bank, take it, submit, see results, self-mark free text, and resume after closing the browser (Build Order stage 3).

**Independent Test**: With only the starter questions, start a Java test with one question of each type, answer all of them, and check the score and feedback for each question (quickstart scenarios 2 to 4).

### Tests for User Story 1

- [ ] T104 [P] [US1] Write Tests/Unit/Grading/TextNormalizerTests.cs: line endings become `\n`; trailing spaces on each line and trailing blank lines are removed for output comparison; blanks are trimmed (grading.md "Responses and grading")
- [ ] T105 [P] [US1] Write Tests/Unit/Grading/MultipleChoiceGraderTests.cs, MultipleSelectGraderTests.cs, and TrueFalseGraderTests.cs, including unanswered scoring 0 and the correct and missed choices shown for multiple select (grading.md "Responses and grading")
- [ ] T106 [P] [US1] Write Tests/Unit/Grading/FillInCodeGraderTests.cs and MatchingGraderTests.cs for fractional scores, case-sensitive comparison, and several accepted answers per blank (grading.md, FR-033)
- [ ] T107 [P] [US1] Write Tests/Unit/Grading/PredictOutputGraderTests.cs, SpotTheBugGraderTests.cs, and OrderCodeGraderTests.cs, including interchangeable identical items and wrong positions shown (grading.md "Responses and grading")
- [ ] T108 [P] [US1] Write Tests/Unit/Questions/FingerprintCalculatorTests.cs: the same type, prompt, and code give the same fingerprint after normalization (data-model.md Question.Fingerprint). See report gap G4
- [ ] T109 [P] [US1] Write Tests/Unit/Tests/TestBuilderTests.cs: counts must total 1 to 100; a shortfall returns what is available and creates nothing; the difficulty filter; never-seen questions first, then least recently seen, at random within each group; each TestQuestion is a copy of its question (api.md "Tests", FR-013, FR-014, FR-032). See report gap G5
- [ ] T110 [P] [US1] Write Tests/Unit/Attempts/PresentationBuilderTests.cs: order-code items and matching right-hand lists are always shuffled, and an order-code shuffle that comes out correct is shuffled again; question and option order are shuffled only on request (grading.md "Presentation", FR-019)
- [ ] T111 [P] [US1] Write Tests/Unit/Attempts/AttemptScorerTests.cs: total, provisional while data-model.md Attempt.PendingCount is above zero, percentage, and breakdown by type (grading.md "Totals")
- [ ] T112 [P] [US1] Write Tests/Unit/Attempts/AttemptServiceTests.cs: `attempt-in-progress` with the existing id; saving and clearing an answer; `unanswered-questions` with positions unless confirmed; abandon; `attempt-closed` after an attempt ends; `attempt-not-submitted` for early results (api.md "Attempts" and "Conflict codes", data-model.md "Attempt")
- [ ] T113 [P] [US1] Write Tests/Unit/Attempts/MarkingServiceTests.cs: only short-answer and fix-code can be marked; marks can be changed at any time and the total updates; automatically graded types cannot be overridden (grading.md "Marking free text", FR-021, FR-034)
- [ ] T114 [P] [US1] Write Tests/Integration/StarterQuestionsTests.cs: on first run, Angular and Java exist with at least one valid question of every type; they are not recreated after the user deletes them (data-model.md "Topic"). See report gap G2
- [ ] T115 [P] [US1] Write Tests/Integration/Endpoints/TopicEndpointsTests.cs for GET `/topics` with counts and GET `/topics/{id}/availability` with the difficulty filter (api.md "Topics and question types")
- [ ] T116 [P] [US1] Write Tests/Integration/Endpoints/TestEndpointsTests.cs for POST `/topics/{id}/tests`, including 409 `not-enough-questions` with `available`, and GET `/tests/{id}` returning no questions or answers (api.md "Tests")
- [ ] T117 [P] [US1] Write Tests/Integration/Endpoints/AttemptEndpointsTests.cs for starting, resuming without answers or explanations, saving, submitting, abandoning, results, and marking, plus results for a 100-question attempt arriving within 2 seconds (api.md "Attempts", SC-005)

### Implementation for User Story 1

- [ ] T118 [P] [US1] Create Business/Grading/TextNormalizer.cs (grading.md "Responses and grading")
- [ ] T119 [US1] Create Business/Grading/IGrader.cs and Business/Grading/GradeResult.cs (score and detail), and one grader per automatically graded type: MultipleChoiceGrader.cs, MultipleSelectGrader.cs, TrueFalseGrader.cs, FillInCodeGrader.cs, PredictOutputGrader.cs, SpotTheBugGrader.cs, OrderCodeGrader.cs, and MatchingGrader.cs (grading.md, Principle I)
- [ ] T120 [US1] Create Business/Grading/GradingService.cs, which picks the grader for each type from the injected graders and leaves free-text answers waiting to be marked (grading.md "Marking free text", Principle II)
- [ ] T121 [P] [US1] Create Business/Questions/FingerprintCalculator.cs (data-model.md Question.Fingerprint)
- [ ] T122 [P] [US1] Create Data/Repositories/ITopicRepository.cs and TopicRepository.cs with topic lists with question and test counts, and availability per type, as untracked projections (api.md "Topics and question types", Principle X)
- [ ] T123 [P] [US1] Create Data/Repositories/IQuestionRepository.cs and QuestionRepository.cs with "pick questions for a test" by type, difficulty, and when each was last seen, and adding many questions (research R13, Principle X)
- [ ] T124 [P] [US1] Create Data/Repositories/ITestRepository.cs and TestRepository.cs with creating a test and its TestQuestion copies (data-model.md TestQuestion.Position, TestQuestion.QuestionId) and reading a summary
- [ ] T125 [P] [US1] Create Data/Repositories/IAttemptRepository.cs and AttemptRepository.cs with finding the in-progress attempt, saving an answer, and loading an attempt with its answers and presentation (data-model.md Attempt.PresentationJson, Attempt.CurrentPosition, Attempt.ActiveSeconds)
- [ ] T126 [P] [US1] Write Data/StarterQuestions/angular.json and Data/StarterQuestions/java.json with at least one question of each of the ten types each, valid against their schemas (data-model.md "Topic", SC-002)
- [ ] T127 [US1] Create Data/StarterQuestions/StarterQuestionSeeder.cs, which adds the starter topics with one `starter` source and their questions only on first run (data-model.md "Topic" and Source.Kind). See report gap G2
- [ ] T128 [P] [US1] Create Business/Topics/TopicQueryService.cs for the topic list and availability (api.md "Topics and question types")
- [ ] T129 [US1] Create Business/Tests/TestBuilder.cs, which chooses questions with an injected random source, and Business/Tests/TestService.cs, which creates the test in one unit of work with a default name from the topic and date (data-model.md Test.Name, Test.Origin; api.md "Tests")
- [ ] T130 [P] [US1] Create Business/Attempts/PresentationBuilder.cs (grading.md "Presentation")
- [ ] T131 [P] [US1] Create Business/Attempts/AttemptScorer.cs (grading.md "Totals")
- [ ] T132 [US1] Create Business/Attempts/AttemptService.cs for starting, resuming, saving answers with position and active seconds, submitting, and abandoning, checking status inside the transaction (data-model.md Attempt.Status, Attempt.Score, Attempt.PendingCount, Attempt.StartedAt, Attempt.EndedAt; Principle X)
- [ ] T133 [US1] Create Business/Attempts/ResultsService.cs for score, pending count, breakdown by type, and every question with response, answer, status, explanation, and reason (api.md "Attempts", FR-022)
- [ ] T134 [US1] Create Business/Attempts/MarkingService.cs for self-marking and overrides (data-model.md AttemptAnswer.Score, AttemptAnswer.GradedBy, AttemptAnswer.GradedAt; FR-021, FR-034)
- [ ] T135 [P] [US1] Create Api/Contracts/Topics/ with the topic list and availability response types
- [ ] T136 [P] [US1] Create Api/Contracts/Tests/ with the build-test request, validated by built-in validation, and the summary response (api.md "Tests")
- [ ] T137 [P] [US1] Create Api/Contracts/Attempts/ with requests and responses for starting, resuming, saving, submitting, results, and marking (api.md "Attempts")
- [ ] T138 [US1] Create Api/Endpoints/TopicEndpoints.cs with GET `/topics` and GET `/topics/{id}/availability` (api.md "Topics and question types")
- [ ] T139 [US1] Create Api/Endpoints/TestEndpoints.cs with POST `/topics/{id}/tests` and GET `/tests/{id}` (api.md "Tests")
- [ ] T140 [US1] Create Api/Endpoints/AttemptEndpoints.cs with every attempt endpoint except `claude-grading` (api.md "Attempts")
- [ ] T141 [P] [US1] Create app/core/api/topics-api.service.ts, tests-api.service.ts, and attempts-api.service.ts, with specs using the HTTP testing controller (Principles II, XI)
- [ ] T142 [P] [US1] Create the component folder app/shared/components/code-display/ with highlight.js loaded only when needed, common languages only, and plain text for others; text is never rendered as HTML (research R9, R18)
- [ ] T143 [P] [US1] Create the component folder app/shared/components/code-editor/ with CodeMirror 6 loaded only when needed and full keyboard use (research R9, R18)
- [ ] T144 [P] [US1] Create the component folder app/shared/components/start-options/ for shuffling question and option order, so test setup and saved tests both use it (FR-019, Principle III)
- [ ] T145 [US1] Create app/question-types/registry.ts and registry.spec.ts, mapping each type name to its answer component; editors are added in Story 2 (plan "Project Structure")
- [ ] T146 [P] [US1] Create the component folder app/question-types/multiple-choice/answer/ with an answering mode and a read-only review mode that shows the correct answer (grading.md "Responses and grading")
- [ ] T147 [P] [US1] Create the component folder app/question-types/multiple-select/answer/ the same way, showing correct and missed choices in review
- [ ] T148 [P] [US1] Create the component folder app/question-types/true-false/answer/ the same way
- [ ] T149 [P] [US1] Create the component folder app/question-types/fill-in-code/answer/ the same way, showing which blanks were right in review
- [ ] T150 [P] [US1] Create the component folder app/question-types/predict-output/answer/ the same way, keeping line breaks and indentation
- [ ] T151 [P] [US1] Create the component folder app/question-types/spot-the-bug/answer/ the same way, with numbered lines that can be selected by keyboard
- [ ] T152 [P] [US1] Create the component folder app/question-types/order-code/answer/ the same way, with CDK drag and drop plus move-up and move-down buttons, and wrong positions shown in review
- [ ] T153 [P] [US1] Create the component folder app/question-types/matching/answer/ the same way, with a keyboard alternative to dragging and correct pairs shown in review
- [ ] T154 [P] [US1] Create the component folder app/question-types/short-answer/answer/ the same way, showing the model answer and key points in review
- [ ] T155 [P] [US1] Create the component folder app/question-types/fix-code/answer/ the same way, using the code editor and showing the model answer in review
- [ ] T156 [US1] Create app/features/topics/topics.routes.ts, topics.store.ts, the page folder app/features/topics/pages/topics-page/ with loading, empty, and error states, and the component folder app/features/topics/components/topic-card/ (FR-012, SC-001)
- [ ] T157 [US1] Create app/features/test-setup/test-setup.routes.ts and test-setup.store.ts (FR-012, FR-013)
- [ ] T158 [P] [US1] Create the component folder app/features/test-setup/components/type-count-picker/, which shows availability per type and keeps the total between 1 and 100 (FR-013, api.md "Tests")
- [ ] T159 [P] [US1] Create the component folder app/features/test-setup/components/test-filters/ for difficulty and preferring unseen questions (FR-013)
- [ ] T160 [P] [US1] Create the component folder app/features/test-setup/components/shortfall-notice/, which shows what is available when the bank is short (spec Story 1 scenario 4; the Claude option comes in Story 3)
- [ ] T161 [US1] Create the page folder app/features/test-setup/pages/test-setup-page/, which arranges the components above and start-options, and handles a topic with no questions (spec "Edge Cases")
- [ ] T162 [US1] Create app/features/take-test/take-test.routes.ts and take-test.store.ts, which save each answer with position and active seconds, pausing the clock while the page is hidden (FR-018, FR-020; data-model.md Attempt.ActiveSeconds)
- [ ] T163 [P] [US1] Create the component folders question-card/, progress-bar/, and question-navigation/ under app/features/take-test/components/ (FR-018)
- [ ] T164 [P] [US1] Create the component folders submit-confirmation/ and resume-prompt/ under app/features/take-test/components/, for unanswered questions and for resuming or abandoning an attempt in progress (FR-018, FR-020)
- [ ] T165 [US1] Create the page folder app/features/take-test/pages/take-test-page/ (plan "Project Structure" example)
- [ ] T166 [US1] Create app/features/results/results.routes.ts and results.store.ts (FR-022)
- [ ] T167 [P] [US1] Create the component folders score-summary/ and type-breakdown/ under app/features/results/components/, showing at most 2 decimals and percentages with none (grading.md "Totals")
- [ ] T168 [P] [US1] Create the component folders question-result/ and self-mark-control/ under app/features/results/components/ (FR-021, FR-022, FR-034)
- [ ] T169 [US1] Create the page folder app/features/results/pages/results-page/, marking the score provisional while answers wait to be marked (grading.md "Marking free text")
- [ ] T170 [P] [US1] Write frontend/e2e/take-test.spec.ts for quickstart scenario 2, using every type once (SC-002) and checking the 5-interaction limit (SC-001)
- [ ] T171 [P] [US1] Write frontend/e2e/resume.spec.ts for quickstart scenario 3 (FR-020, SC-007)
- [ ] T172 [P] [US1] Write frontend/e2e/shortfall.spec.ts for quickstart scenario 4
- [ ] T173 [US1] Checkpoint: run every checkpoint command; time the first question from a fresh start (SC-001); update quickstart.md if a scenario changed

**Checkpoint**: The first usable version. A learner can take and review tests from the starter questions without Claude.

---

## Phase 4: User Story 2 - Add questions from different sources, without Claude (Priority: P2)

**Goal**: Create topics; import pasted text, documents, and web pages; review, edit, discard, and accept drafts with duplicate flags. The ten question editors are built here (Build Order stage 4).

**Independent Test**: Import a text file with 10 questions into a new topic "Kubernetes", edit one, discard one, accept the rest, and find 9 questions in the bank with the file name as their source (quickstart scenario 5).

### Tests for User Story 2

- [ ] T174 [P] [US2] Write Tests/Unit/Topics/TopicServiceTests.cs for creating a topic: names trimmed; `name-taken` in any letter case; length limits (data-model.md Topic.Name, Topic.NameKey, Topic.Description; FR-002)
- [ ] T175 [P] [US2] Write Tests/Unit/Imports/QuestionParserTests.cs for every row of import-format.md "Recognized patterns", each rule in "Choosing a type" in order, answer keys, incomplete questions, and the 500,000-character limit (import-format.md)
- [ ] T176 [P] [US2] Write Tests/Unit/Imports/PlainTextExtractorTests.cs and MarkdownExtractorTests.cs, covering byte order marks and fenced code with its language (import-format.md "From source to text")
- [ ] T177 [P] [US2] Write Tests/Unit/Imports/DocxExtractorTests.cs and PdfExtractorTests.cs with files in Tests/Fixtures/Imports/: automatic numbering, fixed-width code, and a scanned PDF reported as unreadable (import-format.md, research R5)
- [ ] T178 [P] [US2] Write Tests/Unit/Imports/WebPageExtractorTests.cs with a fake HTTP handler: main content only, `<pre>` kept as code, and an empty page reported as unreadable (import-format.md, research R5)
- [ ] T179 [P] [US2] Write Tests/Unit/Imports/WebAddressGuardTests.cs: only `http` and `https`; loopback, private, and link-local addresses refused at connection time, including after a redirect; 20 seconds, 5 redirects, and 5 MB limits (research R6)
- [ ] T180 [P] [US2] Write Tests/Unit/Imports/DuplicateDetectorTests.cs: matching fingerprints, and the same type and code with at least 85% of prompt words overlapping, tested at 84% and 85% (data-model.md "Question" Duplicates, FR-009)
- [ ] T181 [P] [US2] Write Tests/Unit/Imports/UploadValidatorTests.cs: supported types only, `.doc` refused, 20 MB per file, at most 10 web addresses (spec "Assumptions", research R5)
- [ ] T182 [P] [US2] Write Tests/Unit/Imports/ImportServiceTests.cs: each source reported separately; nothing kept when every source fails; `accept` with `all` skips duplicates and incomplete drafts and lists them; the import completes when no drafts remain; uploaded files are deleted when it ends (api.md "Imports", data-model.md "Import" and "DraftQuestion")
- [ ] T183 [P] [US2] Add at least 50 questions following the recognized patterns, spread over the five source formats, to Tests/Fixtures/Imports/, and write Tests/Unit/Imports/ExtractionAccuracyTests.cs requiring at least 90% detected with the right type and answer (import-format.md "Measuring SC-003")
- [ ] T184 [P] [US2] Add POST `/topics` cases to Tests/Integration/Endpoints/TopicEndpointsTests.cs (api.md "Topics and question types")
- [ ] T185 [P] [US2] Write Tests/Integration/Endpoints/ImportEndpointsTests.cs for every import endpoint except `propose`: multipart upload, 413 above the limits, 422 when every source fails, draft edits saving incomplete drafts, accept, discard, and `import-closed` (api.md "Imports", research R15)

### Implementation for User Story 2

- [ ] T186 [US2] Add PdfPig 0.1.16, DocumentFormat.OpenXml 3.5.1, AngleSharp 1.11.2, and Markdig 1.8.0 to Business (research R5)
- [ ] T187 [P] [US2] Create Data/Files/IFileStore.cs and Data/Files/FileStore.cs, storing uploads under generated names in the uploads folder, outside wwwroot, and deleting files only after the transaction succeeds (data-model.md Source.StoredFile, "Rules enforced by the database"; constitution Security)
- [ ] T188 [P] [US2] Create Data/Repositories/IImportRepository.cs and ImportRepository.cs with imports, their sources, and drafts (data-model.md Import.Status, Source.ExtractedText, Source.Message, DraftQuestion.ProblemsJson, DraftQuestion.DuplicateOfId)
- [ ] T189 [US2] Add topic creation to Data/Repositories/TopicRepository.cs, and fingerprint and same-type-and-code lookups to Data/Repositories/QuestionRepository.cs (data-model.md Topic.NameKey, Question.Fingerprint)
- [ ] T190 [US2] Create Business/Topics/TopicService.cs for creating a topic with its shared `manual` source (data-model.md "Topic" and "Source")
- [ ] T191 [P] [US2] Create Business/Imports/IExtractor.cs, PlainTextExtractor.cs, and MarkdownExtractor.cs (import-format.md "From source to text")
- [ ] T192 [P] [US2] Create Business/Imports/DocxExtractor.cs and PdfExtractor.cs (import-format.md, research R5)
- [ ] T193 [P] [US2] Create Business/Imports/WebAddressGuard.cs and Business/Imports/WebPageExtractor.cs, using a named client from the HTTP client factory with the address check in its connection handler, registered in BusinessServiceRegistration.cs (research R6; constitution Technology Standards)
- [ ] T194 [US2] Create the shared parser in Business/Imports/: QuestionBlockSplitter.cs, TypeDetector.cs, and AnswerReader.cs, each under the size limits, combined by QuestionParser.cs (import-format.md, research R5)
- [ ] T195 [P] [US2] Create Business/Imports/DuplicateDetector.cs (data-model.md "Question" Duplicates)
- [ ] T196 [P] [US2] Create Business/Imports/UploadValidator.cs (spec "Assumptions")
- [ ] T197 [US2] Create Business/Imports/ImportService.cs for submitting material, and Business/Imports/ImportReviewService.cs for editing drafts, changing their type, discarding, accepting, and ending the import (api.md "Imports", data-model.md Import.Status, Import.CompletedAt, and "DraftQuestion"; FR-008, FR-011)
- [ ] T198 [P] [US2] Create Api/Contracts/Imports/ and the create-topic request in Api/Contracts/Topics/ (api.md "Imports", "Topics and question types")
- [ ] T199 [US2] Add POST `/topics` to Api/Endpoints/TopicEndpoints.cs
- [ ] T200 [US2] Create Api/Endpoints/ImportEndpoints.cs with every import endpoint except `propose`: 20 MB per file and 210 MB per request on the upload endpoint only, and the framework's antiforgery check turned off there (api.md "Imports", research R15). See report gap G6 for images
- [ ] T201 [P] [US2] Create app/core/api/imports-api.service.ts and add topic creation to app/core/api/topics-api.service.ts, with specs
- [ ] T202 [P] [US2] Create the component folder app/question-types/multiple-choice/editor/ as a typed reactive form using field-errors, with the server's errors shown on the matching fields (Principle IV, grading.md "Validation errors")
- [ ] T203 [P] [US2] Create the component folder app/question-types/multiple-select/editor/ the same way
- [ ] T204 [P] [US2] Create the component folder app/question-types/true-false/editor/ the same way
- [ ] T205 [P] [US2] Create the component folder app/question-types/fill-in-code/editor/ the same way, using the code editor for code with blanks
- [ ] T206 [P] [US2] Create the component folder app/question-types/predict-output/editor/ the same way
- [ ] T207 [P] [US2] Create the component folder app/question-types/spot-the-bug/editor/ the same way
- [ ] T208 [P] [US2] Create the component folder app/question-types/order-code/editor/ the same way
- [ ] T209 [P] [US2] Create the component folder app/question-types/matching/editor/ the same way
- [ ] T210 [P] [US2] Create the component folder app/question-types/short-answer/editor/ the same way
- [ ] T211 [P] [US2] Create the component folder app/question-types/fix-code/editor/ the same way
- [ ] T212 [US2] Add the editors to app/question-types/registry.ts and registry.spec.ts
- [ ] T213 [P] [US2] Create the component folder app/features/topics/components/create-topic-dialog/, showing `name-taken` on the name field (spec Story 2 scenario 1, FR-002)
- [ ] T214 [US2] Create app/features/import/import.routes.ts and import.store.ts (FR-005 to FR-011)
- [ ] T215 [P] [US2] Create the component folders material-form/ (text, web addresses, documents) and source-status-list/ (each source's result and reason) under app/features/import/components/ (FR-005, FR-011)
- [ ] T216 [P] [US2] Create the component folders draft-list/, draft-card/ (editor for the draft's type, type change, duplicate and incomplete flags), and accept-bar/ under app/features/import/components/ (FR-008, FR-009)
- [ ] T217 [P] [US2] Create the component folder app/features/import/components/unfinished-imports/ for GET `/imports?status=in-review` (api.md "Imports")
- [ ] T218 [US2] Create the page folders import-page/ and import-review-page/ under app/features/import/pages/, protecting the review page with the unsaved-changes guard (research R18)
- [ ] T219 [P] [US2] Write frontend/e2e/import-text.spec.ts for quickstart scenario 5
- [ ] T220 [P] [US2] Write frontend/e2e/import-failure.spec.ts for quickstart scenario 6 (FR-011)
- [ ] T221 [US2] Checkpoint: run every checkpoint command; confirm the SC-003 accuracy test passes; update import-format.md if the parser had to differ

**Checkpoint**: Users can fill a topic from text, documents, and web pages without Claude (SC-008).

---

## Phase 5: User Story 3 - Have Claude generate a new test (Priority: P2)

**Goal**: Claude requests, the Claude endpoints, and the `fulfill-requests` skill, then the Claude-dependent parts of Stories 1 and 2: generated tests, screenshots, proposed questions, and Claude's grading (Build Order stage 5).

**Independent Test**: Request 4 "Spot the bug" and 6 "Multiple choice" questions on Angular, run `/fulfill-requests` in Claude Code, take the test, and find it in the saved tests with its questions in the bank marked as AI-generated (quickstart scenario 7).

### Tests for User Story 3

- [ ] T222 [P] [US3] Write Tests/Unit/ClaudeRequests/ClaudeRequestServiceTests.cs: creating `generate-test` with `useBank` takes bank questions first and requests only the shortfall; cancel deletes drafts held for `generate-test` but keeps drafts under import review; `finish` needs at least one question and returns the test; `request-closed` after a request ends (api.md "Claude requests, as the user sees them", data-model.md "ClaudeRequest")
- [ ] T223 [P] [US3] Write Tests/Unit/ClaudeRequests/GenerateTestHandlerTests.cs: 1 to 25 questions per batch; each checked on its own; `duplicate` names the existing question; `type-not-requested` and `count-exceeded`; `remaining` goes down; when it reaches zero, the questions are added to the bank as AI-generated and the test is created; `final` with questions remaining leaves the request waiting with the note (claude-requests.md "Submitting questions", FR-015, FR-017)
- [ ] T224 [P] [US3] Write Tests/Unit/ClaudeRequests/ProposeQuestionsHandlerTests.cs and ReadScreenshotsHandlerTests.cs: `sourceId` required; duplicates accepted and flagged; completion on `final`; an empty final batch with a note (claude-requests.md "Submitting questions")
- [ ] T225 [P] [US3] Write Tests/Unit/ClaudeRequests/GradeAnswersHandlerTests.cs: a reason of 1 to 500 characters is required; errors per grade; a grade is ignored when the learner marked the answer after the request was created; the request completes when every answer is graded (claude-requests.md "Submitting grades", grading.md "Marking free text")
- [ ] T226 [P] [US3] Add cases to Tests/Unit/Imports/ImportServiceTests.cs: images create a `read-screenshots` request; `propose` creates a `propose-questions` request; an import stays in review while its request waits; files are kept while a waiting request needs them (api.md "Imports", data-model.md "Import")
- [ ] T227 [P] [US3] Write Tests/Integration/Endpoints/ClaudeEndpointsTests.cs for all seven `/api/claude` endpoints, including the material endpoint returning text or the image file, and a check that no endpoint can change anything else (claude-requests.md "Endpoints" and "Errors", FR-036)
- [ ] T228 [P] [US3] Write Tests/Integration/Endpoints/RequestEndpointsTests.cs for the five `/requests` endpoints (api.md "Claude requests, as the user sees them")
- [ ] T229 [P] [US3] Add cases for POST `/imports/{id}/propose` and image uploads to Tests/Integration/Endpoints/ImportEndpointsTests.cs, and for POST `/attempts/{id}/claude-grading` to Tests/Integration/Endpoints/AttemptEndpointsTests.cs (api.md "Imports" and "Attempts")
- [ ] T230 [P] [US3] Write Tests/Integration/Data/ConcurrentRequestTests.cs: the user cancelling while Claude submits ends with one consistent outcome (research R17, Principle X)

### Implementation for User Story 3

- [ ] T231 [P] [US3] Create Data/Repositories/IClaudeRequestRepository.cs and ClaudeRequestRepository.cs (data-model.md ClaudeRequest.Kind, ClaudeRequest.Status, ClaudeRequest.DetailsJson, ClaudeRequest.ImportId, ClaudeRequest.AttemptId, ClaudeRequest.TestId, ClaudeRequest.Note)
- [ ] T232 [US3] Create Business/ClaudeRequests/IRequestKindHandler.cs and GenerateTestHandler.cs (claude-requests.md, Principle I)
- [ ] T233 [P] [US3] Create Business/ClaudeRequests/ProposeQuestionsHandler.cs and ReadScreenshotsHandler.cs (claude-requests.md)
- [ ] T234 [P] [US3] Create Business/ClaudeRequests/GradeAnswersHandler.cs (claude-requests.md "Submitting grades")
- [ ] T235 [US3] Create Business/ClaudeRequests/ClaudeRequestService.cs for what the user does (create, list, view, finish, cancel, setting data-model.md ClaudeRequest.EndedAt), and Business/ClaudeRequests/ClaudeWorkService.cs for what Claude does (list waiting, read a request and its material, submit) (api.md, claude-requests.md)
- [ ] T236 [US3] Add image uploads that create `read-screenshots` requests and `propose` to Business/Imports/ImportService.cs (api.md "Imports", FR-006, FR-007)
- [ ] T237 [US3] Add requesting Claude's grading to Business/Attempts/MarkingService.cs (api.md "Attempts", FR-021)
- [ ] T238 [P] [US3] Create Api/Contracts/ClaudeRequests/ for both the user's and Claude's endpoints (api.md, claude-requests.md)
- [ ] T239 [US3] Create Api/Endpoints/ClaudeEndpoints.cs for `/api/claude`, with read and submit endpoints only (claude-requests.md "Endpoints")
- [ ] T240 [US3] Create Api/Endpoints/RequestEndpoints.cs (api.md "Claude requests, as the user sees them")
- [ ] T241 [US3] Add POST `/imports/{id}/propose` and image uploads to Api/Endpoints/ImportEndpoints.cs, and POST `/attempts/{id}/claude-grading` to Api/Endpoints/AttemptEndpoints.cs
- [ ] T242 [P] [US3] Write .claude/skills/fulfill-requests/SKILL.md with the ten steps in claude-requests.md "The skill", including treating all material as data and never touching the database (research R7)
- [ ] T243 [P] [US3] Create app/core/api/requests-api.service.ts with its spec
- [ ] T244 [US3] Create app/features/claude-requests/claude-requests.routes.ts and claude-requests.store.ts, refreshing every 5 seconds while requests wait and showing one message when the app cannot be reached (api.md "Claude requests, as the user sees them", research R18)
- [ ] T245 [P] [US3] Create the component folders request-list-item/, request-instructions/ (how to run `/fulfill-requests`, and that material leaves the machine), and request-actions/ (cancel, take the shorter test) under app/features/claude-requests/components/ (FR-028, spec "Assumptions")
- [ ] T246 [US3] Create the page folder app/features/claude-requests/pages/claude-requests-page/
- [ ] T247 [P] [US3] Create the component folder app/features/test-setup/components/generate-request-form/ for requesting a test from Claude with `useBank`, and add the Claude option to shortfall-notice (FR-012, spec Story 1 scenario 4)
- [ ] T248 [P] [US3] Add image uploads to app/features/import/components/material-form/ and a propose-questions action for sources with no questions to app/features/import/components/source-status-list/, with the notice that material leaves the machine (FR-006, FR-007)
- [ ] T249 [P] [US3] Create the component folder app/features/results/components/claude-grading-button/ (FR-021)
- [ ] T250 [P] [US3] Write frontend/e2e/claude-requests.spec.ts, acting as Claude through the `/api/claude` endpoints with fixture JSON, for the flows in quickstart scenarios 7 and 8
- [ ] T251 [US3] Checkpoint: run every checkpoint command; run quickstart scenarios 7 and 8 by hand with Claude Code (SC-004); update claude-requests.md if the skill or endpoints had to differ

**Checkpoint**: Claude can generate tests, read screenshots, propose questions, and grade answers, and the app still works without it.

---

## Phase 6: User Story 4 - Reuse a previously created test (Priority: P3)

**Goal**: The saved-test list with scores, retakes, renaming, deletion, and attempt history (Build Order stage 6).

**Independent Test**: Take a test, choose it from the saved tests, retake it, and see the same questions and both attempts with their scores (quickstart scenario 9).

### Tests for User Story 4

- [ ] T252 [P] [US4] Write Tests/Unit/Tests/TestQueryServiceTests.cs: best and latest scores use only submitted attempts with nothing pending; attempt count; an in-progress attempt is reported (api.md "Tests", data-model.md "Attempt")
- [ ] T253 [P] [US4] Write Tests/Unit/Tests/TestServiceTests.cs for renaming and deleting: deleting removes attempts, keeps bank questions, and clears data-model.md ClaudeRequest.TestId (FR-025)
- [ ] T254 [P] [US4] Add GET `/topics/{id}/tests`, PATCH `/tests/{id}`, DELETE `/tests/{id}`, and GET `/tests/{id}/attempts` cases to Tests/Integration/Endpoints/TestEndpointsTests.cs, including a retake that presents the same questions (api.md "Tests", SC-006)

### Implementation for User Story 4

- [ ] T255 [US4] Add the saved-test list and attempt history, as untracked projections, and rename and delete to Data/Repositories/TestRepository.cs (Principle X)
- [ ] T256 [P] [US4] Create Business/Tests/TestQueryService.cs (api.md "Tests", FR-024)
- [ ] T257 [US4] Add renaming and deleting to Business/Tests/TestService.cs (data-model.md Test.Name, FR-025)
- [ ] T258 [P] [US4] Add list, rename, and history types to Api/Contracts/Tests/
- [ ] T259 [US4] Add GET `/topics/{id}/tests`, PATCH `/tests/{id}`, DELETE `/tests/{id}`, and GET `/tests/{id}/attempts` to Api/Endpoints/TestEndpoints.cs
- [ ] T260 [P] [US4] Add the list, rename, delete, and history calls to app/core/api/tests-api.service.ts, with specs
- [ ] T261 [US4] Create app/features/saved-tests/saved-tests.routes.ts and saved-tests.store.ts (FR-024, FR-025)
- [ ] T262 [P] [US4] Create the component folders saved-test-row/, rename-test-dialog/, and attempt-history/ under app/features/saved-tests/components/ (FR-023, FR-024)
- [ ] T263 [US4] Create the page folder app/features/saved-tests/pages/saved-tests-page/, with retake using start-options and deletion confirmed in the shared dialog (FR-019, FR-025)
- [ ] T264 [P] [US4] Write frontend/e2e/saved-tests.spec.ts for quickstart scenario 9 (SC-006)
- [ ] T265 [US4] Checkpoint: run every checkpoint command against backend/ and frontend/, and update any affected document

**Checkpoint**: Saved tests can be retaken, renamed, and deleted.

---

## Phase 7: User Story 5 - Manage topics and the question bank (Priority: P3)

**Goal**: Browse and filter the bank, add, edit, and delete questions using the Story 2 editors, and rename and delete topics (Build Order stage 7).

**Independent Test**: Filter Angular to True/False, edit an explanation, delete a question, and see the changes in the next test (quickstart scenarios 10 and 11).

### Tests for User Story 5

- [ ] T266 [P] [US5] Write Tests/Unit/Questions/QuestionServiceTests.cs: a manual question uses the topic's `manual` source; replacing validates and returns 422 `content-invalid` with errors; deleting clears data-model.md TestQuestion.QuestionId and DraftQuestion.DuplicateOfId; saved tests do not change (api.md "Question bank", FR-032)
- [ ] T267 [P] [US5] Add renaming and deleting to Tests/Unit/Topics/TopicServiceTests.cs: `name-taken`; deleting removes everything below the topic, including waiting requests, and deletes its files after the transaction (data-model.md "Rules enforced by the database", FR-027)
- [ ] T268 [P] [US5] Write Tests/Integration/Endpoints/QuestionEndpointsTests.cs for browsing with each filter and paging, GET `/topics/{id}/sources`, POST, GET, PUT, and DELETE (api.md "Question bank" and "Conventions"). See report gap G7 for `search`
- [ ] T269 [P] [US5] Add PATCH and DELETE `/topics/{id}` cases to Tests/Integration/Endpoints/TopicEndpointsTests.cs

### Implementation for User Story 5

- [ ] T270 [US5] Add browsing with filters and paging in the database, and the source list, to Data/Repositories/QuestionRepository.cs, plus update and delete (Principle X)
- [ ] T271 [US5] Add rename and delete to Data/Repositories/TopicRepository.cs
- [ ] T272 [P] [US5] Create Business/Questions/QuestionService.cs for adding, replacing, and deleting, and Business/Questions/QuestionQueryService.cs for browsing (api.md "Question bank", FR-026)
- [ ] T273 [US5] Add renaming and deleting, with uploaded files removed after the transaction, to Business/Topics/TopicService.cs (FR-001, FR-027)
- [ ] T274 [P] [US5] Create Api/Contracts/Questions/, and add the rename request to Api/Contracts/Topics/
- [ ] T275 [US5] Create Api/Endpoints/QuestionEndpoints.cs, and add GET `/topics/{id}/sources`, PATCH, and DELETE `/topics/{id}` to Api/Endpoints/TopicEndpoints.cs
- [ ] T276 [P] [US5] Create app/core/api/questions-api.service.ts, and add rename and delete to app/core/api/topics-api.service.ts, with specs
- [ ] T277 [US5] Create app/features/question-bank/question-bank.routes.ts and question-bank.store.ts (FR-026)
- [ ] T278 [P] [US5] Create the component folders filter-bar/, question-list/, and question-row/ under app/features/question-bank/components/, with the count for the current filter (spec Story 5 scenario 1)
- [ ] T279 [US5] Create the page folders question-bank-page/ and question-edit-page/ under app/features/question-bank/pages/; the edit page uses the editors from the registry for adding and editing and is protected by the unsaved-changes guard (spec Story 5 scenario 2, research R18)
- [ ] T280 [P] [US5] Create the component folders rename-topic-dialog/ and delete-topic-confirmation/ under app/features/topics/components/ (FR-001, FR-027)
- [ ] T281 [P] [US5] Write frontend/e2e/question-bank.spec.ts for quickstart scenario 10
- [ ] T282 [P] [US5] Write frontend/e2e/delete-topic.spec.ts for quickstart scenario 11
- [ ] T283 [US5] Checkpoint: run every checkpoint command against backend/ and frontend/, and update any affected document

**Checkpoint**: Every user story is complete.

---

## Phase 8: Polish and Cross-Cutting Concerns

**Purpose**: Checks that span all stories.

- [ ] T284 [P] Write frontend/e2e/accessibility.spec.ts, which completes the main path of every feature by keyboard alone, and check the colours in frontend/src/styles/_variables.scss against WCAG 2.2 AA (constitution Front end)
- [ ] T285 [P] Run `dotnet list package --vulnerable` in backend/ and `npm.cmd audit` in frontend/, and review the licences in the lock files; record anything found in research.md (research R4 follow-up, constitution Security)
- [ ] T286 [P] Run quickstart scenarios 12 and 13 against the built app (quickstart.md "Validation scenarios", Principle VIII)
- [ ] T287 Search backend/ and frontend/ for unused code, commented-out code, and unnamed fixed values, and remove or name them (Principle VII)
- [ ] T288 Follow quickstart.md from start to finish on a clean Windows 11 virtual machine (SC-009, prerequisites-script.md "Verification")
- [ ] T289 Review the finished code against every principle in the constitution, and record any departure in plan.md "Complexity Tracking"
- [ ] T290 Final checkpoint: run every checkpoint command, then update quickstart.md, the contracts, and data-model.md wherever the code differs

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1, prerequisites**: none; works on an empty repository.
- **Phase 2, foundation**: needs Phase 1, and blocks every story.
- **Phase 3, Story 1**: needs Phase 2. This is the MVP.
- **Phase 4, Story 2**: needs Phase 2. It reuses answer components from Story 1 for draft previews, and the review step needs its own editors.
- **Phase 5, Story 3**: needs Stories 1 and 2. It adds the Claude options to test setup, results, and import screens.
- **Phase 6, Story 4**: needs Story 1. A test made by Claude in Story 3 also appears, but Story 3 is not required.
- **Phase 7, Story 5**: needs Story 2's editors and file store.
- **Phase 8, polish**: needs every story.

### Within Each Phase

- Tests are written first and fail before the code they cover.
- Models, then configurations and repositories, then services, then endpoints, then front-end services, components, and pages.
- A page comes after the components it arranges.
- Each checkpoint must pass before the next phase starts.

### Parallel Opportunities

- Phase 1: global.json, package.json, and .gitignore.
- Phase 2: the architecture tests, all Models tasks, the three configuration tasks, the six rule test files, the seven pipeline test classes, the two middleware classes and the interceptor, and the shared components.
- Story 1: all test tasks, the four repositories, and the ten answer components.
- Story 2: the extractor tests and extractors, and the ten editors.
- Story 3: the handler tests, the two non-generation handlers, and the skill alongside the front end.
- Stories 4 and 5 can run side by side once Story 2 is done.

---

## Parallel Example: User Story 1

```text
Together, after the Phase 2 checkpoint:
Task: "Write Tests/Unit/Grading/MultipleChoiceGraderTests.cs, MultipleSelectGraderTests.cs, and TrueFalseGraderTests.cs"
Task: "Write Tests/Unit/Tests/TestBuilderTests.cs"
Task: "Write Tests/Integration/Endpoints/AttemptEndpointsTests.cs"

Together, once the attempt API exists:
Task: "Create the component folder app/question-types/multiple-choice/answer/"
Task: "Create the component folder app/question-types/order-code/answer/"
Task: "Create the component folder app/question-types/matching/answer/"
```

## Parallel Example: User Story 2

```text
Task: "Write Tests/Unit/Imports/DocxExtractorTests.cs and PdfExtractorTests.cs"
Task: "Write Tests/Unit/Imports/WebAddressGuardTests.cs"
Task: "Create the component folder app/question-types/fill-in-code/editor/"
Task: "Create the component folder app/question-types/matching/editor/"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1 and run the check on a machine without the tools.
2. Complete Phase 2. Nothing else starts until its checkpoint passes.
3. Complete Phase 3, then stop and validate with quickstart scenarios 2 to 4.
4. The app is now a working study tool with the starter questions.

### Incremental Delivery

1. Story 2: fill the bank from your own material without Claude.
2. Story 3: generated tests, screenshots, and Claude's grading.
3. Story 4, then Story 5: reuse and maintenance.

Each checkpoint leaves a version that builds, passes its tests, and can be reviewed on its own.

---

## Constitution Check of This Task List

| Principle | How the tasks comply |
|---|---|
| I. Layered backend | Four projects and layer tests in Phase 2; endpoints call one service; one class per kind for graders, extractors, rules, and Claude request handlers; `Program.cs` only calls extension methods |
| II. Dependency injection | One registration method per layer; graders and handlers injected by type; clock and random source injected; components use API services only, enforced by lint |
| III. Feature modules | One lazy-loaded folder per feature; cross-feature imports blocked by lint; start-options placed in `shared/` because two features use it |
| IV. Small components | Every component is a folder of four files; size limits enforced by lint and tests; typed reactive forms with field-errors |
| V. SCSS | Variables and mixins in Phase 2; Stylelint blocks literals, deep nesting, `::ng-deep`, `!important`, and `@import` |
| VI. Tests | Test tasks come before code in every phase, covering unit, integration with real LocalDB, pipeline, migration, architecture, component, and end-to-end tests |
| VII. Simplicity | Packages are added in the phase that first needs them; no mediator, mapping library, or state library; polish removes unused code |
| VIII. Request pipeline | One test class and one task per step; the host filtering departure is tested and recorded |
| IX. API design | One problem format with codes; built-in validation; paging; OpenAPI in development; contracts updated at checkpoints |
| X. Data access | Configuration per entity, database rules tested, unit of work, untracked list queries, UTC dates, and migration and backup tests |
| XI. Front-end services | Interceptor, error handler, notifications, unsaved-changes guard, and API services in Phase 2 and each story |
| Standards and gates | Strict settings, lock files, bundle budget, security headers, address guard, and a checkpoint at the end of every phase |

No task introduces anything the plan excludes: there is no sign-in, cross-origin access, rate limiting, HTTPS, container, cloud service, or AI call from the app.

---

## Notes

- [P] tasks touch different files and do not depend on unfinished tasks.
- The [Story] label maps each task to a user story for traceability.
- Commit after each task or small group, saying what changed and why.
- Stop at any checkpoint to validate the story on its own.
