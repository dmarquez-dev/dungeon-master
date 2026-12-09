# summary-sentences-handler-check

Clear two backlog rows: put each sentence of the 23 two-sentence `<summary>` text lines in `src/DungeonMaster.App` on its own `///` line (dotnet-format section 9), and call the `ValidateHandlerRegistrations` self-check from a Debug-only application startup path so a missing or duplicated command handler fails loudly at launch.

## Context

PR mode · gh ready. No CLAUDE.md or auto-memory line overrides the PR closeout (preflight `claudeMd: []`, `memory: []`).

Base: `main` at `9fc34d5` (preflight's fast-forwarded head).

Row 1 - `.sir/backlog.md:42`, filed by 20261209-1756-app-summary-docs. Re-measured at `9fc34d5` with the row's own element regex and sentence predicate (`\.\s+[A-Z0-9<("]`), run on the CRLF working-tree bytes of the 79 files `git ls-files -- 'src/DungeonMaster.App/*.cs'` lists, controls passing (`///\t\tOne. Two.` counts 1; `///\t\tSmall (e.g. the sidebar) ones.` counts 0): 23 lines in 7 files.

| File | Lines |
|---|---|
| `src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` | 13 |
| `src/DungeonMaster.App/Services/Platform/CanvasCursorShape.cs` | 5 |
| `src/DungeonMaster.App/Behaviors/HandCursorBehavior.cs` | 1 |
| `src/DungeonMaster.App/Controls/DmSearchBar/DmSearchBar.xaml.cs` | 1 |
| `src/DungeonMaster.App/Graphics/FloorMapPalette.cs` | 1 |
| `src/DungeonMaster.App/Services/Navigation/INavigationService.cs` | 1 |
| `src/DungeonMaster.App/ViewModels/CreateDungeonViewModel.cs` | 1 |

The census script used at Gate 1 lived in the discuss thread's scratch and does not persist; the spec phase re-creates it from the row's text, which states the regex, the predicate and both controls in full.

Row 2 - `.sir/backlog.md:10`, filed by 2026-08-18-make-failure-observable. Still open at `9fc34d5`: `ValidateHandlerRegistrations(IServiceProvider)` is public at `src/DungeonMaster.Application/DependencyInjection.cs:93` (an `internal` overload at `:113`), and a search of `src` for the name finds callers only in `src/DungeonMaster.Tests` (`ApplicationServiceRegistrationTests.cs`; `DispatcherMissingHandlerTests.cs:9` names it in a comment). `src/DungeonMaster.App/MauiProgram.cs` has a `#if DEBUG` block at `:152-154` (adds debug logging), builds the app at `:156` (`var app = builder.Build();`), and wraps the database-folder creation and the synchronous migration in a `try` at `:162` whose `catch` at `:184-193` admits only `IOException`, `UnauthorizedAccessException`, `OperationCanceledException`, `SqliteException` and `DbUpdateException`, logging them with `Debug.WriteLine`.

## Decisions

- Track: Standard (Gate 1).
- Branch type `chore`; branch `chore/summary-sentences-handler-check`.
- Row 1 is doc comments only: the words of every touched summary are unchanged, only line breaks between sentences change, each new line in the `///` plus two-tab form. Done when the row's census prints 0 with both controls, and a words-unchanged comparison against `9fc34d5` holds, each instrument with a must-fail control.
- Row 2: the self-check runs in Debug builds only (the row's "fails loudly at launch"); Release startup is unchanged. Placement relative to the startup `try`/`catch`, and whether the check's exception propagates or is caught, is the spec phase's to settle from evidence; the default is that it propagates (fails loudly), since the existing catch does not admit `InvalidOperationException`.
- Row 2 gets a test; which test project (App.Tests with its MAUI host fixture, or App.UnitTests) is the spec phase's to choose.
- Agent models: architect, implementers and reviewers opus; sir-git haiku.
- Human checks: none planned. A Debug launch confirming the check passes on the real container is optional.
- Rows not taken this session, by `.sir/backlog.md` line at `9fc34d5`: 11 and 12 (need a startup error surface not yet designed), 13 (build investigation), 14, 15, 16, 39 (need the user at the running app or Visual Studio), 17 (token-family design), 24 (no CI pipeline), 25 (machine-wide tool, outside the repository), 35 (permanently deferred), 40 (amends dm-conventions, another repository), 41 (1891-call sweep, figure from 20261207-1958-test-hygiene-follow-ups at `f8a004e`, needs split sessions).
