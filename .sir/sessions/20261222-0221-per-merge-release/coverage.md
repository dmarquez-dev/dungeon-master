# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3.

     Every `|` inside a cell is written `\|` — an evidence cell naming a
     `grep ... | wc -l` otherwise splits the row. After writing, mask every
     `\|` and then check that each data row's field count equals the
     header's: a count that splits on raw bytes counts the escape too and
     rejects a row that renders correctly. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 `release.yml` triggers on push to `main` and `workflow_dispatch`, and on `pull_request` to `main` for the dry run; no tag trigger, no path filter (D3, D4, D8) | T4 c2 | covered | met (T4 c2 met, reviews/T4.md) |
| DoD2 The version rule of C1 section 1; first release `v0.1.0` (D2) | T1 c3-c8; T2 c2, c6-c13; T4 c15-c16 | covered | met (T1 c3-c8, T2 c2 and c6-c13, T4 c15-c16 all met, reviews/T1.md, T2.md, T4.md) |
| DoD3 Self-contained win-x64 zip built with `-p:RestoreLockedMode=true` and `ApplicationVersion` the run number (D7) | T1 c9-c13; T4 c15-c16 | covered | met (T1 c9-c13 and T4 c15-c16 met) |
| DoD4 Tag and release created in the building job, generated notes, `--target` the run's commit (D3, D6) | T4 c6, c9 (static); first GitHub release is human check H2 | covered | met statically (T4 c6, c9 met); H2 not observable before the merge, carried in the DoD11 backlog row |
| DoD5 Releases serialised and never cancelled: workflow-level `concurrency` with `cancel-in-progress: false` and `queue: max` (D5) | T4 c4 (static); ordering on GitHub is human check H6 | covered | met statically (T4 c4 met); H6 not observable before the merge, carried in the DoD11 backlog row |
| DoD6 Pull request dry run: same version computation and build, zip uploaded as an artifact, no tag, no release, no write permission (D8) | T4 c3, c5, c7, c8, c15; on GitHub human check H1 | covered | met statically (T4 c3, c5, c7, c8, c15 met); H1 runs on the pull request after this gate, carried in the DoD11 backlog row |
| DoD7 The release job never runs on `pull_request` | T4 c5 | covered | met (T4 c5 met) |
| DoD8 The versioning rule in the workflow's header comment (D9) | T4 c12 | covered | met (T4 c12 met) |
| DoD9 ADR-003 in `docs/architecture-decisions.md` (D9) | T3 c1-c12 | covered | met (T3 12/12 met at its round-3 review, after amendment A1 and Gate 3 revision round 1) |
| DoD10 Local proof: workflow steps run on `git archive`-equivalent exports with must-fail runs; version computation against fixture tag sets with must-fail controls (D10) | T4 c13-c20; T2 c6-c13; T1 c3-c7, c14-c16 | covered | met (T4 c13-c20, T2 c6-c13, T1 c3-c7 and c14-c16 met) |
| DoD11 The superseded release backlog row is closed at Gate 3 and replaced by a row for the post-merge human checks H1-H7 still open then (D11) | orchestrator | uncovered; Gate 2 Q5: the orchestrator's at Gate 3 (no task edits `.sir/backlog.md`); evidence: the Gate 3 backlog edit and `report.md` | met after approval: `.sir/backlog.md` no longer holds the 20261221-1903-backlog-clearing-batch tag-push release row, and under `## Appended at Gate 3` holds the H1-H7 row and the build-number row (`grep -c '^2026-' .sir/backlog.md` printed 2; CR 29, LF 29) |
| DoD12 Only the five owned paths change, and no `packages.lock.json` is rewritten (lesson 40) | orchestrator | uncovered; Gate 2 Q5: the orchestrator's, evidence recorded in this table's End state at Gate 3: `git -C C:/dm-wt/20261222-0221-per-merge-release diff --name-only ea1f3bc <T4 commit>` prints exactly the five paths, and `git -C C:/dm-wt/20261222-0221-per-merge-release status --short` prints nothing after the T4 commit | met: amendment A1 moved T3's commit after T4's, so the named command at the T4 commit `a9c9d83` printed four paths (no `docs/architecture-decisions.md` yet); at the tip, `git -C C:/dm-wt/20261222-0221-per-merge-release diff --name-only ea1f3bc f06adee \| sort` equals the sorted five-path owns list (`diff` exit 0); `packages.lock.json` hits 0 (control over `ea1f3bc~3..ea1f3bc`: 1); `git -C C:/dm-wt/20261222-0221-per-merge-release status --short --untracked-files=all \| wc -l` 0 |
| DoD13 Nothing is tagged or released before the merge | human check H1 | uncovered; Gate 2 Q5: folded into human check H1 ("no tag and no release exist after the dry run"), carried at Gate 3 in the DoD11 row, since nothing is pushed before the closeout and a pre-Gate-3 check could not fail | decided by human check H1, which runs on the pull request after this gate and is carried in the DoD11 backlog row (at Gate 3, `git ls-remote --tags origin \| wc -l` printed 0) |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `.github/scripts/Get-ReleaseVersion.ps1` (C1 section 2) | T1 | T2 (`-ScriptPath` seam, default path); T1's `Build-Release.ps1` | covered; predicted `called` | called: `.github/scripts/Build-Release.ps1:67` (found by the whole-repository search at `f06adee`; absent at `ea1f3bc`); prediction confirmed |
| `.github/scripts/Build-Release.ps1` (C1 section 3) | T1 | T4 (steps R6, D6) | covered; predicted `called` | called: `.github/workflows/release.yml:106` (R6) and `:163` (D6), at `f06adee`; prediction confirmed |
| Environment-file lines `RELEASE_VERSION` and `RELEASE_ZIP` (C1 section 3 step 6) | T1 | T4 (steps R7, D7) | covered; predicted `applied` | applied: written at `.github/scripts/Build-Release.ps1:136-137`, read at `.github/workflows/release.yml:119` (R7) and `:171` (D7 `path:`), at `f06adee`; prediction confirmed |
| `.github/scripts/Test-ReleaseVersion.ps1` (C1 section 4) | T2 | T4 (step D5) | covered; predicted `called` | called: `.github/workflows/release.yml:154` (D5), at `f06adee`; prediction confirmed |
| C1 section 1, the versioning rule (rule) | T1 | T1, T3, T4 | covered; predicted `applied` | applied: `Get-ReleaseVersion.ps1` (T1 c3-c8), ADR-003 "The version." (T3 c4), the `release.yml` header (T4 c12); prediction confirmed |
| C1 section 5, the workflow shape (rule) | T4 | T4 | covered; predicted `applied` | applied: `.github/workflows/release.yml` (T4 c2-c12); prediction confirmed |
| C1 section 6, the local-proof recipe and step driver (rule; scratch instruments, never committed) | T1, T4 | T1, T4 | covered; predicted `applied` | applied: T1 c9-c16 and T4 c13-c20 proof logs, recorded in reviews/T1.md and reviews/T4.md; prediction confirmed |
| C1 section 7, ADR-003 contents (rule) | T3 | T3 | covered; predicted `applied` | applied: `docs/architecture-decisions.md:210` onwards (T3 c1-c12); prediction confirmed |
