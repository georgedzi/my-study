<!--
Sync Impact Report (remove before committing)
- Version: 1.1.0 -> 1.2.0
- Modified: IV. Small, Reusable Components: the size-limit table (template 120, styles 150,
  component class 200, C# class 300, method 40) is replaced by a split-by-responsibility rule
  with no fixed line counts; rationale rewritten to the owner's intent.
- Modified: Development Workflow and Quality Gates: lint no longer covers "file size limits".
- Added sections: none. Removed sections: none.
- Follow-up (outside this command): specs/001-tech-knowledge-tester/tasks.md T015 and T085, gap G1,
  T194 "each under the size limits", the Principle IV row of the constitution coverage table, and
  plan.md's Constitution Check, which still refer to the removed limits.
-->
# Tech Knowledge Tester Constitution

## Core Principles

### I. Layered Backend

The backend MUST be split into four projects, so the compiler enforces the boundaries:

| Layer | Holds | May reference |
|---|---|---|
| Api | Endpoints, request and response types, startup | Business, Models |
| Business | Rules, validation, grading, workflows | Data, Models |
| Data | Database access, migrations, file storage | Models |
| Models | Entities and shared domain types | Nothing |

- Endpoints MUST only check input, call one business service, and shape the response. They MUST NOT
  contain business rules or query the database.
- Only the Data layer may use the database library. Other layers MUST go through its interfaces.
- Database entities MUST NOT be returned from the API. Responses use their own types.
- Api may reference Data in one place only: registering services at startup.
- `Program.cs` MUST only call registration and pipeline extension methods.
- Behaviour that varies by kind, such as question type or import source, MUST use one interface with
  one class per kind. Adding a kind MUST NOT mean editing a `switch` in several places.

**Rationale**: Each kind of change has one obvious home, and rules can be tested without a web
server or a database.

### II. Dependency Injection

- Every service MUST receive its dependencies through its constructor, as interfaces when they
  belong to another layer or reach outside the process (database, files, network, clock).
- Classes MUST NOT create their own services, use static mutable state, or look services up from the
  container.
- Each layer MUST register its own services in one extension method, such as
  `AddBusinessServices()`. Lifetimes MUST be chosen deliberately: a longer-lived service never
  holds a shorter-lived one.
- The front end MUST use Angular's injection for services. Components MUST NOT call the HTTP client
  directly.
- Plain data and pure functions need neither an interface nor registration.

**Rationale**: Dependencies stay visible, and any part can be replaced in a test.

### III. Feature Modules on the Front End

- Each feature MUST have its own folder with its routes, pages, components, and services, and MUST
  be lazy-loaded.
- A feature MUST NOT import from inside another feature. Shared code moves to `shared/` (reusable
  interface parts) or `core/` (app-wide services).
- "Module" here means a feature folder built from standalone components, Angular's current standard.
  `NgModule` classes MUST NOT be added unless a library requires one.

**Rationale**: A feature can be understood, changed, or removed on its own.

### IV. Small, Reusable Components

- Every component MUST have its own folder with separate `.ts`, `.html`, `.scss`, and `.spec.ts`
  files. Inline templates and styles are not allowed.
- Each component MUST have one job. Pages load data and arrange components; presentational
  components take inputs, emit outputs, and fetch nothing.
- Markup or behaviour used in two or more places MUST become a shared component, directive, or pipe.
- Logic MUST NOT live in templates beyond simple conditions, loops, and calls to pipes or signals.
- Inputs and outputs MUST be typed. A component MUST NOT change an object it received as an input.
- Forms MUST be typed reactive forms, with one shared component for showing field errors.
- Code MUST be split into components, classes, and files by responsibility. No single `.html`,
  `.ts`, `.scss`, or C# file may hold a whole page, feature, or layer.
- There are no fixed line limits. A file or method that has grown hard to read is a reason to split
  it during review, not a build failure.

**Rationale**: The owner wants to open and review the app one piece at a time, never as one very
large file. Splitting by responsibility achieves that; fixed line counts would force splits that
make the code harder to follow.

### V. Consistent Styling with SCSS

- All styles MUST be SCSS. Colours, spacing, type sizes, corner radii, shadows, and breakpoints MUST
  come from shared variables in `src/styles/`. Literal values for these MUST NOT appear in component
  styles.
- Repeated style patterns MUST be mixins. Shared partials MUST be loaded with `@use`, not `@import`.
- Component styles MUST stay scoped to the component. `::ng-deep`, `!important`, and inline `style`
  attributes are not allowed, except to adapt a third-party component, with a comment saying why.
- Nesting MUST NOT go deeper than 3 levels.

**Rationale**: A change to the look of the app happens in one place.

### VI. Tested Behaviour

- Every business rule MUST have unit tests, including invalid and boundary cases.
- Every endpoint MUST have an integration test covering success and its main failures, using a real
  database of the same kind as in production.
- Every component with logic MUST have a test of what the user sees and does, not its internals.
- Every bug fix MUST include a test that failed before the fix.
- An automated test MUST check the layer references in Principle I.
- Integration tests MUST run through the real pipeline in Principle VIII and cover each middleware's
  effect, including a refused request and an unexpected exception.
- Migrations MUST be tested by applying them to an empty database and to one with existing data.
- Tests MUST be independent of each other and of the order they run in.

**Rationale**: Code can be restructured safely only when its behaviour is checked automatically.

### VII. Simplicity and Readability

- Build only what the current specification needs. A new project, pattern, or package MUST solve a
  problem that exists now, and be justified in the plan.
- Names MUST say what something is or does. Abbreviations are limited to widely known ones.
- One public type per file, named after the file.
- Comments MUST explain why, not repeat what the code says. Commented-out code and unused code MUST
  be deleted.
- Fixed values with meaning MUST be named constants or settings.

**Rationale**: This is a single-user app. Structure should make it easier to follow, not harder.

### VIII. Defined Request Pipeline

Behaviour that applies to every request MUST live in middleware, never be repeated in endpoints. The
pipeline MUST be defined in one extension method, such as `UseRequestPipeline()`, in this order:

| Order | Middleware | Responsibility |
|---|---|---|
| 1 | Host filtering | Refuse requests for any host other than localhost |
| 2 | Request logging | Log method, route, status, duration, and trace id, once per request |
| 3 | Security headers | Add content security policy, `nosniff`, frame, and referrer headers |
| 4 | Exception handling | Turn any unhandled exception into a logged, standard problem response |
| 5 | Request guard | Refuse writes whose origin or content type is not allowed |
| 6 | Static files | Serve the built front end |
| 7 | Routing and endpoints | Run the matched endpoint and its filters |
| 8 | Fallback | Return the front end's page for its own routes, and a 404 problem for unknown `/api` paths |

- Each custom middleware MUST be its own class with one job, in `Api/Middleware/`. The framework's
  own middleware MUST be used where it exists.
- Middleware MUST NOT contain business rules or use the database.
- Error responses MUST carry the security headers and a trace id that matches the log. They MUST NOT
  contain stack traces, file paths, or other internal details.
- A request cancelled by the client MUST NOT be logged as an error.
- Checks for one endpoint or group, such as input validation and upload size limits, MUST be endpoint
  filters or endpoint settings, not middleware.
- Logs MUST be structured, and MUST NOT include request bodies, uploaded content, or learner answers.
- Cross-origin access, authentication, rate limiting, and HTTPS redirection are left out on purpose:
  the app has one user and listens on localhost only. If that changes, this table MUST be amended
  first. Authentication and authorization would go between routing and endpoints.

**Rationale**: Order changes behaviour. Logging sits outside exception handling so that it records
the final status, and one fixed list shows everything that happens to a request.

### IX. Consistent API Design

- Paths MUST name resources with plural nouns. A verb is allowed only for an action that is not a
  plain create, read, update, or delete, such as `/submit`.
- GET MUST NOT change data. PUT and DELETE MUST be safe to repeat.
- Status codes MUST have one meaning across the API, as listed in the feature's API contract.
- Every error MUST use the standard problem format. Validation errors MUST name the field and say
  how to fix it.
- Request types MUST be validated before business code runs. Business rules MUST still be enforced
  in the Business layer, whichever endpoint is used.
- Lists that can grow without limit MUST be paged, with a maximum page size.
- Endpoints MUST be grouped by area, one file each, and declare their response types. The API MUST
  publish an OpenAPI description in development.
- A change to the API MUST update its contract document and the front-end types in the same slice.

**Rationale**: The front end and Claude both depend on this API, so it must be predictable.

### X. Deliberate Data Access

- Each entity MUST have its own configuration class. Keys, lengths, required fields, indexes, and
  delete behaviour MUST be stated there, not in attributes on the entity.
- Rules the database can enforce, such as uniqueness and foreign keys, MUST be enforced there as
  well as in the Business layer.
- Read-only queries MUST NOT track entities, and lists MUST select only the columns they need.
- Filtering, sorting, and paging MUST run in the database. Queries inside loops and lazy loading are
  not allowed.
- One business operation MUST be saved as one transaction. Status changes MUST check the current
  status in that transaction, because the user and Claude can act at the same time.
- Repositories MUST offer named operations and MUST NOT expose `IQueryable`.
- Dates MUST be stored in UTC and read from an injected clock.
- Schema changes MUST be made through migrations. An applied migration MUST NOT be edited, and the
  database MUST be backed up before a pending one runs.

**Rationale**: The user's questions and results cannot be recreated, and slow queries are easier to
prevent than to find.

### XI. Central Front-End Services

The front end has the same need for one place per concern. These MUST live in `core/`:

| Concern | Mechanism |
|---|---|
| Failed API calls | One HTTP interceptor that turns problem responses into one typed error |
| Unexpected errors | One global error handler that logs the error and shows a plain message |
| Messages to the user | One notification service; no `alert()` |
| Leaving unsaved work | One reusable route guard |
| API access | One typed service per API area, with the base address from configuration |

- Interceptors and guards MUST be functions, Angular's current standard, with one job each, and be
  registered in one place.
- Components MUST NOT read HTTP status codes. They show the typed error or handle a named case.
- State shared by a feature's components MUST live in that feature's store, be exposed read-only, and
  be changed only through the store's methods. Values that can be calculated MUST be computed
  signals, not stored copies.

**Rationale**: Every screen reports failures the same way without each component handling them.

## Technology and Security Standards

**Backend**
- Nullable reference types MUST be on, and warnings MUST fail the build.
- Input and output calls MUST be asynchronous and accept a cancellation token.
- Expected failures, such as "not found", MUST be explicit results rather than exceptions. Exceptions
  MUST NOT be caught unless the code can recover or add useful context.
- Settings MUST be bound to typed options and validated at startup.
- Outbound web requests MUST use the framework's HTTP client factory, with time, size, and redirect
  limits.
- Work outside a request MUST run in a hosted service that stops cleanly. Unawaited tasks are not
  allowed.

**Front end**
- TypeScript and Angular template strict modes MUST be on. `any` is not allowed.
- State MUST be held in signals. Components MUST use `OnPush` change detection or the framework's
  equivalent default. Subscriptions MUST be cleaned up automatically.
- Every screen that loads data MUST handle loading, empty, and error states.
- Bundle size budgets MUST be set, and exceeding one MUST fail the build.
- Every feature MUST work by keyboard, use semantic HTML and labelled controls, and meet WCAG 2.2 AA
  contrast.

**Security**
- All outside content, including imported material and AI output, MUST be treated as untrusted:
  validated on the server and never shown as raw HTML.
- Web addresses supplied by the user or by content MUST NOT be able to reach the local network.
- Uploaded files MUST be checked for type and size, and stored under generated names outside the
  served folder.
- Secrets and personal data MUST NOT be stored in the repository.
- Packages MUST be pinned through lock files, have a licence suitable for the project, and be
  checked for known vulnerabilities.

## Development Workflow and Quality Gates

- Work MUST be delivered in small slices, each of which builds, passes its tests, and can be
  reviewed by itself.
- Formatting and lint rules MUST be defined in the repository (`.editorconfig`, ESLint, Prettier,
  Stylelint) and cover the rules above that tools can check.
- A task is done only when the build has no warnings, lint and tests pass, and any affected document
  is updated.
- Commit messages MUST say what changed and why.

## Governance

- This constitution takes precedence over other project practices. The specification decides what is
  built; this document decides how.
- **Compliance**: every plan MUST include a Constitution Check before research and after design.
  Every task list and code review MUST check against it. A departure MUST be recorded in the plan's
  Complexity Tracking table, with the reason and the simpler option rejected.
- **Amendments**: changes are made through `/speckit-constitution` and need the project owner's
  approval. Existing plans and tasks MUST then be checked against the new version.
- **Versioning**: MAJOR for removing or redefining a principle, MINOR for adding or materially
  expanding one, PATCH for wording.

**Version**: 1.2.0 | **Ratified**: 2026-12-19 | **Last Amended**: 2026-12-23
