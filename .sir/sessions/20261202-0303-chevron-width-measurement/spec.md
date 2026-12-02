# Chevron width measurement

Record the floor expand chevron's measured width, 21x55 pixels at 1.25 display scale (2026-12-01), in the three places that state its predicted width as fact, and label every figure the measurement did not observe as predicted or derived.

## Context

- The fact `FloorExpandToggleMeasuresAtLeast23HighAndAtMost40Wide` (`src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs:351` at `3bded2a`) logs `FloorExpandToggle[0] size = WxH` (`:357`) and asserts width at most `MaximumToggleWidth` 40 (`:361-362`, const `:162`).
- The spec phase ran it before this gate, per Gate 1's E1 (`measurement.md`, with `measurement-run.log` and `measurement-rerun.log` beside it):
  - The whole `FloorSidebarAutomationTests` class passed 9 of 9, and the fact logged `FloorExpandToggle[0] size = 21x55`.
  - The fact alone was re-run and passed 1 of 1, again logging `21x55`.
  - `LOGPIXELSX` is 120 (scale 1.25) by `GetDeviceCaps`, and the registry's `AppliedDPI` reads 120.
  - 21 pixels is 16.8 DIU. Every prediction the rows ask to reword holds: 21 ≤ 23 pixels and 16.8 ≤ 18 DIU.
- The three places that state the predicted width as fact:
  - README `:150-157` ("the glyph plus 4 DIU of padding, below 23", and "figure has not been recorded").
  - The `MaximumToggleWidth` summary `:154-161`, with "44 at 1.0" at `:157` and the 14 + 2 + 2 composition at `:158-160`, and the because-string at `:362`.
  - The XAML comment at `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml:129-130`.
- A pixel width cannot separate the glyph's advance from the padding or from any native Button chrome, so a composition stays a prediction even though the total is now measured.
- Closes the two `.sir/backlog.md` rows from 20261112-0153-floor-name-tooltip: "Measure the floor expand chevron's narrowed width" and "reword the three places that state its predicted width" (lines 70 and 71 at `3bded2a`).

## Definition of done

- [ ] **D1** The README toggle bullet states the narrowed toggle's size as 21x55 pixels at 1.25 display scale, measured 2026-12-01. It no longer says the figure is unrecorded, and it keeps the 2026-09-14 55x55 as the size before the minimum-width override.
- [ ] **D2** The README bullet's glyph-plus-padding composition is removed, or labelled predicted in its sentence.
- [ ] **D3** The `MaximumToggleWidth` summary states the measured 21 pixels at 1.25 scale, 2026-12-01.
- [ ] **D4** The summary's 1.0-scale "44 at 1.0" is removed or labelled derived.
- [ ] **D5** The summary's 14 + 2 + 2 composition is removed or labelled predicted.
- [ ] **D6** The width assertion's because-string states the measured 21 pixels at 1.25 or labels its figure predicted. Any composition it keeps is labelled predicted.
- [ ] **D7** The ExpandToggle XAML comment states the measured width (21 pixels at 1.25, 16.8 DIU, 2026-12-01, below the 23-DIU minimum) or labels its figure predicted. Any composition it keeps is labelled predicted.
- [ ] **D8** No behaviour or code changes:
  - No assertion, bound, const value, test name, XAML attribute, padding or token changes.
  - Only `///` text, the one because-string literal, README prose and the XML comment change.
  - Line endings, BOM and indentation are as at `3bded2a`.
- [ ] **D9** The gates pass:
  - `dotnet build src/DungeonMaster.sln` reports 0 Warning(s) and 0 Error(s).
  - `dotnet test src/DungeonMaster.sln --no-build` reports 0 failed, with App.UnitTests 238, Tests 1047 and App.Tests 150.
  - `dotnet build src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj -v m` reports 0 Warning(s) and 0 Error(s).
- [ ] **D10** No `.sir/` path and no backlog citation appear in shipped prose.
- [ ] **D11** Human check at Gate 3, with the Appium server running: re-run `FloorExpandToggleMeasuresAtLeast23HighAndAtMost40Wide` over the final diff.
  - It passes and logs a size.
  - The predicted size is `21x55` again, since only text changed. A different figure is a finding for Gate 3, not a pass or a fail of this check.
- [ ] **D12** The measurement is kept in the session directory: `measurement.md`, `measurement-run.log` and `measurement-rerun.log`.
- [ ] **D13** At Gate 3, the two rows this session closes ("Measure the floor expand chevron's narrowed width" and "reword the three places", both 20261112-0153-floor-name-tooltip) are removed from `.sir/backlog.md`. Nothing else in that file changes on this spec's account.
- [ ] **D14** The README tab-walk bullet states the walk the 2026-12-01 run logged as measured: `DungeonNotebookButton`, `AddFloorButton`, `FloorExpandToggle`, reached at press 3. It no longer says the walk is inferred or that the count was not re-measured (Gate 2 D1).
- [ ] **D15** The README opener at `:130-132` and the 9-of-9 record at `:126-128` are true of every measurement the bullets below them now carry. The toggle figure reads as its own run, not as a figure from the 9-of-9 run (Gate 2 D2).

## Scope

- T1 rewords the UiTests README toggle bullet, its opener and the 9-of-9 record (Gate 2 D2), the tab-walk bullet (Gate 2 D1), the `MaximumToggleWidth` summary and the width because-string. It also runs the UiTests and solution gates.
- T2 rewords the ExpandToggle XAML comment and runs the solution gates, after T1.

### Not in scope

- Any change to an assertion bound, const value, padding, token, `MinimumWidthRequest` or test name. T1 criterion 11 and T2 criterion 4 carry it.
- The display-scale row ("Make the Appium size ratchets compare like units", from 2026-09-11-make-the-floor-sidebar-operable), including the class remark at `FloorSidebarAutomationTests.cs:55`. It stays open.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| What display scale was the figure taken at? | 1.25: `LOGPIXELSX` 120 and `AppliedDPI` 120, the scale README `:197-198` already records | 1 | `measurement.md`, "Display scale" |
| Is the figure stable? | Yes. Two runs both logged `21x55` | 1 | `measurement-run.log:28`, `measurement-rerun.log:22` |
| Which date does the shipped prose carry? | 2026-12-01, the local date, matching the README's existing local dates | 1 | `measurement.md`, "The run"; README `:127` |
| Does the measurement confirm the glyph + 2 + 2 composition? | No. A pixel total cannot separate glyph advance, padding and native chrome, so the composition is labelled predicted wherever it stays | 1 | `FloorSidebarAutomationTests.cs:357` logs only `Width x Height` |
| Does the solution build compile the edited because-string? | No. The UiTests project is outside `src/DungeonMaster.sln`, so T1 builds it on its own | 1 | README `:5-8` |
| Do in-solution tests read the edited files? | Yes. `CreateDungeonPopupAutomationIdParityTests` reads the harness `.cs` (its `const string` declarations only). `FloorExpandToggleTests`, `FloorDragHandleTests` and `GeometryScaleTests` read the XAML. So both tasks run the solution tests | 1 | `CreateDungeonPopupAutomationIdParityTests.cs:37`, `:120`; `FloorExpandToggleTests.cs:47`; `FloorDragHandleTests.cs:41`; `GeometryScaleTests.cs:319` |
| Can T1 and T2 build at once? | No. Both build `src/DungeonMaster.sln` into the shared `obj`/`bin`, so T2 runs after T1. No task injects a defect, so there are no injections to order | 1 | Architect report; the manifest's `dependsOn` |
| Who supplies the `git diff` evidence that T1 criteria 11(b) and 12 and T2 criterion 4 name? | The orchestrator, at each review dispatch, because tasks cannot run git | 1 | Project memory, "Orchestrator owns git-history evidence" |
| How are the files indented? | The `.cs` with tabs, README continuation lines with two spaces, and the XAML comment with 21 spaces | 1 | Architect's `cat -A` reads |
| Which conventions bind? | The four bundled disciplines, with no project fragment (`.sir/config.json` sets no `disciplines`). `C:/Users/dmarq/Development/Repos/dm-conventions/backend/dotnet-format.md` is handed to T1 for its `///` edits | 1 | `.sir/config.json`; that file exists |

## Contracts

- None. The two tasks share no interface, and the figure strings are written into each task's criteria.

## Open questions

- None. The Gate 2 decisions are taken at the gate.
