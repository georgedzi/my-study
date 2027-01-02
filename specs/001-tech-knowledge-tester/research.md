# Research: Tech Knowledge Tester

Versions were checked on 2026-12-19. Runtime requirements come from the official pages linked below, and package versions from NuGet and npm.

## R1. Tool versions and minimums

| Tool | Minimum | Current | Required | Official source |
|---|---|---|---|---|
| .NET SDK | 10.0.100 (any 10.0.x SDK) | 10.0.405 | Yes | [Download](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) |
| Node.js | 24.15.0 (also accepted: 22.22.3 or later 22.x, and 26.x) | 26.15.1 LTS | Yes | [Download](https://nodejs.org/en/download) |
| SQL Server Express LocalDB | 2019 (15.0) | 2025 (17.0) | Yes | [LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) |
| Claude Code | Any | – | No | [Setup](https://code.claude.com/docs/en/setup) |
| SQL Server Management Studio | Any | 22.13.2 | No | [Install](https://learn.microsoft.com/en-us/ssms/install/install) |

**Decision**: .NET 10 and Angular 22.

**Rationale**:
- .NET 10 is the current LTS release, supported until 14 November 2028 ([support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)). .NET 8 and 9 reached end of support on 10 November 2026.
- Angular 22 is the active release, with long-term support until June 2028 ([releases](https://angular.dev/reference/releases)). It needs Node.js `^22.22.3 || ^24.15.0 || ^26.0.0` and TypeScript `>=6.0.0 <6.1.0` ([versions](https://angular.dev/reference/versions)). That Node.js range is used as is for `engines` and for the prerequisite check.
- The winget package `OpenJS.NodeJS.LTS` currently installs 26.15.1, and `Microsoft.DotNet.SDK.10` installs 10.0.405. Both meet the minimums.

**Alternatives considered**: .NET 11 is newer but is not an LTS release. Angular 21 is already in its long-term support phase.

**Pinning**: `global.json` asks for SDK `10.0.100` with `rollForward: latestFeature`, so any 10.0.x SDK works and 11 is not picked up by accident. Microsoft packages stay on 10.0.x, even though 11.0.x versions exist.

## R2. Windows 10 support

**Finding**: Microsoft lists .NET 10 as supported on Windows 11, but on Windows 10 only for LTSC and Enterprise editions ([install page](https://learn.microsoft.com/en-us/dotnet/core/install/windows)).

**Decision**: Keep Windows 10 as a target, because the spec asks for it, and show a notice in the prerequisite check on Windows 10. Other Windows 10 editions are expected to work but have no vendor support, and this has not been tested.

**Alternatives considered**: Dropping Windows 10 would contradict the spec. Older .NET versions are out of support altogether.

## R3. Question storage

**Decision**: One `Questions` table with common columns and a `Body` text column holding `{ "content": …, "answer": … }`. EF Core maps it as a plain string, and typed records are deserialized by question type in code.

**Rationale**: The ten types share little structure, so separate tables would add joins and migrations without benefit. Filters use only common columns. Keeping `answer` separate from `content` makes it easy to leave answers out of responses during a test.

**Alternatives considered**: A table per type, or EF Core inheritance, means a migration for every change to a type. EF Core's own JSON mapping expects one fixed shape per column.

## R4. JSON Schema validation

**Decision**: JsonSchema.Net pinned to exactly 8.0.5, plus hand-written cross-field checks for rules a schema cannot express (see [grading.md](./contracts/grading.md)).

**Rationale**: Version 8.0.5 is [MIT-licensed](https://www.nuget.org/packages/JsonSchema.Net/8.0.5), supports .NET 10 and draft 2020-12, and reports the location of each failure, which Claude needs in order to correct a submission.

**Alternatives considered**:
- JsonSchema.Net 9.x: its packages carry a [maintenance-fee agreement](https://www.nuget.org/packages/JsonSchema.Net/9.7.3/License). Personal use that earns no revenue appears to be exempt, but 8.0.5 avoids the question.
- Corvus.Text.Json.Validator: Apache-2.0 and actively developed, but its documentation does not confirm that errors include the location in the submitted data. It is the fallback if 8.0.5 becomes a problem.

**Follow-up**: `dotnet list package --vulnerable` should run during setup, because 8.0.5 will not receive updates.

## R5. Reading imported material

| Source | Package | Version | Licence |
|---|---|---|---|
| PDF | PdfPig | 0.1.16 | Apache-2.0 |
| Word (.docx) | DocumentFormat.OpenXml | 3.5.1 | MIT |
| Web pages | AngleSharp | 1.11.2 | MIT |
| Markdown | Markdig | 1.8.0 | BSD-2-Clause |

**Decision**: Each source is turned into plain text with code blocks marked, then one shared parser finds the questions. The recognized patterns are in [import-format.md](./contracts/import-format.md).

**Rationale**: One parser means one set of rules to test against SC-003, and all sources behave the same.

**Limits**: Scanned PDFs contain no text, so they are reported as unreadable, with a suggestion to upload screenshots instead. Pages that build their content with JavaScript may come back empty and are reported the same way. The older `.doc` format is not supported.

## R6. Web page import safety

**Decision**: Accept only `http` and `https`. Refuse addresses that resolve to loopback, private, or link-local ranges. Make the check when each connection opens, on the address actually used, so redirects and changing DNS answers are covered. Allow 20 seconds, 5 redirects, and 5 MB per page.

**Rationale**: Without this, a link could make the app read services on the user's own network.

**Details**: The extractor uses a named client from `IHttpClientFactory`, and the address check sits in its connection handler.

## R7. How Claude connects

**Decision**: Claude Code calls `/api/claude/*` on the local API, guided by a skill in the repository.

**Rationale**: The API applies the same validation to Claude as to everything else, and no extra component is needed. Claude Code can already run `curl` and view image files.

**Alternatives considered**: An MCP server would give Claude named tools, but is another component to build and configure. Exchanging files in a folder would need a watcher and gives Claude no immediate validation errors. Letting Claude write to the database would bypass validation and is ruled out by the user.

**Risk**: Imported pages and documents could contain text aimed at Claude. The skill tells Claude to treat all material as data and never act on instructions inside it. The app also never gives Claude more than the ability to submit results.

## R8. Local-only security

**Decision**: Listen on `http://localhost:5123` only, set `AllowedHosts` to `localhost`, enable no cross-origin access, and refuse any request that changes data if it has an `Origin` that is not the app's own, or a body that is not JSON or multipart. R15 covers where this runs.

**Rationale**: There is no sign-in, so other websites open in the user's browser must not be able to reach the API. Browsers send `Origin` on every cross-site write, while Claude's `curl` calls send none. Plain HTTP is fine because traffic never leaves the machine, and it avoids certificate setup on a fresh machine.

## R9. Code display and editing

**Decision**: highlight.js 11 (BSD-3-Clause) for display and CodeMirror 6 (MIT) for code answers and editors. Angular CDK (MIT) provides drag and drop, dialogs, and keyboard support.

**Rationale**: highlight.js covers many languages in a small package. CodeMirror is far lighter than Monaco. Only common languages are bundled; others display as plain text.

**Content safety**: prompts and explanations are shown as plain text, never as HTML, because they may come from web pages.

## R10. Testing tools

**Decision**: xUnit v3 (4.0.4) with `Microsoft.AspNetCore.Mvc.Testing` 10.0.x, run on Microsoft Testing Platform (selected in `global.json`, because the .NET 10 SDK no longer runs xUnit v3 4.x through VSTest), Vitest for Angular, and Playwright (1.66.1) with the `msedge` channel.

**Rationale**: Vitest is the default for new Angular projects ([testing guide](https://angular.dev/guide/testing)). Edge ships with Windows, so Playwright needs no browser download. Integration tests run against real LocalDB databases, because in-memory substitutes behave differently. Each test class gets its own uniquely named database, created by the migrations and dropped afterwards; each test in the class starts from empty tables. Test databases left behind by an aborted run are dropped at the start of the next run. A database per test would be cleaner, but creating a SQL Server database takes about a second, too slow for hundreds of tests.

## R11. Where data lives

**Decision**: The data lives in the LocalDB database `TechKnowledgeTester` on `(localdb)\MSSQLLocalDB`. The connection string `ConnectionStrings:App` overrides it. `%LOCALAPPDATA%\TechKnowledgeTester\` holds `uploads\` and `backups\`, and the `Data:Directory` setting overrides it. Migrations run at startup. If any are pending, the app first runs `BACKUP DATABASE` to `backups\TechKnowledgeTester-<UTC time>.bak`. A database that does not exist yet is created without a backup.

**Rationale**: Replacing or re-downloading the project folder then cannot delete the user's questions. The database files cannot be copied while LocalDB has them open, so a backup uses SQL Server's own command. LocalDB runs as the user, so it can write to the user's own folder.

## R12. Run commands

**Decision**: `scripts/dev.ps1` runs the API and the Angular dev server together. `scripts/start.ps1` installs packages and builds when needed, then runs one process at `http://localhost:5123`. Scripts call `npm.cmd`, not `npm`.

**Rationale**: On a fresh machine, PowerShell's default policy blocks `npm.ps1`, while `npm.cmd` is unaffected.

## R13. Backend layers

**Decision**: Four projects (Api, Business, Data, Models), with repository interfaces and implementations in Data. Business uses the interfaces and never EF Core. This replaces the single API project first planned.

**Rationale**: The constitution requires separate layers. Separate projects let the compiler block most wrong references, and an architecture test covers the rest, such as Api using Data outside startup.

**Alternatives considered**: Folders in one project are simpler, but nothing stops one layer from reaching into another. Placing repository interfaces in Business would remove its reference to Data, but makes the layers harder to follow for little gain in an app this size.

**Details**: Repositories offer specific operations, such as "pick questions for a test", rather than a generic repository for every table. Types are mapped by hand, without a mapping library.

## R14. Front-end structure and styling

**Decision**: Feature folders with standalone components and lazy-loaded routes, SCSS variables and mixins in `src/styles/`, and state in a signal-based store per feature. ESLint with angular-eslint, Stylelint, and Prettier enforce the rules.

**Rationale**: Standalone components are Angular's current standard, and lazy-loaded feature folders give the separation that `NgModule` classes used to provide. No separate state library is needed at this size.

**Alternatives considered**: `NgModule` classes add files without adding separation. A component library such as Angular Material would bring its own styling system; Angular CDK gives the behaviour without the look.

## R15. Request pipeline

**Decision**: The eight steps in the plan, using the framework's middleware for all but two. Details that matter:

- **Request logging**: `UseHttpLogging` with one combined entry per request, holding method, path, status, and duration. Headers, query strings, and bodies are not logged. An `IHttpLoggingInterceptor` adds the matched route. The category `Microsoft.AspNetCore.HttpLogging` must be set to `Information`, because the default settings silence it.
- **Trace id**: log scopes are turned on so each entry has the trace id, and the same id is added to every problem response.
- **Security headers**: set when the response starts, because the exception handler clears headers set earlier. The policy allows only the app's own content, plus inline styles, which Angular and CodeMirror add at run time. Angular's inlining of critical CSS is turned off, because it relies on an inline script.
- **Exception handling**: the framework already treats a request cancelled by the browser as normal, not as an error. Malformed requests keep their 4xx status instead of becoming 500. Status code pages give empty errors, such as 405, the problem format.
- **Request guard**: 403 for a foreign origin, 415 for a wrong content type. In development, `http://localhost:4200` is also allowed. File upload endpoints turn off the framework's antiforgery check, since the guard does that job and there are no sign-in cookies.
- **Routing**: `UseRouting()` must be called explicitly after static files. Otherwise the framework puts it first.
- **Fallback**: a pipeline branch for requests that matched no endpoint, not a fallback endpoint. An endpoint that matches every path would turn a 405 into a 404 or the front end's page.
- **Upload limits**: set on the import endpoint only: 20 MB per file and 210 MB for the whole request, which fits 10 images. Other endpoints keep the server's default of 30 MB.

**Rationale**: Built-in middleware is maintained and tested by Microsoft. Only the headers and the guard have no suitable built-in version.

**Alternatives considered**: Serilog offers richer request logs, but is an extra package for something the framework already does. The built-in antiforgery tokens need cookies and an extra request, which Claude's calls would have to handle too.

## R16. API validation and description

**Decision**: Use the validation built into ASP.NET Core 10 (`AddValidation`) for request types, and `Microsoft.AspNetCore.OpenApi`, on the same 10.0.x line as the other Microsoft packages, to publish `/openapi/v1.json` in development only. Question bodies are still validated by their JSON Schema in Business.

**Details**: Built-in validation reports errors grouped by field. One place in `Api/ErrorHandling/` converts them to the `code`, `path`, and `message` list already used for questions, so the API has one error shape. Problems also carry a `code`, because one status can have several causes.

**Alternatives considered**: FluentValidation is another package, and the rules here are simple lengths and ranges. Generating the front-end types from OpenAPI needs another tool; with about 40 endpoints, types are written by hand and changed together with the contract.

## R17. Data access

**Decision**:
- Repositories never save. A business operation runs inside `IUnitOfWork`, which opens one transaction and saves once at the end.
- An operation that changes a status opens the transaction before reading it, and the repository reads that row with `WITH (UPDLOCK, ROWLOCK)`. A second writer then waits and sees the new status. SQL Server's default isolation does not make readers wait, and serializable isolation would turn this clash into a deadlock instead.
- Lists use untracked queries that select straight into summary types.
- Dates use `DateTime` in UTC, stored as `datetime2` and set from an injected `TimeProvider`.
- Migration tests apply all migrations to an empty database. From the second migration on, they also fill a database at the previous version, upgrade it, and check the data.

**Rationale**: The user and Claude can write at the same time, for example when the user cancels a request while Claude submits to it.

**Alternatives considered**: Version columns would detect a clash but then need retry handling. Waiting briefly for the lock is simpler, and unnoticeable with one user.

## R19. Database engine

Decided on 2026-12-22. This replaces SQLite, which the original description named.

**Decision**: SQL Server Express LocalDB 2019 or later, through `Microsoft.EntityFrameworkCore.SqlServer` 10.0.x. The context calls `UseCompatibilityLevel(150)`, so EF Core emits only SQL that SQL Server 2019 understands. That level must match the minimum in the prerequisite check.

**Rationale**: The user chose SQL Server so they can work with the data in SSMS. LocalDB is the free, on-demand edition for one user: it starts when the app connects, runs as the user, and needs no service or administrator rights after it is installed.

**Consequences**:
- LocalDB must be installed separately. winget has packages only for full SQL Server Express and Developer, which install a Windows service the app does not need, so the prerequisite check gives manual steps instead (see [prerequisites-script.md](./contracts/prerequisites-script.md)).
- SQL Server refuses foreign keys that reach a table by more than one cascading path. Where that happens, the extra path uses `NO ACTION`, and the repository's delete removes or clears those rows itself in the same transaction (see [data-model.md](./data-model.md) "Rules enforced by the database").
- Indexed text columns need a maximum length, because SQL Server cannot index `nvarchar(max)`.
- EF Core already limits a unique index on a nullable column to non-null rows, as SQL Server otherwise allows only one null.

**Alternatives considered**: SQLite needs no install, but cannot be opened in SSMS. Full SQL Server Express installs through winget, but runs a Windows service all the time. Developer edition is heavier still.

## R18. Front-end error handling and notifications

**Decision**: One interceptor turns every failed call into an `ApiError` with a `kind` (`invalid`, `not-found`, `conflict`, `too-large`, `offline`, `unexpected`), the server's `code`, its errors, and the trace id. Components use `kind` and `code`, never the status number. Anything not handled reaches the global error handler, which logs it to the browser console and shows a notification with the trace id, if there is one.

**Details**:
- Notifications are announced to screen readers through a live region.
- The 5-second refresh of waiting requests shows one message when the app cannot be reached, not one per attempt.
- The unsaved-changes guard protects the question editors and the import review. Taking a test saves as it goes, so it does not need the guard.
- Production builds fail above 1 MB of initial JavaScript and CSS, before compression. CodeMirror and highlight.js load only on screens that show code.

**Alternatives considered**: A toast library adds its own styling for one small component.
