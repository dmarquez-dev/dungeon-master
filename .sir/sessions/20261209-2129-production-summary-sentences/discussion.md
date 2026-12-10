# production-summary-sentences

Clear two documentation rows of `.sir/backlog.md`: split the two-sentence `<summary>` text lines in the three production projects outside the App (line 42, its production slice), and correct the `MauiProgram.DatabasePathOverride` remark (line 41).

## Context

PR mode · gh ready. No CLAUDE.md or auto-memory line overrides the PR closeout (preflight at `cd50df4`, `claudeMd: []`, `memory: []`).

Base: `main` at `cd50df4` (merge of PR #42, `20261209-1949-summary-sentences-handler-check`). That session split the 23 App lines and filed both rows this session takes.

Backlog line 42 (`.sir/backlog.md:42` at `cd50df4`) defines the count: over every `.cs` file under `src`, skipping directories named `bin` and `obj`, read the CRLF bytes split on CRLF, and count each line lying strictly between a line whose text after its leading tabs is exactly `/// <summary>` and the next whose text after its leading tabs is exactly `/// </summary>` that matches the regex `\.\s+[A-Z0-9<("]`; controls: `///<TAB><TAB>One. Two.` counts 1 and `///<TAB><TAB>Small (e.g. the sidebar) ones.` counts 0.

Measured this session at `cd50df4` with that scan (script `count_summ.py` in the discuss thread's scratch, both controls asserted): TOTAL 485; DungeonMaster.Tests 325, App.Tests 56, App.UiTests 36, App.UnitTests 33, App.Core 21, Application 11, Domain 3, matching the row's figures at `e381110`. The 35 production lines, `file line` at `cd50df4`:

- App.Core (21, 11 files): `Editor/CanvasRect.cs` 4; `Editor/FloorReorderDrop.cs` 4, 59; `Editor/FloorReorderKeys.cs` 4; `Editor/FloorReorderNearest.cs` 10, 22, 34; `Editor/MapEditorState.cs` 41, 95, 322; `Editor/ToolChange.cs` 4; `Interop/CapturedSubscription.cs` 42, 70, 91; `Map/AreaOutlineGeometry.cs` 6, 11; `Map/MapDrawingSession.cs` 11; `Map/MapHitTester.cs` 14; `Timing/ILongPressTimer.cs` 28, 41, 42.
- Application (11, 8 files): `DependencyInjection.cs` 169; `Common/Behaviors/ValidationFailureCollector.cs` 12; `Common/Dispatch/Dispatcher.cs` 21, 82; `Common/Results/Result.cs` 34; `Common/Results/ResultOfT.cs` 27, 52, 117; `Features/Dungeons/Commands/AddPlacedObject/AddPlacedObjectCommandValidator.cs` 13; `Features/Dungeons/Commands/ReorderFloor/ReorderFloorCommandValidator.cs` 6; `Features/Dungeons/Commands/UpdatePlacedObject/UpdatePlacedObjectCommandValidator.cs` 13.
- Domain (3, 3 files): `Entities/MutationOutcome.cs` 9; `Entities/Floors/PlacedObject.cs` 60; `ValueObjects/PathSegment.cs` 35.

Paths are relative to `src/DungeonMaster.<Project>/`. Note `ILongPressTimer.cs` 41 and 42 are adjacent lines; a line may hold more than two sentences, so the split is per sentence, not into two.

Backlog line 41: `src/DungeonMaster.App/MauiProgram.cs:24` at `cd50df4` reads `A process-wide static rather than a parameter because the only production call site is` (the remark continues on the following line). `git grep -n "MauiProgram.CreateMauiApp()" -- src/DungeonMaster.App/Platforms` at `cd50df4` lists exactly `Platforms/MacCatalyst/AppDelegate.cs:12` and `Platforms/Windows/App.xaml.cs:28`.

## Decisions

- Track Standard, approved at Gate 1. Branch `docs/production-summary-sentences`, branch type `docs`.
- Scope is the 35 production lines in App.Core, Application and Domain plus the line-41 remark; the four test projects' 450 lines are out of scope and stay on line 42.
- At Gate 3, line 42 is rewritten to the remaining test-project figure and line 41 is removed.
- Each sentence goes on its own `///` plus two-tab line, words unchanged, per dotnet-format §9 (`../dm-conventions/backend/dotnet-format.md`); the convention file is read before any edit, per the project's memory.
- Proof reuses the 20261209-1949-summary-sentences-handler-check approach: the row's scan prints 0 for the three projects, words and non-comment bytes are unchanged against the base, CRLF is preserved, and the Debug solution build reports 0 warnings and every test suite passes.
- The remark rewording names both platform entry points and keeps the reason the entry points take no parameter.
- Agents on opus; sir-git on haiku. No human checks: no behaviour changes.
