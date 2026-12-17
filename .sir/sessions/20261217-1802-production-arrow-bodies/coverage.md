# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 T1 files (9) in form, +8 lines, D4 leads joined | T1 criteria 1-11 | covered | met (T1 11/11 met, reviews/T1.md) |
| DoD2 T2 files (9) in form, +36 lines | T2 criteria 1-10 | covered | met (T2 10/10 met, reviews/T2.md) |
| DoD3 T3 files (11) in form, +23 lines (3 blank), 4 arms kept | T3 criteria 1-12 | covered | met (T3 12/12 met, reviews/T3.md) |
| DoD4 T4 file (1) in form, +29 lines (5 blank), 5 arms kept | T4 criteria 1-12 | covered | met (T4 12/12 met, reviews/T4.md) |
| DoD5 Every changed line is a listed site laid out per C1 section 1, blanks only at the 8 `B1` entries | T1 criterion 11; T2 criterion 10; T3 criteria 11, 12; T4 criteria 11, 12 | covered | met (each named criterion met) |
| DoD6 No token changes in the 210 files | T1-T4 criterion 6; T5 criterion 8 | covered | met (each named criterion met) |
| DoD7 Bytes kept in the 210 files (`fcheck-tip-expected.txt`) | T1-T4 criterion 7; T5 criterion 9 | covered | met (each named criterion met) |
| DoD8 Line structure and indentation (`shape-tip-expected.txt`, wrapind empty) | T1-T4 criteria 8, 9; T5 criteria 10, 13 | covered | met (each named criterion met) |
| DoD9 Tip `ctok.pl arrow` prints nothing over the 210 files | T1-T4 criterion 4; T5 criterion 6 | covered | met (each named criterion met) |
| DoD10 The 78 arms stay on one line | T3 criterion 10; T4 criterion 10; T1-T4 criterion 5; T5 criterion 7 | covered | met (each named criterion met) |
| DoD11 TWOARG2 prints its 3 kept lines; partwrap prints nothing | T1-T4 criterion 5; T5 criteria 11, 12 | covered | met (each named criterion met) |
| DoD12 The instruments can fail (controls; pre-edit `TOTAL PASS=5 FAIL=3`) | T1-T4 criteria 2, 3; T5 criterion 5 | covered | met (each named criterion met) |
| DoD13 No app lock; fresh solution build 0/0 | T5 criteria 1, 2 | covered | met (T5 criteria 1, 2 met) |
| DoD14 Suites 238, 1065, 152 | T5 criterion 3 | covered | met (T5 criterion 3 met) |
| DoD15 Population still the 210 files | T5 criterion 4 | covered | met (T5 criterion 4 met) |
| DoD16 Only the 30 files change, each in its own task's commit (git) | orchestrator | uncovered: no task runs git, so the row is the orchestrator's (Gate 2 D2). Before the T1-T4 reviews, the orchestrator runs `git -C C:/dm-wt/20261217-1802-production-arrow-bodies status --porcelain` and checks that every path is in the union of `files-T1.txt` to `files-T4.txt`. After T5 and before T5's review, it runs `git diff --name-only 3c7bbb3 HEAD -- src` in the worktree: sorted, it must equal the sorted 30 lines of the four lists. Per task commit, `git show --name-only --format= <commit>` must equal that task's list, with a must-fail control that swaps two lists. Recorded in `reviews/T5.md` and the Gate 3 report | met, the orchestrator's own row, run at Gate 3 by `orch/dod16.sh` in the review phase's scratch: the status check before the T1-T4 reviews is in reviews/T1.md to T4.md (30 ` M` paths, `comm -23` count 0); `git diff --name-only 3c7bbb3 style/production-arrow-bodies` printed 30 paths, all under `src`, and sorted they equal the sorted union of files-T1.txt to files-T4.txt (30 lines, 0 duplicates, `diff` exit 0); `git show --name-only --format=` per commit equals its task's list, T1 `3df11fa` 9, T2 `925d3a7` 9, T3 `fc2cfd0` 11, T4 `fd92f17` 1 (each `diff` exit 0); must-fail control, T1's commit against T2's list and T2's against T1's, `diff` exit 1 both |
| DoD17 Gate 3 removes row 41 | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's (Gate 2 D2, discussion D9). It removes row 41 once T5 criterion 6 is met. Before the edit it greps `.sir/backlog.md` for rows that borrow row 41's terms by position or subject. It counts CR and LF before and after, and runs `git diff --stat`. Recorded in `report.md` | applied after approval, then met: row 41 (2026-12-16, 20261216-1848-production-call-arguments) removed; a grep of `.sir/backlog.md` for `row 41`, `row above`, `row below`, `§7`, `=>` and `arrow` matched only row 41 itself, so no row borrowed its terms; CR 43 LF 43 before, 42/42 after the removal (`git diff --stat` 1 deletion), 44/44 after the two appends (`git diff --stat` 2 insertions, 1 deletion) |
| DoD18 Gate 3 row: dotnet-format §7 to state that switch-expression arms stay on one line | orchestrator | uncovered: the orchestrator's (Gate 2 D2, discussion D2, Gate 1 E1). The row names 78 arm lines in 5 production files and 40 in 4 test files at `3c7bbb3` (C1 section 12, `arms-base-3c7bbb3.txt`, `arms-tests-3c7bbb3.txt`). Recorded in `report.md` | applied after approval, then met: the §7 switch-arm row appended under `## Appended at Gate 3`, naming 78 arm lines in 5 production files and 40 in 4 test files at `3c7bbb3`, per file, as `orch/rowfigs.sh` re-counted them |
| DoD19 Gate 3 row: the four test projects' one-line `=>` bodies | orchestrator | uncovered: the orchestrator's (Gate 2 D2, discussion D8). The row names 249 census lines in 62 files at `3c7bbb3`, by project and by class (C1 section 12, `arrow-tests-3c7bbb3.txt`), with its own predicate. Recorded in `report.md` | applied after approval, then met: the test-project row appended, naming 249 census lines in 62 files at `3c7bbb3` by project and by class, with the census requirement in words and the sizing grep it must not be mistaken for (`git grep -c` as quoted printed 297 lines in 67 files at this gate) |
| DoD20 K1 and K2 recorded with file, base line and reason | orchestrator | uncovered: the record is spec.md's Scope itself (Gate 2 D2). Gate 3 fills this row from spec.md, T5 criterion 7 (K1) and T5 criterion 9 (the K2 file unchanged) | met, the orchestrator's own row: spec.md Scope records K1 (five files with their arm counts, base lines for two) and K2 (`DependencyInjection.cs` 179, interpolation hole, reason D5); T5 criterion 7 met (78 arms, per file 61/3/4/5/5); T5 criterion 9 met (FCHECK PASS, `DependencyInjection.cs` not in files-T1.txt to files-T4.txt) and criterion 11 met (TWOARG2 still prints `DependencyInjection.cs:179`) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation. Every
     row is an instrument or a data file of this session's contracts, with no
     repository call site, so each is a rule whose predicted end state is
     `applied`, evidenced by the runs its criteria quote (.sir/lessons.md lines
     52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `ctok.pl arrow` (C1 section 2) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: `CHECK ARROW` in every task's prove runs (T1-T4 criteria 3, 4; T5 criterion 6); prediction confirmed |
| `ctok.pl arms` (C1 section 2) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: `CHECK ARMS` (T3, T4 criterion 10; T5 criterion 7); prediction confirmed |
| `ctok.pl hash`, `partwrap`, `wrapind` (C1 section 4) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: `CHECK TOKENS`, `PARTWRAP`, `WRAPIND` (T1-T4 criteria 6, 9; T5 criteria 8, 12, 13); prediction confirmed |
| `fcheck.pl` (C1 section 5) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: `CHECK FCHECK` (T1-T4 criterion 7; T5 criterion 9); prediction confirmed |
| `shape.pl` (C1 section 5.1) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: `CHECK SHAPE` (T1-T4 criterion 8; T5 criterion 10); prediction confirmed |
| `twoarg2.pl` (C1 section 6) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: `CHECK TWOARG2` (T1-T4 criterion 5; T5 criterion 11); prediction confirmed |
| `snap.pl` and `prove.pl` (C1 section 6) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: snap and prove logs in T1-T4 criterion 3 and every tip prove; prediction confirmed |
| `controls.pl` and `controls-expected.txt` (C1 section 7) | none (C1, spec phase) | T1-T5 | covered; predicted applied | applied: controls output equal to controls-expected.txt (T1-T4 criterion 2; T5 criterion 5); prediction confirmed |
| Layout rules A1-A4, B1, K1, K2 (C1 section 1) | none (C1, spec phase) | T1-T4 | covered; predicted applied | applied: hunk-by-hunk site checks (T1 criterion 11, T2 criterion 10, T3 criteria 11, 12, T4 criteria 11, 12); prediction confirmed |
| `sites-3c7bbb3.txt` (C1 section 8.1) | none (C1, spec phase) | T1-T4 and their reviewers | covered; predicted applied | applied: read by the same site checks; prediction confirmed |
| `files-tests-3c7bbb3.txt`, `arrow-tests-3c7bbb3.txt`, `arms-tests-3c7bbb3.txt` (C1 section 12) | none (C1, spec phase) | orchestrator (DoD18, DoD19) | covered; predicted applied | applied: re-counted at Gate 3 by `orch/rowfigs.sh` (249 lines in 62 files; 40 arms in 4 files; 199 files), equal to C1 section 12; prediction confirmed |
