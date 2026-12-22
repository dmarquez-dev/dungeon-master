# Backlog

Deferred work carried from the DIR backlog (`.dir-sdlc/backlog.md`) and the open and part-done rows of the audit register (`docs/audit/00-master-index.md`). The triage record that decided each entry, with its disposition, certainty and evidence, lives in `.sir/sessions/20261029-1708-dir-backlog-to-sir/triage/`. Every entry below is to be re-measured before it is scheduled: its claim was true when it was filed and may not be now. Their re-measurement at `4d874be`, with each open entry's disposition and evidence, lives in `.sir/sessions/20261118-0114-backlog-triage/triage/`.

## CORE domain and application code


## App, UI and UIKIT code


## Test coverage and test strength


## Build, tooling, line endings and CI


## Corrections to the audit record


## Process: criteria, contracts and orchestration


## Permanently deferred


## Appended at Gate 3

2026-12-22 20261222-0221-per-merge-release Check the per-merge release workflow `.github/workflows/release.yml` on GitHub (H3-H7 and the installer checks; H1 and H2 were observed by 20261222-1923-release-packaging at its Gate 3 with `gh`: pull request run `51143883117` and merge run `51145752494` succeeded, and `v0.1.0` is tagged at `0c7590c` as `Dungeon Master 0.1.0 (build 2)` with the zip). Installer dry run, on the pull request from branch `ci/release-packaging`: the `Build the installer` step log prints `ISCC <path>`, which names where the runner's ISCC.exe is (or a `Build-Installer: ISCC.exe not found` line, which fails the run), and the run has two artifacts, `DungeonMaster-0.1.0-win-x64-Setup.exe` and `DungeonMaster-0.1.0-win-x64.zip`. Installer release, after that merge: `gh release view v0.1.1` lists both `DungeonMaster-0.1.1-win-x64-Setup.exe` and `DungeonMaster-0.1.1-win-x64.zip`, and its notes name the installer first and the zip as the portable option. H3: `gh release download v0.1.1 --pattern '*.zip'`, unzipped in Windows Sandbox (no .NET SDK), launches `DungeonMaster.App.exe` and its window opens. H4: `gh release view v0.1.1` exists and its title's build number is higher than `v0.1.0`'s `build 2`. H5: if a release run's `Build the release zip` fails with NU1004 naming `Microsoft.NET.ILLink.Tasks`, the runner's SDK (from `global.json`, `rollForward: latestPatch`) is newer than the 10.0.405 that settled `src/DungeonMaster.App/packages.lock.json`: settle the lock file with a restore on the runner's SDK, or pin that SDK in `global.json`. H6: two pull requests merged within one release run's duration both release, neither run cancelled, their tags in merge order (`gh run list --workflow release.yml --branch main`, `git ls-remote --tags origin`). H7: `gh workflow run release.yml --ref <a branch other than main>` fails at `Check the branch` with an `::error::` line naming the ref, and creates no tag. Replaces the 20261221-1903-backlog-clearing-batch tag-push release row, superseded by the per-merge trigger.
2026-12-22 20261222-1923-release-packaging Sign the installer and the app so Windows SmartScreen does not warn on the unsigned `DungeonMaster-<version>-win-x64-Setup.exe`: choose a code-signing certificate (or Azure Trusted Signing), add a signing step to both jobs of `.github/workflows/release.yml` after `Build the installer` that signs `DungeonMaster.App.exe` before ISCC packs it and the Setup.exe after, with the secret held in the repository's Actions secrets; check with `Get-AuthenticodeSignature` on both files reading `Valid`. Gate 1 decision D4 shipped the installer unsigned.
2026-12-22 20261222-1923-release-packaging Measure the run-number claim in `.github/workflows/release.yml` (the R6 `Build the release zip` comment: ApplicationVersion "lands as the fourth part of the Windows package identity version (0.2.0 on run 7 gives 0.2.0.7)") and in `.github/scripts/Build-Release.ps1` (the Step 4 comment, same claim), both older than this session: publish with `dotnet publish src/DungeonMaster.App/DungeonMaster.App.csproj -c Release -f net10.0-windows10.0.19041.0 -p:ApplicationVersion=7`, read the `Identity` element's `Version` in the generated `obj/Release/net10.0-windows10.0.19041.0/win-x64/resizetizer/m/Package.appxmanifest` (and the exe's FileVersion), then reword both comments to say what that shows for this unpackaged build. Reviewer finding T3 A2, carried at Gate 3.
