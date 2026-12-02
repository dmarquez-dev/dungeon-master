# Floor-sidebar test dungeon

Give the floor-sidebar Appium facts in `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` a dungeon with at least one floor of their own, so they run against the empty per-session database that 20261201-1934-uitests-database-redirect introduced. Closes backlog row `.sir/backlog.md:75` (at `996513b`).

## Context

- PR mode · gh ready. Preflight found no CLAUDE.md or auto-memory line overriding the PR closeout.
- Since 20261201-1934-uitests-database-redirect, `AppSession.Open` launches the app on a new, empty database under `%TEMP%\DungeonMaster.App.UiTests\<guid>\` (via `--database-path`).
- `FloorSidebarAutomationTests.OpenFirstDungeonDetailPage` (`FloorSidebarAutomationTests.cs:398-413` at `996513b`) calls `session.FindAllElements(EditDungeonButtonId)[0].Click()` (`:404`) and then waits for `FloorCardId` (`:405`). On an empty database the list is empty, so every fact fails before it reaches a floor card. 9 facts call it: `grep -c "using var session = OpenFirstDungeonDetailPage();" src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` prints 9, matching the 9 `[Fact]` lines at `:155, :173, :196, :218, :241, :266, :306, :333, :368`.
- A newly created dungeon has no floor: `CreateDungeonCommandHandler.cs:22` constructs a bare `Dungeon`, and floors come only from `AddFloorCommand` (driven in the UI by `AddFloorButton`, `DungeonDetailPage.xaml:661`, handler `OnAddFloorClicked`, `DungeonDetailPage.xaml.cs:2731`).
- `CreateDungeonButton` exists (`DungeonListPage.xaml:155`), and `DungeonListPageInteractionTests` already opens the popup with it. The popup `CreateDungeonPopup.xaml` has an `Entry` (`:84`) and two `Button`s (`:113`, `:124`), none with an `AutomationId` (`grep -n AutomationId` on the file prints nothing).
- `DungeonMaster.App.UiTests.csproj:15-19` lists only package references (Appium.WebDriver, FluentAssertions, Microsoft.NET.Test.Sdk, xunit, xunit.runner.visualstudio), with no project reference.
- `src/DungeonMaster.App.UiTests/README.md:100-107` describes the class as reached "by clicking `EditDungeonButton` on the start route".
- The Appium suite sits outside `src/DungeonMaster.sln`, so no session command runs it; the only proof is a human run.
- Rows that depend on this one: `.sir/backlog.md:25` (display scale), `:26` (drag-handle ratchet), `:71` (chevron width). They stay open; this session does not do them.

## Decisions

- Track: Standard (Gate 1).
- Branch type `test`; proposed branch `test/floor-sidebar-test-dungeon`.
- Drive the setup through the UI rather than seeding the database before launch: click `CreateDungeonButton`, fill and confirm the popup, open the new dungeon's detail page, press `AddFloorButton`, then wait for the floor card. Add `AutomationId`s to the popup's name `Entry` and its confirm `Button` (and the cancel one if the spec finds it useful) in `DungeonMaster.App`. The UiTests project gains no project reference. (Gate 1 default, not rejected.)
- Behaviour change for users: none. Adding an `AutomationId` changes no visible behaviour.
- Update `src/DungeonMaster.App.UiTests/README.md` so its description of how the class reaches the detail page matches the new setup.
- Human check at Gate 3: with the Appium server running, `ControlASessionOpensAndTheFirstDungeonDetailPageShowsAtLeastOneFloorCard` passes and its `Describe()` line names a database under `%TEMP%\DungeonMaster.App.UiTests` (the row's own check).
- Dispatch models: implementers and reviewer on opus; sir-git on haiku.
