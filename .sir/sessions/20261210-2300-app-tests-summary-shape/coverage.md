# Coverage

Session 20261210-2300-app-tests-summary-shape. `Item`, `Covering task` and `Gate 2` written at Gate 2; `End state` at Gate 3.

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1. Every App.Tests `<summary>` in section 9 form (census `SUMBLOCKS=239 NOTFORM=0 MIDSENT=0 XMLBAD=0`) | T1 (1), T2 (1), T4 (3) | covered | met: T1 1, T2 1 and T4 3 met (`reviews/T1.md`, `reviews/T2.md`, `reviews/T4.md`) |
| DoD2. No two-sentence summary line in App.Tests (`COUNT 0`; `COUNT 325` over `src`) | T1 (2), T2 (2), T4 (4, 5) | covered | met: T1 2, T2 2, T4 4 and 5 met |
| DoD3. No one-space description line in App.UiTests (line 44's `git grep` 0; `desc_shape.py census` `ONESPACE=0 I1=4 DESC=149 DTAB=4 DEND=4 DMID=1`) | T3 (1, 2), T4 (8); orchestrator (T4 criterion 23, line 44's `git grep` at the tip, recorded in `reviews/T4.md`) | covered | met: T3 1 and 2, T4 8 and 23 met; orchestrator's re-run at Gate 3 in the worktree, `git grep -hE '^[[:space:]]*/// [^<[:space:]]' HEAD -- 'src/DungeonMaster.App.UiTests/*.cs' \| wc -l` printed 0 at `51cfcbb` (control: the same at `02972d6` printed 129) |
| DoD4. Every target exactly as C1 section 3 (shape and desc diffs against the expected files) | T1 (3), T2 (3), T3 (1, 3) | covered | met: T1 3, T2 3, T3 1 and 3 met |
| DoD5. The two `<para>` blocks move into a new `<remarks>` (D8) | T1 (8) | covered | met: T1 8 met |
| DoD6. Words unchanged, no non-`///` line changed, over all 418 `src` files | T1 (4, 5), T2 (4, 5), T3 (4, 5), T4 (2) | covered | met: T1 4 and 5, T2 4 and 5, T3 4 and 5, T4 2 met |
| DoD7. CR equals LF, LONECR=0, BOM=0 in the 38 files; LF net -68, -77, -58 | T1 (6, 7), T2 (6, 7), T3 (6, 7) | covered | met: T1 6 and 7, T2 6 and 7, T3 6 and 7 met |
| DoD8. Tip census over `src` equals `census-expected-src.txt` | T4 (1) | covered | met: T4 1 met |
| DoD9. DungeonMaster.Tests figures for Gate 3 (`NOTFORM=345 FILESNOTFORM=55`, `COUNT 325`) | T4 (6, 7) | covered | met: T4 6 and 7 met |
| DoD10. Fresh Debug solution build and App.UiTests build, 0 warnings and 0 errors | T4 (12, 16) | covered | met: T4 12 and 16 met |
| DoD11. Suites pass with totals 1065, 238, 152 | T4 (13, 14, 15) | covered | met: T4 13, 14 and 15 met |
| DoD12. Documentation builds `NON1591=0` and must-fire controls `NON1591=6` and `2` | T4 (17, 18, 19, 20) | covered | met: T4 17, 18, 19 and 20 met |
| DoD13. Session diff: C1 section 8's 38 numstat lines (284 added, 487 deleted), every `-U0` `+`/`-` line a `///` line | orchestrator (T4 criteria 21 and 22: no task runs git; the orchestrator runs `git diff --minimal --numstat 02972d6 HEAD -- src` and `git diff --minimal -U0 02972d6 HEAD -- src` in the worktree after T4 and hands both outputs to T4's reviewer; recorded in `reviews/T4.md`) | uncovered; Gate 2 D13: the orchestrator's (no task can run git), evidence as named in the covering cell | met, the orchestrator's own row, re-run at Gate 3 in the worktree at `51cfcbb`: `git diff --minimal --numstat 02972d6 HEAD -- src` printed 38 lines summing to 284 added and 487 deleted, and `diff --strip-trailing-cr` against C1 lines 2338-2375 exited 0 (control: KeyChordTests `2 1` changed to `2 2` exited 1); over `git diff --minimal -U0 02972d6 HEAD -- src`, 771 `+`/`-` lines outside the file headers, of which `grep -cvE '^[+-][[:space:]]*///'` counted 0 (control: a fed `-<TAB>public class X` line counted 1); T4 21 and 22 met in `reviews/T4.md` |

No contract declares an operation: every rule and instrument in C1 (`summary_shape.py`, `sentence_lines.py`, `desc_shape.py`, `doc_diag.py`, rules R1-R10 and W1) is a rule whose end state is `applied`, evidenced by the runs the criteria quote.

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
