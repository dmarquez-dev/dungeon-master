# DungeonMaster.App.UiTests

An Appium end-to-end harness that drives the real, unpackaged `DungeonMaster.App.exe` on Windows.

**This project is deliberately NOT in `src/DungeonMaster.sln`.** Its tests cannot pass without an
Appium server running and the app built, so including it would make a solution-wide `dotnet test`
fail by default on every machine that has not installed the tooling below. This README is the
compensating control: it carries the commands the solution file would otherwise imply.

## Prerequisites, and the versions this was proven against

| Component | Version | Proven on | How to check |
| --- | --- | --- | --- |
| Appium server | `3.7.0` | 2026-09-04, re-proven 2026-09-14 | `appium --version` |
| Appium Windows driver | `windows@6.1.1` | 2026-09-04, re-proven 2026-09-14 | `appium driver list --installed` |
| WinAppDriver | `1.2.200902003-release` | 2026-09-04, re-proven 2026-09-14 | `(Get-Item 'C:\Program Files (x86)\Windows Application Driver\WinAppDriver.exe').VersionInfo.ProductVersion` |
| `Appium.WebDriver` client | `8.3.2`, pinned in `Directory.Packages.props` | 2026-09-04, re-proven 2026-09-14 | see that file's comment |

Windows must be in **Developer Mode** for WinAppDriver to attach to an application. Check it with
`(Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock').AllowDevelopmentWithoutDevLicense`,
which must answer `1`. It answered `1` on 2026-09-14.

The client version is pinned to one that was **observed opening a session against this server**, not
to the `8.0.0` the Microsoft MAUI UI-testing page shows. That page targets the Appium 2.x-era client.

Install the server and driver with:

```
npm install -g appium
appium driver install --source=npm appium-windows-driver
```

## 1. Build the app under test

```
dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug
```

This produces `src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`,
which is the path the harness launches. The app is unpackaged (`WindowsPackageType` is `None`), so it
has no package identity and no AUMID: it is addressed by **executable path**, through the
`appium:app` capability the installed `windows@6.1.1` driver documents for a classic app.

## 2. Start the Appium server

In its own terminal, and leave it running:

```
appium --address 127.0.0.1 --port 4723
```

`http://127.0.0.1:4723/status` should answer `"ready":true`.

## 3. Build and run the harness

```
dotnet build src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj -v m
dotnet test src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --logger "console;verbosity=detailed"
```

`verbosity=detailed` is not decoration: the per-step console output (session id, the element
located, the click, the resulting popup title) is what makes a passing run readable as something
other than a green tick.

The facts about each session's own database (how its path is chosen and quoted, and what `Dispose`
deletes) need no Appium server and no built app. Run them alone with:

```
dotnet test src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~DungeonMaster.App.UiTests.AppSessionDatabaseTests" --logger "console;verbosity=detailed"
```

The facts about the display scale (`DisplayScaleTests`: the pixel-to-DIU conversion, the parse of a
`NativeWindowHandle`, and the exceptions a bad handle or a 0 DPI throws) also need no Appium server
and no built app. Run them alone with:

```
dotnet test src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~DungeonMaster.App.UiTests.DisplayScaleTests"
```

Stop the server when finished. Each test quits its own driver, which normally closes the app window
it launched. That is not a guarantee: after a run in which a test FAILED, one
`DungeonMaster.App.exe` was measured still running with the driver already quit (2026-09-04). Check
with `Get-Process DungeonMaster.App` after a red run and stop what is left.

## Overrides

| Variable | Effect |
| --- | --- |
| `DM_UITESTS_APPIUM_URL` | Appium server endpoint. Default `http://127.0.0.1:4723/`. |
| `DM_UITESTS_APP_PATH` | Absolute path to the executable under test. Default is the `Debug` path above. |

## What the tests do

`DungeonListPageInteractionTests` drives the app's start route as three facts that form one
experiment:

- `ASessionOpensAndTheDungeonListPageIsReachable` — control. A session opens and returns a session
  id, and `CreateDungeonButton` resolves by `AccessibilityId`.
- `TheCreateDungeonPopupIsAbsentBeforeTheButtonIsClicked` — control. `PopupTitle` is absent while
  the button is reachable, so "not open" is distinguishable from "looking at nothing".
- `ClickingCreateDungeonOpensTheCreateDungeonPopup` — the driven interaction. `Click()` on
  `CreateDungeonButton`, then `PopupTitle` appears reading `New Dungeon`.

The controls exist because a UI experiment in which everything fails cannot tell a detected defect
apart from a broken apparatus. Removing the `Click()` reddens the third fact and leaves the first
two green; that asymmetry is the evidence the click is what the assertion reads.

`FloorSidebarAutomationTests` drives the floor sidebar on `DungeonDetailPage`. Each fact first
populates a database of its own through the UI, then measures a fresh launch of it, in two sessions:

1. A seed session launches on a new session database and creates a dungeon: it clicks
   `CreateDungeonButton`, types a name into `CreateDungeonNameEntry`, waits for
   `CreateDungeonConfirmButton` to report enabled and clicks it. It then opens that dungeon with
   `EditDungeonButton`, waits until the detail page shows the dungeon's name, presses
   `AddFloorButton`, waits for a `FloorCard`, and ends keeping its database
   (`AppSession.EndKeepingDatabase`).
2. A second session relaunches the app on that same database (`AppSession.Open(string)`), clicks
   `EditDungeonButton`, and waits for a `FloorCard`. This is the session every fact measures, and
   its `Dispose` deletes the database.

The second launch exists because adding a floor selects it, and so expands it, and that selection
lives in the page's transient view model. A fresh launch shows the floor collapsed, with focus at
page entry, which is the state every fact starts from. Both sessions print a `Describe()` line, and
both are written to name the same `database=` path.

The seed session waits for the name because the page shows it only once its first load of the
dungeon has completed. Adding a floor reloads the dungeon, and nothing orders that reload against
the first load, so a floor added sooner can be missing from the sidebar the seed session waits on.

The change that added the seeding route could not run it: this suite is outside
`src/DungeonMaster.sln` and no Appium server was available. Its first run with a server failed in
the seed session: no `FloorCard` appeared after the `AddFloorButton` click. The cause of that
failure was not established. The wait for the dungeon's name was added after that run. A later
run of the whole `FloorSidebarAutomationTests` class, with that wait in place, passed 9 of 9 on
2026-12-01. That run is recorded as each fact's pass or fail only; no figure from it is recorded
here. A separate run of the class on 2026-12-01, which also passed 9 of 9, logged the expand
toggle's size and the tab walk; those are the two measurements the bullets below date to that day.
Those runs predate the conversion of measurements to DIU, described under Notes, and the scale
control that came with it. On 2026-12-02 the whole class, including the DIU-converted facts
(`ControlFloorNotebookButtonMeasuresAtLeast23By23`,
`FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide` and
`FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14`) and the scale control
`ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5`, was run against an Appium server and passed
10 of 10. Each scale line it logged read `dpi=120` and `factor=1.25`, and each size line was in
the `<int> px = <decimal> DIU` form described under Notes.

The facts' measurements below were proven on **2026-09-14**, against the route the class used
before the seeding route replaced it, except the tab walk and the expand toggle's narrowed size,
which were measured on **2026-12-01**. Each fact names the control that stays green when it
reddens, and the first bullet is the apparatus control every fact in the class shares:

- `ControlASessionOpensAndTheFirstDungeonDetailPageShowsAtLeastOneFloorCard` — the apparatus
  control for the whole class. If this reddens, the session never reached a page with floors and every
  other failure in the class is apparatus rather than defect.
- `ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5` — the control for the pixel-to-DIU
  conversion in `ControlFloorNotebookButtonMeasuresAtLeast23By23`,
  `FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide` and
  `FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14`. It reads the app window's
  scale exactly as they do (the window element's `NativeWindowHandle`, then `GetDpiForWindow` on
  that handle), writes the scale line described under Notes, and asserts 1.0 <= factor <= 5.0, a
  display scale of 100% to 500%. If it reddens, the scale was not read, or was read outside that
  range, and the DIU comparisons in those three facts mean nothing.
- `TabbingFromTheDetailPageEntryReachesFloorExpandToggle` — presses `Tab`, reports the focused
  `AutomationId` after each press, and asserts `FloorExpandToggle` appears in the sequence. It
  does not assert a press number. The walk measured on 2026-12-01 is `DungeonNotebookButton`,
  `AddFloorButton`, `FloorExpandToggle`, so it is reached at press 3, from focus at page entry on
  `NavigationViewBackButton`. That is the walk measured on 2026-09-14 minus `StartSessionButton`,
  which is no longer a stop: `DungeonDetailPage.xaml` now declares it `IsEnabled="False"`
  unconditionally, and "Disabled controls are automatically removed from tab order."
  (<https://learn.microsoft.com/windows/apps/design/accessibility/keyboard-accessibility>).
  Control:
  `ControlOneTabPressFromPageEntryMovesFocusOffTheEntryElement`, which establishes only that a
  `Tab` reaches the app at all — so a red walk beside a green control means the chevron is
  genuinely out of the tab ring, which is what it was while it was a `Label`.
- `FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide` — the chevron's hit footprint. The
  implicit `Button` style's 44x44 minimum (`DmTouchTargetMinimum`) is what sized the button: it
  measured 55x55 pixels on 2026-09-14, before this change, which is 44x44 DIU at the 1.25 scale
  that display reported. At the user's choice the toggle overrides that style's minimum width
  with 0 on this button only; the style's 44 minimum height stays and holds the row. The fact
  converts the measured width and height from pixels to DIU at the scale it logs, then asserts
  width at most 32 DIU and height at least 23 DIU. 32 is the 40 pixels the fact's earlier pixel
  bound allowed, at that 1.25 scale. The un-overridden 44-DIU minimum width, 55 pixels at 1.25
  scale, fails the 32-DIU bound. The separate 2026-12-01 run named above measured the narrowed
  toggle at 21x55 pixels at 1.25 display scale, which is 16.8x44 DIU, and a re-run of the fact
  alone, then still comparing pixels, measured 21x55 pixels again; the height is the 44-DIU
  minimum height at that scale. The width was
  predicted to be the glyph plus 4 DIU of padding, below 23; a pixel width cannot separate the
  glyph's advance from the padding or any native `Button` chrome, so that composition remains
  predicted.
  Control: `ControlFloorNotebookButtonMeasuresAtLeast23By23`, an untouched button of the same
  header row read through the same rectangle channel, and compared in DIU after the same
  conversion: width and height each at least 23 DIU.
- `FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14` — the `MASTER-163`
  ratchet. The clearance is measured in pixels between the two right edges, converted to DIU at
  the logged scale, and compared with a 14-DIU threshold. Measured clearance 30 pixels, which is
  24 DIU at the 1.25 scale that display reported, against the 14-DIU threshold. Control:
  `ControlTheSidebarScrollViewportResolvesAsAScrollViewerWiderThanAFloorCard`, which proves the
  element the clearance is measured against really is the scroll viewport.
- `AddAreaButtonIsAbsentWhileTheFloorIsCollapsedAndPresentAfterTheExpandToggleIsActivated` —
  0 before the click, 1 after. Control:
  `ControlFloorDeleteButtonIsPresentWhileTheFloorIsCollapsed`, which distinguishes "the add-area
  row is not shown" from "this session is looking at nothing". Removing the `Click()` was run on
  2026-09-14 and produced 1 failed, 2 passed — the fact red, both controls green.

### What this harness cannot assert, and why it is written down rather than attempted

- **That a floor reorder succeeds.** Synthetic `mouse_event` input was measured on 2026-09-11 not
  to initiate WinUI drag-and-drop at all: the source card stayed at full opacity, so
  `OnDragStarting` never fired. **W3C pointer actions were attempted on 2026-09-14 and cannot
  reach it either**: a `mouse` pointer input source is refused by this server/driver pair with
  `unsupported operation: Currently only pen and touch pointer input source types are
  supported`, so the instrument has no mouse to press, let alone to drag. The sibling `key`
  input source is refused the same way — `Currently key input source type is not supported`,
  which is why `Tab` is sent to an element instead. Contract C2 section 3 recorded the pointer
  route as UNPROVEN; it is now measured, and it is closed. The reorder is verified by human
  observation instead.
- **The mouse cursor shape.** `HandCursorBehavior` sets WinUI's non-public `ProtectedCursor`,
  which no other process can read, and screenshots do not capture the Windows cursor.
- **The focused element via the active-element endpoint.** Both `GET` and `POST` on
  `/session/{id}/element/active` answer 405 and 404 through this proxy (measured 2026-09-14), so
  focus is read out of the page source instead. The host `InputSiteWindowClass` pane reports
  `HasKeyboardFocus="True"` alongside the real control, so the reader takes the LAST match, not
  the first — taking the first reports a featureless pane forever and makes a working tab walk
  look broken.

Every `AutomationId` addressed here is already declared in the app's XAML. **This project adds none
and edits no `.xaml` file.**

## Notes

- **The driver reports rectangles in physical pixels, and the thresholds are DIU figures compared
  with DIU values.** This display reports 120 `LOGPIXELSX`, a 1.25 scale: a 44-DIU button
  measured 55 pixels on 2026-09-14. So each measurement that meets a threshold
  (`MinimumToggleEdge` 23, `MaximumToggleWidth` 32, `MinimumHandleClearance` 14) is converted to
  DIU, its pixels divided by the scale factor, before it is compared. The factor is the DPI that
  `GetDpiForWindow` reports for the app's own window, divided by 96, and the window's handle is
  read from the app window element's `NativeWindowHandle` attribute
  (`AppSession.ReadAppWindowNativeWindowHandle`). A comparison of one pixel measurement with
  another, or with zero, holds in either unit and stays in pixels.
- **No fallback scale is used.** A `NativeWindowHandle` that does not parse, a zero handle, or a
  0 DPI from `GetDpiForWindow` fails the fact with an exception naming the value read
  (`DisplayScale.ParseNativeWindowHandle` quotes the text it was given; `DisplayScale.ForWindow`
  names the handle in hexadecimal). A substituted factor of 1.0 would compare pixels with DIU
  again.
- **Where the scale appears in a run's output.** Each fact that converts, and the scale control,
  writes one scale line before any size line:
  `display scale: source=GetDpiForWindow NativeWindowHandle='<raw>' hwnd=0x<HEX> dpi=<int> factor=<decimal>`.
  Each measured edge or clearance compared with a threshold is then written in both units, as
  `<int> px = <decimal> DIU`, for example
  `clearance = <int> px = <decimal> DIU (threshold 14 DIU)`. The drag handle's and the
  viewport's right edges are logged in pixels only. Run with `verbosity=detailed` to see them.
- **The clearance threshold is 14 and not the 23 that was measured.** The property it guards is
  that the drag handle clears the overlay scrollbar band, measured at 14 DIU wide, not the
  clearance's exact size: asserting 23 would redden on a layout change that used up the slack
  without reintroducing `MASTER-163`.
- **Test classes do not run in parallel** (`AssemblyInfo.cs`). Every test owns its session, but
  the desktop's foreground keyboard focus is shared, so two collections at once would have one
  test's `Tab` land in another test's window.

- The app under test never opens the real local database under
  `%LOCALAPPDATA%\DungeonMaster\dungeon-master.db`. Each session launches the app with
  `--database-path` pointing at a file of its own,
  `<system temp>\DungeonMaster.App.UiTests\<guid>\dungeon-master.db`, passed through the
  `appium:appArguments` capability. The session prints that path in its `Describe()` line, and on
  `Dispose` deletes it with its SQLite `-journal`, `-wal` and `-shm` side files, then the directory
  if nothing else is in it. A file the app still holds open is left in place rather than failing
  the test, at the path the `Describe()` line named. The one exception is a seed session in
  `FloorSidebarAutomationTests`, which ends through `EndKeepingDatabase` and deletes nothing: its
  database passes to the second session the same test opens on it, and that session's `Dispose`
  deletes it. The file is still the test's own, and no other test reads it.
- The project targets plain `net10.0`. The `System.Drawing.Common` platform annotations that
  `Appium.WebDriver` drags in produce no `CA1416` here, measured on 2026-09-04. The project does
  use two `System.Drawing` types, `System.Drawing.Size` and `System.Drawing.Point`, read through
  `IWebElement.Size` and `IWebElement.Location` in `FloorSidebarAutomationTests.cs`. Both live in
  `System.Drawing.Primitives`, not `System.Drawing.Common`, and neither carries a platform
  annotation, so neither raises `CA1416`. If a future test uses a `System.Drawing.Common` type
  that carries a platform annotation, move the project to `net10.0-windows10.0.19041.0` rather
  than adding `NoWarn`.
- This project uses **xunit**, like the rest of the repository — `Appium.WebDriver` is a client
  library and imposes no runner, so no second test framework is introduced. Driver lifetime is an
  ordinary `IDisposable` owned by each test, not a framework-scoped fixture holding a shared driver.
