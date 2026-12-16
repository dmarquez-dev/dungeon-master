# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 T1 files (7, App/Theme part A) in form | T1 criteria 1, 2 | covered | met (T1 criteria 1, 2 met; T1 19/19 met, reviews/T1.md) |
| DoD2 T2 files (6, App/Theme part B) in form, K17 and K18 kept | T2 criteria 1, 2 | covered | met (T2 criteria 1, 2 met; T2 19/19 met, reviews/T2.md) |
| DoD3 T3 files (2, App/Accessibility) in form, DTAB 38 to 0 | T3 criteria 1, 2 | covered | met (T3 criteria 1, 2 met; T3 19/19 met, reviews/T3.md) |
| DoD4 T4 files (2, App/Layout) in form, DTAB 44 to 0 | T4 criteria 1, 2 | covered | met (T4 criteria 1, 2 met; T4 19/19 met, reviews/T4.md) |
| DoD5 T5 files (9, the rest) in form, the `ReadStoredPositionAsync` sentence whole, K20-K22 kept | T5 criteria 1-3 | covered | met (T5 criteria 1-3 met; T5 20/20 met, reviews/T5.md) |
| DoD6 Words unchanged (DOCW, DOCN, DOCT) | T1-T4 criteria 3, 4; T5 criteria 4, 5 | covered | met (all ten criteria met; reviews/T1.md-T5.md) |
| DoD7 Code unchanged (CODE, CODEX) | T1-T4 criterion 5; T5 criterion 6 | covered | met (all five criteria met; reviews/T1.md-T5.md) |
| DoD8 Bytes kept (LF as targeted, CR = LF, LONECR 0, BOM 0, XMLBAD 0) | T1-T4 criteria 6-8; T5 criteria 7-9 | covered | met (all fifteen criteria met; reviews/T1.md-T5.md) |
| DoD9 The instruments can fail (selftests; controls c1-c8 per task) | T1-T4 criteria 9-19; T5 criteria 10-20 | covered | met (all 55 criteria met, the 40 control criteria tagged injected defect; reviews/T1.md-T5.md) |
| DoD10 No app lock; fresh solution build 0/0 | T6 criteria 1, 2 | covered | met (T6 criteria 1, 2 met; reviews/T6.md) |
| DoD11 Suites 1065, 238, 152 | T6 criteria 3-6 | covered | met (T6 criteria 3-6 met; reviews/T6.md) |
| DoD12 DungeonMaster.Tests documentation build as at base, and its control fires in that project | T6 criteria 7-9 | covered | met (T6 criteria 7-9 met, 8 and 9 tagged injected defect; reviews/T6.md) |
| DoD13 DungeonMaster.Tests census at the tip; DTAB and DMID 0; DEND only K13-K22 | T6 criteria 10-12 | covered | met (T6 criteria 10-12 met, reviewer-reproduced; reviews/T6.md) |
| DoD14 src description and summary censuses at the tip (no stray change) | T6 criteria 13, 14 | covered | met (T6 criteria 13, 14 met, reviewer-reproduced; reviews/T6.md) |
| DoD15 Only the `///` lines of the 26 owned files change (git) | orchestrator | uncovered: no task runs git; the orchestrator's (Gate 2 D1): after T6 and before T6's review it runs `git diff --minimal --numstat 5085b8b HEAD -- src` in the worktree (must diff empty against `numstat-expected.txt`: 26 lines, 259 added, 482 deleted) and saves `git diff --minimal -U0 5085b8b HEAD -- src` for `doc_only.py check` (must print `FILES=26 ADDED=259 DELETED=482 DOC=741 NONDOC=0`), hands both to T6's reviewer, and records them in `reviews/T6.md`; predicted on the orchestrator's independently applied tip at Gate 2 (numstat identical, `doc_only.py check` the same line) | met (the orchestrator's own row, run again at Gate 3 in the worktree at `7b6a0a0`: the saved numstat has 26 lines and `diff --strip-trailing-cr` against `contracts/numstat-expected.txt` exits 0; `python -I -B contracts/doc_only.py check` over the saved `-U0` diff printed `FILES=26 ADDED=259 DELETED=482 DOC=741 NONDOC=0`; must-fail control, the numstat over `5085b8b 1d59011` against the same file, exits 1; the first run, after T6, is in reviews/T6.md) |
| DoD16 Kept exceptions K13-K22 recorded with their reasons, no backlog row | orchestrator | uncovered: the record is spec.md itself (Gate 2 D2), its Scope section listing K13-K22 by file, base line and reason (C1 section 5); Gate 3 fills this row from spec.md and T6 criterion 12 | met (spec.md Scope lists K13-K22 with file, base line and reason; T6 criterion 12 met, the tip's only DEND lines being those ten; Gate 3 files no backlog row for them) |
| DoD17 Backlog row 41 removed at Gate 3 | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's (Gate 2 D2): before it, `.sir/backlog.md` is grepped for rows borrowing row 41's terms by position (`the row above`, `the row below`) or subject (`description-line`, `desc_shape`, `DEND`, `DMID`, `DTAB`, `K12`, `20261210-2300`) and anything a survivor borrows is inlined in the same edit; CR and LF counted before and after, CRLF kept, checked with `git diff --stat`; the removal is justified from T6 criterion 13's tip `src` census summed by first path segment; recorded in `report.md` | met (applied after approval: the row-41 line removed from `.sir/backlog.md` by a byte-level edit, CR 42 to 41 and LF 42 to 41, CRLF kept, `git diff --stat` 1 deletion, every `##` heading kept; the grep found the terms only in row 41 itself, and `description-line` in row 42 only inside its session id `20261215-2125-app-unittests-description-lines`, so nothing is inlined; the removal is justified by T6 criteria 10-13: DungeonMaster.Tests DTAB 0, DMID 0, DEND only K13-K22, and the `src` TOTAL `DTAB=0 DEND=23 DMID=1`, every one a recorded kept exception) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation: every
     row is an instrument in a session's contracts, with no repository call
     site, so each is a rule whose predicted end state is `applied`, evidenced by
     the runs its criteria quote (.sir/lessons.md lines 52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `desc_shape.py shape` and `selftest` (reused, 20261210-2300-app-tests-summary-shape contracts) | none: a contract instrument, no repository definition site | T1-T5 | covered; predicted applied | applied, by T1-T4 criteria 1 and 9 and T5 criteria 1 and 10; prediction confirmed |
| `desc_shape.py census` (reused) | none: a contract instrument | T6 | covered; predicted applied | applied, by T6 criteria 10-13; prediction confirmed |
| `summary_shape.py shape` and `selftest` (reused, 20261209-1756-app-summary-docs contracts) | none: a contract instrument | T1-T5 | covered; predicted applied | applied, by T1-T4 criteria 2, 3, 5-8 and 10 and T5 criteria 2, 4, 6-9 and 11; prediction confirmed |
| `summary_shape.py census` (reused) | none: a contract instrument | T6 | covered; predicted applied | applied, by T6 criterion 14; prediction confirmed |
| `doc_tokens.py shape` and `selftest` (reused, 20261214-2312-production-description-lines contracts) | none: a contract instrument | T1-T5 | covered; predicted applied | applied, by T1-T4 criteria 4 and 11 and T5 criteria 5 and 12; prediction confirmed |
| `ctl_run.py` (this session) | none: a contract instrument | T1-T5 | covered; predicted applied | applied, by T1-T4 criteria 12-19 and T5 criteria 13-20, each run ending `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0`; prediction confirmed |
| `docctl_dmtests.py` (this session) | none: a contract instrument | T6 | covered; predicted applied | applied, by T6 criteria 8, 9; prediction confirmed |
| `doc_diag.py` (reused, 20261209-1756-app-summary-docs contracts) | none: a contract instrument | T6 | covered; predicted applied | applied, by T6 criteria 7, 9; prediction confirmed |
| `doc_only.py check` (this session) | none: a contract instrument | orchestrator (DoD15) | covered; predicted applied | applied, by the orchestrator's DoD15 runs (reviews/T6.md, and again at Gate 3); prediction confirmed |
| `C1-targets.md` (the data the edits follow) | none: contract data | T1-T5 | covered; predicted applied | applied, by T1-T5's edits, each reviewer comparing the diff with it (`BAD=0` or `SEQUENCE_EQUAL=True` in reviews/T1.md-T5.md); prediction confirmed |
| `abbrev_scan.py scan` (reused) and `hidden_scan.py` (this session) | none: contract instruments | none: authoring measurements backing two Assumptions rows (`abbrev-base-5085b8b.txt`, `hidden-base-5085b8b.txt`) | covered; predicted applied | applied, by the Gate 2 runs spec.md's Assumptions table records; prediction confirmed |
