<#
.SYNOPSIS
    Checks that this Windows machine has the tools needed to build and run the
    Tech Knowledge Tester, and can install what is missing.

.DESCRIPTION
    By default the check only reports and changes nothing. With -Install it
    offers to install each required tool that is missing or too old, and asks
    before each one.

    Runs on the Windows PowerShell 5.1 that ships with Windows, with no
    modules. Keep this file plain ASCII.

    Exit codes: 0 all required tools are OK, 1 a required tool needs
    attention, 2 the check itself failed or this is not Windows 10 or 11.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\check-prerequisites.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\check-prerequisites.ps1 -Install
#>
[CmdletBinding()]
param(
    [switch]$Install
)

# Minimums. They must match global.json and "engines" in frontend/package.json;
# scripts/tests/check-prerequisites.Tests.ps1 checks this.
$DotNetSdkMinimum = '10.0.100'
$NodeMinimums = @('22.22.3', '24.15.0', '26.0.0')
# SQL Server 2019. The app sets EF Core's compatibility level to match (research R19).
$LocalDbMinimumMajor = 15
# Visual Studio 2026. The .NET 10 SDK needs MSBuild 18, so Visual Studio 2022 cannot load the projects.
$VisualStudioMinimumMajor = 18

$DotNetWingetId = 'Microsoft.DotNet.SDK.10'
$NodeWingetId = 'OpenJS.NodeJS.LTS'
$SsmsWingetId = 'Microsoft.SQLServerManagementStudio.22'
$VisualStudioWingetId = 'Microsoft.VisualStudio.Community'
$VisualStudioDownloadUrl = 'https://visualstudio.microsoft.com/downloads/'
$VisualStudioTooOldReason = 'Visual Studio 2022 cannot load .NET 10 projects. Visual Studio 2026 installs alongside it; VS Code with C# Dev Kit also works.'
$VsWherePath = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$DotNetDownloadUrl = 'https://dotnet.microsoft.com/en-us/download/dotnet/10.0'
$NodeDownloadUrl = 'https://nodejs.org/en/download'
$LocalDbDownloadUrl = 'https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb'
$SsmsDownloadUrl = 'https://learn.microsoft.com/en-us/ssms/install/install'
$ClaudeSetupUrl = 'https://code.claude.com/docs/en/setup'
$LocalDbHint = 'No winget package. Run the SQL Server Express installer, choose Download Media, then LocalDB, and run SqlLocalDB.msi.'
$LocalDbRegistryKey = 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions'
$UninstallRegistryKeys = @(
    'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*',
    'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*'
)
$SqlServerYears = @{ 13 = '2016'; 14 = '2017'; 15 = '2019'; 16 = '2022'; 17 = '2025' }
$WindowsElevenFirstBuild = 22000

# ---------------------------------------------------------------------------
# Version rules. These take text and return a status, so they can be tested
# without installing anything.
# ---------------------------------------------------------------------------

function New-ToolStatus([string]$Status, [string]$Found) {
    return [pscustomobject]@{ Status = $Status; Found = $Found }
}

function ConvertTo-ParsedVersion([string]$Text) {
    # Returns the version and whether it is a preview, or $null if unreadable.
    if ($Text -notmatch '^\s*v?(\d+)\.(\d+)\.(\d+)(-\S+)?') { return $null }
    return [pscustomobject]@{
        Text      = "$($Matches[1]).$($Matches[2]).$($Matches[3])$($Matches[4])"
        Version   = [version]"$($Matches[1]).$($Matches[2]).$($Matches[3])"
        IsPreview = [bool]$Matches[4]
    }
}

function Get-DotNetSdkStatus([string[]]$ListSdksOutput) {
    # Reads `dotnet --list-sdks`. Only a released 10.0.x SDK at or above the
    # minimum is accepted, because global.json rolls forward within 10.0 only.
    $lines = @($ListSdksOutput | Where-Object { $_ -and $_.Trim() })
    if ($lines.Count -eq 0) { return New-ToolStatus 'MISSING' $null }

    $sdks = @($lines | ForEach-Object { ConvertTo-ParsedVersion $_ } | Where-Object { $_ })
    if ($sdks.Count -eq 0) { return New-ToolStatus 'ERROR' $null }

    $minimum = [version]$DotNetSdkMinimum
    $accepted = @($sdks | Where-Object {
            -not $_.IsPreview -and $_.Version -ge $minimum -and
            $_.Version.Major -eq $minimum.Major -and $_.Version.Minor -eq $minimum.Minor
        } | Sort-Object Version)
    if ($accepted.Count -gt 0) { return New-ToolStatus 'OK' $accepted[-1].Text }

    $newest = @($sdks | Sort-Object Version)[-1]
    if ($newest.Version.Major -gt $minimum.Major) { return New-ToolStatus 'UNSUPPORTED' $newest.Text }
    return New-ToolStatus 'TOO OLD' $newest.Text
}

function Get-NodeStatus([string]$VersionOutput) {
    # Reads `node --version`. Accepted: the same major version as one of the
    # minimums, at or above it. Majors that Angular does not list are unsupported.
    if (-not $VersionOutput -or -not $VersionOutput.Trim()) { return New-ToolStatus 'MISSING' $null }
    $parsed = ConvertTo-ParsedVersion $VersionOutput
    if (-not $parsed) { return New-ToolStatus 'ERROR' $null }

    $minimums = @($NodeMinimums | ForEach-Object { [version]$_ })
    $sameMajor = @($minimums | Where-Object { $_.Major -eq $parsed.Version.Major })
    if ($sameMajor.Count -gt 0) {
        if ($parsed.Version -ge $sameMajor[0] -and -not $parsed.IsPreview) { return New-ToolStatus 'OK' $parsed.Text }
        return New-ToolStatus 'TOO OLD' $parsed.Text
    }
    if ($parsed.Version.Major -lt $minimums[0].Major) { return New-ToolStatus 'TOO OLD' $parsed.Text }
    return New-ToolStatus 'UNSUPPORTED' $parsed.Text
}

function Get-AnyVersionStatus([string]$VersionOutput) {
    # For tools where any version will do, such as npm and Claude Code.
    if (-not $VersionOutput -or -not $VersionOutput.Trim()) { return New-ToolStatus 'MISSING' $null }
    $parsed = ConvertTo-ParsedVersion $VersionOutput
    if ($parsed) { return New-ToolStatus 'OK' $parsed.Text }
    return New-ToolStatus 'OK' $VersionOutput.Trim()
}

function Get-SqlServerVersionName([int]$Major) {
    # '15' becomes '2019 (15.0)'.
    $year = $SqlServerYears[$Major]
    if ($year) { return "$year ($Major.0)" }
    return "$Major.0"
}

function Get-LocalDbStatus([string[]]$InstalledVersions) {
    # Reads the key names under LocalDB's "Installed Versions", such as '15.0'.
    $names = @($InstalledVersions | Where-Object { $_ -and $_.Trim() })
    if ($names.Count -eq 0) { return New-ToolStatus 'MISSING' $null }

    $majors = @($names | Where-Object { $_ -match '^\s*(\d+)\.\d+' } | ForEach-Object { [int]($_ -replace '^\s*(\d+)\..*$', '$1') })
    if ($majors.Count -eq 0) { return New-ToolStatus 'ERROR' $null }

    $newest = @($majors | Sort-Object)[-1]
    $found = Get-SqlServerVersionName $newest
    if ($newest -ge $LocalDbMinimumMajor) { return New-ToolStatus 'OK' $found }
    return New-ToolStatus 'TOO OLD' $found
}

function Get-SsmsStatus($UninstallEntries) {
    # Reads Windows uninstall entries, each with DisplayName and DisplayVersion.
    # Language packs and other add-ons are ignored. Any version will do.
    $ssms = @($UninstallEntries | Where-Object {
            $_.DisplayName -match '^\s*(Microsoft )?SQL Server Management Studio( \d+)?( - [\d.]+)?\s*$'
        })
    if ($ssms.Count -eq 0) { return New-ToolStatus 'MISSING' $null }
    $versions = @($ssms | ForEach-Object { ConvertTo-ParsedVersion $_.DisplayVersion } | Where-Object { $_ } | Sort-Object Version)
    if ($versions.Count -gt 0) { return New-ToolStatus 'OK' $versions[-1].Text }
    return New-ToolStatus 'OK' 'unknown version'
}

function Get-VisualStudioStatus([string[]]$InstallationVersions) {
    # Reads installation versions from vswhere, such as '17.14.36408.4'. The newest one counts.
    $versions = @($InstallationVersions | ForEach-Object { ConvertTo-ParsedVersion $_ } | Where-Object { $_ } | Sort-Object Version)
    if ($versions.Count -eq 0) { return New-ToolStatus 'MISSING' $null }
    $newest = $versions[-1]
    if ($newest.Version.Major -ge $VisualStudioMinimumMajor) { return New-ToolStatus 'OK' $newest.Text }
    return New-ToolStatus 'TOO OLD' $newest.Text
}

function Get-NodeEnginesRange {
    # The "engines" value package.json must use.
    return (($NodeMinimums | ForEach-Object { "^$_" }) -join ' || ')
}

function Get-WindowsSupport([int]$Major, [int]$Build, [string]$EditionId) {
    # Windows 10 and 11 both report major version 10; Windows 11 starts at build 22000.
    $supported = $Major -eq 10
    $notice = $null
    if ($supported -and $Build -lt $WindowsElevenFirstBuild -and $EditionId -notlike 'Enterprise*' -and $EditionId -notlike 'IoTEnterprise*') {
        $notice = 'Windows 10: Microsoft supports .NET 10 here only on LTSC and Enterprise editions. ' +
        'Other editions are expected to work but have no vendor support.'
    }
    return [pscustomobject]@{ Supported = $supported; Notice = $notice }
}

function Get-ExitCode([string[]]$Statuses) {
    # Statuses of the required tools only.
    if ($Statuses -contains 'ERROR') { return 2 }
    if (@($Statuses | Where-Object { $_ -ne 'OK' }).Count -gt 0) { return 1 }
    return 0
}

# ---------------------------------------------------------------------------
# Finding the tools on this machine.
# ---------------------------------------------------------------------------

function Invoke-ToolCommand([string]$Name, [string[]]$Arguments) {
    # Runs a tool and returns its output lines, or $null if the tool is not on PATH.
    if (-not (Get-Command $Name -CommandType Application -ErrorAction SilentlyContinue)) { return $null }
    try {
        return @(& $Name @Arguments 2>$null)
    }
    catch {
        return $null
    }
}

function Get-LocalDbInstalledVersions {
    # The registry is read instead of running SqlLocalDB.exe, so a PATH that has
    # not been refreshed since the install does not hide LocalDB.
    return @(Get-ChildItem $LocalDbRegistryKey -ErrorAction SilentlyContinue | ForEach-Object { $_.PSChildName })
}

function Get-UninstallEntries {
    return @(Get-ItemProperty $UninstallRegistryKeys -ErrorAction SilentlyContinue |
        Where-Object { $_.PSObject.Properties['DisplayName'] } |
        Select-Object DisplayName, DisplayVersion)
}

function Get-VisualStudioVersions {
    # vswhere comes with the Visual Studio Installer, so it exists wherever Visual Studio does.
    if (-not (Test-Path $VsWherePath)) { return @() }
    try {
        return @(& $VsWherePath -all -prerelease -products * -property installationVersion 2>$null)
    }
    catch {
        return @()
    }
}

function Get-RequiredTools {
    # dotnet --list-sdks is used because dotnet --version fails when global.json
    # asks for an SDK that is not installed.
    $dotnet = Get-DotNetSdkStatus (Invoke-ToolCommand 'dotnet.exe' @('--list-sdks'))
    $node = Get-NodeStatus ((Invoke-ToolCommand 'node.exe' @('--version')) | Select-Object -First 1)
    $npm = Get-AnyVersionStatus ((Invoke-ToolCommand 'npm.cmd' @('--version')) | Select-Object -First 1)
    $localDb = Get-LocalDbStatus (Get-LocalDbInstalledVersions)
    return @(
        (New-ToolEntry '.NET SDK' $dotnet "$DotNetSdkMinimum or later (10.0.x)" $DotNetWingetId $DotNetDownloadUrl),
        (New-ToolEntry 'Node.js' $node (($NodeMinimums | ForEach-Object { "^$_" }) -join ', ') $NodeWingetId $NodeDownloadUrl),
        (New-ToolEntry 'npm' $npm 'any version; comes with Node.js' $null $NodeDownloadUrl),
        (New-ToolEntry 'SQL LocalDB' $localDb ((Get-SqlServerVersionName $LocalDbMinimumMajor) + ' or later') $null $LocalDbDownloadUrl $LocalDbHint)
    )
}

function Get-OptionalTools {
    $claude = Get-AnyVersionStatus ((Invoke-ToolCommand 'claude' @('--version')) | Select-Object -First 1)
    $ssms = Get-SsmsStatus (Get-UninstallEntries)
    $visualStudio = Get-VisualStudioStatus (Get-VisualStudioVersions)
    $visualStudioReason = if ($visualStudio.Status -eq 'TOO OLD') { $VisualStudioTooOldReason } else { $null }
    return @(
        (New-ToolEntry 'Claude Code' $claude 'used to generate tests and read screenshots' $null $ClaudeSetupUrl),
        (New-ToolEntry 'SSMS' $ssms 'used to browse and back up the database' $SsmsWingetId $SsmsDownloadUrl),
        (New-ToolEntry 'Visual Studio' $visualStudio '2026 (18.0) or later, if you use it; VS Code also works' $VisualStudioWingetId $VisualStudioDownloadUrl $null $visualStudioReason)
    )
}

function New-ToolEntry($Name, $Result, $Need, $WingetId, $Url, $Hint, $Reason) {
    # Hint says how to install a tool that this script cannot install.
    # Reason says why a tool that was found should still be changed.
    return [pscustomobject]@{
        Name = $Name; Status = $Result.Status; Found = $Result.Found
        Need = $Need; WingetId = $WingetId; Url = $Url; Hint = $Hint; Reason = $Reason
    }
}

# ---------------------------------------------------------------------------
# Report.
# ---------------------------------------------------------------------------

function Write-ToolLine($Tool, [bool]$Optional) {
    $label = ('[' + $Tool.Status + ']').PadRight(14)
    if ($Optional -and $Tool.Status -eq 'OK') {
        Write-Host ("  {0}{1} found {2}" -f $label, $Tool.Name.PadRight(13), $Tool.Found)
        return
    }
    if ($Optional -and -not $Tool.Found) {
        Write-Host ("  {0}{1} {2}" -f $label, $Tool.Name.PadRight(13), $Tool.Need)
    }
    else {
        $found = if ($Tool.Found) { $Tool.Found } else { 'nothing' }
        Write-Host ("  {0}{1} found {2} need {3}" -f $label, $Tool.Name.PadRight(13), $found.PadRight(12), $Tool.Need)
    }
    if ($Tool.Status -eq 'OK') { return }
    if ($Tool.WingetId) { Write-Host ("  {0}Install:  winget install --id {1} --exact" -f (' ' * 14), $Tool.WingetId) }
    if ($Tool.Reason) { Write-Host ("  {0}Why:      {1}" -f (' ' * 14), $Tool.Reason) }
    if ($Tool.Hint) { Write-Host ("  {0}How:      {1}" -f (' ' * 14), $Tool.Hint) }
    Write-Host ("  {0}Manual:   {1}" -f (' ' * 14), $Tool.Url)
}

function Write-Report($Required, $Optional, $Windows) {
    Write-Host ''
    Write-Host 'Tech Knowledge Tester - prerequisite check'
    Write-Host ''
    if ($Windows.Notice) {
        Write-Host ('Note: ' + $Windows.Notice)
        Write-Host ''
    }
    Write-Host 'Required'
    foreach ($tool in $Required) { Write-ToolLine $tool $false }
    Write-Host ''
    Write-Host 'Optional'
    foreach ($tool in $Optional) { Write-ToolLine $tool $true }
    Write-Host ''
    Write-Summary $Required
}

function Write-Summary($Required) {
    $code = Get-ExitCode @($Required | ForEach-Object { $_.Status })
    $count = @($Required | Where-Object { $_.Status -ne 'OK' }).Count
    if ($code -eq 0) {
        Write-Host 'Ready. Next: scripts\start.ps1'
        return
    }
    if ($code -eq 2) {
        Write-Host 'The check could not read the version of a required tool. See ERROR above.'
        return
    }
    $noun = if ($count -eq 1) { 'tool needs' } else { 'tools need' }
    Write-Host "Not ready: $count required $noun attention."
    if (-not $Install) { Write-Host 'Run this script again with -Install to be offered each install.' }
}

# ---------------------------------------------------------------------------
# Installing, only with -Install and only after the user agrees.
# ---------------------------------------------------------------------------

function Test-CanAsk {
    # True when someone can answer a prompt. Unattended runs skip every install.
    if (-not [Environment]::UserInteractive) { return $false }
    if ([Console]::IsInputRedirected) { return $false }
    return -not ([Environment]::GetCommandLineArgs() -match '^-NonI')
}

function Get-WingetVersion([string]$WingetId) {
    # The version winget would install, or 'unknown'.
    $lines = Invoke-ToolCommand 'winget.exe' @('show', '--id', $WingetId, '--exact')
    $line = @($lines | Where-Object { $_ -match '^\s*Version:\s*(\S+)' } | Select-Object -First 1)
    if ($line.Count -gt 0 -and $line[0] -match '^\s*Version:\s*(\S+)') { return $Matches[1] }
    return 'unknown'
}

function Write-InstallWarning($Tool) {
    if ($Tool.Name -eq 'Node.js' -and $Tool.Found) {
        Write-Host "  Warning: Node.js $($Tool.Found) is installed and will probably be replaced."
        Write-Host '  Other projects on this machine may depend on it. A version manager such as'
        Write-Host '  nvm-windows is an alternative if you need several versions.'
    }
    if ($Tool.Name -eq '.NET SDK') {
        Write-Host '  .NET SDKs install side by side, so existing versions are kept.'
    }
}

function Install-Tool($Tool) {
    # Returns $true if winget reported success.
    $command = "winget install --id $($Tool.WingetId) --exact"
    Write-Host ''
    Write-Host ("{0}: {1}, need {2}" -f $Tool.Name, $Tool.Status, $Tool.Need)
    Write-Host ("  winget will install version {0} with: {1}" -f (Get-WingetVersion $Tool.WingetId), $command)
    Write-InstallWarning $Tool
    if (-not (Test-CanAsk)) {
        Write-Host '  No one can answer a prompt here, so this install is skipped.'
        return $false
    }
    $answer = Read-Host '  Install now? [y/N]'
    if ($answer -notmatch '^\s*(y|yes)\s*$') {
        Write-Host '  Skipped.'
        return $false
    }
    & winget.exe install --id $Tool.WingetId --exact
    if ($LASTEXITCODE -ne 0) {
        Write-Host ("  winget failed with exit code {0}. Install it yourself from {1}" -f $LASTEXITCODE, $Tool.Url)
        return $false
    }
    return $true
}

function Update-PathFromRegistry {
    # Picks up PATH changes made by installers, for this run only.
    $machine = [Environment]::GetEnvironmentVariable('Path', 'Machine')
    $user = [Environment]::GetEnvironmentVariable('Path', 'User')
    $env:Path = (@($machine, $user) | Where-Object { $_ }) -join ';'
}

function Invoke-Installs($Required) {
    # Returns $true if anything was installed.
    foreach ($tool in @($Required | Where-Object { $_.Status -ne 'OK' -and $_.Hint })) {
        Write-Host ''
        Write-Host ("{0}: {1}. This script cannot install it. {2}" -f $tool.Name, $tool.Status, $tool.Hint)
        Write-Host ("  Manual: {0}" -f $tool.Url)
    }
    $toInstall = @($Required | Where-Object { $_.Status -ne 'OK' -and $_.WingetId })
    if ($toInstall.Count -eq 0) { return $false }
    if (-not (Get-Command 'winget.exe' -ErrorAction SilentlyContinue)) {
        Write-Host ''
        Write-Host 'winget was not found. It comes with Microsoft "App Installer" from the Microsoft Store.'
        Write-Host 'Install the tools yourself using the Manual links above.'
        return $false
    }
    $installed = $false
    foreach ($tool in $toInstall) {
        if (Install-Tool $tool) { $installed = $true }
    }
    if ($installed) { Update-PathFromRegistry }
    return $installed
}

# ---------------------------------------------------------------------------
# Main.
# ---------------------------------------------------------------------------

function Invoke-PrerequisiteCheck {
    $os = [Environment]::OSVersion.Version
    $edition = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion' -ErrorAction SilentlyContinue).EditionID
    $windows = Get-WindowsSupport -Major $os.Major -Build $os.Build -EditionId $edition
    if (-not $windows.Supported) {
        Write-Host 'This project supports Windows 10 and 11 only.'
        return 2
    }

    $required = Get-RequiredTools
    Write-Report $required (Get-OptionalTools) $windows
    if ($Install -and (Invoke-Installs $required)) {
        $required = Get-RequiredTools
        Write-Report $required (Get-OptionalTools) $windows
        Write-Host 'Something was installed. Open a new terminal so it picks up the change.'
    }
    return Get-ExitCode @($required | ForEach-Object { $_.Status })
}

# Run only when started as a script, not when dot-sourced by the tests.
if ($MyInvocation.InvocationName -ne '.') {
    try {
        exit (Invoke-PrerequisiteCheck)
    }
    catch {
        Write-Host ('The check failed: ' + $_.Exception.Message)
        exit 2
    }
}
