# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. The switch selects the path, name case-insensitive | T1 (A8, A9) | covered | met (T1 A8, A9 met; T1 24/24 met) |
| 2. No switch gives the default; element 0 never read | T1 (A6, A7) | covered | met (T1 A6, A7 met) |
| 3. A malformed switch throws, never falls back | T1 (A10-A16) | covered | met (T1 A10-A16 met) |
| 4. The override still wins; arguments not read when it is set | T1 (A4, A5, A24) | covered | met (T1 A4, A5, A24 met) |
| 5. Override docs describe the launch route, still not an environment variable | T1 (A18, A19) | covered | met (T1 A18, A19 met) |
| 6. CreateMauiApp selects through one Select call | T1 (A17) | covered | met (T1 A17 met) |
| 7. Open passes a per-session temp database as appium:appArguments | T2 (B1, B2, B6, B8) | covered | met (T2 B1, B2, B6, B8 met; T2 23/23 met) |
| 8. Describe and Capabilities report it | T2 (B3, B13) | covered | met (T2 B3, B13 met) |
| 9. Dispose deletes the database and side files, nothing else, never outside the root | T2 (B4, B9-B12) | covered | met (T2 B4, B9-B12 met) |
| 10. README no longer says the real database | T2 (B15) | covered | met (T2 B15 met) |
| 11. Solution build 0/0, solution tests pass, UiTests build 0/0 | T1 (A23, A24), T2 (B18, B22, B23) | covered | met (T1 A23, A24 and T2 B18, B22, B23 met, all reviewer-reproduced) |
| 12. Human check: real database unchanged, Describe shows the temp path, no directory left | orchestrator | uncovered: orchestrator's (Gate 2 D3), a human check at Gate 3 as decided at Gate 1; no Appium server in this session. Needs: the app built (README section 1), `appium --address 127.0.0.1 --port 4723` running (README section 2), one fact run with `--logger "console;verbosity=detailed"`, and `Get-FileHash` plus `LastWriteTime` of the real database before and after. Recorded in report.md | met: human check H1 passed at Gate 3, run against the session worktree `C:/dm-wt/20261201-1934-uitests-database-redirect` at d89264b with the report's H1 steps (`dotnet test ...DungeonMaster.App.UiTests.csproj --filter "FullyQualifiedName~ASessionOpensAndTheDungeonListPageIsReachable" --logger "console;verbosity=detailed"`, `Get-FileHash` and `LastWriteTime` of the real database before and after) |
| 13. Backlog row :25 removed, :26 and :27 kept | orchestrator | uncovered: orchestrator's at Gate 3 (Gate 2 D3), decided at Gate 1. Evidence: `grep -c -F "Give the out-of-process Appium layer a database redirect" .sir/backlog.md` prints 0 (1 at df6074b, line 25), recorded in report.md | met after approval: `grep -c -F "Give the out-of-process Appium layer a database redirect" .sir/backlog.md` prints 0; the display-scale row and the drag-handle ratchet row both remain (`grep -c "2026-09-11-make-the-floor-sidebar-operable Make the Appium size\\|Run the drag-handle Appium ratchet" .sir/backlog.md` prints 2) |
| 14. Parity fact fails on switch drift and on a missing declaration | T2 (B19, B20, B21) | covered (added by Gate 2 D1) | met (T2 B19 met on its text as amended by A1; B20, B21 met) |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| O1 `--database-path` switch protocol (C1 section 1) | T1 | T2 (`AppSession.Open` through `DatabaseArguments`) | covered; defined by T1's `DatabasePathSelection.Select` | applied: written by `AppSession.Open` (`src/DungeonMaster.App.UiTests/AppSession.cs:226`, `appium:appArguments` = `DatabaseArguments(databasePath)`), read by `DatabasePathSelection.Select` from `src/DungeonMaster.App/MauiProgram.cs:126`; a protocol, so no call site to search |
| O2 `DatabasePathSelection.SwitchName` (C1 section 2) | T1 | T2 (`AppSessionSwitchParityTests`, a test-project consumer) | covered (added by Gate 2 D1) | called (test seam): `src/DungeonMaster.App.UnitTests/AppSessionSwitchParityTests.cs:64`; whole-word search of the diff and then the repository at `d89264b` found only the definition file, T1's tests and two doc-comment mentions (`AppSession.cs:37`, `MauiProgram.cs:21`) |
