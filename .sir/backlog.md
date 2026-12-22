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

2026-12-22 20261222-0221-per-merge-release Check the per-merge release workflow `.github/workflows/release.yml` on GitHub (H1-H7; it has never run there). H1, on the pull request from branch `ci/per-merge-release`: the `Release` run is accepted with no validation error on `queue: max` or the concurrency group expression; `Windows x64 release dry run` passes, its `Test the version computation` log ends `TOTAL PASS=18 FAIL=0` and its `Build the release zip` log has no NU1004; the run has the artifact `DungeonMaster-0.1.0-win-x64.zip`; `Windows x64 release` is skipped; and `git ls-remote --tags origin` and `gh release list` both print nothing. H2, after the merge: `gh run list --workflow release.yml --branch main --limit 1` shows the push run succeeded, `git ls-remote --tags origin` prints `v0.1.0` at the merge commit, and `gh release view v0.1.0` shows the title `Dungeon Master 0.1.0 (build <n>)`, generated notes after the fixed sentence, and the zip. H3: `gh release download v0.1.0 --pattern '*.zip'`, unzipped in Windows Sandbox (no .NET SDK), launches `DungeonMaster.App.exe` and its window opens. H4: the next merge releases `v0.1.1` with a higher build number in its title. H5: if a release run's `Build the release zip` fails with NU1004 naming `Microsoft.NET.ILLink.Tasks`, the runner's SDK (from `global.json`, `rollForward: latestPatch`) is newer than the 10.0.405 that settled `src/DungeonMaster.App/packages.lock.json`: settle the lock file with a restore on the runner's SDK, or pin that SDK in `global.json`. H6: two pull requests merged within one release run's duration both release, neither run cancelled, their tags in merge order (`gh run list --workflow release.yml --branch main`, `git ls-remote --tags origin`). H7: `gh workflow run release.yml --ref <a branch other than main>` fails at `Check the branch` with an `::error::` line naming the ref, and creates no tag. Replaces the 20261221-1903-backlog-clearing-batch tag-push release row, superseded by the per-merge trigger.
2026-12-22 20261222-0221-per-merge-release Correct the build-number claim in `.github/workflows/release.yml` (header comment, lines 36-37 at `f06adee`: every run "advances" the run number "so the build numbers of successive releases rise but can skip numbers") and in ADR-003 of `docs/architecture-decisions.md` (lines 286-287 at `f06adee`: "the numbers of successive releases rise but are not" consecutive). `github.run_number` does not change when a run is re-run (GitHub's contexts reference), so a re-run of an older failed release run after a later run has released, or a re-run of an already-released commit, makes a release whose build number is lower than or equal to the previous release's. Reword both to say build numbers rise from run to run except on a re-run, and read every hit of `git grep -n -e 'rise' -e 'run number' -- .github/workflows/release.yml docs/architecture-decisions.md` for the same premise (5 hits at `f06adee`). Reviewer finding T4 A5 and its ADR-003 counterpart, carried at Gate 3.
