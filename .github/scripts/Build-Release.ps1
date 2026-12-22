<#
.SYNOPSIS
	Builds the self-contained Windows x64 release zip of the App and records its version, the zip's
	path and the path of the publish folder it was zipped from.

.DESCRIPTION
	Computes the release version with the sibling Get-ReleaseVersion.ps1, publishes the App
	self-contained and unpackaged for win-x64 with that version, zips the publish folder's
	contents, at the archive root, to <OutputDirectory>/DungeonMaster-<version>-win-x64.zip, and
	appends three lines to EnvironmentFile, in this order: RELEASE_VERSION=<version>,
	RELEASE_ZIP=<zip path> and RELEASE_PUBLISH=<publish folder path>. The publish folder is
	<OutputDirectory>/publish, the folder the zip holds the contents of; its path is written in
	full, with no trailing separator, so a later step can package the same files again. The
	release workflow passes $env:GITHUB_ENV as EnvironmentFile, so its later steps read all three.

	The repository root is the directory two levels above this script, never the current
	directory. OutputDirectory and EnvironmentFile, when relative, resolve against the current
	directory. EnvironmentFile is written by the last step only, so on any failure it is untouched.

	On failure the script writes a line beginning "Build-Release: " to stderr, naming the
	operation and its input, and exits 1. It runs no git command itself.

.PARAMETER BuildNumber
	The ApplicationVersion of the build: an integer from 1 to 999999999 with no leading zero.

.PARAMETER OutputDirectory
	The directory that receives the publish folder and the zip. The zip must not exist yet.

.PARAMETER EnvironmentFile
	The file the three NAME=value lines are appended to, as UTF-8 without a byte order mark.

.EXAMPLE
	pwsh -NoProfile -File .github/scripts/Build-Release.ps1 -BuildNumber 7 -OutputDirectory release -EnvironmentFile $env:GITHUB_ENV
#>

[CmdletBinding()]
param(
	[Parameter(Mandatory)] [string] $BuildNumber,
	[Parameter(Mandatory)] [string] $OutputDirectory,
	[Parameter(Mandatory)] [string] $EnvironmentFile
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
Set-StrictMode -Version Latest

# An expected failure: one stderr line naming the operation and its input, then exit 1.
function Exit-WithFailure([string] $Message) {
	[Console]::Error.WriteLine("Build-Release: $Message")
	exit 1
}

# Anything not handled below is a defect. It still fails with the prefix and exit code callers read.
trap {
	Exit-WithFailure "unexpected failure building release build number '$BuildNumber' into '$OutputDirectory': $_"
}

# Step 1. \z rather than $: in .NET a $ also matches before a final newline.
if ($BuildNumber -cnotmatch '^[1-9][0-9]{0,8}\z') {
	Exit-WithFailure "build number '$BuildNumber' is not an integer from 1 to 999999999 without a leading zero"
}

$root = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, '..', '..'))
$projectPath = [System.IO.Path]::Combine($root, 'src', 'DungeonMaster.App', 'DungeonMaster.App.csproj')
$outputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
$environmentPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($EnvironmentFile)

# Step 2. Get-ReleaseVersion.ps1 runs as its own process, per its invocation contract; its stderr
# passes through and its one stdout line is the version.
$pwsh = Join-Path $PSHOME ($IsWindows ? 'pwsh.exe' : 'pwsh')
$getReleaseVersion = Join-Path $PSScriptRoot 'Get-ReleaseVersion.ps1'
$versionLines = @(& $pwsh -NoProfile -File $getReleaseVersion -ProjectPath $projectPath -RepositoryPath $root)
$versionExitCode = $LASTEXITCODE

if ($versionExitCode -ne 0) {
	Exit-WithFailure "Get-ReleaseVersion.ps1 exited $versionExitCode computing the release version from '$projectPath' and the tags of '$root'"
}

if ($versionLines.Count -ne 1 -or $versionLines[0] -cnotmatch '^[0-9]{1,9}\.[0-9]{1,9}\.[0-9]{1,10}\z') {
	Exit-WithFailure "Get-ReleaseVersion.ps1 printed '$($versionLines -join '|')' for '$projectPath', not one version line"
}

$version = $versionLines[0]
[Console]::Out.WriteLine("Release version $version")

# Step 3.
$zipPath = [System.IO.Path]::Combine($outputPath, "DungeonMaster-$version-win-x64.zip")

if (Test-Path -LiteralPath $zipPath) {
	Exit-WithFailure "release zip '$zipPath' already exists"
}

# Step 4. ApplicationVersion is the build number. The build is unpackaged (WindowsPackageType=None):
# 0.2.0 with build number 7 gives Identity Version 0.2.0.7 in the Package.appxmanifest generated
# under obj, but no package manifest reaches the publish folder, and the exe's FileVersion is
# 0.2.0.0. The build number does reach the published dll: its AssemblyMetadata attribute
# Microsoft.Maui.ApplicationModel.AppInfo.Version is 0.2.0.7.
$publishPath = [System.IO.Path]::Combine($outputPath, 'publish')

$publishArguments = @(
	'publish'
	$projectPath
	'-f'
	'net10.0-windows10.0.19041.0'
	'-c'
	'Release'
	'-p:WindowsPackageType=None'
	'-p:SelfContained=true'
	'-p:WindowsAppSDKSelfContained=true'
	'-p:RestoreLockedMode=true'
	"-p:ApplicationDisplayVersion=$version"
	"-p:ApplicationVersion=$BuildNumber"
	'-o'
	$publishPath
)

[Console]::Out.WriteLine("dotnet $($publishArguments -join ' ')")
& dotnet @publishArguments
$publishExitCode = $LASTEXITCODE

if ($publishExitCode -ne 0) {
	Exit-WithFailure "dotnet publish of '$projectPath' to '$publishPath' exited $publishExitCode"
}

# Step 5. The publish folder's contents sit at the root of the archive.
Add-Type -AssemblyName System.IO.Compression.ZipFile

try {
	[System.IO.Compression.ZipFile]::CreateFromDirectory(
		$publishPath,
		$zipPath,
		[System.IO.Compression.CompressionLevel]::Optimal,
		$false)
}
catch {
	Exit-WithFailure "zipping '$publishPath' to release zip '$zipPath' failed: $($_.Exception.GetBaseException().Message)"
}

[Console]::Out.WriteLine("Release zip $zipPath")

# Step 6. The only write to EnvironmentFile.
$environmentLines = [string[]] @(
	"RELEASE_VERSION=$version"
	"RELEASE_ZIP=$zipPath"
	"RELEASE_PUBLISH=$publishPath"
)

try {
	[System.IO.File]::AppendAllLines(
		$environmentPath,
		$environmentLines,
		[System.Text.UTF8Encoding]::new($false))
}
catch {
	Exit-WithFailure "appending RELEASE_VERSION, RELEASE_ZIP and RELEASE_PUBLISH to environment file '$EnvironmentFile' failed: $($_.Exception.GetBaseException().Message)"
}

exit 0
