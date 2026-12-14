# Coverage

Session 20261214-1743-dungeonmaster-tests-summary-shape. `Item`, `Covering task` and `Gate 2` written at Gate 2; `End state` at Gate 3. Task criteria are cited as task (criterion numbers).

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1. Every `<summary>` in `src/DungeonMaster.Tests` in section 9 form (census `SUMBLOCKS=842 NOTFORM=0 MIDSENT=0 XMLBAD=0`) | T1-T6 (1), T7 (3) | covered | met: T1-T6 criterion 1 and T7 criterion 3 met (`reviews/T1.md` to `reviews/T7.md`) |
| DoD2. No two-sentence summary line (`COUNT 0` over `src/DungeonMaster.Tests`, `src` and each task's copy) | T1-T6 (2), T7 (4, 5) | covered | met: T1-T6 criterion 2 and T7 criteria 4, 5 met |
| DoD3. The 8 I1 lines in form (I1 0 in the 5 files, worktree and committed tip; App.UiTests I1 0; `src` I1 50) | T3 (9), T6 (9, 10), T7 (6, 7); orchestrator-run T7 (23), recorded in `reviews/T7.md` | covered | met: T3 9, T6 9 and 10, T7 6, 7 and 23 met; T7 23 re-run at Gate 3 from the main checkout, `MSYS_NO_PATHCONV=1 git show 7f402b0:<path> \| awk -f contracts/i1.awk` printed nothing for each of the 5 paths, against 2, 1, 1, 3, 1 lines at `52af12f` |
| DoD4. Every target exactly as `C1-targets.md` (shape and desc diffs against the expected files) | T1-T6 (3), T3 (9), T6 (9) | covered | met: T1-T6 criterion 3, T3 9 and T6 9 met |
| DoD5. Block content leaves `<summary>` without loss (C1 section 4.3 tag counts; D8) | T1-T6 (8) | covered | met: T1-T6 criterion 8 met |
| DoD6. Words unchanged, no non-`///` line changed, over all 418 `src` files | T1-T6 (4, 5), T7 (2) | covered | met: T1-T6 criteria 4, 5 and T7 criterion 2 met |
| DoD7. CR equals LF, LONECR=0, BOM=0 in the 64 files; LF per C1 section 4.2 | T1-T6 (6, 7) | covered | met: T1-T6 criteria 6, 7 met |
| DoD8. Tip census over `src` equals `census-expected-src.txt` | T7 (1) | covered | met: T7 criterion 1 met |
| DoD9. Description-line figures at the tip for Gate 3 (DungeonMaster.Tests `DESC=1076`, `src` `I1=50 DESC=3276`) | T7 (7, 8) | covered | met: T7 criteria 7, 8 met |
| DoD10. Fresh Debug solution build and App.UiTests build, 0 warnings and 0 errors | T7 (12, 16) | covered | met: T7 criteria 12, 16 met |
| DoD11. Suites pass with totals 1065, 238, 152 | T7 (13, 14, 15) | covered | met: T7 criteria 13, 14, 15 met |
| DoD12. Documentation builds `NON1591=0` and must-fire controls `NON1591=8` and `2` | T7 (17, 18, 19, 20) | covered | met: T7 criteria 17-20 met |
| DoD13. Session diff: the 64 numstat lines of `numstat-expected.txt` (1106 added, 1637 deleted), every `-U0` `+`/`-` line a `///` line | Orchestrator-run T7 (21, 22), after T7 and before its review, output handed to the reviewer and recorded in `reviews/T7.md` | covered | met: the orchestrator's own row, re-run at Gate 3 in the worktree at `7f402b0`: `git diff --minimal --numstat 52af12f HEAD -- src` is `cmp`-identical to `numstat-expected.txt` (exit 0; 64 lines, 1106 added, 1637 deleted); over `git diff --minimal -U0 52af12f HEAD -- src`, 0 `+`/`-` lines are not `///` and 2743 are, the filter's control printing 1 |

C1 declares no contract operation: every rule and instrument in it is a rule whose end state is `applied` (`.sir/lessons.md` lines 52 and 61). End state at Gate 3: `applied`, evidenced by the criteria runs in `reviews/T1.md` to `reviews/T7.md`.

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
