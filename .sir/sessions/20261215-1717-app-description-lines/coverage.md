# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 T1 files in form | T1 criterion 1 | covered | met (T1 1 met, reviews/T1.md) |
| DoD2 T2 files in form | T2 criterion 1 | covered | met (T2 1 met, reviews/T2.md) |
| DoD3 T3 files in form | T3 criterion 1 | covered | met (T3 1 met, reviews/T3.md) |
| DoD4 Exactly four kept exceptions, K1-K4 | T1 criteria 3, 4; T3 criteria 3, 4; T4 criterion 10 | covered (K1-K4 kept as recorded exceptions, Gate 2 D1) | met (T1 3, 4, T3 3, 4, T4 10 met) |
| DoD5 Rewritten lines read their targets | T1, T2, T3 criterion 2 | covered | met (T1 2, T2 2, T3 2 met) |
| DoD6 Words unchanged (DOCW, DOCN, DOCT) | T1 criteria 5, 6; T2 criteria 3, 4; T3 criteria 5, 6 | covered | met (T1 5, 6, T2 3, 4, T3 5, 6 met) |
| DoD7 Code unchanged (CODE, CODEX) | T1 criterion 7; T2 criterion 5; T3 criterion 7 | covered | met (T1 7, T2 5, T3 7 met) |
| DoD8 Bytes kept (LF, CR, LONECR, BOM, XMLBAD) | T1 criteria 8-10; T2 criteria 6-8; T3 criteria 8-10 | covered | met (T1 8-10, T2 6-8, T3 8-10 met) |
| DoD9 The instruments can fail | T1 criteria 11-21; T2 criteria 9-19; T3 criteria 11-21; T4 criterion 8 | covered | met (T1 11-21, T2 9-19, T3 11-21, T4 8 met) |
| DoD10 App census at the tip | T4 criterion 9 | covered | met (T4 9 met) |
| DoD11 src description census at the tip | T4 criterion 11 | covered | met (T4 11 met; the orchestrator's Gate 3 re-run of `desc_shape.py census` over the worktree `src` at `c7cf9f5` also diffs empty against `desc-census-expected-src.txt`, DIFFEXIT=0, base-against-expected control 78) |
| DoD12 No stray change in src | T4 criterion 12 | covered | met (T4 12 met) |
| DoD13 Only `///` lines of the 38 owned files change (git) | orchestrator | uncovered: no task runs git; the orchestrator's, per Gate 2 D2: after T4 and before T4's review it runs `git diff --minimal --numstat 97dbf47 HEAD -- src` (must equal `numstat-expected.txt`) and saves `git diff --minimal -U0 97dbf47 HEAD -- src` for `doc_only.py check` (must print `FILES=38 ADDED=246 DELETED=495 DOC=741 NONDOC=0`) in the worktree, hands both to T4's reviewer, and records them in `reviews/T4.md` | met, the orchestrator's row: at `c7cf9f5`, after T4 and before its review, the numstat diffed empty against `numstat-expected.txt` (DIFFEXIT=0, 38 lines, 246 added, 495 deleted) and `doc_only.py check` printed `FILES=38 ADDED=246 DELETED=495 DOC=741 NONDOC=0` (reviews/T4.md, consistent with T4's reviewer); re-run by the orchestrator at Gate 3 at the same tip in the worktree: numstat DIFFEXIT=0 (control against an unrelated file 457), `doc_only.py check` the same line |
| DoD14 Fresh solution build 0/0 | T4 criteria 1, 2 | covered | met (T4 1, 2 met) |
| DoD15 Suites 1065, 238, 152 | T4 criteria 3-6 | covered | met (T4 3-6 met) |
| DoD16 App documentation build as at base | T4 criterion 7 | covered | met (T4 7 met) |
| DoD17 Row 41 trimmed and restated at Gate 3 | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's, per Gate 2 D3: restated from T4 criterion 11's `desc-src.txt` summed by first path segment, recorded in `report.md` | applied after approval, and applied: row 41 in `.sir/backlog.md` was rewritten in place after Gate 3's approval (spec routing answer: carry, trim per DoD17), `git diff --stat` 1 insertion and 1 deletion, CR count 41 before and after; the orchestrator's Gate 3 census at `c7cf9f5` (equal to `desc-census-expected-src.txt`) summed by first path segment gives App 529/1/0/3/4 (K1-K4), App.Tests 305/56/60/191/29, App.UnitTests 251/57/0/159/12, DungeonMaster.Tests 1076/139/102/372/29 (DESC/DMID/DTAB/DEND/files out), the DoD17 figures; the per-project sums total the census TOTAL (3005, 253, 162, 727, 76), and the same sum over `desc-census-base-97dbf47-src.txt` totals its TOTAL (3254, 375, 171, 1101, 110) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation: every
     row is an instrument in a session's contracts, with no repository call
     site, so each is a rule whose predicted end state is `applied`, evidenced by
     the runs its criteria quote (.sir/lessons.md lines 52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `desc_shape.py shape` | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 1, 3, 4, T2 1, T3 1, 3, 4 runs (reviews/T1.md to T3.md); prediction confirmed |
| `desc_shape.py census` (App, `src`) | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T4 | covered; predicted applied | applied: T4 9, 10, 11 runs, and the orchestrator's Gate 3 re-run over `src`; prediction confirmed |
| `summary_shape.py shape` | none (reused, 20261209-1756-app-summary-docs contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 2, 5, 7-10, T2 2, 3, 5-8, T3 2, 5, 7-10 runs; prediction confirmed |
| `summary_shape.py census` (`src`) | none (reused, 20261209-1756-app-summary-docs contracts) | T4 | covered; predicted applied | applied: T4 12 run; prediction confirmed |
| `doc_tokens.py shape` and `selftest` | none (reused, 20261214-2312-production-description-lines contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 6, 13, T2 4, 11, T3 6, 13 runs; prediction confirmed |
| `ctl_run.py` | none (this session's contract) | T1, T2, T3 | covered; predicted applied | applied: T1 14-21, T2 12-19, T3 14-21 runs, each `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0`; prediction confirmed |
| `docctl_app.py` | none (this session's contract) | T4 | covered; predicted applied | applied: T4 8 run (`TOTAL LINES=108 NON1591=6 APPSRC1591=0 APPCS1570=6`); prediction confirmed |
| `doc_diag.py` | none (reused, 20261209-1756-app-summary-docs contracts) | T4 | covered; predicted applied | applied: T4 7, 8 runs; prediction confirmed |
| `doc_only.py check` | none (this session's contract) | orchestrator (DoD13, Gate 2 D2) | covered; predicted applied | applied: the orchestrator's run after T4 (reviews/T4.md, selftest `SELFTEST PASS=6 FAIL=0`) and its Gate 3 re-run, each `NONDOC=0`; prediction confirmed |
| `abbrev_scan.py scan` | none (reused, 20261214-2312-production-description-lines contracts) | orchestrator (Gate 2 Assumptions evidence) | covered: re-run by the orchestrator at Gate 2, equal to `abbrev-base-97dbf47.txt`; predicted applied | applied: the Gate 2 re-run recorded in spec.md Assumptions; prediction confirmed |
| `C1-targets.md` (data the edits follow) | none (this session's contract) | T1, T2, T3 | covered: applied by the orchestrator's independent applier at Gate 2, `BAD=0`, tip byte-identical to the architect's; predicted applied | applied: T1 2 (the reviewer's `plus_cmp.py`, `BAD=0`), T2 2, T3 2 runs, each DOCX equal to the frozen fingerprint; prediction confirmed |
