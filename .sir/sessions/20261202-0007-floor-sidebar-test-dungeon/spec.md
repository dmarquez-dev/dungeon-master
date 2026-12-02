# Floor-sidebar test dungeon

Give the nine floor-sidebar Appium facts a dungeon with a floor of their own, created through the UI, so they run against the empty per-session database every Appium session now starts on.

## Context

- Since 20261201-1934-uitests-database-redirect, `AppSession.Open` launches the app on a new, empty database under `%TEMP%\DungeonMaster.App.UiTests\<guid>\` through `--database-path`.
- `FloorSidebarAutomationTests.OpenFirstDungeonDetailPage` (`src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs:398-413` at `996513b`) clicks `FindAllElements("EditDungeonButton")[0]`. On an empty database the list is empty, so all 9 facts fail before they reach a floor card. `grep -c "using var session = OpenFirstDungeonDetailPage();"` on that file prints 9.
- Creating a dungeon leaves the user on the list page, which reloads (`DungeonListPage.xaml.cs:71-92`). The create popup's name `Entry` (`CreateDungeonPopup.xaml:84`) and CREATE `Button` (`:124`) carry no `AutomationId`, and CREATE is disabled while the name is blank (`CreateDungeonViewModel.cs:49`, `:56`).
- Adding a floor (`OnAddFloorClicked`, `DungeonDetailPage.xaml.cs:2731-2758`) also selects it 80 ms later, and every floor row's `IsExpanded` is bound to the selection (`:958-963`). So within the launch that added it, the floor is expanded and focus has moved. Two facts assume the opposite: `AddAreaButtonIsAbsent...` asserts no `AddAreaButton` before its click because "every floor starts collapsed" (`:376`), and the tab walk "starts at a freshly launched app" (`:260`).
- The selection is not persisted: it lives in the transient `DungeonDetailViewModel` (`MauiProgram.cs:151-152`). A fresh launch on the same database shows the floor collapsed, with focus at page entry.
- The Appium suite sits outside `src/DungeonMaster.sln` and no Appium server runs here (`curl -s -m 3 http://127.0.0.1:4723/status` exit 7), so the suite's only proof is a human run.
- Closes `.sir/backlog.md` row `2026-12-01 20261201-1934-uitests-database-redirect` (line 75 at `996513b`). The display-scale, drag-handle and chevron-width rows run these facts; they stay open.

## Definition of done

- [ ] **D1** In `src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml`, the name `Entry` carries `AutomationId="CreateDungeonNameEntry"` and the CREATE `Button` carries `AutomationId="CreateDungeonConfirmButton"`. No other element in that file carries an id.
- [ ] **D2** No user-visible change. The popup file differs from `996513b` only by those two attributes, and no other file under `src/DungeonMaster.App` changes.
- [ ] **D3** All 9 facts reach a detail page showing at least one floor, in a database the fact populated through the UI. No database file is written from test code, and the UiTests project gains no project reference.
- [ ] **D4** Each fact measures a fresh launch, so its floor starts collapsed and the tab walk starts at page entry. The fact bodies and their documentation (`FloorSidebarAutomationTests.cs:148-390` at `996513b`) are unchanged.
- [ ] **D5** `AppSession` can open a session on a given session database and can end a session keeping its database. Before the app launches, it refuses a blank path, an unquotable path and a path outside the session root, each with an `ArgumentException` whose `ParamName` is `databasePath`. Server-free tests cover each refusal, and the 13 existing `AppSessionDatabaseTests` cases still pass.
- [ ] **D6** The seeded database is deleted on every path: seeding fails, the relaunch fails, a later step fails, or the fact passes.
- [ ] **D7** An in-solution test fails when the harness's two id constants and the popup's ids diverge, including when an id moves to another control.
- [ ] **D8** `src/DungeonMaster.App.UiTests/README.md` describes the seed-and-relaunch route and says it has not been run against an Appium server. Every sentence about a session's database ownership stays true. The "adds none and edits no `.xaml` file" sentences (README `:161-162`, class remark `:16-17`) are byte-identical.
- [ ] **D9** The gates pass:
  - `dotnet build src/DungeonMaster.sln` reports 0 Warning(s) and 0 Error(s).
  - `dotnet test src/DungeonMaster.sln --no-build` reports Failed 0, with App.UnitTests at 236 + k, Tests at 1047 and App.Tests at 150.
  - The UiTests build reports 0 Warning(s) and 0 Error(s).
  - The server-free `AppSessionDatabaseTests` filter passes at least 17 cases.
- [ ] **D10** Human check at Gate 3, with the Appium server running, over the whole class (`--filter FullyQualifiedName~FloorSidebarAutomationTests`, Gate 2 D3):
  - `ControlASessionOpensAndTheFirstDungeonDetailPageShowsAtLeastOneFloorCard` passes. This is the pass condition.
  - For that fact, the seed session's `Describe()` line and the measured session's both name the same `database=` path, under `%TEMP%\DungeonMaster.App.UiTests\`.
  - Each of the other eight facts' outcomes is recorded with its output. A failing one is carried to `.sir/backlog.md`, not fixed in this session.
  - The predicted appearance: two app windows open and close in turn for the fact. The first shows the New Dungeon popup and then a detail page gaining one floor card. The second opens on the list, then on that dungeon's detail page, with the floor card collapsed.
- [ ] **D11** The backlog row `2026-12-01 20261201-1934-uitests-database-redirect` is removed from `.sir/backlog.md` at Gate 3. The rows for display scale, drag-handle ratchet and chevron width stay.
- [ ] **D12** The `EditDungeonButtonId` remark in `FloorSidebarAutomationTests.cs` no longer claims the button is the only route to the detail page. It names the card tap (`OnCardTapped`) as the other route (Gate 2 D2).

## Scope

- T1 declares the two ids in the app.
- T2 adds `AppSession.Open(string)` and `EndKeepingDatabase()` with their server-free tests, the UI seeding helper, the seed-then-relaunch `OpenFirstDungeonDetailPage`, and the README update.
- T3 adds the in-solution parity guard and runs the repository gates.

### Not in scope

- The display-scale, drag-handle ratchet and chevron-width backlog rows, which run these facts. They are deferred work, and stay open.
- Seeding the database from test code before launch. Gate 1 ruled it out, and T2 criterion 9 carries it.
- A project reference from the UiTests project to the app. T3 criterion 10 carries it.
- Any change to the CANCEL button or the description `Editor`. T1 criterion 3 carries it.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Where does the user land after creating a dungeon? | On the list page, which reloads. `EditDungeonButton[0]` is then the new dungeon. | 1 | `DungeonListPage.xaml.cs:71-92` |
| Does adding a floor leave it collapsed? | No. It is selected 80 ms later, and selection expands it. | 1 | `DungeonDetailPage.xaml.cs:2731-2758`, `:958-963` |
| Does a fresh launch on the same database show it collapsed? | Yes. The selection is held only in the transient view model. | 1 | `MauiProgram.cs:151-152`. Architect: `SelectedFloorId` is written at `DungeonDetailPage.xaml.cs:888, 938, 955, 962, 2750` and never on page entry, and `Preferences.(Set\|Get)` occurs 0 times in `DungeonMaster.App`. |
| Can the harness go back from the detail page and re-enter it? | Not by `AutomationId`. The detail page declares no back control. | 1 | `grep -n AutomationId= DungeonDetailPage.xaml` |
| Is CREATE clickable straight after typing? | Only once it is enabled. The name must be non-blank, so the seed waits for `Enabled`. | 1 | `CreateDungeonViewModel.cs:49`, `:56` |
| Can the driver type into the popup's `Entry`? | Assumed yes. `SendKeys` on an edit control is the driver's documented route, but it is unproven on a MAUI `Entry` in this app, and only the Gate 3 human run settles it. | 3 | https://appium.readthedocs.io/en/stable/en/drivers/windows/ (Notepad `Edit` sample) |
| What are the new ids called? | `CreateDungeonNameEntry` and `CreateDungeonConfirmButton`. `CreateDungeonButton` is already the list page's floating action button. | 1 | `DmConfirmPopup.xaml:58` `ConfirmPopupConfirmButton`; `DmSearchBar.xaml:33` `DungeonSearchEntry`; `DungeonListPage.xaml:155` |
| Can T1 and T2 build at the same time? | Yes. The UiTests project references nothing in the solution and no shared output tree is set, so their builds write disjoint `obj`/`bin`. T3 runs alone, after both. | 1 | `grep -c ProjectReference` on the UiTests csproj prints 0. A grep for `Artifacts\|OutputPath\|BaseIntermediate` in `Directory.Build.props` prints nothing (exit 1). |
| Does anything in the solution read `AppSession.cs`, which T2 rewrites? | Only `AppSessionSwitchParityTests`, at the `DatabasePathSwitch` declaration (`AppSession.cs:43`). T2's injections may not touch it. | 1 | Grep for `AppSession` across `src`, outside the UiTests project, matches one file |
| Is the parity guard worth a task? | Yes. Without it, a renamed id shows up only as a 15 s element timeout at the next human Appium run. The guard follows the switch-parity precedent. | 1 | `AppSessionSwitchParityTests.cs:44-58`, `:77-99`; `AppSession.cs:31` |
| Which formatting conventions bind? | The four bundled bases, composed with no project fragment (`.sir/config.json` sets no `disciplines`). The C# formatting rules in `C:/Users/dmarq/Development/Repos/dm-conventions/backend/dotnet-format.md` are handed to each C# implementer in its brief. | 1 | `.sir/config.json`; that file exists (glob) |

## Contracts

- [C1, the create-dungeon popup's two AutomationIds](contracts/C1-create-dungeon-popup-ids.md)

## Open questions

- None. The Gate 2 decisions are taken at the gate.
