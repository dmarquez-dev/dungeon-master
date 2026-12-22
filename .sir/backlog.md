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

2026-12-21 20261221-1903-backlog-clearing-batch Run the release workflow on GitHub for the first time: push a `v0.x.y` tag from `main` once 20261222-0005-final-backlog-rows has merged (`.github/workflows/release.yml` runs on a pushed `v*` tag only), then check that the Publish step, which passes `-p:RestoreLockedMode=true` since 20261222-0005-final-backlog-rows, completes with no NU1004; that the run creates a GitHub Release whose `DungeonMaster-X.Y.Z-win-x64.zip` asset downloads, unpacks and launches `DungeonMaster.App.exe` on a Windows machine with no .NET SDK installed; and that a second tag's release has a higher `ApplicationDisplayVersion` (from the tag) and a higher `ApplicationVersion` (from the run number). If the Publish step fails with NU1004 naming `Microsoft.NET.ILLink.Tasks`, the runner's SDK (from `global.json`, `rollForward: latestPatch`) is newer than the 10.0.405 that settled `src/DungeonMaster.App/packages.lock.json`, which records it as `[10.0.16, )` under the Mac Catalyst key: settle the lock file with a restore on the runner's SDK version, or pin that version in `global.json`. The workflow's `run:` steps ran locally on `git archive` exports of `e46dfa5` and, with the locked restore, `e5e136e`, with tag `v0.2.0` and run number 7; the workflow has never run on GitHub. -- source: spec DoD9 of 20261221-1903-backlog-clearing-batch, replacing the 20261215-2125-app-unittests-description-lines release row that session closed; reworded by 20261222-0005-final-backlog-rows (its spec item 13).
