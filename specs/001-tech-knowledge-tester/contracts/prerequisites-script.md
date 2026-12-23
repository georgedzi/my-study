# Contract: `scripts/check-prerequisites.ps1`

Checks that a Windows machine has what the app needs, and can install what is missing (FR-038 to FR-041).

## Constraints

- Runs on Windows PowerShell 5.1 with nothing else installed. Plain ASCII, with no modules and no downloads of its own.
- Needs no administrator rights to report. Installers may ask for them.
- Makes no change unless `-Install` is given **and** the user agrees to that item.
- Never uninstalls anything or changes the system's script execution policy.

## Usage

```powershell
powershell -ExecutionPolicy Bypass -File scripts\check-prerequisites.ps1
powershell -ExecutionPolicy Bypass -File scripts\check-prerequisites.ps1 -Install
```

`-ExecutionPolicy Bypass` applies to that one run. It is needed because Windows blocks scripts by default.

| Exit code | Meaning |
|---|---|
| 0 | All required tools are OK |
| 1 | A required tool is missing or too old |
| 2 | The check itself failed, or this is not Windows 10 or 11 |

## What is checked

| Tool | Required | Minimum | How it is found | winget package |
|---|---|---|---|---|
| .NET SDK | Yes | Any 10.0.x SDK, 10.0.100 or later | `dotnet --list-sdks` | `Microsoft.DotNet.SDK.10` |
| Node.js | Yes | `^22.22.3`, `^24.15.0`, or `^26.0.0` | `node --version` | `OpenJS.NodeJS.LTS` |
| npm | Yes | Any | `npm.cmd --version` | Comes with Node.js |
| SQL Server Express LocalDB | Yes | 2019 (15.0) | Key names under `HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions` | None; manual steps and link |
| Claude Code | No | Any | `claude --version` | None; link only |
| SQL Server Management Studio (SSMS) | No | Any | Windows uninstall entries named `SQL Server Management Studio`, ignoring language packs | `Microsoft.SQLServerManagementStudio.22` |
| Visual Studio | No | 2026 (18.0) | `vswhere.exe -all -prerelease -products * -property installationVersion`; the newest counts | `Microsoft.VisualStudio.Community` |

- Visual Studio is not needed; VS Code with C# Dev Kit also works. It is checked because Visual Studio 2022 (17.x) cannot load the projects: the .NET 10 SDK needs MSBuild 18, and Visual Studio 2022 reports every project as "The SDK 'Microsoft.NET.Sdk' specified could not be found". When only an older version is found, the report says so and notes that Visual Studio 2026 installs alongside it.

- LocalDB is read from the registry rather than by running `SqlLocalDB.exe`, so a PATH that has not been refreshed since the install does not hide it. winget has no LocalDB-only package, so the report and `-Install` show the manual steps instead: run the SQL Server Express installer, choose **Download Media**, then **LocalDB**, and run `SqlLocalDB.msi`. The LocalDB minimum must match the compatibility level the app gives EF Core (research R19).
- SSMS is not needed to run the app. It is listed so the user can browse and back up the database.
- `dotnet --list-sdks` is used because `dotnet --version` fails when `global.json` asks for an SDK that is not installed. A machine with only a .NET runtime counts as missing the SDK.
- A newer Node.js major version that Angular does not list is reported as unsupported, not as OK.
- The script states the minimums in one place at the top. They must match `global.json` and `engines`, and a test checks this.
- On Windows 10, a notice says that Microsoft supports .NET 10 there only on LTSC and Enterprise editions. It does not affect the exit code.

## Report

```text
Tech Knowledge Tester - prerequisite check

Required
  [OK]       .NET SDK     found 10.0.405     need 10.0.100 or later (10.0.x)
  [TOO OLD]  Node.js      found 20.10.0      need 24.15.0 or later
             Install:  winget install --id OpenJS.NodeJS.LTS --exact
             Manual:   https://nodejs.org/en/download
  [OK]       npm          found 10.2.3       need any version; comes with Node.js
  [MISSING]  SQL LocalDB  found nothing      need 2019 (15.0) or later
             How:      No winget package. Run the SQL Server Express installer, ...
             Manual:   https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb

Optional
  [MISSING]  Claude Code  used to generate tests and read screenshots
             Manual:   https://code.claude.com/docs/en/setup
  [OK]       SSMS         found 22.13.2

Not ready: 2 required tools need attention.
Run this script again with -Install to be offered each install.
```

When everything is OK, the last line is `Ready. Next: scripts\start.ps1`.

## With `-Install`

For each required tool that needs attention and has no winget package (LocalDB), show the manual steps and link. Optional tools are never installed.

For each required tool that is missing or too old and has a winget package:

1. Show the tool, the version winget will install, and the exact command.
2. If a Node.js version is already installed, warn that it will probably be replaced, that other projects may depend on it, and that a version manager such as nvm-windows is an alternative. For .NET, say that versions install side by side.
3. Ask `Install now? [y/N]`. Anything but `y` or `yes` skips the item. If no one can answer, as in an unattended run, skip it.
4. Run winget. If it fails, show its exit code and the manual link, then continue with the next tool.
5. Reload PATH from the registry for this run and check again.

At the end, show the report again, and tell the user to open a new terminal if anything was installed.

If winget is missing, show the manual links and say that winget comes with Microsoft's "App Installer". If there is no internet connection, winget's failure is reported the same way.

## Verification

- Version rules are in functions that take text and return a status, so they can be tested without installing anything.
- Run with PATH reduced to the Windows folders, the script must report every required tool found through PATH as missing and exit with 1. LocalDB is found through the registry, so its status does not change.
- Two runs in a row without `-Install` must give the same result.
- Before release, follow [quickstart.md](../quickstart.md) once on a clean Windows 11 virtual machine (SC-009).
