# C1: Release packaging (session 20261222-1923-release-packaging)

Frozen at Gate 2. Base `0c7590ca99614779af4d06d343c3efa807cd01b2` (`0c7590c`), worktree
`C:/dm-wt/20261222-1923-release-packaging`. Every repository path below is relative to the worktree
root. Discussion decisions D2-D8 (`discussion.md` in this session directory) are the requirements;
this contract fixes the interfaces between the tasks that implement them.

Owners: T1 `.github/scripts/Build-Release.ps1`, `src/DungeonMaster.App/DungeonMaster.App.csproj`;
T2 `.github/scripts/Build-Installer.ps1`, `.github/installer/DungeonMaster.iss`;
T3 `.github/workflows/release.yml`; T4 `docs/architecture-decisions.md`.

Sections 1, 4, 5 and 6 are operations or names one task produces and another consumes. Sections
2, 3, 7, 8, 9 and 10 are rules and scratch instruments: they are applied, never called, and no
instrument in them is committed.

## 1. Release asset names (rule; produced by T1 and T2, consumed by T3, recorded by T4)

`<version>` is the `RELEASE_VERSION` value (`MAJOR.MINOR.PATCH`, ADR-003).

| Asset | File name | Produced by |
|---|---|---|
| Portable zip | `DungeonMaster-<version>-win-x64.zip` (unchanged from ADR-003) | `Build-Release.ps1` (T1) |
| Installer | `DungeonMaster-<version>-win-x64-Setup.exe` | `Build-Installer.ps1` (T2), compiling `.github/installer/DungeonMaster.iss` |

Both land directly in the `-OutputDirectory` the workflow passes (`release`). These two names are
the only spellings of the assets' file names; no file, comment or note in this session spells either
file name any other way. (Prose such as section 7.1's notes, "run the Setup.exe" and "unzip the .zip",
refers to an asset and spells no file name.)

## 2. Payload census instrument (rule; applied by T1 and T3, figures quoted by T4)

Scratch instrument, extracted by the applying task into its own scratch as `payload-census.ps1`
and run as `pwsh -NoProfile -File <scratch>/payload-census.ps1 -Path <publish folder> -Zip <zip>`.
It is the orchestrator's `measure.ps1` plus the `SATELLITE`, `PACKPNG` and `-Zip` readings.

```powershell
param(
	[Parameter(Mandatory)] [string] $Path,
	[string] $Zip
)
$ErrorActionPreference = 'Stop'
$files = @(Get-ChildItem -LiteralPath $Path -Recurse -File -Force)
$dirs = @(Get-ChildItem -LiteralPath $Path -Recurse -Directory -Force)
$rootDirs = @(Get-ChildItem -LiteralPath $Path -Directory -Force)
$rootFiles = @(Get-ChildItem -LiteralPath $Path -File -Force)
$rootPath = (Get-Item -LiteralPath $Path).FullName.TrimEnd('\')
$bytes = ($files | Measure-Object -Property Length -Sum).Sum
$nonLocale = @('2_Minute_Tabletop', 'Microsoft.UI.Xaml', 'NpuDetect', 'packs')
$locale = @($rootDirs | Where-Object { $nonLocale -notcontains $_.Name })
"FILES=$($files.Count) BYTES=$bytes DIRS=$($dirs.Count) ROOTFILES=$($rootFiles.Count) ROOTDIRS=$($rootDirs.Count) LOCALEDIRS=$($locale.Count)"
"PDB=$(@($files | Where-Object Extension -eq '.pdb').Count) GITKEEP=$(@($files | Where-Object Name -eq '.gitkeep').Count) MUI=$(@($files | Where-Object Extension -eq '.mui').Count) SATELLITE=$(@($files | Where-Object { $_.Name -like '*.resources.dll' -and $_.DirectoryName -ne $rootPath }).Count) PACKPNG=$(@($files | Where-Object { $_.Extension -eq '.png' -and $_.FullName -like '*2_Minute_Tabletop*' }).Count)"
"ROOTEXE=$((@($rootFiles | Where-Object Extension -eq '.exe' | ForEach-Object Name) | Sort-Object) -join ',')"
foreach ($n in 'onnxruntime.dll', 'DirectML.dll', 'NpuDetect') {
	"$n=$([bool](Test-Path -LiteralPath (Join-Path $Path $n)))"
}
"NONLOCALE_ROOTDIRS=$((@($rootDirs | Where-Object { $nonLocale -contains $_.Name } | ForEach-Object Name) | Sort-Object) -join ',')"
"LOCALE_SAMPLE=$((@($locale | Select-Object -First 5 | ForEach-Object Name)) -join ',')"
if ($Zip) {
	Add-Type -AssemblyName System.IO.Compression.FileSystem
	$archive = [System.IO.Compression.ZipFile]::OpenRead($Zip)
	try {
		$entries = @($archive.Entries | Where-Object { -not $_.FullName.EndsWith('/') })
		"ZIPBYTES=$((Get-Item -LiteralPath $Zip).Length) ZIPENTRIES=$($entries.Count) ZIPPDB=$(@($entries | Where-Object { $_.FullName.EndsWith('.pdb') }).Count) ZIPEXEATROOT=$([bool](@($entries | Where-Object FullName -ceq 'DungeonMaster.App.exe').Count -eq 1))"
	}
	finally {
		$archive.Dispose()
	}
}
```

Predicate checks made by the architect: `SATELLITE` counts `*.resources.dll` below the root only;
the two root files `Microsoft.Windows.ApplicationModel.Resources.dll` and
`Microsoft.Windows.Workloads.Resources.dll` are its near-miss and are not counted (base 34, where
`find <publish> -mindepth 2 -name '*.resources.dll' | wc -l` also prints 34 and a root-inclusive
case-insensitive count prints 36).

Figures, measured by the architect on 2026-12-22 from the worktree at `0c7590c`:

| Reading | Base (`Build-Release.ps1 -BuildNumber 9`, orchestrator's publish) | Slim (all of section 3, architect's publish) |
|---|---|---|
| line 1 | `FILES=683 BYTES=309095515 DIRS=131 ROOTFILES=438 ROOTDIRS=123 LOCALEDIRS=119` | `FILES=466 BYTES=264186570 DIRS=11 ROOTFILES=431 ROOTDIRS=4 LOCALEDIRS=1` |
| line 2 | `PDB=5 GITKEEP=5 MUI=172 SATELLITE=34 PACKPNG=29` | `PDB=0 GITKEEP=0 MUI=2 SATELLITE=0 PACKPNG=29` |
| ROOTEXE | `createdump.exe,DungeonMaster.App.exe,RestartAgent.exe` | the same |
| ML items | `onnxruntime.dll=True`, `DirectML.dll=True`, `NpuDetect=True` | all three `False` |
| NONLOCALE_ROOTDIRS | `2_Minute_Tabletop,Microsoft.UI.Xaml,NpuDetect,packs` | `2_Minute_Tabletop,Microsoft.UI.Xaml,packs` |
| LOCALE_SAMPLE | `af-ZA,am-ET,ar,ar-SA,as-IN` | `en-us` |
| zip | `ZIPBYTES=120658944 ZIPENTRIES=683 ZIPPDB=5 ZIPEXEATROOT=True` | `ZIPBYTES=101531255 ZIPENTRIES=466 ZIPPDB=0 ZIPEXEATROOT=True` |

The slim column was produced by `dotnet publish` with Build-Release.ps1's publish arguments plus
`-p:CustomAfterMicrosoftCommonTargets=<a scratch .targets file>` carrying exactly the three changes
of section 3, then zipped with `ZipFile.CreateFromDirectory(..., Optimal, $false)`. In MiB
(bytes / 1048576, rounded to the nearest whole MiB): publish 295 base and 252 slim; zip 115 base
and 97 slim. Two slim publishes, one with `-p:DebugType=none` and one with the section 3 `.pdb`
removal, gave the same 466 paths, the same BYTES, and differed only in the five `DungeonMaster.*.dll`
files' bytes; their zips differed by 874 bytes.

## 3. The slimmed publish (rule; implemented by T1 in `src/DungeonMaster.App/DungeonMaster.App.csproj`)

All three changes live in the App csproj; `Build-Release.ps1`'s `dotnet publish` argument list
(lines 93-108 at `0c7590c`) does not change, so a plain `dotnet publish` with the same arguments
produces the same payload.

1. The `MauiAsset Include="Resources\Assets\Packs\**"` item excludes every `.gitkeep` below that
   folder (`Exclude="Resources\Assets\Packs\**\.gitkeep"` or an equivalent `Remove`).
2. `SatelliteResourceLanguages` is `en`, so no .NET satellite assembly folder is copied.
3. One target, conditioned on the Windows target platform
   (`$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'windows'`), runs
   `AfterTargets="ComputeResolvedFilesToPublishList"` and removes from `ResolvedFileToPublish`:
   - every item with extension `.mui` whose `RelativePath` does not start with `en-us\`;
   - every item whose file name is `onnxruntime.dll`, `DirectML.dll` or `NPUDetect.dll`;
   - every item with extension `.pdb`.

It removes nothing else. In particular it keeps `onnxruntime_providers_shared.dll`,
`Microsoft.Windows.AI.MachineLearning.dll`, `.winmd` and `.Projection.dll` (outside D3's list; the
projection is listed in `DungeonMaster.App.deps.json` and must stay), and the build output under
`bin/` is untouched: a debug run still has every file and every `.pdb`.

Why `en-us` is kept: the 172 `.mui` files are the Windows App SDK's WinUI string tables
(`Microsoft.ui.xaml.dll.mui`, `Microsoft.UI.Xaml.Phone.dll.mui`, two per locale folder), added by
`microsoft.windowsappsdk.base/1.8.251216001/buildTransitive/Microsoft.WindowsAppSDK.SelfContained.targets:114,147`
and `microsoft.windowsappsdk.winui/1.8.251222000/buildTransitive/Microsoft.WinUI.References.targets:22`,
not by satellite assemblies, so `SatelliteResourceLanguages` does not reach them. The app's own text
is English; keeping the English table gives WinUI a string table to fall back to on every Windows
display language (judgment: the fallback on a non-English Windows was not measured; the slim build
was launched on this machine, whose UI culture is `en-US`).

ML evidence (D3): see section 8; on 2026-12-22 the build with the three ML items launched, and the
build without them launched, and in neither did the process load `onnxruntime.dll`,
`DirectML.dll`, `NPUDetect.dll` or `Microsoft.Windows.AI.MachineLearning.dll`.

Restore inputs: none of the three changes is a restore input. Over the architect's five publishes
the nine tracked `packages.lock.json` files kept their sha256 (compared before and after);
`src/DungeonMaster.App/packages.lock.json` is
`d8cb03544c583aae8f383c6fc4ac7bd09348c2b6e28967394bc85999492c2db9` (CRLF worktree file at `0c7590c`).

## 4. `.github/scripts/Build-Release.ps1` (implemented by T1; called by T3's R6 and D6)

Parameters unchanged: `BuildNumber`, `OutputDirectory`, `EnvironmentFile`, each
`[Parameter(Mandatory)] [string]`, in that order. Steps 1-5 and every failure unchanged.

Step 6 appends exactly three lines to `EnvironmentFile`, in this order, UTF-8 without a byte order
mark, still the script's only write to that file:

```
RELEASE_VERSION=<version>
RELEASE_ZIP=<full path of <OutputDirectory>\DungeonMaster-<version>-win-x64.zip>
RELEASE_PUBLISH=<full path of <OutputDirectory>\publish, no trailing separator>
```

`RELEASE_PUBLISH` is new. Its failure message, if the append fails, names all three variables.
The comment-based help's synopsis and description say what the third line is.

## 5. `.github/scripts/Build-Installer.ps1` (implemented by T2; called by T3's R7 and D7)

House style of `Build-Release.ps1`: comment-based help (SYNOPSIS, DESCRIPTION, one PARAMETER per
parameter, EXAMPLE), `$ErrorActionPreference = 'Stop'`, `Set-StrictMode -Version Latest`, an
`Exit-WithFailure` function writing one stderr line beginning `Build-Installer: ` and exiting 1, a
`trap` turning anything unhandled into such a line, the repository root taken as two levels above
`$PSScriptRoot`, relative paths resolved against the current directory, and no git command.

### 5.1 Parameters, in this order

| Name | Declaration | Meaning |
|---|---|---|
| `PublishDirectory` | `[Parameter(Mandatory)] [string]` | The publish folder to package (the workflow passes `$env:RELEASE_PUBLISH`). |
| `Version` | `[Parameter(Mandatory)] [string]` | The release version (the workflow passes `$env:RELEASE_VERSION`). |
| `OutputDirectory` | `[Parameter(Mandatory)] [string]` | Receives the installer. |
| `EnvironmentFile` | `[Parameter(Mandatory)] [string]` | Receives the `RELEASE_SETUP` line. |
| `IsccPath` | `[string]`, no default | When given, the only ISCC.exe the script will use. |

### 5.2 Steps, in this order; each failure is one `Build-Installer: ` line and exit 1

1. `Version` must match `^[0-9]{1,9}\.[0-9]{1,9}\.[0-9]{1,10}\z` (case-sensitive, the pattern
   Build-Release.ps1 applies to Get-ReleaseVersion's output). Failure I1 names the value.
2. `PublishDirectory` must be a directory holding `DungeonMaster.App.exe`. Failure I2 names the
   directory.
3. The installer path is `<OutputDirectory>\DungeonMaster-<Version>-win-x64-Setup.exe`; it must not
   exist yet. Failure I3 names it.
4. ISCC discovery. With `IsccPath` given, that file must exist, and nothing else is tried
   (failure I4 names it). Without it, the first of these that exists is used:
   1. `ISCC.exe` as `Get-Command -CommandType Application` resolves it on `PATH`;
   2. `${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe`;
   3. `$env:ProgramFiles\Inno Setup 6\ISCC.exe`;
   4. `$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe` (a per-user Inno Setup install).
   A candidate whose environment variable is unset or empty is skipped. When none exists, failure
   I5 is the single line
   `Build-Installer: ISCC.exe not found on PATH or at <c2>, <c3>, <c4>` with `<c2>`-`<c4>` the
   full candidate paths as resolved, in that order, skipped ones left out.
   The script then prints `ISCC <full path>` to stdout.
5. It runs ISCC once:
   `& <iscc> "/DAppVersion=<Version>" "/DPublishDir=<full PublishDirectory path, no trailing separator>" "/O<full OutputDirectory path>" <repository root>\.github\installer\DungeonMaster.iss`.
   A non-zero exit is failure I6, naming the exit code and the `.iss` path.
6. The installer path of step 3 must now exist; otherwise failure I7 names it. It prints
   `Release installer <full path>`.
7. The only write to `EnvironmentFile`: it appends the one line
   `RELEASE_SETUP=<full installer path>`, UTF-8 without a byte order mark. Failure I8 names
   `RELEASE_SETUP` and the file.

`OutputDirectory` is created if missing (before step 5). On every failure I1-I8 the environment
file is untouched, and on I1-I5 no ISCC process starts and no installer file is written.

Evidence for ISCC's interface: jrsoftware.org `ishelp/topic_compilercmdline.htm` (exit code 0
success, 1 invalid parameters or fatal error, 2 compile failed; short options accept a `/` prefix;
`-o<path>` overrides OutputDir) and `ispphelp/topic_isppcc.htm` (`-d`/`--define` emulates
`#define public <name> <value>`). Measured by the orchestrator on 2026-12-22 with ISCC 6.7.1,
installed per user at Gate 2, on a model `.iss` holding section 6's 19 section lines and both guards,
over a stub publish folder:
- `"/DAppVersion=0.1.0" "/DPublishDir=<stub>" "/O<dir>"` exited 0 and wrote
  `<dir>\DungeonMaster-0.1.0-win-x64-Setup.exe`, whose `VersionInfo.FileVersion` reads `0.1.0`;
- the same without `/DAppVersion` exited 2 and printed the guard's `#error` text naming `AppVersion`;
- `/DAppVersion=0.1.70000` exited 2.

## 6. `.github/installer/DungeonMaster.iss` (implemented by T2; read by Build-Installer.ps1)

ASCII only, CRLF, no byte order mark. It opens with two preprocessor guards, each `#ifndef` /
`#error` / `#endif`, for `AppVersion` and `PublishDir`, so a compile without either define fails
with a message naming it. It may hold `;` comment lines. Its section lines, read by the
instrument below, are exactly the 19 listed. Meaning, per Inno Setup's documentation
(`ishelp/topic_consts.htm`, `ishelp/topic_setup_privilegesrequired.htm`): `PrivilegesRequired=lowest`
makes Setup never request administrative privileges and always run in non administrative install
mode, where `{autopf}` is `{userpf}` (`{localappdata}\Programs`), so the app installs to
`%LocalAppData%\Programs\Dungeon Master`, and `{autoprograms}` is `{userprograms}`, the user's
Start-menu Programs folder. The uninstall entry is the per-user one Inno writes for AppId
`{1A915DD8-55A4-4348-81A0-76E3413D6B74}` (expected under
`HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\{1A915DD8-55A4-4348-81A0-76E3413D6B74}_is1`;
judgment, unobserved). The file has no `[UninstallDelete]`, `[InstallDelete]`, `[Registry]`,
`[Tasks]` or `[Code]` section, and nothing it installs or deletes is under
`%LocalAppData%\DungeonMaster`, where the app keeps its database
(`src/DungeonMaster.App/DatabasePathSelection.cs`, default path), so uninstalling leaves the
database. The AppId GUID is frozen: changing it makes the next release a different application to
Windows, installed beside the old one.

Instrument, extracted by T2 into its scratch as `iss-lines.ps1`, run as
`pwsh -NoProfile -File <scratch>/iss-lines.ps1 -Path C:/dm-wt/20261222-1923-release-packaging/.github/installer/DungeonMaster.iss`:

```powershell
param([Parameter(Mandatory)] [string] $Path)
$ErrorActionPreference = 'Stop'
$section = ''
$out = [System.Collections.Generic.List[string]]::new()
foreach ($raw in [System.IO.File]::ReadAllLines($Path)) {
	$line = $raw.Trim()
	if ($line -eq '' -or $line.StartsWith(';') -or $line.StartsWith('#')) { continue }
	if ($line -cmatch '^\[([A-Za-z]+)\]$') { $section = $Matches[1]; continue }
	$out.Add("$section|$line")
}
$lines = $out.ToArray()
[System.Array]::Sort($lines, [System.StringComparer]::Ordinal)
$lines
"TOTAL LINES=$($lines.Count)"
```

Expected output, exactly these 20 lines (measured by the architect on a model file holding exactly
the declarations below; a copy of it with `PrivilegesRequired=admin` differed in exactly that line):

```
Files|Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Icons|Name: "{autoprograms}\Dungeon Master"; Filename: "{app}\DungeonMaster.App.exe"
Run|Filename: "{app}\DungeonMaster.App.exe"; Description: "Launch Dungeon Master"; Flags: nowait postinstall skipifsilent
Setup|AppId={{1A915DD8-55A4-4348-81A0-76E3413D6B74}
Setup|AppName=Dungeon Master
Setup|AppPublisher=dmarquez-dev
Setup|AppVersion={#AppVersion}
Setup|ArchitecturesAllowed=x64compatible
Setup|ArchitecturesInstallIn64BitMode=x64compatible
Setup|Compression=lzma2
Setup|DefaultDirName={autopf}\Dungeon Master
Setup|MinVersion=10.0.17763
Setup|OutputBaseFilename=DungeonMaster-{#AppVersion}-win-x64-Setup
Setup|PrivilegesRequired=lowest
Setup|SolidCompression=yes
Setup|UninstallDisplayIcon={app}\DungeonMaster.App.exe
Setup|UninstallDisplayName=Dungeon Master
Setup|VersionInfoVersion={#AppVersion}
Setup|WizardStyle=modern
TOTAL LINES=19
```

`AppId={{...}` is Inno's escaped form of the GUID in braces. `OutputDir` is deliberately absent:
Build-Installer.ps1 passes it with `/O`. `MinVersion=10.0.17763` is the App's
`SupportedOSPlatformVersion` (`DungeonMaster.App.csproj:101` at `0c7590c`).

## 7. `.github/workflows/release.yml` (implemented by T3)

Workflow level (name, triggers, `permissions`, `concurrency`) and the jobs' `name`, `if`,
`runs-on`, `permissions` and `defaults` stay as at `0c7590c`.

### 7.1 Job `windows-release` steps, in order

R1-R6 are the existing six steps unchanged (`git config`, checkout, setup-dotnet, workload restore,
`Check the branch`, `Build the release zip`), comments aside. Then:

R7, new:

```yaml
      - name: Build the installer
        run: |
          pwsh -NoProfile -File .github/scripts/Build-Installer.ps1 -PublishDirectory $env:RELEASE_PUBLISH -Version $env:RELEASE_VERSION -OutputDirectory release -EnvironmentFile $env:GITHUB_ENV
          if ($LASTEXITCODE -ne 0) {
            exit $LASTEXITCODE
          }
```

R8, the existing `Create the tag and the GitHub Release` with its `env:` unchanged and its `run:`
exactly:

```yaml
        run: |
          gh release create "v$env:RELEASE_VERSION" $env:RELEASE_SETUP $env:RELEASE_ZIP `
            --target $env:GITHUB_SHA `
            --title "Dungeon Master $env:RELEASE_VERSION (build $env:GITHUB_RUN_NUMBER)" `
            --notes "Windows x64. Install: run the Setup.exe, which installs for your user account with no administrator prompt and adds a Start menu shortcut and an uninstall entry. Portable: unzip the .zip anywhere and run DungeonMaster.App.exe. Both are unsigned, so Windows SmartScreen may warn before the first run." `
            --generate-notes
          if ($LASTEXITCODE -ne 0) {
            exit $LASTEXITCODE
          }
```

### 7.2 Job `windows-dry-run` steps, in order

D1-D6 are the existing six steps unchanged (`git config`, checkout, setup-dotnet, workload restore,
`Test the version computation`, `Build the release zip`). D7 is R7, byte for byte. Then D8 and D9
replace the existing unnamed upload step:

```yaml
      - name: Upload the installer
        uses: actions/upload-artifact@v7
        with:
          path: ${{ env.RELEASE_SETUP }}
          archive: false
          if-no-files-found: error

      - name: Upload the zip
        uses: actions/upload-artifact@v7
        with:
          path: ${{ env.RELEASE_ZIP }}
          archive: false
          if-no-files-found: error
```

Counts at the tip, by `tr -d '\r' < .github/workflows/release.yml | grep -cE '^ +(- )?run: '`: 11
(9 at `0c7590c`; the `      run:` key of each job's `defaults:` is the near-miss neither counts),
and by the same command with `uses: `: 6 (5 at `0c7590c`).

### 7.3 Comments

The header and step comments describe the two assets: the header's opening paragraph, its
Triggers paragraph ("builds the zip") and its Dry run paragraph ("uploads the zip as a workflow
artifact") say the installer and the zip; the comment above D1 (lines 136-137 at `0c7590c`) says
the first four steps, `Build the release zip` and `Build the installer` repeat the release job's
byte for byte; the comment above R6 still describes Build-Release.ps1, now with `RELEASE_PUBLISH`;
a comment above R7 says what Build-Installer.ps1 does and that it finds the runner's preinstalled
Inno Setup 6 (section 5.2 step 4); the comment above the uploads says each file is uploaded as
itself. The build-number paragraph is section 9's.

## 8. Launch probe (rule; applied by T1; instrument for D3's "launches")

Scratch instrument, extracted as `launch-probe.ps1`, run as
`pwsh -NoProfile -File <scratch>/launch-probe.ps1 -PublishDirectory <folder> -DatabasePath <fully qualified scratch path>`.
It always passes `--database-path`, so the run never touches the real database. It stops only the
process it started.

```powershell
param(
	[Parameter(Mandatory)] [string] $PublishDirectory,
	[Parameter(Mandatory)] [string] $DatabasePath,
	[int] $TimeoutSeconds = 90,
	[int] $SettleSeconds = 15
)
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PublishDirectory 'DungeonMaster.App.exe'
"EXE=$exe"
"ML_PRESENT onnxruntime.dll=$(Test-Path (Join-Path $PublishDirectory 'onnxruntime.dll')) DirectML.dll=$(Test-Path (Join-Path $PublishDirectory 'DirectML.dll')) NpuDetect=$(Test-Path (Join-Path $PublishDirectory 'NpuDetect'))"
$p = Start-Process -FilePath $exe -ArgumentList @('--database-path', $DatabasePath) -PassThru
"PID=$($p.Id)"
$sw = [Diagnostics.Stopwatch]::StartNew()
$windowed = $false
while ($sw.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
	Start-Sleep -Milliseconds 500
	$p.Refresh()
	if ($p.HasExited) { break }
	if ($p.MainWindowHandle -ne [IntPtr]::Zero -and -not [string]::IsNullOrEmpty($p.MainWindowTitle)) { $windowed = $true; break }
}
"WINDOW=$windowed AFTER_MS=$([int]$sw.Elapsed.TotalMilliseconds) TIMEOUT_S=$TimeoutSeconds"
if (-not $p.HasExited) {
	# Let startup finish (database migration, first page) before reading modules.
	Start-Sleep -Seconds $SettleSeconds
	$p.Refresh()
}
if ($p.HasExited) {
	"EXITED=True EXITCODE=$($p.ExitCode)"
}
else {
	"EXITED=False TITLE=$($p.MainWindowTitle) RESPONDING=$($p.Responding)"
	$mods = @($p.Modules | ForEach-Object ModuleName)
	"MODULES_TOTAL=$($mods.Count)"
	foreach ($n in 'onnxruntime.dll', 'onnxruntime_providers_shared.dll', 'DirectML.dll', 'NPUDetect.dll', 'Microsoft.Windows.AI.MachineLearning.dll', 'Microsoft.ui.xaml.dll', 'Microsoft.UI.Xaml.Controls.dll') {
		"LOADED $n=$([bool]($mods -contains $n))"
	}
	$mui = @($p.Modules | Where-Object { $_.FileName -like '*.mui' } | ForEach-Object FileName)
	"LOADED_MUI=$($mui -join ';')"
	Stop-Process -Id $p.Id
	$p.WaitForExit(10000) | Out-Null
	"STOPPED=$($p.HasExited)"
}
"DB_EXISTS=$(Test-Path -LiteralPath $DatabasePath)"
```

Measured by the architect on 2026-12-22 (machine UI culture `en-US`):

| Run | Result |
|---|---|
| ML present, all locales (`.gitkeep` removal only) | `WINDOW=True AFTER_MS=2575`, `EXITED=False TITLE=Dungeon Master RESPONDING=True`, `MODULES_TOTAL=208`, every ML `LOADED ...=False`, `Microsoft.ui.xaml.dll=True`, `STOPPED=True`, `DB_EXISTS=True` |
| Slim (section 3 complete, ML removed) | `WINDOW=True AFTER_MS=529` and `2060` over two publishes, `TITLE=Dungeon Master`, `MODULES_TOTAL=208`, every ML `LOADED ...=False`, `STOPPED=True`, `DB_EXISTS=True` |
| Control: slim copy with `Microsoft.ui.xaml.dll` deleted | `WINDOW=False`, `EXITED=True EXITCODE=-532462766`, `DB_EXISTS=False` |
| Control: slim, `-DatabasePath relative.db` (malformed switch) | `WINDOW=False`, `EXITED=True EXITCODE=-1073741189` |

`tasklist /FI "IMAGENAME eq DungeonMaster.App.exe"` printed `INFO: No tasks are running which match
the specified criteria.` after every run.

## 9. Local proof of the workflow (rule; applied by T3, scratch instruments)

### 9.1 Export root

Every export is built under T3's own scratch directory, written `<scratch>` below. The orchestrator
measured on 2026-12-22 that a tar export of the worktree (step 1's exclusions) at
`<session scratch root>/T3/ex` published the App with Build-Release.ps1's publish arguments, exit 0
and no `error` line, its deepest `obj` directory path 179 characters long. If a build there fails on
path length, the task reports it as an escalation and does not move the export elsewhere.

### 9.2 Export recipe

1. `tar --exclude=./.git --exclude=obj --exclude=bin --exclude=.vs -cf <scratch>/copy.tar -C /c/dm-wt/20261222-1923-release-packaging .`
2. Extract into `<scratch>/copy`; there `git init -q -b main`, `git add -A`, and commit
   with `-c user.name=fixture -c user.email=fixture@example.invalid`. Git runs only in this copy and
   its clones, never against the session repository or the worktree.
   Control: `git -C <scratch>/copy ls-files | wc -l` prints 2727 (2725 tracked at
   `0c7590c`, by `git -C <worktree> ls-files | wc -l`, plus T2's two new files; T1, T3 and T4 add
   no file).
3. CRLF export (what R1/D1 and R2/D2 produce on the runner):
   `git clone -q -c core.autocrlf=true <scratch>/copy <scratch>/ex`.
   Control: `tr -cd '\r' < <scratch>/ex/src/DungeonMaster.App/MauiProgram.cs | wc -c` and
   the same with `'\n'` both print 227 (`0c7590c`).
4. LF export (must-fail variant): `git clone -q -c core.autocrlf=false -c core.eol=lf <scratch>/copy <scratch>/exlf`;
   the step 3 control prints CR 0, LF 227.
5. Tagged variant: `git -C <scratch>/copy tag v0.1.0`, then clone as in step 3 to
   `<scratch>/ext`; the clone carries the tag, as `fetch-depth: 0` does.

### 9.3 Step driver

A scratch program that reads the export's `.github/workflows/release.yml` and, for one named job,
walks its steps in order:

- One line per step, `STEP <n> <RUN|SKIP|USES> <label> exit=<code or ->`, `<label>` the step's
  `name:` or its one-line `run:`/`uses:` text.
- `USES` steps are not run (R2, R3, D2, D3, D8, D9).
- `SKIP`, never run, exactly: R1/D1 (writes the user's global git configuration; the CRLF clone
  reproduces it), R4/D4 (installs workloads machine-wide) and R8 (would publish a real release).
- Every other `run:` step, R7 and D7 included: its script is written unchanged to a `.ps1` file
  and run as `pwsh -NoProfile -Command ". '<file>'"` with the export as working directory; its
  `env:` values become environment variables with `github.ref` the variant's ref (default
  `refs/heads/main`), `github.run_number` `1`, `github.sha` the export's `HEAD`, `runner.temp` a
  scratch directory; `GITHUB_ENV` names a scratch file, and the `NAME=value` lines a step appends
  become environment variables of every later step.
- Stops after the first step that exits non-zero.
- Extractor control: on the task's copy of the `0c7590c` file (sha256
  `4f6f3d70ee939b02ce268f0fa1a086e42f0dd1e0a7277cb6e7affaffd4280ae1`, CRLF, 7903 bytes) it finds 9
  `run:` steps, and on any version its `run:` count equals section 7.2's grep count.

### 9.4 The installer step

Gate 2 decision D1 installed Inno Setup 6.7.1 for the user, at
`%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe` (section 5.2 step 4's fourth route; not on `PATH`).
R7/D7 must therefore end in this state: exit 0, `RELEASE_SETUP` in the `GITHUB_ENV` file naming
`<export>\release\DungeonMaster-<version>-win-x64-Setup.exe`, which exists. Exit 1 with failure I5
(section 5.2) is the state of a machine with no ISCC, and here it fails the proof.

## 10. The build-number claim (rule; D5; T3 in `release.yml`, T4 in ADR-003)

One claim in two files. Its old premise is that every run advances the run number; GitHub's
contexts reference says `github.run_number` does not change when a run is re-run (backlog row
`20261222-0221-per-merge-release` "Correct the build-number claim").

Census of the old premise, per file (whitespace-joined so a phrase split across lines is still
found):

```
tr -d '\r#' < <file> | tr '\n' ' ' | tr -s ' ' | grep -o -e 'advances it' -e 'advances the run number' -e 'releases rise but' | wc -l
```

At `0c7590c`: `.github/workflows/release.yml` 2 (`advances it`, `releases rise but`),
`docs/architecture-decisions.md` 2 (`advances the run number`, `releases rise but`). Control for
the join: a plain `grep -c 'advances the run number' docs/architecture-decisions.md` prints 0 at
`0c7590c`, because that phrase spans lines 286-287. At the tip both files print 0.

Frozen text. In `release.yml` the header paragraph that begins `# ApplicationVersion is the run
number` (lines 36-38 at `0c7590c`) becomes, read with each line's leading `# ` removed and the
lines joined by single spaces, exactly:

> ApplicationVersion is the run number of this workflow. Each new run of this file takes the next run number, pull request dry runs included, but a re-run keeps the number of the run it re-runs. So the build numbers of successive releases rise from run to run and can skip numbers, except that a re-run repeats an earlier number: re-running an older failed release run after a later run has released gives a release a lower build number than the one before it, and re-running a release run that succeeded makes a second release with the same build number. It resets if this file is renamed.

In ADR-003 the paragraph that begins `*Build identity.*` (lines 285-289 at `0c7590c`) becomes,
joined the same way, exactly:

> *Build identity.* `ApplicationDisplayVersion` is the release version, and `ApplicationVersion` stays the workflow's run number, as it was before this change. Each new run of `release.yml` takes the next run number, pull request dry runs included, but a re-run keeps the number of the run it re-runs (`github.run_number` does not change on a re-run, per GitHub's contexts reference). So the numbers of successive releases rise from run to run and are not consecutive, except that a re-run repeats an earlier number: re-running an older failed release run after a later run has released gives a release a lower build number than the one before it, and re-running a release run that succeeded makes a second release with the same build number. The publish keeps `-p:RestoreLockedMode=true`, so a release restores exactly what the committed lock files name or fails.

Lines break only at spaces, never inside a word or at a hyphen, so the join restores the text.
These two blockquotes are the only lines of this contract that begin `> `; the instrument below
reads them from here, so neither is ever retyped. Extracted as `para-check.py`, run as
`python <scratch>/para-check.py C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261222-1923-release-packaging/contracts/C1-release-packaging.md <yml|adr> <file>`:

```python
import sys
contract, which, path = sys.argv[1], sys.argv[2], sys.argv[3]
quotes = [l[2:].rstrip('\r\n') for l in open(contract, encoding='utf-8').read().split('\n') if l.startswith('> ')]
assert len(quotes) == 2, f'contract blockquotes: {len(quotes)}'
expected = quotes[0] if which == 'yml' else quotes[1]
lines = open(path, 'rb').read().decode('utf-8').replace('\r\n', '\n').split('\n')
if which == 'yml':
	start = [i for i, l in enumerate(lines) if l.startswith('# ApplicationVersion is the run number')]
	assert len(start) == 1, f'start lines: {len(start)}'
	i, parts = start[0], []
	while i < len(lines) and lines[i].startswith('# '):
		parts.append(lines[i][2:].strip()); i += 1
else:
	start = [i for i, l in enumerate(lines) if l.startswith('*Build identity.*')]
	assert len(start) == 1, f'start lines: {len(start)}'
	i, parts = start[0], []
	while i < len(lines) and lines[i].strip() != '':
		parts.append(lines[i].strip()); i += 1
got = ' '.join(parts)
print(f'LINES {start[0] + 1}-{i}')
print('MATCH' if got == expected else 'MISMATCH')
print('GOT: ' + got)
```

Measured by the architect: at `0c7590c` it prints `LINES 36-38` `MISMATCH` for `release.yml` and
`LINES 285-289` `MISMATCH` for ADR-003; on two model CRLF files holding the frozen texts wrapped at
94 and 100 columns it printed `MATCH` for each.

The other three hits of `grep -n -e 'rise' -e 'run number'` at `0c7590c` were read for the premise:
`release.yml:100` ("ApplicationVersion is the run number: it lands as the fourth part ...") states
no ordering and stays; the other two are the paragraphs above.

## 11. ADR-004 (rule; implemented by T4)

Appended after ADR-003, separated by `---`, headed
`## ADR-004: Each Release Ships a Per-User Installer and a Slimmed Portable Zip`, with
**Status** (`Accepted`), **Context**, **Decision**, **Consequences**, **Revisit condition** and
**Alternatives Considered**, in that order, each once, in ADR-003's formatting. ADR-003's own status
line becomes `**Status:** Accepted. Its release assets and the pull request dry run's upload are
amended by ADR-004.` ADR-003 changes nowhere else except section 10's paragraph. Every figure ADR-004
states is one of section 2's or section 8's, said as measured on 2026-12-22 with the command that
produced it, or a figure a task log of this session measured.
