# Quickstart: Tech Knowledge Tester

From a fresh Windows 10 or 11 machine to a running app, then how to check that each part works.

> The scripts below are created during implementation. Until then, this is the target they are built to meet.

## 1. Check the machine

You need an internet connection for setup.

1. Copy the project folder onto the machine. If you downloaded a ZIP file, extract it first.
2. Open the Start menu, type `PowerShell`, and open **Windows PowerShell**.
3. Go to the project folder, using your own path:

   ```powershell
   cd "C:\path\to\my-study"
   ```

4. Run the check. It only reports and changes nothing:

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\check-prerequisites.ps1
   ```

Windows blocks scripts by default. `-ExecutionPolicy Bypass` allows this one run without changing your settings.

| Tool | Minimum version | Required |
|---|---|---|
| .NET SDK | 10.0.100 (any 10.0.x SDK) | Yes |
| Node.js, which includes npm | 24.15.0 (22.22.3 or later 22.x, and 26.x, also work) | Yes |
| SQL Server Express LocalDB | 2019 (15.0) | Yes |
| Claude Code | Any | Only for generating tests, reading screenshots, proposing questions, and Claude's grading |
| SQL Server Management Studio (SSMS) | Any | No; for browsing and backing up the database |
| Visual Studio | 2026 (18.0) | No; only if you open the code in it. Visual Studio 2022 cannot load .NET 10 projects. VS Code with C# Dev Kit also works |

You do not need to install Angular. It comes with the project's packages.

## 2. Install what is missing

Skip this step if the check ended with `Ready`.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\check-prerequisites.ps1 -Install
```

It asks before each install. If you already use Node.js for other projects, read the warning before agreeing, because your current version will probably be replaced.

LocalDB has no winget package, so `-Install` cannot install it. If you have Visual Studio with the **Data storage and processing** workload, you already have it. Otherwise:

1. Download the SQL Server Express installer from <https://www.microsoft.com/en-us/sql-server/sql-server-downloads>.
2. Run it, choose **Download Media**, select **LocalDB**, and download.
3. Run the downloaded `SqlLocalDB.msi` with the default options.

**If that does not work**, install these yourself with the default options:

- .NET 10 SDK: <https://dotnet.microsoft.com/en-us/download/dotnet/10.0>. Choose **SDK**, not Runtime.
- Node.js LTS: <https://nodejs.org/en/download>
- SSMS, if you want it: `winget install --id Microsoft.SQLServerManagementStudio.22 --exact`, or <https://learn.microsoft.com/en-us/ssms/install/install>

Then close PowerShell, open it again, return to the project folder, and repeat the check until it says `Ready`.

## 3. Start the app

```powershell
powershell -ExecutionPolicy Bypass -File scripts\start.ps1
```

The first start downloads packages and builds the app, so it takes longer than later ones. When it is running, open <http://localhost:5123>. You should see the topics Angular and Java. Press `Ctrl+C` in PowerShell to stop the app.

Your questions, tests, and attempts are kept in the LocalDB database `TechKnowledgeTester` on `(localdb)\MSSQLLocalDB`. Uploaded files and backups are kept in `%LOCALAPPDATA%\TechKnowledgeTester`. Both are separate from the project folder. The app backs up the database to the `backups` folder there before each upgrade. To back it up yourself, connect SSMS to `(localdb)\MSSQLLocalDB`, right-click the database, and choose **Tasks** > **Back Up**; also copy the uploads folder.

## 4. Set up Claude (optional)

1. Install Claude Code by following <https://code.claude.com/docs/en/setup>, then sign in.
2. With the app running, open a second PowerShell window in the project folder and run `claude`.
3. Type `/fulfill-requests` whenever the app shows waiting requests.

Material in a request is sent to Claude when it is processed.

## For developers

| Task | Command, from the project folder |
|---|---|
| Run with live reload, at <http://localhost:4200> | `powershell -ExecutionPolicy Bypass -File scripts\dev.ps1` |
| Backend tests | `dotnet test --solution backend\TechKnowledgeTester.slnx` |
| Front-end tests | `npm.cmd --prefix frontend test` |
| End-to-end tests, in Microsoft Edge | `npm.cmd --prefix frontend run e2e` |

Use `npm.cmd` rather than `npm`, which PowerShell blocks by default.

While `dev.ps1` is running, the API description is at <http://localhost:5123/openapi/v1.json>.

## Problems

| What you see | What to do |
|---|---|
| "running scripts is disabled on this system" | Use the full command with `-ExecutionPolicy Bypass` |
| A tool was installed but is still reported missing | Open a new PowerShell window |
| `winget` is not recognized | Use the manual links in step 2 |
| Visual Studio shows "The SDK 'Microsoft.NET.Sdk' specified could not be found" for every project | You are using Visual Studio 2022, which cannot load .NET 10 projects. Install Visual Studio 2026, or use VS Code with C# Dev Kit |
| Port 5123 is in use | Stop the other copy of the app; `start.ps1` says what is using the port |
| The app cannot connect to `(localdb)\MSSQLLocalDB` | Run `SqlLocalDB start MSSQLLocalDB`, which also creates the instance if it is missing; if `SqlLocalDB` is not recognized, open a new PowerShell window or reinstall LocalDB |

## Validation scenarios

Run these in order. Each one proves part of the feature.

| # | Do this | Expect | Covers |
|---|---|---|---|
| 1 | In a new PowerShell window, run `$env:Path = "$env:SystemRoot\System32;$env:SystemRoot\System32\WindowsPowerShell\v1.0"`, then the check from step 1. Close the window afterwards | Every required tool is missing, with install steps, except LocalDB, which is found through the registry; nothing is changed | FR-038 to 041 |
| 2 | Start a Java test with one question of each type; answer all, leaving the free-text ones for last | Formats suit each type; the score is right; free-text answers can be self-marked | Story 1, SC-002, SC-008 |
| 3 | Answer half a test, stop the app and close the browser, then start both again | The attempt resumes with its answers and order intact | FR-020, SC-007 |
| 4 | Ask for more questions of a type than exist | The available number is shown, and no test is created | Story 1 |
| 5 | Import a text file with 10 questions into a new topic "Kubernetes"; edit one, discard one, accept the rest | 9 questions are in the bank, with the file name as their source | Story 2 |
| 6 | Import a page address that does not exist together with valid text | The address fails with a reason; the text still reaches review | FR-011 |
| 7 | Request 4 "Spot the bug" and 6 "Multiple choice" on Angular, then run `/fulfill-requests` | A 10-question test appears, and its questions are in the bank marked as AI-generated | Story 3, SC-004 |
| 8 | Upload a screenshot of a quiz, then run `/fulfill-requests` | The questions appear for review | FR-007 |
| 9 | Edit a bank question used in a saved test, delete another, then retake the test | The test is unchanged, and both attempts are listed | Story 4, FR-032 |
| 10 | Filter the Angular bank to True/False, edit an explanation, and delete a question | The list and count update, and new tests use the edit | Story 5 |
| 11 | Delete the topic "Kubernetes" | Its questions, tests, and attempts are gone after confirmation | FR-027 |
| 12 | With the app running, run `curl.exe -i http://localhost:5123/api/nothing` | A 404 in the problem format, with security headers and a `traceId` that also appears in the app's log | Principle VIII |
| 13 | Run `curl.exe -i -X POST -H "Origin: http://example.com" http://localhost:5123/api/topics` | A 403 with code `foreign-origin`, and no topic is created | Principle VIII |

Expected payloads and rules are in [contracts](./contracts/) and [data-model.md](./data-model.md).
