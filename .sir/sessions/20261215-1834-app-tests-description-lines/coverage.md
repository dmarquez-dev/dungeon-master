# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 T1 files in form | T1 criterion 1 | covered | met (T1 1 met, reviews/T1.md) |
| DoD2 T2 files in form, hidden boundary split | T2 criteria 1, 4 | covered | met (T2 1, 4 met, reviews/T2.md) |
| DoD3 T3 files in form | T3 criterion 1 | covered | met (T3 1 met, reviews/T3.md) |
| DoD4 Exactly eight kept exceptions, K5-K12 | T1 criterion 3; T2 criterion 3; T4 criterion 10 | covered (K5-K12 kept as recorded exceptions, Gate 2 D1 and D2) | met (T1 3, T2 3, T4 10 met) |
| DoD5 Rewritten lines read their targets | T1, T2, T3 criterion 2 | covered | met (T1 2, T2 2, T3 2 met) |
| DoD6 Words unchanged (DOCW, DOCN, DOCT) | T1 criteria 4, 5; T2 criteria 5, 6; T3 criteria 3, 4 | covered | met (T1 4, 5, T2 5, 6, T3 3, 4 met) |
| DoD7 Code unchanged (CODE, CODEX) | T1 criterion 6; T2 criterion 7; T3 criterion 5 | covered | met (T1 6, T2 7, T3 5 met) |
| DoD8 Bytes kept (LF, CR, LONECR, BOM, XMLBAD) | T1 criteria 7-9; T2 criteria 8-10; T3 criteria 6-8 | covered | met (T1 7-9, T2 8-10, T3 6-8 met) |
| DoD9 The instruments can fail | T1 criteria 10-20; T2 criteria 11-21; T3 criteria 9-19; T4 criterion 8 | covered | met (T1 10-20, T2 11-21, T3 9-19, T4 8 met) |
| DoD10 App.Tests census at the tip | T4 criterion 9 | covered | met (T4 9 met) |
| DoD11 src description census at the tip | T4 criterion 11 | covered | met (T4 11 met; the orchestrator's Gate 3 re-run of `desc_shape.py census` over the worktree `src` at `832604b` also diffs empty against `desc-census-expected-src.txt`, DIFFEXIT=0, base-against-expected control 58) |
| DoD12 No stray change in src | T4 criterion 12 | covered | met (T4 12 met) |
| DoD13 Only `///` lines of the 28 owned files change (git) | orchestrator | uncovered: no task runs git; the orchestrator's, per Gate 2 D3: after T4 and before T4's review it runs `git diff --minimal --numstat 6a63533 HEAD -- src` (must equal `numstat-expected.txt`) and saves `git diff --minimal -U0 6a63533 HEAD -- src` for `doc_only.py check` (must print `FILES=28 ADDED=123 DELETED=251 DOC=374 NONDOC=0`) in the worktree, hands both to T4's reviewer, and records them in `reviews/T4.md` | met, the orchestrator's row: at `832604b`, after T4 and before its review, the numstat diffed empty against `numstat-expected.txt` (NUMSTAT_DIFFEXIT=0, 28 lines, 123 added, 251 deleted; control without T3's commit 10) and `doc_only.py check` printed `FILES=28 ADDED=123 DELETED=251 DOC=374 NONDOC=0` (reviews/T4.md, reproduced by T4's reviewer); re-run by the orchestrator at Gate 3 at the same tip in the worktree: numstat NUMSTAT_DIFFEXIT=0 (control `6a63533 HEAD~1` 10), `doc_only.py check` the same line |
| DoD14 Fresh solution build 0/0 | T4 criteria 1, 2 | covered | met (T4 1, 2 met) |
| DoD15 Suites 1065, 238, 152 | T4 criteria 3-6 | covered | met (T4 3-6 met) |
| DoD16 App.Tests documentation build as at base | T4 criterion 7 | covered | met (T4 7 met) |
| DoD17 Backlog row trimmed and restated at Gate 3 | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's, per Gate 2 D4: restated from T4 criterion 11's `desc-src.txt` summed by first path segment, recorded in `report.md` | applied after approval, and applied: row 41 in `.sir/backlog.md` was rewritten in place after Gate 3's approval (trimmed to App.UnitTests and DungeonMaster.Tests at `832604b`, App.Tests recorded done at 179/0/0/8/3 with K5-K12 named beside K1-K4, E1 and E2), `git diff --stat` 1 insertion and 1 deletion, CR count 41 before and after; the orchestrator's Gate 3 census at `832604b` (equal to `desc-census-expected-src.txt`) summed by first path segment gives App.Tests 179/0/0/8/3, App.UnitTests 251/57/0/159/12, DungeonMaster.Tests 1076/139/102/372/29 (DESC/DMID/DTAB/DEND/files out), the DoD17 figures; the per-project sums total the census TOTAL (2879, 197, 102, 544, 50), and the same sum over `desc-census-base-6a63533-src.txt` totals its TOTAL (3005, 253, 162, 727, 76) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation: every
     row is an instrument in a session's contracts, with no repository call
     site, so each is a rule whose predicted end state is `applied`, evidenced by
     the runs its criteria quote (.sir/lessons.md lines 52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `desc_shape.py shape` | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 1, 3, T2 1, 3, T3 1 runs (reviews/T1.md to T3.md); prediction confirmed |
| `desc_shape.py census` (App.Tests, `src`) | none (reused, 20261210-2300-app-tests-summary-shape contracts) | T4 | covered; predicted applied | applied: T4 9, 10, 11 runs, and the orchestrator's Gate 3 re-run over `src`; prediction confirmed |
| `summary_shape.py shape` | none (reused, 20261209-1756-app-summary-docs contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 2, 4, 6-9, T2 2, 5, 7-10, T3 2, 3, 5-8 runs; prediction confirmed |
| `summary_shape.py census` (`src`) | none (reused, 20261209-1756-app-summary-docs contracts) | T4 | covered; predicted applied | applied: T4 12 run; prediction confirmed |
| `doc_tokens.py shape` and `selftest` | none (reused, 20261214-2312-production-description-lines contracts) | T1, T2, T3 | covered; predicted applied | applied: T1 5, 12, T2 6, 13, T3 4, 11 runs; prediction confirmed |
| `ctl_run.py` | none (this session's contract) | T1, T2, T3 | covered; predicted applied | applied: T1 13-20, T2 14-21, T3 12-19 runs, each `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0`; prediction confirmed |
| `docctl_tests.py` | none (this session's contract) | T4 | covered: re-run by the orchestrator at Gate 2 on a scratch copy, `TOTAL LINES=140 NON1591=10 APPSRC1591=0 APPCS1570=0`; predicted applied | applied: T4 8 run (`TOTAL LINES=140 NON1591=10 APPSRC1591=0 APPCS1570=0`); prediction confirmed |
| `doc_diag.py` | none (reused, 20261209-1756-app-summary-docs contracts) | T4 | covered; predicted applied | applied: T4 7, 8 runs; prediction confirmed |
| `doc_only.py check` | none (this session's contract) | orchestrator (DoD13, Gate 2 D3) | covered: re-run by the orchestrator at Gate 2 over a `git diff --no-index --minimal -U0` of the worktree and the applied tip, `FILES=28 ADDED=123 DELETED=251 DOC=374 NONDOC=0`; predicted applied | applied: the orchestrator's run after T4 (reviews/T4.md, selftest `SELFTEST PASS=6 FAIL=0`) and its Gate 3 re-run, each `NONDOC=0`; prediction confirmed |
| `abbrev_scan.py scan` | none (reused, 20261214-2312-production-description-lines contracts) | none (an authoring record of C1 section 5, as in the precedent; no criterion runs it) | covered: evidence for the spec Assumptions row on abbreviations; predicted applied | applied: the Gate 2 run recorded in spec.md Assumptions (`contracts/abbrev-base-6a63533.txt`); prediction confirmed |
| `C1-targets.md` (data the edits follow) | none (this session's contract) | T1, T2, T3 | covered: applied by the orchestrator's independent applier at Gate 2, `BAD=0`, tip byte-identical to the architect's in all 28 files; predicted applied | applied: T1 2, T2 2 (the reviewer's `tgtcmp.py`, `PLUS_EQUAL=True`, `MINUS_EQUAL=True`), T3 2 (the reviewer's `targets_check.py`, `HUNKS OK=18 BAD=0`) runs, each DOCX equal to the frozen fingerprint; prediction confirmed |
