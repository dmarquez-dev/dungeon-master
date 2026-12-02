# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| D1 two ids on the popup, no other | T1 c1-c3, c6 | covered | met (T1 7/7 met, reviews/T1.md) |
| D2 no user-visible change | T1 c4 (popup diff); orchestrator for "no other `src/DungeonMaster.App` file changes": `git diff --name-only <base>..<tip> -- src/DungeonMaster.App` prints only the popup path, recorded in report.md | covered (half orchestrator, approved at Gate 2) | met: T1 c4 met; orchestrator ran `git diff --name-only 996513b..e43017c -- src/DungeonMaster.App`, which printed only `src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml` |
| D3 nine facts reach a floor through the UI | T2 c8-c10; T3 c10 | covered | met (T2 c8-c10, T3 c10; runtime by human check H1: the user's re-run at 656f8cf of `dotnet test C:/dm-wt/20261202-0007-floor-sidebar-test-dungeon/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --filter "FullyQualifiedName~FloorSidebarAutomationTests" --logger "console;verbosity=detailed"` passed 9 of 9) |
| D4 fresh launch, facts untouched | T2 c10, c12 | covered | met (T2 c10, c12) |
| D5 Open(string), EndKeepingDatabase, refusals | T2 c1-c7 | covered | met (T2 c1-c7; 17/17 server-free cases) |
| D6 seeded database deleted on every path | T2 c11 | covered | met (T2 c11; H1 re-run left no `<guid>` folder, read by the orchestrator under %TEMP%; the one folder there dates from the cancelled first run) |
| D7 in-solution parity guard | T3 c1-c4 | covered | met (T3 c1-c4, three injections red, k = 2) |
| D8 README and ownership sentences | T2 c13, c15-c18 | covered | met (T2 c13, c15-c18; c16 as amended at Gate 3, A1 under E1) |
| D9 gates | T1 c7; T2 c7, c19; T3 c7-c9 | covered | met (T3 c7-c9: sln 0/0; tests 238 + 1047 + 150, Failed 0; UiTests 0/0; filter 17/17) |
| D10 Gate 3 human check, whole class | T2 c22-c23 (human) | covered | met by human check H1 (re-run at 656f8cf, 9 of 9; first run at 31f567d failed 4 of 4 in the seed and was fixed in T2 revision round 1) |
| D11 backlog row removed at Gate 3 | orchestrator: the Gate 3 edit to `.sir/backlog.md`, recorded in report.md | uncovered, orchestrator (approved at Gate 2) | met after approval: the Gate 3 backlog edit removed row `2026-12-01 20261201-1934-uitests-database-redirect`; the display-scale and chevron-width rows stay (re-anchored), the drag-handle row was also removed by the Gate 3 spec-routing answer |
| D12 only-route remark corrected | T2 c24 | covered (added by Gate 2 D2) | met (T2 c24) |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| C1 O1 `CreateDungeonNameEntry` | T1 | T2 (seed `SendKeys`, c9); T3 (guard, c1) | covered; predicted called | called (test seam): `FloorSidebarAutomationTests.cs:84` via `:482`; guard `CreateDungeonPopupAutomationIdParityTests.cs:57`; absent at base; prediction confirmed |
| C1 O2 `CreateDungeonConfirmButton` | T1 | T2 (wait for `Enabled`, then click, c9); T3 (guard, c2) | covered; predicted called | called (test seam): `FloorSidebarAutomationTests.cs:90` via `:484`; guard `CreateDungeonPopupAutomationIdParityTests.cs:70`; absent at base; prediction confirmed |
| C1 section 2 `CreateDungeonNameEntryId` / `CreateDungeonConfirmButtonId` | T2 | T3 (reads both from source, c1-c2) | covered | called (test seam): `CreateDungeonPopupAutomationIdParityTests.cs:57`, `:70` |
