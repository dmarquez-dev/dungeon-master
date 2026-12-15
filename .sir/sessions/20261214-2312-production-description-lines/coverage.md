# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 App.Core in form | T1 criteria 1, 3 | covered | met (T1 1, 3 met, reviews/T1.md) |
| DoD2 Application and Domain in form | T2 criteria 1, 2, 5, 6 | covered | met (T2 1, 2, 5, 6 met, reviews/T2.md) |
| DoD3 Exactly two kept exceptions, E1 and E2 | T1 criterion 4; T3 criterion 15 | covered | met (T1 4, T3 15 met) |
| DoD4 Rewritten lines read their targets | T1 criterion 2; T2 criteria 3, 4 | covered | met (T1 2, T2 3, 4 met) |
| DoD5 Words unchanged (DOCW, DOCN, DOCT) | T1 criteria 5, 6; T2 criteria 7, 8 | covered | met (T1 5, 6, T2 7, 8 met) |
| DoD6 Code unchanged (CODE, CODEX) | T1 criterion 7; T2 criterion 9 | covered | met (T1 7, T2 9 met) |
| DoD7 Bytes kept (LF, CR, LONECR, BOM, XMLBAD) | T1 criteria 8-10; T2 criteria 10-12 | covered | met (T1 8-10, T2 10-12 met) |
| DoD8 The instruments can fail | T1 criteria 11-21; T2 criteria 13-23; T3 criterion 12 | covered | met (T1 11-21, T2 13-23, T3 12 met) |
| DoD9 src description census at the tip | T3 criterion 13 | covered | met (T3 13 met; the orchestrator's Gate 3 re-run of the same census at `57f09ef` also diffs empty against `desc-census-expected-src.txt`, DIFFEXIT=0) |
| DoD10 No stray change in src | T3 criterion 14 | covered | met (T3 14 met) |
| DoD11 Only `///` lines of the 24 owned files change (git) | orchestrator | uncovered: no task runs git; the orchestrator's, by Gate 2 D2: after T3 and before T3's review it runs `git diff --minimal --numstat 422d022 HEAD -- src` (must equal `numstat-expected.txt`) and `git diff --minimal -U0 422d022 HEAD -- src` (every `+`/`-` line a `///` line) in the worktree, hands both to T3's reviewer, and records them in `reviews/T3.md` | met, the orchestrator's row: at `57f09ef`, after T3 and before its review, `git diff --minimal --numstat 422d022 HEAD -- src` printed 24 lines, 178 added and 225 deleted, equal to `numstat-expected.txt` (diff exit 0), and the `-U0` diff gave `CHANGED=403 SLASH=403 OTHER=0` (reviews/T3.md, re-run by T3's reviewer); re-run by the orchestrator at Gate 3 at the same tip, numstat diff exit 0 |
| DoD12 Fresh solution build and App.UiTests build 0/0 | T3 criteria 1, 2, 7 | covered | met (T3 1, 2, 7 met) |
| DoD13 Suites 1065, 238, 152 | T3 criteria 3-6 | covered | met (T3 3-6 met) |
| DoD14 Four documentation builds as at base | T3 criteria 8-11 | covered | met (T3 8-11 met) |
| DoD15 Row 41 trimmed and restated at Gate 3 | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's, by Gate 2 D2: restated from T3 criterion 13's `desc-src.txt` summed by first path segment, recorded in `report.md` | applied after approval: the orchestrator's Gate 3 census at `57f09ef` (equal to `desc-census-expected-src.txt`) summed by first path segment gives App 778/123/9/377/38, App.Tests 305/56/60/191/29, App.UnitTests 251/57/0/159/12, DungeonMaster.Tests 1076/139/102/372/29 (DESC/DMID/DTAB/DEND/files out), the DoD15 figures; the per-project sums total the census TOTAL (3254, 375, 171, 1101, 110) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation: every
     row is an instrument in the session's contracts, with no repository call
     site, so each is a rule whose predicted end state is `applied`, evidenced by
     the runs its criteria quote (.sir/lessons.md lines 52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `desc_shape.py shape` | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T1, T2 | covered; predicted applied | applied: T1 1, T2 1, 2 runs (reviews/T1.md, T2.md); prediction confirmed |
| `desc_shape.py census` (per project, `src`) | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 3, T2 5, 6, T3 13, 15 runs, and the orchestrator's Gate 3 re-run; prediction confirmed |
| `summary_shape.py shape` | none (reused, 20261209-1756-app-summary-docs contracts) | T1, T2 | covered; predicted applied | applied: T1 2, T2 3, 4 runs; prediction confirmed |
| `summary_shape.py census` (`src`) | none (reused, 20261209-1756-app-summary-docs contracts) | T3 | covered; predicted applied | applied: T3 14 run; prediction confirmed |
| `doc_tokens.py shape` and `selftest` | none (this session's contract) | T1, T2 | covered; predicted applied | applied: T1 6, 13, T2 8, 15 runs; prediction confirmed |
| `ctl_run.py` | none (this session's contract) | T1, T2 | covered; predicted applied | applied: T1 14-21, T2 16-23 runs, each `CONTROLS TIP=MATCH MATCH=8`; prediction confirmed |
| `docctl.py` | none (this session's contract) | T3 | covered; predicted applied | applied: T3 12 run (`TOTAL LINES=80 NON1591=6 APPSRC1591=0 APPCS1570=2`); prediction confirmed |
| `doc_diag.py` | none (reused, 20261209-1756-app-summary-docs contracts) | T3 | covered; predicted applied | applied: T3 8-12 runs; prediction confirmed |
| `abbrev_scan.py scan` | none (this session's contract) | orchestrator (Gate 2 Assumptions evidence) | covered: re-run by the orchestrator at Gate 2, the same 44 suspects as `abbrev-base-422d022.txt`; predicted applied | applied: the Gate 2 re-run recorded in spec.md Assumptions; prediction confirmed |
| `C1-targets.md` (data the edits follow) | none (this session's contract) | T1, T2 | covered; predicted applied | applied: T1 2 (the reviewer's independent applier, `BAD 0`), T2 3, 4 runs; prediction confirmed |
