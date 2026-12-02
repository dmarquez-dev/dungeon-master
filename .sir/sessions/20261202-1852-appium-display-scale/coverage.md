# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. Scale from GetDpiForWindow on the app window via NativeWindowHandle; fails loudly | T1 (1, 2, 13-15, 23, 27); runtime reading: human check (item 12) | covered | met: T1 33/33 met (reviews/T1.md); runtime reading met by human check H1 (user's 2026-12-02 run of the FloorSidebarAutomationTests filter against Appium on the worktree build: dpi=120 factor=1.25, 10 of 10) |
| 2. Scale line written to the test output | T1 (27, 28); runtime reading: human check (item 12) | covered | met: T1 33/33 met (27, 28 source only); runtime scale line met by human check H1 (scale line on each scale-reading fact) |
| 3. Five pixel-vs-DIU assertions compare DIU with DIU | T1 (25, 28) | covered | met: T1 33/33 met |
| 4. 23 and 14 kept; toggle maximum a DIU figure (D1); names agree | T1 (9, 10, 24, 26) | covered | met: T1 33/33 met |
| 5. DisplayScaleTests without Appium, both backlog cases, injected defects | T1 (6-22) | covered | met: T1 33/33 met, injected defects I1-I4 |
| 6. Class remarks UNITS paragraph corrected, no "cannot redden" | T1 (30, 31) | covered | met: T1 33/33 met |
| 7. README units note and toggle bullet corrected | T2 (1-6) | covered | met: T2 12/12 met (reviews/T2.md) |
| 8. README documents DisplayScaleTests command, scale control, output lines | T2 (7-9) | covered | met: T2 12/12 met |
| 9. UiTests builds 0/0; AppSessionDatabaseTests 17 and App.UnitTests 238 green | T1 (3, 4, 16-18) | covered | met: T1 33/33 met (reviewer-reproduced) |
| 10. No file outside src/DungeonMaster.App.UiTests/ changes | orchestrator | uncovered: orchestrator's (Gate 2 D2, accepted), evidence `git diff --name-only <base>..<tip>` listing only src/DungeonMaster.App.UiTests/ paths, recorded in report.md | met (orchestrator row): `git diff --name-only f7a9bed..370bfcc`, run from the main checkout, printed 5 paths, every one under src/DungeonMaster.App.UiTests/ |
| 11. No shipped claim that an Appium fact ran this session before Gate 3 | T1 (32), T2 (10) | covered | met: T1 32 and T2 10 met |
| 12. Gate 3 human run of FloorSidebarAutomationTests; README run status follows the result | human check per C1 section 6; T2 (10) | uncovered: human check at Gate 3 (Gate 2 D3: T2 writes form A, then a revision sets form B or C after the run), state and actions in C1 section 6 | met by human check H1: the user ran `dotnet test C:\dm-wt\20261202-1852-appium-display-scale\src\DungeonMaster.App.UiTests\DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~DungeonMaster.App.UiTests.FloorSidebarAutomationTests" --logger "console;verbosity=detailed"` against Appium on the worktree build, 10 of 10 passed, dpi=120 factor=1.25; README run status revised to form (B) in cfd424e (T2 revision round 1) |
| 13. Backlog row "Make the Appium size ratchets compare like units ..." removed | orchestrator | uncovered: orchestrator's (Gate 2 D2, accepted), evidence the Gate 3 backlog edit's diff, recorded in report.md | applied after approval |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|

No cross-task operation is declared. C1 section 2's DisplayScale members are produced and consumed inside T1 only, so they are recorded as rules (Gate 2 D4: kept in C1 as rules), not as operations.
