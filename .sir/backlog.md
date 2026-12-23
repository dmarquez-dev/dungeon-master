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

2026-12-22 20261222-0221-per-merge-release Check the per-merge release workflow `.github/workflows/release.yml` on GitHub (H3, H6 and H8 are left). Already observed: H1 and H2 by 20261222-1923-release-packaging at its Gate 3 with `gh` (pull request run `51143883117`, merge run `51145752494`, `v0.1.0` tagged at `0c7590c` as `Dungeon Master 0.1.0 (build 2)`); the installer dry run, the installer release, H4 and H7 by 20261222-2314-release-workflow-checks with `gh` (dry run `51186363351` printed `ISCC C:\ProgramData\Chocolatey\bin\ISCC.exe` and uploaded `DungeonMaster-0.1.1-win-x64-Setup.exe` and `DungeonMaster-0.1.1-win-x64.zip`; `v0.1.1` is `Dungeon Master 0.1.1 (build 4)` with both assets, its notes naming the installer first and the zip as the portable option; `v0.1.2` is `build 6`; dispatch run `51195866961` on the throwaway branch `ci/h7-dispatch-probe` failed at `Check the branch` with `Ref 'refs/heads/ci/h7-dispatch-probe' is not refs/heads/main: only main is released.` and created no tag). H3: on any Windows x64 PC without the .NET SDK (a second PC, a VM or a friend's machine; Windows Sandbox is one way, but it is not installed on the maintainer's machine), download the latest release's `DungeonMaster-<version>-win-x64.zip` from the repository's Releases page, unzip it and run `DungeonMaster.App.exe` (SmartScreen may warn: More info, then Run anyway); pass is the Dungeon Master window opening. It is the only check that the self-contained build runs without installed runtimes. H5, the NU1004 recovery note, was removed by 20261222-2348-exact-sdk-pin, which pins `global.json` to SDK 10.0.405 with `rollForward: disable` so the runner's SDK and `src/DungeonMaster.App/packages.lock.json` move only together. H8: on that session's pull request (branch `build/exact-sdk-pin`) dry run and on its merge's release run, take the run id from `gh run list --workflow release.yml --branch <build/exact-sdk-pin or main>` and read `gh run view <id> --log` at the `actions/setup-dotnet@v6` step; pass is the `install-dotnet.ps1` command naming version `10.0.405` with no `-Channel 10.0.4xx` (release run 51200078461 showed `-Channel 10.0.4xx` before the pin) and the build step passing with no `NU1004`; fail is `-Channel 10.0.4xx`, any other SDK version, or NU1004. H6: two pull requests merged within one release run's duration both release, neither run cancelled, their tags in merge order (`gh run list --workflow release.yml --branch main`, `git ls-remote --tags origin`). Replaces the 20261221-1903-backlog-clearing-batch tag-push release row, superseded by the per-merge trigger.
2026-12-22 20261222-1923-release-packaging Sign the installer and the app so Windows SmartScreen does not warn on the unsigned `DungeonMaster-<version>-win-x64-Setup.exe`: choose a code-signing certificate (or Azure Trusted Signing), add a signing step to both jobs of `.github/workflows/release.yml` after `Build the installer` that signs `DungeonMaster.App.exe` before ISCC packs it and the Setup.exe after, with the secret held in the repository's Actions secrets; check with `Get-AuthenticodeSignature` on both files reading `Valid`. Gate 1 decision D4 shipped the installer unsigned.
