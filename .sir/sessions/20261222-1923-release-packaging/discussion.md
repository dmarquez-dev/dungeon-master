# Release packaging

Turn each per-merge release into a lean, easy Windows install: slim the published payload, and
ship it as a per-user Inno Setup installer alongside a slimmed portable zip.

## Context

PR mode · gh ready. No CLAUDE.md or auto-memory line overrides the PR closeout (preflight printed
`claudeMd: []`, `memory: []` at `0c7590c`).

ADR-003 (`docs/architecture-decisions.md`, from line 210) made every push to `main` publish a
self-contained, unpackaged Windows x64 build: `.github/scripts/Build-Release.ps1` runs
`dotnet publish` of `src/DungeonMaster.App/DungeonMaster.App.csproj` with
`-f net10.0-windows10.0.19041.0 -c Release -p:WindowsPackageType=None -p:SelfContained=true
-p:WindowsAppSDKSelfContained=true -p:RestoreLockedMode=true`, zips the publish folder to
`DungeonMaster-<version>-win-x64.zip`, and `.github/workflows/release.yml`'s release job attaches
it with `gh release create ... --notes "Self-contained Windows x64 build. Unzip it anywhere and
run DungeonMaster.App.exe." --generate-notes`. The pull request dry run builds the same zip and
uploads it as a workflow artifact.

The first release exists: `gh release list` printed `Dungeon Master 0.1.0 (build 2)  Latest
v0.1.0  2026-12-22T19:16:38Z`. The user downloaded and unzipped it to
`C:\Users\dmarq\Downloads\DungeonMaster-0.1.0-win-x64` and found it bloated. Measured there on
2026-12-22 with PowerShell `Get-ChildItem -Recurse` (discuss phase):

- 683 files, 309095719 bytes (about 295 MiB), 131 directories; 561 entries at the root
  (438 files, 123 directories).
- 119 locale folders at the root: the 123 root directories less `2_Minute_Tabletop`,
  `Microsoft.UI.Xaml`, `NpuDetect` and `packs` (control: `en-us` counted as locale, `packs` not).
  Together they hold about 3.9 MB, mostly `.mui` (172 files) and satellite `.resources.dll`.
- 5 `.pdb` files: `DungeonMaster.App`, `.App.Core`, `.Application`, `.Domain`, `.Infrastructure`.
- 5 `.gitkeep` files under `2_Minute_Tabletop\Objects\{decoration,doors,furniture,lighting,storage}`,
  shipped by the `MauiAsset Include="Resources\Assets\Packs\**"` glob in the csproj.
- Windows App SDK ML/AI binaries: `onnxruntime.dll` 20.6 MB, `DirectML.dll` 17.7 MB,
  `NpuDetect\NPUDetect.dll`. They arrive because `Microsoft.WindowsAppSDK` 1.8.260101001 (a
  transitive dependency, `src/DungeonMaster.App/packages.lock.json`) depends on
  `Microsoft.WindowsAppSDK.ML` [1.8.2119] and `Microsoft.WindowsAppSDK.AI` [1.8.44]. Microsoft's
  Windows ML distribution guidance says self-contained mode deploys the ONNX Runtime binaries
  alongside the app. Whether the app launches without them is not yet measured.
- Largest files: `Microsoft.Windows.SDK.NET.dll` 52.8 MB, `onnxruntime.dll` 20.6 MB,
  `DirectML.dll` 17.7 MB, `Microsoft.WinUI.dll` 15.6 MB, `System.Private.CoreLib.dll` 15.3 MB.
- Three executables at the root: `DungeonMaster.App.exe`, `createdump.exe`, `RestartAgent.exe`.

The App stores its database under `Environment.SpecialFolder.LocalApplicationData`
(`src/DungeonMaster.App/MauiProgram.cs:147`), not beside the executable, so an install directory
can be read-only to the app and an uninstall need not touch user data.

Backlog rows this session touches (`.sir/backlog.md`, both from 20261222-0221-per-merge-release):

- The build-number claim row: correct "successive releases rise" in the `release.yml` header and
  ADR-003, since `github.run_number` does not change on a re-run. Folded in (D5).
- The H1-H7 GitHub check row for the per-merge workflow. Stays open (D6).

## Decisions

- D1 (Gate 1, track): Standard. One subsystem, the Windows release pipeline, but several files and
  several independently checkable claims.
- D2 (Gate 1, E1, reason `ambiguous`, the request left the artifact form open): each release ships
  an **Inno Setup `Setup.exe` installer plus the slimmed portable zip**. Options offered, in rank
  order: (1) Inno Setup Setup.exe plus slimmed zip, recommended: per-user install with a Start-menu
  shortcut and an Add/Remove Programs entry, no admin prompt, no change to the app's code, zip kept
  for portable use (evidence: judgment); (2) Velopack Setup.exe with auto-update from GitHub
  Releases: adds a NuGet package and a startup hook in the App's Windows entry point, fit with an
  unpackaged MAUI build unverified (evidence: external, docs.velopack.io GitHub Actions page);
  (3) slimmed zip only. Answer: option 1. Spec carries E1 into `state.json`'s `escalations` with
  these options and this answer.
- D3 (Gate 1 default): slim the publish output, each change measured against the v0.1.0 figures
  above: English-only satellite resources, no `.pdb` in either shipped artifact, no `.gitkeep`
  from the asset glob, and the ML/AI binaries (`onnxruntime.dll`, `DirectML.dll`, `NpuDetect`)
  removed only if the app still launches and works without them; if it does not, they stay and the
  measurement is recorded.
- D4 (Gate 1 default): the installer installs per user under `%LocalAppData%\Programs` with no
  admin prompt, adds a Start-menu shortcut and an uninstall entry, and leaves the
  LocalApplicationData database in place on uninstall. Unsigned: code signing is out of scope, the
  SmartScreen prompt on an unsigned Setup.exe is accepted, and Gate 3 carries a backlog row for
  signing.
- D5 (Gate 1 default): fold in the build-number claim row: reword the `release.yml` header and
  ADR-003 so build numbers rise from run to run except on a re-run, reading every hit of
  `git grep -n -e 'rise' -e 'run number' -- .github/workflows/release.yml docs/architecture-decisions.md`.
- D6 (Gate 1 default): the H1-H7 row stays open; this session's PR dry run and its merge release
  are recorded against it at Gate 3.
- D7 (Gate 1 default): versioning, triggers and serialisation stay exactly as ADR-003 decided.
  The release job attaches both the Setup.exe and the zip; the dry run uploads both. The fixed
  notes sentence is rewritten to name the installer first and the zip as the portable option. The
  packaging decision is recorded as ADR-004 in `docs/architecture-decisions.md`.
- D8 (Gate 1 default): no IL trimming, ReadyToRun or single-file publish, and no MSIX (sideloading
  needs a trusted signing certificate, and `DungeonMaster.App.csproj:81` records that a packaged
  build moves the app-data folder). Route: out of scope with no backlog row, since none was asked.
- D9 (Gate 1 default): architect, implementers and reviewers dispatch on opus, sir-git on haiku.

## Open for the spec phase

- How the GitHub `windows-latest` runner gets Inno Setup (preinstalled or installed in a step):
  unmeasured at Gate 1, settle from the runner image's documentation or a dry run.
- Whether `SatelliteResourceLanguages` also removes the Windows App SDK `.mui` folders, or whether
  those need their own property or a publish-time exclusion: unmeasured.
- Whether removing the ML/AI binaries is done by a package-level exclusion or a publish-time file
  removal, and how the launch without them is demonstrated.
