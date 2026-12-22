<#
.SYNOPSIS
	Checks Get-ReleaseVersion.ps1 against fixture git repositories, one per case.

.DESCRIPTION
	Runs the script at ScriptPath as "pwsh -NoProfile -File <ScriptPath> -ProjectPath <csproj>
	-RepositoryPath <directory>" once per case, each case in its own fixture directory. A fixture
	is a git repository whose one commit holds an App.csproj with the case's
	ApplicationDisplayVersion, with the case's tags created on that commit; the error cases vary
	the project file, and one runs outside any git repository.

	The fixtures live in a new subdirectory of WorkingDirectory, which the script removes before it
	exits. It writes nothing outside that subdirectory. Every git command that needs an identity
	passes one with -c, so the script needs no git configuration: a GitHub runner has no identity.

	A success case passes when the script exits 0 and its stdout, CR removed, is exactly the
	expected version line. An error case passes when the script exits 1, prints no non-empty stdout
	line and prints a stderr line beginning "Get-ReleaseVersion: ".

	The output is one line per case, "PASS <id> <description>" or "FAIL <id> <description>:
	expected <expected>, got <what happened>", then the line "TOTAL PASS=<p> FAIL=<f>". The script
	exits 0 when all 18 cases pass and 1 otherwise.

.PARAMETER ScriptPath
	The Get-ReleaseVersion.ps1 under test. Defaults to the one beside this script.

.PARAMETER WorkingDirectory
	An existing directory that receives the fixture subdirectory, for example $env:RUNNER_TEMP.

.EXAMPLE
	pwsh -NoProfile -File .github/scripts/Test-ReleaseVersion.ps1 -WorkingDirectory $env:RUNNER_TEMP
#>

[CmdletBinding()]
param(
	[string] $ScriptPath = (Join-Path $PSScriptRoot 'Get-ReleaseVersion.ps1'),
	[Parameter(Mandatory)] [string] $WorkingDirectory
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
Set-StrictMode -Version Latest

$expectedCaseCount = 18
$timeoutMilliseconds = 120000
$identity = @('-c', 'user.name=Test-ReleaseVersion', '-c', 'user.email=test-release-version@example.invalid')

# A failure of the test itself, before or after the cases: one stderr line, then exit 1.
function Exit-WithFailure([string] $Message) {
	[Console]::Error.WriteLine("Test-ReleaseVersion: $Message")
	exit 1
}

function Get-ProjectText([string] $Version) {
	return "<Project>`n`t<PropertyGroup>`n`t`t<ApplicationDisplayVersion>$Version</ApplicationDisplayVersion>`n`t</PropertyGroup>`n</Project>`n"
}

# Expected is the version line of a success case, or $null for an error case. ProjectText $null
# writes no App.csproj. Repository $false leaves the fixture directory outside any git repository.
$cases = @(
	@{ Id = 'V01'; Description = 'no tags: first release is patch 0'; Expected = '0.1.0'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @(); AnnotatedTags = @() }
	@{ Id = 'V02'; Description = 'one release tag: next patch'; Expected = '0.1.1'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.1.0'); AnnotatedTags = @() }
	@{ Id = 'V03'; Description = 'consecutive tags: one above the highest'; Expected = '0.1.3'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.1.0', 'v0.1.1', 'v0.1.2'); AnnotatedTags = @() }
	@{ Id = 'V04'; Description = 'patch compared numerically, not lexically'; Expected = '0.1.11'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.1.9', 'v0.1.10'); AnnotatedTags = @() }
	@{ Id = 'V05'; Description = 'highest patch, not the tag count'; Expected = '0.1.4'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.1.0', 'v0.1.3'); AnnotatedTags = @() }
	@{ Id = 'V06'; Description = 'tags of other MAJOR.MINOR only'; Expected = '0.1.0'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.10.5', 'v1.1.7', 'v0.2.3', 'v1.0.0'); AnnotatedTags = @() }
	@{ Id = 'V07'; Description = 'other MAJOR.MINOR beside a matching tag'; Expected = '0.1.5'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.1.4', 'v0.10.5', 'v0.2.9'); AnnotatedTags = @() }
	@{ Id = 'V08'; Description = 'non-release tags only'; Expected = '0.1.0'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.1.99-rc1', 'foo', 'V0.1.50', 'v0.1', 'v0.1.2.3', 'release-0.1.7'); AnnotatedTags = @() }
	@{ Id = 'V09'; Description = 'non-release tags beside a release tag'; Expected = '0.1.2'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @('v0.1.1', 'v0.1.99-rc1', 'v0.1.2.3'); AnnotatedTags = @() }
	@{ Id = 'V10'; Description = 'annotated tag counts'; Expected = '0.1.7'; ProjectText = (Get-ProjectText '0.1.0'); Repository = $true; Tags = @(); AnnotatedTags = @('v0.1.6') }
	@{ Id = 'V11'; Description = 'two-part csproj version; previous minor ignored'; Expected = '0.2.0'; ProjectText = (Get-ProjectText '0.2'); Repository = $true; Tags = @('v0.1.5'); AnnotatedTags = @() }
	@{ Id = 'V12'; Description = 'csproj patch component ignored'; Expected = '1.4.1'; ProjectText = (Get-ProjectText '1.4.7'); Repository = $true; Tags = @('v1.4.0'); AnnotatedTags = @() }
	@{ Id = 'E01'; Description = 'missing project file (G1)'; Expected = $null; ProjectText = $null; Repository = $true; Tags = @(); AnnotatedTags = @() }
	@{ Id = 'E02'; Description = 'no ApplicationDisplayVersion (G3)'; Expected = $null; ProjectText = '<Project><PropertyGroup></PropertyGroup></Project>'; Repository = $true; Tags = @(); AnnotatedTags = @() }
	@{ Id = 'E03'; Description = 'two ApplicationDisplayVersion elements (G3)'; Expected = $null; ProjectText = '<Project><PropertyGroup><ApplicationDisplayVersion>0.1.0</ApplicationDisplayVersion><ApplicationDisplayVersion Condition="''$(Configuration)'' == ''Release''">0.2.0</ApplicationDisplayVersion></PropertyGroup></Project>'; Repository = $true; Tags = @(); AnnotatedTags = @() }
	@{ Id = 'E04'; Description = 'malformed ApplicationDisplayVersion (G4)'; Expected = $null; ProjectText = (Get-ProjectText '1.0-beta'); Repository = $true; Tags = @(); AnnotatedTags = @() }
	@{ Id = 'E05'; Description = 'not a git repository (G5)'; Expected = $null; ProjectText = (Get-ProjectText '0.1.0'); Repository = $false; Tags = @(); AnnotatedTags = @() }
	@{ Id = 'E06'; Description = 'project file not well-formed XML (G2)'; Expected = $null; ProjectText = '<Project><PropertyGroup>'; Repository = $true; Tags = @(); AnnotatedTags = @() }
)

# Runs a program with each argument passed as is, stdin closed and a timeout, and returns its exit
# code and its stdout and stderr text. Environment adds variables for this one process only.
function Invoke-Program([string] $FilePath, [string[]] $ArgumentList, [string] $Directory, [hashtable] $Environment) {
	$startInfo = [System.Diagnostics.ProcessStartInfo]::new($FilePath)

	foreach ($argument in $ArgumentList) {
		$startInfo.ArgumentList.Add($argument)
	}

	foreach ($name in $Environment.Keys) {
		$startInfo.Environment[$name] = $Environment[$name]
	}

	$startInfo.WorkingDirectory = $Directory
	$startInfo.UseShellExecute = $false
	$startInfo.RedirectStandardInput = $true
	$startInfo.RedirectStandardOutput = $true
	$startInfo.RedirectStandardError = $true
	$startInfo.StandardOutputEncoding = [System.Text.UTF8Encoding]::new($false)
	$startInfo.StandardErrorEncoding = [System.Text.UTF8Encoding]::new($false)

	$process = [System.Diagnostics.Process]::Start($startInfo)

	try {
		$process.StandardInput.Close()
		$stdoutTask = $process.StandardOutput.ReadToEndAsync()
		$stderrTask = $process.StandardError.ReadToEndAsync()
		$timedOut = -not $process.WaitForExit($timeoutMilliseconds)

		if ($timedOut) {
			$process.Kill($true)
		}

		$process.WaitForExit()

		return [pscustomobject]@{
			TimedOut = $timedOut
			ExitCode = $process.ExitCode
			StdOut = $stdoutTask.GetAwaiter().GetResult()
			StdErr = $stderrTask.GetAwaiter().GetResult()
		}
	}
	finally {
		$process.Dispose()
	}
}

function Invoke-FixtureGit([string] $Directory, [string[]] $ArgumentList) {
	$result = Invoke-Program $gitPath (@('-C', $Directory) + $ArgumentList) $Directory @{}

	if ($result.TimedOut -or $result.ExitCode -ne 0) {
		throw "'git $($ArgumentList -join ' ')' in '$Directory' exited $($result.ExitCode), stderr $(Format-Text $result.StdErr)"
	}
}

function New-Fixture([hashtable] $Case, [string] $Directory) {
	[void][System.IO.Directory]::CreateDirectory($Directory)

	if ($Case.Repository) {
		Invoke-FixtureGit $Directory @('init', '-q', '-b', 'main')
	}

	if ($null -eq $Case.ProjectText) {
		return
	}

	[System.IO.File]::WriteAllText((Join-Path $Directory 'App.csproj'), $Case.ProjectText, [System.Text.UTF8Encoding]::new($false))

	if (-not $Case.Repository) {
		return
	}

	Invoke-FixtureGit $Directory @('add', 'App.csproj')
	Invoke-FixtureGit $Directory ($identity + @('commit', '-q', '-m', "Fixture $($Case.Id)"))

	# A lightweight tag records no tagger; an annotated tag does, so it gets the identity.
	foreach ($tag in $Case.Tags) {
		Invoke-FixtureGit $Directory @('tag', $tag)
	}

	foreach ($tag in $Case.AnnotatedTags) {
		Invoke-FixtureGit $Directory ($identity + @('tag', '-a', $tag, '-m', "Fixture $($Case.Id) $tag"))
	}
}

function Get-Lines([string] $Text) {
	return ($Text -replace "`r", '') -split "`n"
}

function Format-Text([string] $Text) {
	return "'" + (($Text -replace "`r", '') -replace "`n", '\n') + "'"
}

# Returns $null when the case passes, otherwise what happened.
function Test-Case([hashtable] $Case, [string] $Directory) {
	$projectPath = Join-Path $Directory 'App.csproj'
	$environment = @{}

	# Without a ceiling, git would find a repository above the fixture, if WorkingDirectory has one.
	if (-not $Case.Repository) {
		$environment['GIT_CEILING_DIRECTORIES'] = Split-Path -Parent $Directory
	}

	$result = Invoke-Program $pwshPath @('-NoProfile', '-File', $scriptFullPath, '-ProjectPath', $projectPath, '-RepositoryPath', $Directory) $Directory $environment

	if ($result.TimedOut) {
		return "no exit within $($timeoutMilliseconds / 1000) s, process killed"
	}

	$happened = "exit $($result.ExitCode), stdout $(Format-Text $result.StdOut), stderr $(Format-Text $result.StdErr)"
	$stdout = $result.StdOut -replace "`r", ''

	if ($null -ne $Case.Expected) {
		$isExpectedLine = $stdout -ceq "$($Case.Expected)`n" -or $stdout -ceq $Case.Expected

		if ($result.ExitCode -eq 0 -and $isExpectedLine) {
			return $null
		}

		return $happened
	}

	$stdoutLines = @((Get-Lines $result.StdOut) | Where-Object { $_ -ne '' })
	$failureLines = @((Get-Lines $result.StdErr) | Where-Object { $_.StartsWith('Get-ReleaseVersion: ', [System.StringComparison]::Ordinal) })

	if ($result.ExitCode -eq 1 -and $stdoutLines.Count -eq 0 -and $failureLines.Count -gt 0) {
		return $null
	}

	return $happened
}

$workingFullPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($WorkingDirectory)
$scriptFullPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($ScriptPath)

if (-not (Test-Path -LiteralPath $workingFullPath -PathType Container)) {
	Exit-WithFailure "working directory '$WorkingDirectory' is not an existing directory"
}

if (-not (Test-Path -LiteralPath $scriptFullPath -PathType Leaf)) {
	Exit-WithFailure "script under test '$ScriptPath' is not an existing file"
}

$pwshCommand = Get-Command -Name 'pwsh' -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
$gitCommand = Get-Command -Name 'git' -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1

if ($null -eq $pwshCommand -or $null -eq $gitCommand) {
	Exit-WithFailure "pwsh and git must both be on PATH to run the cases"
}

$pwshPath = $pwshCommand.Source
$gitPath = $gitCommand.Source
$fixtureRoot = Join-Path $workingFullPath "Test-ReleaseVersion-$PID"

if (Test-Path -LiteralPath $fixtureRoot) {
	Exit-WithFailure "fixture directory '$fixtureRoot' already exists; it must be new"
}

$passCount = 0
$failCount = 0
$failure = $null

try {
	[void][System.IO.Directory]::CreateDirectory($fixtureRoot)

	foreach ($case in $cases) {
		$label = "$($case.Id) $($case.Description)"
		$expected = if ($null -eq $case.Expected) { 'exit 1' } else { $case.Expected }
		$directory = Join-Path $fixtureRoot $case.Id

		try {
			New-Fixture $case $directory
			$happened = Test-Case $case $directory
		}
		catch {
			# One line per case: a message spanning lines is folded like the script's own output.
			$happened = 'the case did not run: ' + (("$_" -replace "`r", '') -replace "`n", '\n')
		}

		if ($null -eq $happened) {
			$passCount++
			[Console]::Out.WriteLine("PASS $label")
		}
		else {
			$failCount++
			[Console]::Out.WriteLine("FAIL ${label}: expected $expected, got $happened")
		}
	}
}
catch {
	$failure = "unexpected failure running the cases in '$fixtureRoot': $_"
}
finally {
	try {
		if (Test-Path -LiteralPath $fixtureRoot) {
			Remove-Item -LiteralPath $fixtureRoot -Recurse -Force
		}
	}
	catch {
		$failure = "cannot remove fixture directory '$fixtureRoot': $_"
	}
}

if ($null -ne $failure) {
	Exit-WithFailure $failure
}

[Console]::Out.WriteLine("TOTAL PASS=$passCount FAIL=$failCount")

if ($passCount -eq $expectedCaseCount -and $failCount -eq 0) {
	exit 0
}

exit 1
