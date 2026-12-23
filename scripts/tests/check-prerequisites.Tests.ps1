# Tests for scripts/check-prerequisites.ps1.
# Uses Pester 3.4 syntax, the version that ships with Windows PowerShell 5.1.
# Run with: Invoke-Pester scripts/tests

$scriptPath = Join-Path $PSScriptRoot '..\check-prerequisites.ps1'
. $scriptPath

Describe 'Get-DotNetSdkStatus' {
    It 'accepts the minimum SDK' {
        (Get-DotNetSdkStatus -ListSdksOutput @('10.0.100 [C:\Program Files\dotnet\sdk]')).Status | Should Be 'OK'
    }

    It 'accepts a later 10.0.x SDK and reports the highest one' {
        $result = Get-DotNetSdkStatus -ListSdksOutput @(
            '9.0.304 [C:\Program Files\dotnet\sdk]',
            '10.0.100 [C:\Program Files\dotnet\sdk]',
            '10.0.405 [C:\Program Files\dotnet\sdk]')
        $result.Status | Should Be 'OK'
        $result.Found | Should Be '10.0.405'
    }

    It 'reports only 9.x SDKs as too old' {
        $result = Get-DotNetSdkStatus -ListSdksOutput @(
            '9.0.201 [C:\Program Files\dotnet\sdk]',
            '9.0.304 [C:\Program Files\dotnet\sdk]')
        $result.Status | Should Be 'TOO OLD'
        $result.Found | Should Be '9.0.304'
    }

    It 'does not accept a 10.0 preview of the minimum' {
        (Get-DotNetSdkStatus -ListSdksOutput @('10.0.100-rc.2.25502.107 [C:\Program Files\dotnet\sdk]')).Status | Should Be 'TOO OLD'
    }

    It 'does not accept only an 11.x SDK, because global.json needs 10.0.x' {
        $result = Get-DotNetSdkStatus -ListSdksOutput @('11.0.100 [C:\Program Files\dotnet\sdk]')
        $result.Status | Should Be 'UNSUPPORTED'
        $result.Found | Should Be '11.0.100'
    }

    It 'reports a runtime without an SDK as missing' {
        (Get-DotNetSdkStatus -ListSdksOutput @()).Status | Should Be 'MISSING'
        (Get-DotNetSdkStatus -ListSdksOutput $null).Status | Should Be 'MISSING'
    }

    It 'reports output it cannot read as an error' {
        (Get-DotNetSdkStatus -ListSdksOutput @('something unexpected')).Status | Should Be 'ERROR'
    }
}

Describe 'Get-NodeStatus' {
    $cases = @(
        @{ Version = 'v20.10.0'; Expected = 'TOO OLD' },
        @{ Version = 'v22.22.2'; Expected = 'TOO OLD' },
        @{ Version = 'v22.22.3'; Expected = 'OK' },
        @{ Version = 'v23.11.0'; Expected = 'UNSUPPORTED' },
        @{ Version = 'v24.14.9'; Expected = 'TOO OLD' },
        @{ Version = 'v24.15.0'; Expected = 'OK' },
        @{ Version = 'v25.0.0'; Expected = 'UNSUPPORTED' },
        @{ Version = 'v26.0.0'; Expected = 'OK' },
        @{ Version = 'v26.15.1'; Expected = 'OK' },
        @{ Version = 'v27.0.0'; Expected = 'UNSUPPORTED' }
    )

    foreach ($case in $cases) {
        It "reports $($case.Version) as $($case.Expected)" {
            $result = Get-NodeStatus -VersionOutput $case.Version
            $result.Status | Should Be $case.Expected
            $result.Found | Should Be $case.Version.TrimStart('v')
        }
    }

    It 'reports no output as missing' {
        (Get-NodeStatus -VersionOutput $null).Status | Should Be 'MISSING'
        (Get-NodeStatus -VersionOutput '').Status | Should Be 'MISSING'
    }

    It 'reports output it cannot read as an error' {
        (Get-NodeStatus -VersionOutput 'not a version').Status | Should Be 'ERROR'
    }
}

Describe 'Get-AnyVersionStatus' {
    It 'accepts any version' {
        (Get-AnyVersionStatus -VersionOutput '10.9.2').Status | Should Be 'OK'
    }

    It 'reports no output as missing' {
        (Get-AnyVersionStatus -VersionOutput $null).Status | Should Be 'MISSING'
    }
}

Describe 'Get-LocalDbStatus' {
    It 'accepts LocalDB 2019' {
        $result = Get-LocalDbStatus -InstalledVersions @('15.0')
        $result.Status | Should Be 'OK'
        $result.Found | Should Be '2019 (15.0)'
    }

    It 'reports the newest of several versions' {
        $result = Get-LocalDbStatus -InstalledVersions @('13.0', '17.0', '15.0')
        $result.Status | Should Be 'OK'
        $result.Found | Should Be '2025 (17.0)'
    }

    It 'reports only LocalDB 2017 or earlier as too old' {
        $result = Get-LocalDbStatus -InstalledVersions @('13.0', '14.0')
        $result.Status | Should Be 'TOO OLD'
        $result.Found | Should Be '2017 (14.0)'
    }

    It 'shows a version it has no year for as a number' {
        (Get-LocalDbStatus -InstalledVersions @('18.0')).Found | Should Be '18.0'
    }

    It 'reports no installed versions as missing' {
        (Get-LocalDbStatus -InstalledVersions @()).Status | Should Be 'MISSING'
        (Get-LocalDbStatus -InstalledVersions $null).Status | Should Be 'MISSING'
    }

    It 'reports names it cannot read as an error' {
        (Get-LocalDbStatus -InstalledVersions @('something unexpected')).Status | Should Be 'ERROR'
    }
}

Describe 'Get-SsmsStatus' {
    function New-Entry($Name, $Version) { [pscustomobject]@{ DisplayName = $Name; DisplayVersion = $Version } }

    It 'finds SSMS 19 and reports the highest version' {
        $result = Get-SsmsStatus -UninstallEntries @(
            (New-Entry 'SQL Server Management Studio' '19.1.56.0'),
            (New-Entry 'Microsoft SQL Server Management Studio - 19.1' '19.1.56.0'),
            (New-Entry 'Microsoft SQL Server 2019 LocalDB ' '15.0.4382.1'))
        $result.Status | Should Be 'OK'
        $result.Found | Should Be '19.1.56'
    }

    It 'finds SSMS 22, which is named with its major version' {
        (Get-SsmsStatus -UninstallEntries @(New-Entry 'SQL Server Management Studio 22' '22.13.2')).Status | Should Be 'OK'
    }

    It 'ignores language packs and other SQL Server products' {
        $result = Get-SsmsStatus -UninstallEntries @(
            (New-Entry 'SQL Server Management Studio Language Pack - English' '19.1.56.0'),
            (New-Entry 'Microsoft SQL Server 2019 LocalDB ' '15.0.4382.1'))
        $result.Status | Should Be 'MISSING'
    }

    It 'reports no entries as missing' {
        (Get-SsmsStatus -UninstallEntries @()).Status | Should Be 'MISSING'
        (Get-SsmsStatus -UninstallEntries $null).Status | Should Be 'MISSING'
    }
}

Describe 'Get-VisualStudioStatus' {
    It 'reports only Visual Studio 2022 as too old, because it cannot load .NET 10 projects' {
        $result = Get-VisualStudioStatus -InstallationVersions @('17.14.36408.4')
        $result.Status | Should Be 'TOO OLD'
        $result.Found | Should Be '17.14.36408'
    }

    It 'accepts Visual Studio 2026, also next to 2022' {
        $result = Get-VisualStudioStatus -InstallationVersions @('17.14.36408.4', '18.13.2')
        $result.Status | Should Be 'OK'
        $result.Found | Should Be '18.13.2'
    }

    It 'reports no installation as missing' {
        (Get-VisualStudioStatus -InstallationVersions @()).Status | Should Be 'MISSING'
        (Get-VisualStudioStatus -InstallationVersions $null).Status | Should Be 'MISSING'
    }
}

Describe 'Get-WindowsSupport' {
    It 'accepts Windows 11 without a notice' {
        $result = Get-WindowsSupport -Major 10 -Build 26100 -EditionId 'Core'
        $result.Supported | Should Be $true
        $result.Notice | Should BeNullOrEmpty
    }

    It 'adds a notice on Windows 10 Home' {
        $result = Get-WindowsSupport -Major 10 -Build 19045 -EditionId 'Core'
        $result.Supported | Should Be $true
        $result.Notice | Should Match 'LTSC and Enterprise'
    }

    It 'adds no notice on Windows 10 Enterprise or LTSC' {
        (Get-WindowsSupport -Major 10 -Build 19045 -EditionId 'Enterprise').Notice | Should BeNullOrEmpty
        (Get-WindowsSupport -Major 10 -Build 17763 -EditionId 'EnterpriseS').Notice | Should BeNullOrEmpty
    }

    It 'does not support earlier Windows versions' {
        (Get-WindowsSupport -Major 6 -Build 9600 -EditionId 'Core').Supported | Should Be $false
    }
}

Describe 'Get-ExitCode' {
    It 'is 0 when every required tool is OK' {
        Get-ExitCode -Statuses @('OK', 'OK', 'OK', 'OK') | Should Be 0
    }

    It 'is 1 when a required tool needs attention' {
        Get-ExitCode -Statuses @('OK', 'TOO OLD', 'OK') | Should Be 1
        Get-ExitCode -Statuses @('MISSING', 'OK', 'OK') | Should Be 1
        Get-ExitCode -Statuses @('OK', 'UNSUPPORTED', 'OK') | Should Be 1
    }

    It 'is 2 when a check failed' {
        Get-ExitCode -Statuses @('ERROR', 'MISSING', 'OK') | Should Be 2
    }
}

Describe 'Version pins' {
    $repoRoot = Join-Path $PSScriptRoot '..\..'

    It 'global.json asks for the minimum .NET SDK and stays on 10.0.x' {
        $globalJson = Get-Content -Raw (Join-Path $repoRoot 'global.json') | ConvertFrom-Json
        $globalJson.sdk.version | Should Be $DotNetSdkMinimum
        $globalJson.sdk.rollForward | Should Be 'latestFeature'
    }

    It 'package.json engines matches the Node.js minimums' {
        $packageJson = Get-Content -Raw (Join-Path $repoRoot 'frontend\package.json') | ConvertFrom-Json
        $packageJson.engines.node | Should Be (Get-NodeEnginesRange)
    }
}

Describe 'Script file' {
    It 'contains only ASCII characters' {
        $bytes = [System.IO.File]::ReadAllBytes((Resolve-Path $scriptPath))
        @($bytes | Where-Object { $_ -gt 127 }).Count | Should Be 0
    }
}
