<#
.SYNOPSIS
	Compiles the per-user Windows x64 installer of a published App with Inno Setup 6 and records the
	installer's path.

.DESCRIPTION
	Checks that Version is a MAJOR.MINOR.PATCH release version and that PublishDirectory holds
	DungeonMaster.App.exe, finds ISCC.exe, and compiles .github/installer/DungeonMaster.iss once,
	passing the version, the publish folder and the output folder. The installer it writes is
	<OutputDirectory>/DungeonMaster-<version>-win-x64-Setup.exe, which must not exist yet. Then it
	appends one line to EnvironmentFile: RELEASE_SETUP=<installer path>, the path written in full.
	The release workflow passes $env:GITHUB_ENV as EnvironmentFile, so its later steps read it.

	ISCC.exe is the IsccPath file when IsccPath is given, and nothing else is tried. Otherwise it is
	the first that exists of: ISCC.exe on PATH; ${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe;
	$env:ProgramFiles\Inno Setup 6\ISCC.exe; $env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe (a
	per-user install). A candidate whose environment variable is unset or empty is skipped. The
	path used is printed as "ISCC <path>".

	The repository root is the directory two levels above this script, never the current
	directory. PublishDirectory, OutputDirectory, EnvironmentFile and IsccPath, when relative,
	resolve against the current directory. OutputDirectory is created if missing, after every
	check and before ISCC runs. EnvironmentFile is written by the last step only, so on any failure
	it is untouched; on a failure before ISCC runs, no ISCC process starts and no installer is
	written.

	On failure the script writes a line beginning "Build-Installer: " to stderr, naming the
	operation and its input, and exits 1. It runs no git command.

.PARAMETER PublishDirectory
	The publish folder to package; it must hold DungeonMaster.App.exe. The release workflow passes
	the RELEASE_PUBLISH value Build-Release.ps1 records.

.PARAMETER Version
	The release version, MAJOR.MINOR.PATCH. The release workflow passes the RELEASE_VERSION value
	Build-Release.ps1 records.

.PARAMETER OutputDirectory
	The directory that receives the installer. The installer must not exist yet.

.PARAMETER EnvironmentFile
	The file the RELEASE_SETUP=<installer path> line is appended to, as UTF-8 without a byte order
	mark.

.PARAMETER IsccPath
	When given, the only ISCC.exe the script uses. When omitted, ISCC.exe is searched for as the
	description says.

.EXAMPLE
	pwsh -NoProfile -File .github/scripts/Build-Installer.ps1 -PublishDirectory $env:RELEASE_PUBLISH -Version $env:RELEASE_VERSION -OutputDirectory release -EnvironmentFile $env:GITHUB_ENV
#>

[CmdletBinding()]
param(
	[Parameter(Mandatory)] [string] $PublishDirectory,
	[Parameter(Mandatory)] [string] $Version,
	[Parameter(Mandatory)] [string] $OutputDirectory,
	[Parameter(Mandatory)] [string] $EnvironmentFile,
	[string] $IsccPath
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
Set-StrictMode -Version Latest

# An expected failure: one stderr line naming the operation and its input, then exit 1.
function Exit-WithFailure([string] $Message) {
	[Console]::Error.WriteLine("Build-Installer: $Message")
	exit 1
}

# Anything not handled below is a defect. It still fails with the prefix and exit code callers read.
trap {
	Exit-WithFailure "unexpected failure building the installer of '$PublishDirectory' version '$Version' into '$OutputDirectory': $_"
}

# A full path with no trailing separator, a relative one resolved against the current directory.
function Resolve-FullPath([string] $Path) {
	$providerPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path)

	return [System.IO.Path]::TrimEndingDirectorySeparator([System.IO.Path]::GetFullPath($providerPath))
}

# Step 1. The pattern Build-Release.ps1 applies to the release version. \z rather than $: in .NET
# a $ also matches before a final newline.
if ($Version -cnotmatch '^[0-9]{1,9}\.[0-9]{1,9}\.[0-9]{1,10}\z') {
	Exit-WithFailure "version '$Version' is not a MAJOR.MINOR.PATCH release version"
}

$root = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, '..', '..'))
$issPath = [System.IO.Path]::Combine($root, '.github', 'installer', 'DungeonMaster.iss')
$publishPath = Resolve-FullPath $PublishDirectory
$outputPath = Resolve-FullPath $OutputDirectory
$environmentPath = Resolve-FullPath $EnvironmentFile

# Step 2.
$exePath = [System.IO.Path]::Combine($publishPath, 'DungeonMaster.App.exe')

if (-not (Test-Path -LiteralPath $exePath -PathType Leaf)) {
	Exit-WithFailure "publish directory '$PublishDirectory' ('$publishPath') is not a directory holding DungeonMaster.App.exe"
}

# Step 3.
$installerPath = [System.IO.Path]::Combine($outputPath, "DungeonMaster-$Version-win-x64-Setup.exe")

if (Test-Path -LiteralPath $installerPath) {
	Exit-WithFailure "release installer '$installerPath' already exists"
}

# Step 4. An explicit IsccPath is the only candidate; otherwise PATH, then the three install folders.
if ($PSBoundParameters.ContainsKey('IsccPath')) {
	if ([string]::IsNullOrEmpty($IsccPath) -or -not (Test-Path -LiteralPath (Resolve-FullPath $IsccPath) -PathType Leaf)) {
		Exit-WithFailure "ISCC.exe '$IsccPath' given as -IsccPath does not exist"
	}

	$iscc = Resolve-FullPath $IsccPath
}
else {
	$onPath = @(Get-Command -Name 'ISCC.exe' -CommandType Application -ErrorAction SilentlyContinue)

	if ($onPath.Count -gt 0) {
		$iscc = $onPath[0].Source
	}
	else {
		$candidates = [System.Collections.Generic.List[string]]::new()

		foreach ($installRoot in @(${env:ProgramFiles(x86)}, $env:ProgramFiles)) {
			if (-not [string]::IsNullOrEmpty($installRoot)) {
				$candidates.Add([System.IO.Path]::Combine($installRoot, 'Inno Setup 6', 'ISCC.exe'))
			}
		}

		if (-not [string]::IsNullOrEmpty($env:LOCALAPPDATA)) {
			$candidates.Add([System.IO.Path]::Combine($env:LOCALAPPDATA, 'Programs', 'Inno Setup 6', 'ISCC.exe'))
		}

		$found = @($candidates | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf })

		if ($found.Count -eq 0) {
			Exit-WithFailure "ISCC.exe not found on PATH or at $($candidates -join ', ')"
		}

		$iscc = $found[0]
	}
}

[Console]::Out.WriteLine("ISCC $iscc")

try {
	[System.IO.Directory]::CreateDirectory($outputPath) | Out-Null
}
catch {
	Exit-WithFailure "creating output directory '$outputPath' failed: $($_.Exception.GetBaseException().Message)"
}

# Step 5. ISCC's exit code is 0 on success, 1 for invalid parameters or a fatal error and 2 when
# the compile fails; its output passes through.
$isccArguments = @(
	"/DAppVersion=$Version"
	"/DPublishDir=$publishPath"
	"/O$outputPath"
	$issPath
)

& $iscc @isccArguments
$isccExitCode = $LASTEXITCODE

if ($isccExitCode -ne 0) {
	Exit-WithFailure "ISCC exited $isccExitCode compiling '$issPath' for version '$Version' from '$publishPath'"
}

# Step 6.
if (-not (Test-Path -LiteralPath $installerPath -PathType Leaf)) {
	Exit-WithFailure "ISCC exited 0 but release installer '$installerPath' does not exist"
}

[Console]::Out.WriteLine("Release installer $installerPath")

# Step 7. The only write to EnvironmentFile.
try {
	[System.IO.File]::AppendAllLines(
		$environmentPath,
		[string[]] @("RELEASE_SETUP=$installerPath"),
		[System.Text.UTF8Encoding]::new($false))
}
catch {
	Exit-WithFailure "appending RELEASE_SETUP to environment file '$EnvironmentFile' failed: $($_.Exception.GetBaseException().Message)"
}

exit 0
