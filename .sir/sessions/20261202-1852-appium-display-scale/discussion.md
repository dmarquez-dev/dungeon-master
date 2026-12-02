# Appium display scale

Make the floor-sidebar Appium size ratchets in `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` compare DIU with DIU: derive the display scale at run time, write it to the test output, and convert each pixel measurement to DIU before it meets a DIU threshold. This closes `.sir/backlog.md:25` (row `2026-09-14 2026-09-11-make-the-floor-sidebar-operable`, "Make the Appium size ratchets compare like units ...").

## Context

- PR mode · gh ready (preflight at `f7a9bed`, no CLAUDE.md or auto-memory override lines).
- The backlog row, as filed: asserting DIU thresholds against physical-pixel measurements lets a regression to 20 DIU pass at 1.25 scale; the fixed `MaximumToggleWidth = 40` pixel bound is exceeded by a correct 18-DIU chevron above 40/18 scale; and the class remark claiming a display change can never redden the tests is wrong. Its check: the suite logs the derived scale and every size assertion compares DIU with DIU.
- Re-measured at `f7a9bed` (grep -n over `FloorSidebarAutomationTests.cs`):
  - The UNITS paragraph of the class remarks is `:51-57`; the "can never redden these tests" claim is at `:55`.
  - `MinimumToggleEdge = 23` at `:152`, `MaximumToggleWidth = 40` at `:165` (the row cites `:162` at `e43017c`; the chevron session's comment growth moved it, which is drift), `MinimumHandleClearance = 14` at `:179`.
  - Five assertions compare a pixel measurement with a DIU threshold: notebook button width `:252` and height `:254` against `MinimumToggleEdge`; toggle width `:364` against `MaximumToggleWidth`; toggle height `:366` against `MinimumToggleEdge`; drag-handle clearance `:402` against `MinimumHandleClearance`. The toggle's `Width > 0` (`:362`) and the viewport-wider-than-card comparison (`:278`) compare like with like and need no conversion.
  - `src/DungeonMaster.App.UiTests/README.md` states the same units policy at `:200-203` and the toggle's pixel bound at `:155-159`.
- The row's suggested scale source, the notebook button's "declared DIU size", does not exist as written: `FloorNotebookButton` (`src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml:199-200`) uses `DmIconButton`, which sets `MinimumHeightRequest` to `DmTouchTargetMinimum` (44) and `MinimumWidthRequest` 0 with Padding 14,10 (`src/DungeonMaster.App/Resources/Theme/Controls.Base.xaml:111-114`). Only a 44-DIU minimum height is pinned, not a fixed size.
- The previous session, `20261202-0303-chevron-width-measurement`, measured the narrowed toggle at 21x55 pixels at 1.25 scale on 2026-12-01 (its record; README `:156-158`), and kept this row open by spec.
- Appium runs are out of process and need the user at the machine, so the end-to-end check is a human check at Gate 3.

## Decisions

- Track: Standard (Gate 1, approved by the user).
- Branch: `test/appium-display-scale` (type `test`).
- Scale source: chosen by the spec phase from evidence. The notebook button is not a fixed-size reference as the row assumed; candidates are the OS-reported DPI for the app window or the screen, or an element whose DIU edge is pinned (for example a 44-DIU minimum height that is known to be the rendered height). Whatever is chosen must be logged with the derived scale.
- Thresholds stay DIU figures with their current values (23, 14, and the toggle-width maximum restated as a DIU bound); only the comparison's units change. The restated toggle bound must still fail the un-overridden 44-DIU minimum width and pass the measured 16.8-DIU toggle.
- The class remark's UNITS paragraph and the README's units statements are corrected to describe the DIU-with-DIU comparison; the false "never redden" claim is removed.
- No app code changes; the work is confined to `src/DungeonMaster.App.UiTests`.
- Human check at Gate 3: the user runs `FloorSidebarAutomationTests` against an Appium server and reads the logged scale and the size facts' results.
- Dispatch models: implementer and reviewer on opus, sir-git on haiku.
