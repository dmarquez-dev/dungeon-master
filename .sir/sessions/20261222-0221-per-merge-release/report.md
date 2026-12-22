sir-sdlc 1.0.62 — Gate 3 report — 20261222-0221-per-merge-release

**Decisions needed:** none blocking — Gate 3 asked a disposition on 13 findings in section 4, all answered before this re-render; both escalations (E1, E2) resolved with no deferred action.

## 2. Acceptance criteria

66 criteria across 4 tasks (`validate.mjs criteria`), 66 met.

- **T1** · backend · 18 criteria · 18 met
- **T2** · test · 15 criteria · 15 met
- **T3** · architecture · 12 criteria · 12 met (criterion 9 was not met at the round-1 review and met at the round-2 review, after amendment A1; all 12 met again at the round-3 review, after Gate 3 revision round 1)
- **T4** · backend · 21 criteria · 21 met (all 21 met again at the round-2 review, after Gate 3 revision round 1, a comment-only edit)

Criteria resting on a demonstration: 40 criteria in 40 rows. T3's rows are from its round-3 review, and T4's criteria 12 and 21 from its round-2 review. T4's other rows are from its round-1 review, which its round-2 review carried over: every non-comment line is equal to HEAD, by two routes, with a must-fail control.

- **T1 c3** · met · injected defect: V01-V05 = 0.1.0, 0.1.1, 0.1.3, 0.1.11, 0.1.4, exit 0, one stdout line each; injection B turned V04 red (`0.1.10`); reviewer re-ran V04 on its own fixture: `0.1.11`
- **T1 c4** · met · injected defect: V06-V10 = 0.1.0, 0.1.5, 0.1.0, 0.1.2, 0.1.7; V10 annotated (`cat-file -t` printed `tag`); injection A turned V08 red (`0.1.51`); reviewer re-ran V06, V08, V10 with the same values
- **T1 c5** · met · reviewer-reproduced: V11 `0.2.0`, V12 `1.4.1`, exit 0; reviewer reproduced both
- **T1 c6** · met · reviewer-reproduced: E01, E06, E02, E03, E04 exit 1, stdout_bytes=0, `Get-ReleaseVersion: ` line naming the `-ProjectPath` as passed; E02/E03 counts 0 and 2, E04 `1.0-beta`; reviewer reproduced E03 with a namespaced, Conditioned second element (count 2)
- **T1 c7** · met · reviewer-reproduced: E05 exit 1, 0 stdout bytes, last stderr line names `-RepositoryPath` and `exited 128`; reviewer reproduced it identically
- **T1 c14** · met · reviewer-reproduced: B1 exit 1 with `Build-Release: build number '0' ...`, env sha256 `a02723f0...` before and after; reviewer reproduced B1 with `1000000000`
- **T1 c15** · met · reviewer-reproduced: B2 on the second export: exit 1, `Get-ReleaseVersion:` line naming `0.1-beta`, `Build-Release:` line naming exit 1, no `ex2/release` afterwards, env sha256 unchanged; reviewer reproduced with `0.4-beta` on a fake root
- **T1 c16** · met · reviewer-reproduced: B3 exit 1 naming the existing zip path, zip sha256 `b4164483...` unchanged, env file the same two lines; reviewer reproduced B3 with relative `-OutputDirectory` and `-EnvironmentFile`
- **T1 c17** · met · reviewer-reproduced: python non-ASCII count 0 and 0 (control 2); `grep -c '^ '` 0 and 0; reviewer's second instrument `LC_ALL=C tr -d '\000-\177' \| wc -c` 0 for both
- **T2 c2** · met · reviewer-reproduced: reviewer's run on its own empty WorkingDirectory: exit 0, 0 stderr bytes, 19 lines; a Python parse of C1's 18 `[VE]nn` rows into `PASS <id> <desc>` plus the TOTAL line is identical to the output
- **T2 c3** · met · reviewer-reproduced: under `GIT_CONFIG_GLOBAL`=0-byte file and `GIT_CONFIG_NOSYSTEM=1`: exit 0, 18 PASS lines, last line `TOTAL PASS=18 FAIL=0`; control `git commit` printed `Author identity unknown`, exit 128
- **T2 c4** · met · reviewer-reproduced: `ls -A <wd> \| wc -l` 0 before and after the criterion 2 run and after 9 other runs; implementer's keep-copy control left 1 entry
- **T2 c5** · met · reviewer-reproduced: lines 55, 61-78 match C1 section 4's rows; V10 annotated (line 70); E05 no repository with `GIT_CEILING_DIRECTORIES` its parent (lines 180-181); `-c` identity on `commit` and `tag -a` (lines 154, 162); ceiling reproduced: real test PASS E05, the no-ceiling copy FAIL E05
- **T2 c7** · met · injected defect: D1 confined to line 105, FAIL V04 only (`0.1.10`); reviewer's last-seen-wins injection the same
- **T2 c8** · met · injected defect: D2 confined to line 104, FAIL V06 and V07 (both `0.1.6`), 16 passing
- **T2 c9** · met · injected defect: D3 confined to line 100, FAIL V08 and V09 (both `0.1.100`)
- **T2 c10** · met · injected defect: D4 confined to line 105, FAIL V04, V05, V07, V09, V10
- **T2 c11** · met · injected defect: D5 confined to line 109, FAIL V01-V12, V02 `0.1.0`
- **T2 c12** · met · injected defect: D6 lines 70 and 74, printed `0.0.0`, FAIL E02 only
- **T2 c13** · met · injected defect: D7 confined to line 91, FAIL E05 only; reviewer's line-93 injection the same
- **T2 c15** · met · reviewer-reproduced: Python non-ASCII count 0 (control 2), `grep -c '^ '` 0, `grep -c '\.sir/'` 0; CR 294, LF 294
- **T3 c1** · met · reviewer-reproduced: `head -c 21384 F \| sha256sum` printed `e2a4c9bf65d69d3a6ab8e2a34fb3f8db33def6cd866002c6469c97daba5b286e`; a copy with byte 9000 flipped printed `d28a2d96...32da`
- **T3 c2** · met · reviewer-reproduced: `tail -c +21385 \| head -c 21 \| cmp` exit 0, `+21384` control exit 1; `tr -d '\r' \| grep -n '^## ADR-'` printed exactly lines 9, 131 and `210:## ADR-003: Every Merge to main Publishes a Versioned Windows Release`
- **T3 c3** · met · reviewer-reproduced: past byte 21384, 6 lines in order: Status Accepted (6), Context (8), Decision (28), Consequences (85), Revisit condition (93), Alternatives Considered (101)
- **T3 c11** · met · reviewer-reproduced: past byte 21384 `.sir/` 0 and `release\.yml:[0-9]` 0; controls 2 over the first 21384 bytes and 1 on `x release.yml:42`
- **T3 c12** · met · reviewer-reproduced: CR 311, LF 311; last two bytes `\r \n`; lone LF 0, lone CR 0 by a Python regex count, control on `a\nb\r\nc\rd\r\n` 1 and 1
- **T4 c2** · met · reviewer-reproduced: lines 36-43 hold push/main, pull_request/main, workflow_dispatch; the grep prints 0 on the new file, 1 on `release.base.yml`
- **T4 c3** · met · reviewer-reproduced: `permissions: contents: read` at 45-46, `contents: write` at 58-59 inside windows-release, nothing after 124; non-comment `contents: write` count 1
- **T4 c4** · met · reviewer-reproduced: lines 48-51 hold exactly C1's group expression, `cancel-in-progress: false`, `queue: max`; `grep -c '^ *concurrency:'` 1
- **T4 c8** · met · reviewer-reproduced: extractor `cmp` exit 0, one-character D6 control exit 1; reviewer's awk ranges 98-105 vs 155-162 and 66-77 vs 134-144 (comments dropped) both `cmp` exit 0
- **T4 c9** · met · reviewer-reproduced: lines 115-122: tag, asset, `--target $env:GITHUB_SHA`, C1's `--title` and `--notes`, `--generate-notes`, `$LASTEXITCODE` exit; `grep -c -- --verify-tag` 0
- **T4 c10** · met · injected defect: the four invocations (102, 115-119, 150, 159) each followed by the `$LASTEXITCODE` exit; `lastexit.py` VIOLATIONS 0, control 1
- **T4 c12** · met · reviewer-reproduced: header lines 3-38 hold every C1 section 5.1 element (versioning rule and csproj path 6-14, first release 10, bump 11-13, triggers 16-18, GITHUB_TOKEN reason 19-21, no path filter 18-19, queued-order serialisation 23-24, dry run 32-34, run number 36-37); `grep -c '\.sir/'` 0, control 1
- **T4 c13** · met · reviewer-reproduced: driver read against C1 section 6.2 and conforms; base copy 6 run steps with first lines at 26, 34, 43, 60, 77, 87; new file `RUN_STEPS 9` equals the grep count 9
- **T4 c14** · met · reviewer-reproduced: `t4-fixture.log` 2708, CR/LF 227/227 for CRLF exports and 0/227 for the LF one; reviewer rebuilt the fixture: 2708 and 227/227
- **T4 c16** · met · reviewer-reproduced: reviewer's own tagged CRLF export: R5 exit 0, R6 exit 0, R7 SKIP, `RELEASE_VERSION=0.1.1`, FileVersion `0.1.1.0`, matching `t4-p2.log`
- **T4 c17** · met · reviewer-reproduced: reviewer's own export with `refs/heads/feature`: `::error::Ref 'refs/heads/feature' ...`, `STEP 5 ... exit=1`, stopped, no `release`
- **T4 c18** · met · reviewer-reproduced: `t4-p4.log` D5 exit 0, D6 exit 1, `grep -c 'error IDE0055'` 942, line 980 the `Build-Release: ... exited 1` line
- **T4 c19** · met · injected defect: `t4-p5.log` D5 exit 0, D6 exit 1, `Get-ReleaseVersion:` line naming `0.1-beta`, `ex-p5/release/publish` absent
- **T4 c21** · met · reviewer-reproduced: `tr -cd '\t' \| wc -c` 0 (control 1); CR 173, LF 173

Every criterion's row: `.sir/sessions/20261222-0221-per-merge-release/reviews/T1.md` to `T4.md`.

**Coverage**, as mapped at Gate 2, amended where an amendment changed a contract (none did), and checked at Gate 3: 10 of 13 definition-of-done rows met by their tasks' verdicts, and 8 of 8 contract rows `called` or `applied`, every prediction confirmed. Exceptions:

- **DoD11** · uncovered at Gate 2 (Q5: the orchestrator's at Gate 3) · applied after approval: the backlog edit that closes the superseded release row and appends the H1-H7 row.
- **DoD12** · uncovered at Gate 2 (Q5: the orchestrator's) · met: amendment A1 moved T3's commit after T4's, so the named command at T4's first commit `a9c9d83` printed four paths; at the tip `f06adee` the changed paths equal the five owned paths, no `packages.lock.json` changed, and the worktree status is empty.
- **DoD13** · uncovered at Gate 2 (Q5: folded into H1) · decided by human check H1, which runs on the pull request after this gate (at Gate 3, `git ls-remote --tags origin` printed no tag).

**Limits:**

- `actionlint` · not runnable: re-probed at Gate 3 at the session tip 85cbf24: which: no actionlint in (PATH), exit=1

**Human checks.** None can be made at this gate: every one needs the workflow running on GitHub, which starts only when the closeout opens the pull request. So no evidence is taken here, and Gate 3 carries all seven as one backlog row (DoD11), replacing the release row from 20261221-1903-backlog-clearing-batch ("Run the release workflow on GitHub for the first time: push a `v0.x.y` tag ..."), which this session supersedes and closes. Gate 1 named five of them (D10: the pull request dry run and the first release; D11: the zip launching with no .NET SDK, a higher version on the next release, and the NU1004 fallback). Two were added at Gate 2: H6, because `queue: max` ordering can be seen only on GitHub, and H7, because Gate 2 Q1 kept the `Check the branch` step. Nothing is launched from the worktree.

- **H1** · on the pull request, after the closeout opens it:
  1. Open the pull request's Checks and find the `Release` workflow run.
  2. Pass: GitHub accepts the file, with no validation error on `queue: max` or the concurrency group expression. `Windows x64 release dry run` succeeds, and its `Test the version computation` log ends `TOTAL PASS=18 FAIL=0`. Its `Build the release zip` log has no `NU1004`. The run has an artifact named `DungeonMaster-0.1.0-win-x64.zip`. `Windows x64 release` shows as skipped.
  3. Run `git ls-remote --tags origin` and `gh release list`: both print nothing.
  4. Fail: a validation error, a red dry run, a missing artifact, a release job that ran, or any tag or release.
- **H2** · after the merge:
  1. Run `gh run list --workflow release.yml --branch main --limit 1`: the push run for the merge commit succeeded.
  2. Run `git ls-remote --tags origin`: it prints `v0.1.0` at the merge commit's sha.
  3. Run `gh release view v0.1.0`: the title is `Dungeon Master 0.1.0 (build <n>)`, the notes start with the fixed sentence and continue with GitHub's generated notes, and `DungeonMaster-0.1.0-win-x64.zip` is attached.
- **H3** · after H2:
  1. Download the zip with `gh release download v0.1.0 --pattern '*.zip'`.
  2. In Windows Sandbox, which has no .NET SDK, unzip it anywhere and run `DungeonMaster.App.exe`.
  3. Pass: the app's window opens. Fail: a missing-runtime dialog, or no window.
- **H4** · on the next merge to `main`: `gh release view v0.1.1` exists, and its title's build number is higher than `v0.1.0`'s.
- **H5** · only if the H2 run fails: where its `Build the release zip` log shows `NU1004` naming `Microsoft.NET.ILLink.Tasks`, the runner's SDK is newer than 10.0.405. Settle `src/DungeonMaster.App/packages.lock.json` with a restore on that SDK, or pin the SDK in `global.json`.
- **H6** · two pull requests merged within one release run's duration: `gh run list --workflow release.yml --branch main` shows both push runs completed, neither cancelled, and `git ls-remote --tags origin` shows their two tags in merge order.
- **H7** · run `gh workflow run release.yml --ref <a branch other than main>`: the run fails at `Check the branch` with an `::error::` line naming the ref, and no tag is created.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · 03cd804
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · bf6fba0
- **T3** · sir-architect, then sir-reviewer · architecture · opus / opus · 3 reviews (the second after amendment A1's re-dispatch, not charged as a round; the third after Gate 3 revision round 1) · 1 round · 0 redispatches · d67aa43 (revision round 1, on 85cbf24)
- **T4** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 2 reviews (the second after Gate 3 revision round 1) · 1 round · 0 redispatches · f06adee (revision round 1, on a9c9d83, itself sir-git's `2ac28c6` with its message amended at readback and the tree unchanged)

Operations: `init-session` (sir-git, haiku), `decomposition` (sir-architect, opus), `commit-T1` to `commit-T4`, `amend-message-T4`, and `commit-T3` and `commit-T4` again for the Gate 3 revisions (sir-git, haiku).

**Amendments:** 1.

- **A1** · `manifest.json` · before: T3 `"dependsOn": []` · after: T3 `"dependsOn": ["T4"]`, so T3 is re-dispatched after T4's proofs and states their results as measured under criterion 9 (criterion text unchanged) · authorised by E2

**Change surface:** `ea1f3bc..f06adee` (`git merge-base main ci/per-merge-release` to the branch tip), 6 commits, 5 files changed, 782 insertions, 43 deletions (`git diff --stat ea1f3bc..f06adee`). The full diff is `git diff ea1f3bc..f06adee`. GitHub performs the merge after this gate, through the pull request, so there is no local merged tree to compare.

## 4. Advisory findings

Contract gaps: 2

- `.github/scripts/Build-Release.ps1:55`: step 1 uses `^[1-9][0-9]{0,8}\z` where C1 section 3 step 1 writes `$`; the two disagree only on a value with a trailing newline, which no criterion exercises and `$env:GITHUB_RUN_NUMBER` cannot produce (T1 A1) · dropped.
- `.github/workflows/release.yml:83-85`: the R5 comment's claim that GitHub ignores `env:` mappings of `GITHUB_*` names is the `ea1f3bc:36-38` text, kept verbatim as C1 section 5.1 requires; nothing in the session measured or cited it, and it does not cover D5's `RUNNER_TEMP` mapping, a `RUNNER_*` name (T4 A2, cited at `:79-81` before the Gate 3 fix) · dropped.

Correctness risks: 10

- `.github/scripts/Build-Release.ps1:121-130`: on B5 a partial zip may remain at the zip path, so a re-run fails with B3 until it is deleted; C1's B5 row requires no cleanup (T1 A2) · dropped.
- `.github/scripts/Build-Release.ps1:122`: `ZipFile.CreateFromDirectory` replaces `release.yml:78`'s `Compress-Archive`; unlike `Compress-Archive -Path publish/*`, it would add entries for empty directories; the measured publish folder has 0 (T1 A3) · dropped.
- `docs/architecture-decisions.md:271-272` and `:301` (at `85cbf24`): "no two runs compute the same version" is absolute; a run that fails before its tag, its re-run and every dry run compute a version another run also computes (T3 A2) · fixed in `d67aa43`.
- `docs/architecture-decisions.md:293` (at `85cbf24`): "a step driver that ran each job's `run:` steps in order" overstated; R1/D1, R4/D4 and R7 were not run (T3 A3) · fixed in `d67aa43`.
- `docs/architecture-decisions.md:293` (at `85cbf24`): "PATCH taken as the count of tags" was looser than D4, which counts matching tags (T3 A4) · fixed in `d67aa43`.
- `.github/workflows/release.yml:24-25` (at `85cbf24`): "two quick merges never compute the same version" overclaimed; it holds only for successful runs (T4 A1) · fixed in `f06adee`.
- `docs/architecture-decisions.md:275`: "every pull request dry run computes the version the next release will take" is false for a pull request that edits `<ApplicationDisplayVersion>`, whose dry run computes the new MAJOR.MINOR's patch, taken next only if that pull request merges next (T3 A5, from the round-3 review) · dropped.
- `docs/architecture-decisions.md:303`: "the guarantee that no merge loses its release rests on `queue: max`" is an unqualified universal read alone: a merge whose release run fails has no release until a re-run, and one queued beyond 100 pending runs is not kept (T3 A6, from the round-3 review) · dropped.
- `.github/workflows/release.yml:36-37`: "the build numbers of successive releases rise but can skip numbers" is false on a re-run, since `github.run_number` does not change when a run is re-run: a re-run of an older failed run, or of an already-released commit, releases with a lower or repeated build number (T4 A5, from the round-2 review) · carried to the backlog.
- `docs/architecture-decisions.md:287`: the same claim, "the numbers of successive releases rise but are not" consecutive; found at this gate by a search for T4 A5's claim, not filed by a reviewer, and present since `85cbf24` · carried to the backlog, in the same row as T4 A5.

Session conduct: 1

- T4's implementer report cites values from the discarded first proof run ("sha = export HEAD `962cac4...`" where every surviving proof log shows `sha=4625c7d1...`, and "first change 09:46:14", which t4-checks.log does not hold); neither affects a verdict (T4 A3) · dropped.

Test and CI concerns: 2, in `reviews/T2.md` and `reviews/T4.md`.

Cosmetics: 1, in `reviews/T1.md`.

## 5. Metrics

- **userInteractions** · 4 (Gate 1, Gate 2, the E2 escalation, and this Gate 3, whose closeout question is part of it)
- **escalationsRaised** · 2 (E1 at Gate 1, E2 in the implement phase)
- **reviewRounds** · 2, the sum of section 3's rounds: T3's and T4's Gate 3 revision round 1
