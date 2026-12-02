# Appium display scale

Make the floor-sidebar Appium size ratchets compare DIU with DIU: derive the app window's display scale at run time, log it, and convert each pixel measurement to DIU before it meets a DIU threshold.

## Context

`src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` asserts five pixel measurements against DIU thresholds (base `f7a9bed`: `:252`, `:254`, `:364`, `:366`, `:402`). The class remarks (`:50-58`) and the README notes (`README.md:200-205`) justify this on the claim that a display change "can never redden these tests" (`:55`, `README.md:204`). The backlog row "Make the Appium size ratchets compare like units ..." (session `2026-09-11-make-the-floor-sidebar-operable`) shows that the claim is false in both directions:

- A regression to 20 DIU passes at 1.25 scale.
- A correct 18-DIU chevron fails the 40-pixel toggle bound above a 40/18 scale.

The previous session measured the narrowed toggle at 21x55 pixels at 1.25 scale on 2026-12-01. The Appium suite is outside `src/DungeonMaster.sln` and needs a server and the user at the machine, so this session cannot run it.

## Definition of done

1. The display scale is derived at run time from `GetDpiForWindow` on the app's window, whose handle is read from the window element's `NativeWindowHandle`. A handle that does not parse, a zero handle, or a 0 DPI throws with the value read; no 1.0 fallback exists.
2. Every measuring fact writes the scale line (handle text, hwnd, dpi, factor) to the test output.
3. The five assertions that met a DIU threshold with a pixel value now meet it with a DIU value. The two like-with-like pixel comparisons (`:278`, `:362`) are unchanged.
4. `MinimumToggleEdge` stays 23 and `MinimumHandleClearance` stays 14. The toggle-width maximum is 32 DIU (decided at Gate 2), which fails 44 DIU and passes 16.8 DIU. The fact's name and every reference to it agree with the figure.
5. `DisplayScaleTests` run without Appium and cover both of the backlog row's failure cases (25 px at 1.25 = 20 DIU fails 23; 45 px at 2.5 = 18 DIU passes the maximum), plus 21 px → 16.8, 55 px → 44, and the refusals. An injected defect in the conversion turns them red, and its revert restores the file byte for byte.
6. The class remarks' UNITS paragraph describes the DIU-with-DIU comparison, and no line claims a display change cannot redden the tests.
7. The README's units note and its expand-toggle bullet describe the DIU comparison in DIU figures, and the README no longer carries the "cannot redden" claim.
8. The README documents the `DisplayScaleTests` command, the new scale control fact, and where the scale appears in a run's output.
9. The UiTests project builds with 0 warnings and 0 errors. `AppSessionDatabaseTests` (17) and `DungeonMaster.App.UnitTests` (238) stay green.
10. No file outside `src/DungeonMaster.App.UiTests/` changes.
11. No shipped text claims an Appium fact was run during this session before the Gate 3 human check.
12. At Gate 3 the user runs `FloorSidebarAutomationTests` against an Appium server and reads the scale line and each size fact's result. Expected on this machine: `dpi=120 factor=1.25`, toggle 21 px = 16.8 DIU wide and 55 px = 44 DIU high, and 10 of 10 facts passing. The README's run status then states the result.
13. The backlog row "Make the Appium size ratchets compare like units ..." is removed from `.sir/backlog.md` at Gate 3. That removal is the only change this spec asks of that file.

## Scope

All of the work is in `src/DungeonMaster.App.UiTests`: a new `DisplayScale.cs` and `DisplayScaleTests.cs`, plus edits to `AppSession.cs`, `FloorSidebarAutomationTests.cs` and `README.md`.

### Not in scope

- Any change to app code or `.xaml` (C1 rule R5).
- Any change to the UiTests `.csproj` or `packages.lock.json`; T1 criterion 2 pins their hashes.
- `DungeonListPageInteractionTests`, which asserts no sizes.
- The architect flagged one README claim it did not verify: `README.md:221-224` says nothing in the project touches a `System.Drawing` type, while the driver's `Size` and `Location` may be `System.Drawing` types. This session does not touch or settle it. It is offered for the backlog at Gate 3.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Where does the display scale come from? | `GetDpiForWindow(hwnd) / 96` on the app's top-level window. The value depends on the window's own DPI awareness, not on the test host's. | 3 (one doc lookup) + 1 (measured) | https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getdpiforwindow ; architect scratch build 2026-12-02: handles 0/1/-1 returned 0, the desktop window returned 120 |
| Why not an element of known size? | No element has a fixed DIU size. `DmIconButton` pins only a 44 minimum height, and deriving the scale from a measured element would be circular with the facts it checks. | 1 | `src/DungeonMaster.App/Resources/Theme/Controls.Base.xaml:111-114` |
| Where does the window handle come from? | The UIA `NativeWindowHandle` of `FindByXPath("/*")`. The text WinAppDriver returns is unobserved, so the parse accepts decimal and `0x` hex; the Gate 3 run settles it. | 4 | `AppSession.cs:405` uses that element as the window; C1 R2 |
| What happens when the scale cannot be read? | It throws, naming the value read. A silent 1.0 would recreate the defect. | 1 | the backlog row; C1 R3 |
| Which P/Invoke form? | `DllImport`. `LibraryImport` fails without `AllowUnsafeBlocks`, so no csproj change is needed. | 1 | architect scratch build: DllImport 0/0; LibraryImport SYSLIB1062 + CS0227 |
| What range should the scale control accept? | 1.0 to 5.0. | 4 | judgment: Windows display scaling runs 100%-500%; uncited |
| Do the 23 and 14 thresholds keep their values? | Yes; only the units of the comparison change. | 1 | `discussion.md` Decisions (Gate 1) |
| Can the conversion be tested without Appium? | Yes, as `AppSessionDatabaseTests` are, in the same project. | 1 | `README.md:65-70`; `DisplayScaleTests` filter run in architect scratch, 15/15 |
| What does the README's clearance figure mean in DIU? | 30 pixels at 1.25 = 24 DIU, against a 14-DIU threshold. | 1 | `README.md:165`, `:201` |
| Does another suite read these files? | Yes. `DungeonMaster.App.UnitTests` reads `FloorSidebarAutomationTests.cs` and `AppSession.cs` from source, so it must stay green. | 1 | `CreateDungeonPopupAutomationIdParityTests.cs:36-37`, `AppSessionSwitchParityTests.cs:31` |
| Can tasks build concurrently? | Only T1 builds. T2 edits the README, depends on T1 for names, and runs no build. | 1 | manifest ownership; one `obj/` per project |

## Contracts

- [C1 — display scale](contracts/C1-display-scale.md): rules R1-R5, the `DisplayScale` declarations and error table, the thresholds, the fact names, the log lines L1-L2, and the Gate 3 human-check recipe.

## Open questions

- What text WinAppDriver returns for `NativeWindowHandle`. Resolved by the user's Gate 3 run; the parse accepts both plausible forms and fails loudly otherwise.
