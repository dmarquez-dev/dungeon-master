# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| D1 README bullet states 21x55 pixels at 1.25, 2026-12-01; unrecorded sentence gone; 2026-09-14 55x55 kept as pre-change | T1 (c1, c2, c4) | covered | met (T1 c1, c2, c4 met, reviews/T1.md round 1) |
| D2 README composition removed or labelled predicted | T1 (c3) | covered | met (T1 c3 met) |
| D3 Summary states 21 pixels at 1.25, 2026-12-01 | T1 (c6) | covered | met (T1 c6 met) |
| D4 Summary "44 at 1.0" removed or labelled derived | T1 (c7) | covered | met (T1 c7 met) |
| D5 Summary composition removed or labelled predicted | T1 (c8) | covered | met (T1 c8 met) |
| D6 Because-string: measured figure or predicted label; its "44 at 1.0" not called measured (Gate 2 D2) | T1 (c9, c10) | covered | met (T1 c9, c10 met) |
| D7 XAML comment: measured figure or predicted label | T2 (c1, c2) | covered | met (T2 c1, c2 met, reviews/T2.md round 1) |
| D8 No behaviour or code change; text only; line endings, BOM, indentation kept | T1 (c11-c13), T2 (c3-c5) | covered; the `git diff` halves of T1 c11(b), T1 c12 and T2 c4 are run by the orchestrator and handed to the reviewer at dispatch | met (T1 c11-c13, T2 c3-c5 met) |
| D9 Solution build 0/0, tests 238/1047/150, UiTests build 0/0 | T1 (c14-c16), T2 (c6, c7) | covered | met (T1 c14-c16, T2 c6, c7 met) |
| D10 No `.sir/` path or backlog citation in shipped prose | T1 (c17), T2 (c8) | covered | met (T1 c17, T2 c8 met) |
| D11 Gate 3 human Appium re-run passes and logs a size (predicted `21x55`) | orchestrator | uncovered: no task can run Appium; the orchestrator presents it as a Gate 3 human check with README sections 1-3's commands, and records the logged size line in `report.md` | met (human check H1: the user ran `dotnet test C:/dm-wt/20261202-0303-chevron-width-measurement/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~FloorExpandToggleMeasuresAtLeast23HighAndAtMost40Wide" --logger "console;verbosity=detailed"` against the worktree at 3439453; passed, `FloorExpandToggle[0] size = 21x55`) |
| D12 Measurement kept: `measurement.md`, `measurement-run.log`, `measurement-rerun.log` in the session directory | orchestrator | uncovered: written by the spec phase before Gate 2; evidence is `ls` of the session directory, recorded in `report.md` | met (orchestrator's row: `ls` of the session directory at Gate 3 lists `measurement.md`, `measurement-run.log`, `measurement-rerun.log`) |
| D13 The two closed rows removed from `.sir/backlog.md` at Gate 3 | orchestrator | uncovered: Gate 3's own edit; evidence is `git diff` of `.sir/backlog.md` in the records commit, recorded in `report.md`. Accepted as the orchestrator's at Gate 2 D4, as were D11 and D12 | met (applied after approval: `git diff --stat -- .sir/backlog.md` printed `1 file changed, 2 deletions(-)`, the two 20261112-0153-floor-name-tooltip rows "Measure the floor expand chevron's narrowed width" and "Once ... reword the three places") |
| D14 README tab-walk bullet states the measured press-3 walk (Gate 2 D1) | T1 (c18, c12) | covered | met (T1 c18, c12 met) |
| D15 README opener and 9-of-9 record true of every bullet; the toggle figure reads as its own run (Gate 2 D2) | T1 (c1, c5, c12) | covered | met (T1 c1, c5, c12 met) |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
