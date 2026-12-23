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

2026-12-22 20261222-0221-per-merge-release Check the per-merge release workflow `.github/workflows/release.yml` on GitHub (H3 is left). Already observed: H1 and H2 by 20261222-1923-release-packaging at its Gate 3 with `gh` (pull request run `51143883117`, merge run `51145752494`, `v0.1.0` tagged at `0c7590c` as `Dungeon Master 0.1.0 (build 2)`); the installer dry run, the installer release, H4 and H7 by 20261222-2314-release-workflow-checks with `gh` (dry run `51186363351` printed `ISCC C:\ProgramData\Chocolatey\bin\ISCC.exe` and uploaded `DungeonMaster-0.1.1-win-x64-Setup.exe` and `DungeonMaster-0.1.1-win-x64.zip`; `v0.1.1` is `Dungeon Master 0.1.1 (build 4)` with both assets, its notes naming the installer first and the zip as the portable option; `v0.1.2` is `build 6`; dispatch run `51195866961` on the throwaway branch `ci/h7-dispatch-probe` failed at `Check the branch` with `Ref 'refs/heads/ci/h7-dispatch-probe' is not refs/heads/main: only main is released.` and created no tag); H8 by 20261223-0016-h8-sdk-pin-check with `gh` (pull request dry run `51204917926` on branch `build/exact-sdk-pin` and merge release run `51205778709` on `main` each ran `install-dotnet.ps1` with `-Version 10.0.405` and no `-Channel 10.0.4xx`, both runs succeeded with no `NU1004` in either log, and the merge run released `v0.1.4` as `Dungeon Master 0.1.4 (build 11)`; release run `51200078461`, before the pin, showed `-Channel 10.0.4xx`); H6 by 20261223-0034-h6-release-queue-check with `gh` (three `workflow_dispatch` runs queued on `main` back to back, which take the same `release` concurrency group as a push (`.github/workflows/release.yml:59`): run `51210235592` was `in_progress` while `51210251009` and `51210265235` both waited as `pending`, the state in which the default `queue: single` cancels the older waiting run; none was cancelled, all three succeeded one after another and released `857cb46` in queue order as `v0.1.6` (build 14), `v0.1.7` (build 15) and `v0.1.8` (build 16), each with both assets). H3: on any Windows x64 PC without the .NET SDK (a second PC, a VM or a friend's machine; Windows Sandbox is one way, but it is not installed on the maintainer's machine), download the latest release's `DungeonMaster-<version>-win-x64.zip` from the repository's Releases page, unzip it and run `DungeonMaster.App.exe` (SmartScreen may warn: More info, then Run anyway); pass is the Dungeon Master window opening. It is the only check that the self-contained build runs without installed runtimes. H5, the NU1004 recovery note, was removed by 20261222-2348-exact-sdk-pin, which pins `global.json` to SDK 10.0.405 with `rollForward: disable` so the runner's SDK and `src/DungeonMaster.App/packages.lock.json` move only together. Replaces the 20261221-1903-backlog-clearing-batch tag-push release row, superseded by the per-merge trigger.
2026-12-22 20261222-1923-release-packaging Sign the installer and the app so Windows SmartScreen does not warn on the unsigned `DungeonMaster-<version>-win-x64-Setup.exe`: choose a code-signing certificate (or Azure Trusted Signing), add a signing step to both jobs of `.github/workflows/release.yml` after `Build the installer` that signs `DungeonMaster.App.exe` before ISCC packs it and the Setup.exe after, with the secret held in the repository's Actions secrets; check with `Get-AuthenticodeSignature` on both files reading `Valid`. Gate 1 decision D4 shipped the installer unsigned.
