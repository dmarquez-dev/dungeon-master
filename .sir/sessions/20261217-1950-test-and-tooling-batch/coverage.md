# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 one-line `=>` bodies moved, census empty over the 199 files | T2, T3, T4, T5 (criterion 4 each), T9 (criterion 8) | covered | met: T2-T5 criterion 4 met each, T9 criterion 8 met |
| DoD2 token streams equal the prime streams | T1 (criterion 3), T2-T5 (criterion 6 each), T9 (criterion 9) | covered | met: T1 criterion 3, T2-T5 criterion 6 each, T9 criterion 9 |
| DoD3 the 40 switch-expression arms and the 9 comment or string `=>` lines unchanged | T9 (criterion 10 for the arms, criterion 9 for the comment and string lines; ARMS is vacuous within T2-T5's lists, C1 section 2.2) | covered | met: T9 criteria 9 and 10 |
| DoD4 package files name AwesomeAssertions 9.6.0, not FluentAssertions | T1 (criteria 3, 7), T9 (criterion 17) | covered | met: T1 criteria 3 and 7, T9 criterion 17 |
| DoD5 no `using FluentAssertions` under src; row :39 check names one library | T1 (criteria 5, 6), T9 (criterion 16); and orchestrator: in the implement phase, after T8's commit and before T9's review, `git -C C:/dm-wt/20261217-1950-test-and-tooling-batch grep -l -E "^using FluentAssertions" -- src` (prints nothing) and `git -C C:/dm-wt/20261217-1950-test-and-tooling-batch grep -l -E "^using (Fluent\|Awesome)Assertions;" -- src \| wc -l` (142), recorded in `reviews/T9.md` | covered; git half orchestrator | met: T1 criteria 5 and 6, T9 criterion 16; git half recorded in `reviews/T9.md` after `fb3cb27`: the first `git grep` printed 0 files (control at `9c173b9`: 142), the second 142 |
| DoD6 solution 0 warnings, suites at base counts, App.UiTests builds | T1 (criteria 9-11), T9 (criteria 3-6) | covered | met: T1 criteria 9-11, T9 criteria 3-6 |
| DoD7 `.config/dotnet-tools.json` pins dotnet-ef 10.0.11, no version warning | T6 (criteria 2-8, 10), T9 (criterion 18) | covered | met: T6 criteria 2-8 and 10, T9 criterion 18 |
| DoD8 the pull-request workflow file | T6 (criteria 14, 15); its first GitHub run: orchestrator, review phase, stated at Gate 3 and read from the closeout's wait | covered; first run orchestrator | file half met: T6 criteria 14 and 15; first-run half applied after approval: the run is this session's pull request, read from the closeout wait's `checks` |
| DoD9 check passes at the tip and fails on a model change | T6 (criteria 9, 11-13), T9 (criterion 18) | covered | met: T6 criteria 9 and 11-13, T9 criterion 18 |
| DoD10 MAUIG2045 experiment recorded, edits reverted | T7 (criteria 3-8) | covered | met: T7 criteria 3-8 (6 and 7 as amended by A1) |
| DoD11 the popup comment states the finding, opt-out kept | T7 (criteria 9-12) | covered | met: T7 criteria 9-12 (OUTCOME-Z) |
| DoD12 Windows TFM first; MSB3270 reproduced and fixed under VS MSBuild | T8 (criteria 3-7) | covered | met: T8 criteria 3-7 |
| DoD13 Visual Studio build and F5 | human check at Gate 3: open the worktree's `src/DungeonMaster.sln` in Visual Studio 18 (installed: `vswhere` finds it), build the solution, set `DungeonMaster.App` as the startup project with no framework chosen by hand, press F5; predicted: no MSB3270 in the Error List and the app window opens | uncovered; routed to a human check at Gate 3 | met, by human check H1 against the worktree at `4e80773`: the first observation failed (Visual Studio restore NU1105, then NU1201 and NETSDK1005); fixed in T8 revision round 1 (`<Version>$(ApplicationDisplayVersion)</Version>`, amendment A2); re-observed by the user as Pass (no NU1105, NU1201, NETSDK1005 or MSB3270 on load or Rebuild Solution; F5 opened the window), `reviews/T8.md` criterion 12 |
| DoD14 backlog rows closed, row :40 clause, first workflow run stated | orchestrator, review phase: `.sir/backlog.md` edit at Gate 3 after a grep for rows that borrow the removed rows' terms (`.sir/lessons.md` line 80), CRLF kept; evidence in `report.md` and the records commit | uncovered; orchestrator | met after approval: `git diff --stat -- .sir/backlog.md` 2 insertions, 7 deletions; removed the rows for MAUIG2045 (2026-09-01), the has-pending-model-changes CI check and pin dotnet-ef (2026-08-18), Visual Studio (2026-11-04, H1 passed), the assertion library (2026-12-07) and the test-project arrow bodies (2026-12-17), each needle grep 0 against a control of 1; the 2026-12-15 row's CI clause now names `.github/workflows/ef-model-check.yml`; one row appended (the IDE/CLI App.Tests lock file); `CR=39 LF=39 CRLF=39 loneCR=0` |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1-C3 declare layout rules, frozen data
     and scratch-only instruments, none of them committed (.sir/lessons.md line 61),
     so each is listed as a rule whose end state is `applied`. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| rule: C1 layout A1-A7, B1, K1-K2 and `prove.pl` (scratch instrument) | T2, T3, T4, T5 | T2, T3, T4, T5, T9 | covered; predicted applied | applied, by T2-T5's edits and every `prove.pl` run their criteria and T9's quote; prediction confirmed |
| rule: C2 package edits and `aswap.pl` (scratch instrument) | T1 | T1 | covered; predicted applied | applied, by T1's commit `47a660c` and its `aswap.log`; prediction confirmed |
| rule: C3 tool manifest, workflow, EF control, MAUIG2045 legs and outcome table, TFM and PlatformTarget block | T6, T7, T8 | T6, T7, T8 | covered; predicted applied | applied, by T6 `7321cfd`, T7 `9311f7f` and T8 `fb3cb27`; prediction confirmed |
