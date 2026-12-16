# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 T1 files in form, hidden boundary split | T1 criteria 1, 3 | covered | met (T1 1, 3 met, reviews/T1.md) |
| DoD2 T2 files in form | T2 criterion 1 | covered | met (T2 1 met, reviews/T2.md) |
| DoD3 T3 files in form | T3 criterion 1 | covered | met (T3 1 met, reviews/T3.md) |
| DoD4 No kept exception in App.UnitTests | T1, T2, T3 criterion 1; T4 criterion 10 | covered | met (T1 1, T2 1, T3 1, T4 10 met) |
| DoD5 Rewritten lines read their targets | T1, T2, T3 criterion 2 | covered | met (T1 2, T2 2, T3 2 met) |
| DoD6 Words unchanged (DOCW, DOCN, DOCT) | T1 criteria 4, 5; T2 criteria 3, 4; T3 criteria 3, 4 | covered | met (T1 4, 5, T2 3, 4, T3 3, 4 met) |
| DoD7 Code unchanged (CODE, CODEX) | T1 criterion 6; T2 criterion 5; T3 criterion 5 | covered | met (T1 6, T2 5, T3 5 met) |
| DoD8 Bytes kept (LF, CR, LONECR, BOM, XMLBAD) | T1 criteria 7-9; T2 criteria 6-8; T3 criteria 6-8 | covered | met (T1 7-9, T2 6-8, T3 6-8 met) |
| DoD9 The instruments can fail | T1 criteria 10-20; T2 criteria 9-19; T3 criteria 9-19; T4 criterion 8 | covered | met (T1 10-20, T2 9-19, T3 9-19, T4 8 met) |
| DoD10 App.UnitTests census at the tip | T4 criterion 9 | covered | met (T4 9 met) |
| DoD11 src description census at the tip | T4 criterion 11 | covered | met (T4 11 met; the orchestrator's Gate 3 re-run of `desc_shape.py census` over the worktree `src` at `3a2a6de` also diffs empty against `desc-census-expected-src.txt`, DIFFEXIT=0, base-against-tip control 26) |
| DoD12 No stray change in src | T4 criterion 12 | covered | met (T4 12 met) |
| DoD13 Only `///` lines of the 12 owned files change (git) | orchestrator | uncovered: no task runs git; the orchestrator's (Gate 2 D1): after T4 and before T4's review it runs `git diff --minimal --numstat 74fa99c HEAD -- src` in the worktree (must diff empty against `numstat-expected.txt`) and saves `git diff --minimal -U0 74fa99c HEAD -- src` for `doc_only.py check` (must print `FILES=12 ADDED=105 DELETED=206 DOC=311 NONDOC=0`), hands both to T4's reviewer, and records them in `reviews/T4.md` | met, the orchestrator's row: at `3a2a6de`, after T4 and before its review, the numstat diffed empty against `numstat-expected.txt` (NUMSTAT_DIFFEXIT=0, 12 lines, 105 added, 206 deleted; control `74fa99c HEAD~1` 4) and `doc_only.py check` printed `FILES=12 ADDED=105 DELETED=206 DOC=311 NONDOC=0` (reviews/T4.md, checked by T4's reviewer); re-run by the orchestrator at Gate 3 at the same tip in the worktree (`git status --short` empty): NUMSTAT_DIFFEXIT=0, control 4, `doc_only.py check` the same line |
| DoD14 Fresh solution build 0/0 | T4 criteria 1, 2 | covered | met (T4 1, 2 met; criterion 2's `--no-incremental` rests on T4's report and the 29.10 s elapsed time, advisory A1) |
| DoD15 Suites 1065, 238, 152 | T4 criteria 3-6 | covered | met (T4 3-6 met) |
| DoD16 App.UnitTests documentation build as at base | T4 criterion 7 | covered | met (T4 7 met) |
| DoD17 Backlog row 41 trimmed and restated at Gate 3 | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's (Gate 2 D2): restated from T4 criterion 11's `desc-src.txt` summed by first path segment, CRLF kept and checked with `git diff --stat`, recorded in `report.md` | applied after approval, and applied: row 41 in `.sir/backlog.md` was rewritten in place after Gate 3's approval (trimmed to DungeonMaster.Tests at `3a2a6de`, App.UnitTests recorded done at 150/0/0/0/0 with no kept exception), `git diff --stat` 2 insertions and 1 deletion with R1's append, CR count 41 before and 42 after, equal to the LF count; the figures it restates are reproduced at Gate 3: the orchestrator's census of the worktree `src` at `3a2a6de` (equal to `desc-census-expected-src.txt`) summed by first path segment gives App.UnitTests 150/0/0/0/0 and DungeonMaster.Tests 1076/139/102/372/29 (DESC/DMID/DTAB/DEND/files out), the per-project sums totalling the census TOTAL (2778, 140, 102, 385, 38), and the same sum over `desc-census-base-74fa99c-src.txt` totals its TOTAL (2879, 197, 102, 544, 50) |
| DoD18 Row R1 appended at Gate 3 | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's (Gate 2 D2): R1's facts re-read at the Gate 3 base, appended as discussion.md D10 gives it, recorded in `report.md` | applied after approval, and applied: R1 appended as `.sir/backlog.md`'s last line, under `## Appended at Gate 3`, its words as discussion.md D10 gives them with the code spans discussion.md line 34 names, CRLF-terminated by a byte-level append; R1's facts re-read at the Gate 3 base `origin/main` = `main` = `74fa99c`: `git tag --list` prints nothing, `git ls-tree -d --name-only origin/main .github` prints nothing (control `src` prints `src`), and `DungeonMaster.App.csproj` holds `TargetFrameworks` at `:9`, `ApplicationDisplayVersion` `0.1.0` at `:79`, `ApplicationVersion` `1` at `:80` and `WindowsPackageType` `None` at `:83` (`git show origin/main:<path> \| grep -n`): nothing moved |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation: every
     row is an instrument in a session's contracts, with no repository call
     site, so each is a rule whose predicted end state is `applied`, evidenced by
     the runs its criteria quote (.sir/lessons.md lines 52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `desc_shape.py shape` and `selftest` (reused) | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 1, 10, T2 1, 9, T3 1, 9 runs (reviews/T1.md to T3.md); prediction confirmed |
| `desc_shape.py census` (reused) | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T4 | covered; predicted applied | applied: T4 9, 10, 11 runs, and the orchestrator's Gate 3 re-run over `src`; prediction confirmed |
| `summary_shape.py shape` and `selftest` (reused) | none (reused, 20261209-1756-app-summary-docs contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 2, 4, 6-9, 11, T2 2, 3, 5-8, 10, T3 2, 3, 5-8, 10 runs; prediction confirmed |
| `summary_shape.py census` (reused) | none (reused, 20261209-1756-app-summary-docs contracts) | T4 | covered; predicted applied | applied: T4 12 run; prediction confirmed |
| `doc_tokens.py shape` and `selftest` (reused) | none (reused, 20261214-2312-production-description-lines contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 5, 12, T2 4, 11, T3 4, 11 runs; prediction confirmed |
| `ctl_run.py` (this session) | none (this session's contract) | T1, T2, T3 | covered; predicted applied | applied: T1 13-20, T2 12-19, T3 12-19 runs, each `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0`; prediction confirmed |
| `docctl_unittests.py` (this session) | none (this session's contract) | T4 | covered; predicted applied | applied: T4 8 run (`TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=0`); prediction confirmed |
| `doc_diag.py` (reused) | none (reused, 20261209-1756-app-summary-docs contracts) | T4 | covered; predicted applied | applied: T4 7, 8 runs; prediction confirmed |
| `doc_only.py check` (this session) | none (this session's contract) | orchestrator (DoD13) | covered; predicted applied | applied: the orchestrator's run after T4 (reviews/T4.md, selftest `SELFTEST PASS=6 FAIL=0`) and its Gate 3 re-run, each `NONDOC=0`; prediction confirmed |
| `C1-targets.md` (the data the edits follow) | none (this session's contract) | T1, T2, T3 | covered; predicted applied | applied: T1 2, T2 2, T3 2 runs, each DOCX equal to the frozen fingerprint (T3's reviewer also compared all 22 `+` lines byte for byte, `BAD 0`); prediction confirmed |
| `abbrev_scan.py scan` (reused) | none (reused, 20261214-2312-production-description-lines contracts) | none: an authoring measurement backing the Assumptions row, run at Gate 2 (`abbrev-base-74fa99c.txt`) | covered; predicted applied | applied: the Gate 2 run recorded in spec.md Assumptions (`contracts/abbrev-base-74fa99c.txt`); prediction confirmed |
