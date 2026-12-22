<#
.SYNOPSIS
	Prints the version of the next release of the App.

.DESCRIPTION
	MAJOR and MINOR are the first two components of the one ApplicationDisplayVersion element in
	the project file; a third component there is ignored. PATCH is one more than the highest PATCH
	among the repository's release tags of that MAJOR.MINOR, or 0 when there is none, so the first
	release of a MAJOR.MINOR is PATCH 0. A release tag is a tag whose whole name is
	vMAJOR.MINOR.PATCH, each component one to nine digits; every other tag (v0.1.0-rc1, V0.1.5,
	v0.1, v0.1.2.3) is ignored. Components compare as integers, so v0.1.10 is above v0.1.9.

	On success the script prints one line, the version without a leading v, and exits 0. On
	failure it prints nothing on stdout, writes a line beginning "Get-ReleaseVersion: " to stderr
	naming the operation and its input, and exits 1.

	The only git command it runs is "git -C <RepositoryPath> tag --list". It writes no file and
	changes no git state.

.PARAMETER ProjectPath
	The project file that holds ApplicationDisplayVersion.

.PARAMETER RepositoryPath
	A directory of the git repository whose tags are read.

.EXAMPLE
	pwsh -NoProfile -File .github/scripts/Get-ReleaseVersion.ps1 -ProjectPath src/DungeonMaster.App/DungeonMaster.App.csproj -RepositoryPath .
#>

[CmdletBinding()]
param(
	[Parameter(Mandatory)] [string] $ProjectPath,
	[Parameter(Mandatory)] [string] $RepositoryPath
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
Set-StrictMode -Version Latest

# An expected failure: one stderr line naming the operation and its input, then exit 1.
function Exit-WithFailure([string] $Message) {
	[Console]::Error.WriteLine("Get-ReleaseVersion: $Message")
	exit 1
}

# Anything not handled below is a defect. It still fails with the prefix and exit code callers read.
trap {
	Exit-WithFailure "unexpected failure computing the release version from project file '$ProjectPath' and the tags of '$RepositoryPath': $_"
}

$projectFullPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($ProjectPath)

if (-not (Test-Path -LiteralPath $projectFullPath -PathType Leaf)) {
	Exit-WithFailure "cannot read project file '$ProjectPath': no such file"
}

$project = [System.Xml.XmlDocument]::new()
$project.XmlResolver = $null

try {
	$project.Load($projectFullPath)
}
catch {
	Exit-WithFailure "cannot load project file '$ProjectPath' as XML: $($_.Exception.GetBaseException().Message)"
}

# Any namespace and any Condition: a second, conditional element would make the version ambiguous.
$elements = @($project.SelectNodes("//*[local-name()='ApplicationDisplayVersion']"))

if ($elements.Count -ne 1) {
	Exit-WithFailure "project file '$ProjectPath' holds $($elements.Count) ApplicationDisplayVersion elements; exactly 1 is required"
}

$displayVersion = $elements[0].InnerText.Trim()

if ($displayVersion -cnotmatch '^([0-9]{1,9})\.([0-9]{1,9})(\.[0-9]{1,9})?$') {
	Exit-WithFailure "ApplicationDisplayVersion '$displayVersion' in project file '$ProjectPath' is not MAJOR.MINOR or MAJOR.MINOR.PATCH"
}

$major = [int]$Matches[1]
$minor = [int]$Matches[2]

# git's own stderr, if any, passes through ahead of the failure line.
try {
	$tags = @(& git -C $RepositoryPath tag --list)
}
catch {
	Exit-WithFailure "cannot run 'git -C $RepositoryPath tag --list' to read the release tags of '$RepositoryPath': $($_.Exception.Message)"
}

$gitExitCode = $LASTEXITCODE

if ($gitExitCode -ne 0) {
	Exit-WithFailure "'git -C $RepositoryPath tag --list' exited $gitExitCode reading the release tags of '$RepositoryPath'"
}

$highestPatch = -1

foreach ($tag in $tags) {
	if ($tag -cnotmatch '^v([0-9]{1,9})\.([0-9]{1,9})\.([0-9]{1,9})$') {
		continue
	}

	if ([int]$Matches[1] -eq $major -and [int]$Matches[2] -eq $minor) {
		$highestPatch = [Math]::Max($highestPatch, [int]$Matches[3])
	}
}

[Console]::Out.WriteLine("$major.$minor.$($highestPatch + 1)")
exit 0
