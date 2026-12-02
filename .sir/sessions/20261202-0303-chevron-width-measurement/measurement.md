# Chevron width measurement

Taken by the spec phase before Gate 2, per E1 (`state.json`). The figures below are quoted from the two saved
console outputs beside this file; nothing here is recalled.

## The run

- Tree: the session worktree `C:/dm-wt/20261202-0303-chevron-width-measurement`, at `3bded2a` (= `origin/main`), clean
  (`git status --short` printed nothing before and after).
- App under test: `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`
  in the worktree, 0 Warning(s), 0 Error(s); the harness launched
  `C:\dm-wt\20261202-0303-chevron-width-measurement\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.exe`
  (every `Describe()` line in the logs names it).
- Server: `appium --address 127.0.0.1 --port 4723`; `http://127.0.0.1:4723/status` answered `"ready":true`, build `3.7.0`.
- Date: 2026-12-01 local (UTC-8), 2026-12-02 UTC; the logs were written at 19:13:16 and 19:13:50 local (03:13Z).

## Results

1. `measurement-run.log` — `dotnet test src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~DungeonMaster.App.UiTests.FloorSidebarAutomationTests" --logger "console;verbosity=detailed"`:
   `Total tests: 9`, `Passed: 9`.
   - `:28` `FloorExpandToggle[0] size = 21x55` — the fact under measurement, `FloorExpandToggleMeasuresAtLeast23HighAndAtMost40Wide`.
   - `:21` `FloorNotebookButton[0] size = 30x55` — its control, `ControlFloorNotebookButtonMeasuresAtLeast23By23`.
   - `:50-53` the tab walk: `focus at page entry = NavigationViewBackButton`, `Tab 1 -> DungeonNotebookButton`,
     `Tab 2 -> AddFloorButton`, `Tab 3 -> FloorExpandToggle`.
2. `measurement-rerun.log` — the same command with `--filter "FullyQualifiedName~FloorExpandToggleMeasuresAtLeast23HighAndAtMost40Wide"`:
   `Total tests: 1`, `Passed: 1`; `:22` `FloorExpandToggle[0] size = 21x55`.

## Display scale, and how it was read

- `(Get-ItemProperty 'HKCU:\Control Panel\Desktop\WindowMetrics').AppliedDPI` printed `120`.
- `GetDeviceCaps` on the screen DC from a DPI-aware PowerShell process printed
  `LOGPIXELSX=120 LOGPIXELSY=120 DESKTOPHORZRES=1920 DESKTOPVERTRES=1200 scale=1.25`.
- 120 / 96 = 1.25, the scale `README.md:197-198` already records for this display.

## What the figure says

- Width 21 pixels at 1.25 scale, which is 16.8 DIU (21 / 1.25). Height 55 pixels, which is the 44-DIU implicit-style minimum height at 1.25.
- Against the predictions the rows ask to reword: the because-string's "at most 23 pixels at 1.25 scale" and the summary's
  "at most 18 DIU ... 23 at 1.25" hold (21 <= 23; 16.8 <= 18); the README's "below 23" holds in either unit; the XAML's
  "below Microsoft's 23-DIU minimum" holds (16.8 < 23).
- Against the assertion: 21 <= `MaximumToggleWidth` 40, and 55 >= `MinimumToggleEdge` 23. No bound is at issue.
