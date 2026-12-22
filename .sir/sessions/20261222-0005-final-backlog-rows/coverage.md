# Coverage

Session `20261222-0005-final-backlog-rows`. Items are `spec.md`'s definition of done, by number. `Gate 2` is written at Gate 2; `End state` at Gate 3.

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. Line 34, csproj: Mac Catalyst `RuntimeIdentifiers` in every configuration (E5) | T3 (criteria 5, 9) | covered | met: T3 criteria 5 and 9 met (`reviews/T3.md`) |
| 2. Line 34, lock file settled at `d8cb0354...` by a restore only; unchanged by build, tests and Release build; eight other lock files unchanged | T3 (criteria 7, 11, 12, 13) | covered | met: T3 criteria 7, 11, 12 and 13 met (`reviews/T3.md`) |
| 3. Line 34, workflow: locked Publish (E7), comment `:56-60` gone (E6) | T3 (criterion 6) | covered | met: T3 criterion 6 met (`reviews/T3.md`) |
| 4. Line 34, red and green locked restore in the worktree | T3 (criteria 4, 8) | covered | met: T3 criteria 4 and 8 met (`reviews/T3.md`) |
| 5. Line 34, workflow steps on a tip export pass and on a base export fail with NU1004 | T4 (criteria 5-8); exports by the orchestrator before dispatch | covered | met: T4 criteria 5-8 met (`reviews/T4.md`) |
| 6. Whole tree: `--no-incremental` build 0 warnings 0 errors; 1085, 281, 157 pass | T3 (criteria 9, 10) | covered | met: T3 criteria 9 and 10 met (`reviews/T3.md`) |
| 7. Line 33, palette comment reworded (E1); `216px` gone; nothing else changes | T1 (criteria 3-6) | covered | met: T1 criteria 3-6 met (`reviews/T1.md`) |
| 8. Line 28, `MASTER-158` DELIBERATELY UNCHANGED (E2), 11 separators | T2 (criterion 6) | covered | met: T2 criterion 6 met (`reviews/T2.md`) |
| 9. Line 28, `UIKIT-027` AMENDED block (E4); bold-parity guard passes and fails under injection | T2 (criteria 4, 7-10) | covered | met: T2 criteria 4 and 7-10 met (`reviews/T2.md`) |
| 10. Line 10, `MASTER-176` AMENDED note (E3), still done | T2 (criterion 6) | covered | met: T2 criterion 6 met (`reviews/T2.md`) |
| 11. Line 11, H1: `FloorNameLabel` width recorded in `measurements.md` | orchestrator | orchestrator: Gate 3 human check; evidence site `measurements.md` in this session directory; predicted about 93 DIU (80-105) | met by human check H1: 209 px at 125%, 167 DIU, read with Inspect (`C:/Program Files (x86)/Windows Kits/10/bin/10.0.26100.0/x64/inspect.exe`) on the worktree Release exe, recorded in `measurements.md`; prediction refuted (outside 80-105 on the confirmed element) |
| 12. Line 12, H2: three Release-build actions profiled, recorded in `measurements.md`, each with an entry verdict | orchestrator | orchestrator: Gate 3 human check; evidence site `measurements.md`; Release build from T3 criterion 12 | not met: H2 not taken; the user observed no lag and dropped the profiling at Gate 3, recorded in `measurements.md` |
| 13. Backlog edit at Gate 3: six rows removed, line 32 reworded, carries appended | orchestrator | orchestrator: Gate 3 edit of `.sir/backlog.md`; evidence the diff of that file in the records commit, recorded in `report.md` | met after approval: six rows removed (drag-handle tab stop, floor-name DIU, Release stalls on the user's Gate 3 drop, MASTER-158, palette comment, locked release restore), the first-release-run row reworded, nothing appended; `git diff --stat -- .sir/backlog.md` printed 1 insertion, 7 deletions, 28 CRLF lines from 34 |
| 14. Clean trees at Gate 3; lock-file drift settled or carried | orchestrator | orchestrator: `git -C <worktree> status --short` before Gate 3 and `git status --short` in the main checkout after the merge, recorded in `report.md` | applied after approval: worktree half measured at Gate 3, `git -C C:/dm-wt/20261222-0005-final-backlog-rows status --short` printed nothing, exit 0, so no lock-file drift; the main-checkout half is read after `settle` |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| E1 (`contracts/edits.md`) | T1 | T1 | covered; rule, predicted `applied` | applied by T1 in `23a469c` (T1 criterion 5, `EDIT E1 OLD=0 NEW=1`); prediction confirmed |
| E2, E3, E4 (`contracts/edits.md`) | T2 | T2 | covered; rule, predicted `applied` | applied by T2 in `2f07fed` (T2 criteria 6 and 7, `EDIT E2`, `E3`, `E4` `NEW=1`); prediction confirmed |
| E5, E6, E7 (`contracts/edits.md`) | T3 | T3 | covered; rule, predicted `applied` | applied by T3 in `e5e136e` (T3 criteria 5 and 6, `EDIT E5`, `E6`, `E7` `NEW=1`); prediction confirmed |
| `fbr_check.py` `check` and `selftest` | | T1, T2, T3, T4 | covered; scratch-run instrument, predicted `applied` | applied: `SELFTEST PASS=14 FAIL=0` in T1, T2, T3 and T4 (criteria 2, 2, 3, 3), and every task's `check` lines; prediction confirmed |
| `runsteps.py` `run` and `selftest` | | T4 | covered; scratch-run instrument, predicted `applied` | applied: `SELFTEST PASS=5 FAIL=0` and the tip and base runs (T4 criteria 3, 5, 8); prediction confirmed |
| `lock.diff` (C1 section 4) | | T3 | covered; predicted `applied` | applied: the App lock file's added lines equal `lock.diff`'s, `cmp` exit 0 (T3 criterion 7); prediction confirmed |
| The csproj runtime-identifier setting (C1 section 2) | T3 | T4 (export restore and publish); the release workflow via line 32 | covered; predicted `applied` | applied: the tip export's locked Publish passes and the base's fails NU1004 (T4 criteria 5 and 8); the workflow half waits on the first tag run, backlog row reworded at this gate; prediction confirmed |
| C1 section 8 facts for H2 | | orchestrator (Gate 3 recipe) | covered; predicted `applied` | applied: the Gate 3 H2 recipe names the Release exe C1 section 8 gives, present in the worktree at 17:21 local; prediction confirmed |
| The bold-parity guard (C2 section 6) | | T2 (criteria 9, 10), T3 (criterion 10) | covered; predicted `applied` | applied: passes 10 of 10 and fails 1 under injection (T2 criteria 9 and 10), and inside the full test run (T3 criterion 10); prediction confirmed |
