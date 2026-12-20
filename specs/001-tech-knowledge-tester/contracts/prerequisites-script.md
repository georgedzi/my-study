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
| Claude Code | No | Any | `claude --version` | None; link only |

- `dotnet --list-sdks` is used because `dotnet --version` fails when `global.json` asks for an SDK that is not installed. A machine with only a .NET runtime counts as missing the SDK.
- A newer Node.js major version that Angular does not list is reported as unsupported, not as OK.
- The script states the minimums in one place at the top. They must match `global.json` and `engines`, and a test checks this.
- On Windows 10, a notice says that Microsoft supports .NET 10 there only on LTSC and Enterprise editions. It does not affect the exit code.

## Report

```text
Tech Knowledge Tester - prerequisite check

Required
  [OK]       .NET SDK     found 10.0.405   need 10.0.100 or later (10.0.x)
  [TOO OLD]  Node.js      found 20.10.0    need 24.15.0 or later
             Install:  winget install --id OpenJS.NodeJS.LTS --exact
             Manual:   https://nodejs.org/en/download

Optional
  [MISSING]  Claude Code  used to generate tests and read screenshots
             Manual:   https://code.claude.com/docs/en/setup

Not ready: 1 required tool needs attention.
Run this script again with -Install to be offered each install.
```

When everything is OK, the last line is `Ready. Next: scripts\start.ps1`.

## With `-Install`

For each required tool that is missing or too old:

1. Show the tool, the version winget will install, and the exact command.
2. If a Node.js version is already installed, warn that it will probably be replaced, that other projects may depend on it, and that a version manager such as nvm-windows is an alternative. For .NET, say that versions install side by side.
3. Ask `Install now? [y/N]`. Anything but `y` or `yes` skips the item. If no one can answer, as in an unattended run, skip it.
4. Run winget. If it fails, show its exit code and the manual link, then continue with the next tool.
5. Reload PATH from the registry for this run and check again.

At the end, show the report again, and tell the user to open a new terminal if anything was installed.

If winget is missing, show the manual links and say that winget comes with Microsoft's "App Installer". If there is no internet connection, winget's failure is reported the same way.

## Verification

- Version rules are in functions that take text and return a status, so they can be tested without installing anything.
- Run with PATH reduced to the Windows folders, the script must report every required tool as missing and exit with 1.
- Two runs in a row without `-Install` must give the same result.
- Before release, follow [quickstart.md](../quickstart.md) once on a clean Windows 11 virtual machine (SC-009).
