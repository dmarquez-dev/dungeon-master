# Source-scan readers

Close two source-scan test rows of `.sir/backlog.md`, both re-measured open at `381749d` (main at session start, after `preflight`): `:29` (a shared `RepoPaths` source reader that fails on an empty glob or an empty file) and `:39` (a source scan pinning `PlaceVertex(` to `.EnsurePlacementOutcome()`).

## Context

- PR mode, `gh` ready.
- `preflight` found a closeout override in `CLAUDE.md:5`, and override lines in the auto-memory at `memory/MEMORY.md:3`, `memory/feedback_git.md:2`, `:3`, `:14`, `memory/project_audit_fix_sessions.md:27`, `:30`; this session follows the plugin's PR closeout.
- The two rows, by their line in `.sir/backlog.md` at `381749d`, and what the discuss phase measured:
  1. `:29` (2026-09-18-result-value-nullability) -- `RepoPaths.AppSourceFiles` is at `src/DungeonMaster.Tests/App/Theme/RepoPaths.cs:57`; its `<remarks>` at `:52-56` say it returns an EMPTY LIST on no match and leave non-emptiness to the caller. `ResultSentinelIsAbsentTests` guards with `.HaveCount(4)` at `src/DungeonMaster.Tests/App/ViewModels/ResultSentinelIsAbsentTests.cs:82` over the fixed `DetailViewModelFileNames` literal (`:46`), each read by `File.ReadAllText` at `:191` with no empty-file check. `FailureIsSurfacedTests` reads `RepoPaths.AppSourceFiles("*ViewModel.cs")` at `src/DungeonMaster.Tests/App/ViewModels/FailureIsSurfacedTests.cs:243` (`File.ReadAllText` at `:247`) and `File.ReadAllLines` at `:69`; the row names its facts at `:145`, `:187`, `:243` (not re-read here). The rule chosen for the reader is Gate 3 of 20261118-0114-backlog-triage, per the row.
  2. `:39` (2026-09-18-drawsessionresult-none-rejection) -- `grep -rn "PlaceVertex(" src --include=*.cs --exclude-dir=obj --exclude-dir=bin`, less test files, prints the declaration `src/DungeonMaster.App.Core/Map/MapDrawingSession.cs:78` and one consumer, `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1631`, already followed by `.EnsurePlacementOutcome()` (declared at `src/DungeonMaster.App/Views/DungeonDetailPage/DrawSessionResultGuard.cs:27`). The model test `ConfigureAwaitDisciplineTests.cs` is the only file in `src/DungeonMaster.Tests/Infrastructure/Async/`.
- `grep -rn --include=*.cs "AppSourceFiles(" src/DungeonMaster.Tests`, less `RepoPaths.cs`, prints 16 lines at `381749d` (`| wc -l`), one of them `FailureIsSurfacedTests.cs:243`.
- Passed over at Gate 1, under the same heading: `:25` (Appium database redirect, a production launch change), `:26` (MauiHostFixture dispatcher exceptions, needs the 6b-i spike re-run), `:27` and `:28` (Appium-only, outside `src/DungeonMaster.sln`).

## Decisions

- Track Standard, branch `test/source-scan-readers` (Gate 1, approved as recommended).
- The reader is a new `RepoPaths` member beside `AppSourceFiles`; `AppSourceFiles` itself and its 15 other call lines stay as they are, out of scope.
- The reader is routed through by `ResultSentinelIsAbsentTests`, the `FailureIsSurfacedTests` facts the row names, and the new `PlaceVertex` scan.
- The `PlaceVertex` scan lives in `DungeonMaster.Tests` beside the other source scans, modelled on `ConfigureAwaitDisciplineTests`, scoped to `src/DungeonMaster.App`, with a must-fail fixture and no analyser project.
- Every demonstration injects the defect into the code or data under test (an empty or missing source for `:29`, a deleted `.EnsurePlacementOutcome()` at the consumer for `:39`), never into the test's expectation, and is green after the revert.
- Implementers and reviewers dispatch on opus; `sir-git` on haiku.
- Gate 3 removes rows `:29` and `:39` from `.sir/backlog.md`.
- No human checks are expected.
