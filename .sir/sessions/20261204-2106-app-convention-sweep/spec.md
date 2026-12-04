# app-convention-sweep

Close backlog rows :18 (one top-level type per file in `DungeonMaster.App`) and :19 (the mechanical `dm-conventions/backend/dotnet-format.md` layout fixes) as they stand at `de3753c`, with no behaviour change.

## Context

Both rows were carried from `2026-10-09-uikit-layer-batch` and re-measured at `de3753c` (`discussion.md`; every figure re-run at Gate 2 by the orchestrator, `gate2-checks.sh` in its scratch, against the clean worktree):

- Row :18: the census in `contracts/C1-measurement.md` section 2 prints 5 lines in 4 files: `FloorMapPalette` in `Graphics/FloorMapDrawable.cs`, `PackLoadResult` in `Assets/ObjectAssets/ObjectPackRegistry.cs`, `PackObjectEntry` in `Assets/ObjectAssets/PackManifest.cs`, and `PlatformCanvasCursor` and `PlatformPointer` in `Services/Platform/PlatformSeams.Unsupported.cs`.
- Row :19: 75 single-line `/// <summary>...</summary>` lines across `src` (`grep -rn --include=*.cs --exclude-dir=obj --exclude-dir=bin -E '/// <summary>.*</summary>' <WT>/src | wc -l`), 8 one-line `*Args` records, and the base lists at `DungeonDetailViewModel.cs:23` and `DungeonListViewModel.cs:17` plus the two-parameter constructor at `DungeonDetailViewModel.cs:54`. The row's `<param>` half is split off (E1, Gate 1).

`dotnet-format.md` §2 (one type per file), §3 and §6 (parameter and base-list layout) and §9 (tag descriptions on their own line, two tabs) are the rules; they reach the implementers through the composed `disciplines/backend.md` and `disciplines/test.md`.

## Definition of done

1. The row :18 census (C1 §2), run against the worktree, prints nothing, and its population still examines the moved types (78 declaration lines, including `Graphics/FloorMapPalette.cs` and `Services/Platform/PlatformCanvasCursor.Unsupported.cs`).
2. `FloorMapPalette`, `PackLoadResult` and `PackObjectEntry` each live in a file named after the type, moved byte-for-byte with their doc comments, in the namespace of the file they left.
3. `PlatformSeams.Unsupported.cs` is split into `PlatformCanvasCursor.Unsupported.cs` and `PlatformPointer.Unsupported.cs` (Gate 2 decision D1, option A), each body inside its own `#if !WINDOWS && !MACCATALYST` block, and the remarks still tell a future author where a new seam's platform-less body goes and still state the no-discard and no-throw rules as governing every `*.Unsupported.cs` body.
4. All 75 single-line summaries in `src` are in the three-line §9 form with their text unchanged: 10 in `FloorMapDrawable.cs` (T1), 28 in `DungeonMaster.App` and `DungeonMaster.App.Core` (T2), 37 in `DungeonMaster.App.Tests` and `DungeonMaster.App.UiTests` (T3).
5. The 8 `*Args` records carry one positional parameter per line.
6. `DungeonDetailViewModel`'s base list and `DungeonListViewModel`'s base list are on their own lines, and `DungeonDetailViewModel`'s two-parameter constructor is wrapped one parameter per line.
7. Every file a task touches or creates is CRLF only, with no lone CR, no space-led line, no trailing whitespace and no BOM (`contracts/bytes.pl`, working-tree bytes).
8. No other line changes: each touched file's LF count equals the figure C1 §5 requires.
9. `dotnet build src/DungeonMaster.sln` succeeds with 0 warnings and 0 errors, and `dotnet build src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj` likewise.
10. `dotnet test src/DungeonMaster.sln --no-build` passes with the base totals: App.UnitTests 238/238, DungeonMaster.Tests 1048/1048, App.Tests 150/150.
11. The row's own whole-`src` checks print nothing at the branch tip: `grep -rn --include=*.cs --exclude-dir=obj --exclude-dir=bin -E '/// <summary>.*</summary>' src`, `grep -rn --include=*.cs --exclude-dir=obj --exclude-dir=bin -E 'record [A-Za-z]+Args[(][A-Za-z]' src`, and the two `grep -n -F` checks of C1 §3.3.
12. In `.sir/backlog.md`, the rows for :18 and :19 (`2026-10-09-uikit-layer-batch` "Resolve the type-versus-filename mismatches" and `2026-10-09-uikit-layer-batch,2026-10-12-ui-layer-batch` "Bring four populations") are removed and one row for the split-off `<param>` half is appended. This bounds those named changes only, not the file's total.

## Scope

The three tasks T1 → T2 → T3 in `manifest.json`, serialized because each builds the solution. `.sir/config.json` gains a `disciplines` map naming `../dm-conventions/backend/dotnet-format.md` for `backend` and `test`, written at spec setup.

### Not in scope

- Row :19's `<param>` half (measure and document the public `DungeonMaster.App` members lacking `<param>`), deferred to a new backlog row at Gate 3 (E1). Single-line `<param>` tags such as those in `RemoveAreaArgs.cs` and `PlaceObjectArgs.cs` belong to that row.
- `PlatformCanvasCursor.cs:14-15`'s stale claim that "Both target frameworks supply an implementing declaration" and that a third one would be a compile error (false since the plain `net10.0` TFM exists): carried to the backlog at Gate 3 (Gate 2 D2).
- `src/DungeonMaster.Tests/App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs:132` citing `Graphics/FloorMapDrawable.cs` line 291 as a commented `TODO(macOS)` blocking call (`grep -c 'TODO(macOS)'` over `FloorMapDrawable.cs` prints 0 at `de3753c`), carried to the backlog at Gate 3.
- `docs/audit/03-app-shell-and-views.md:1641`'s dated AMENDED block recording `ObjectPackRegistry.cs:54` and `FloorMapDrawable.cs:40`: historical, left as written.
- Executing the `DungeonMaster.App.UiTests` facts (they need Appium and a running app); their files are covered by the build and the greps only.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Can two tasks build the solution concurrently? | No: the projects share `obj/` and `bin/`, so every building task is ordered (T1 → T2 → T3). | repo | `src/DungeonMaster.sln`; lessons.md:29 |
| Do new `.cs` files need a csproj edit? | No: SDK default globbing; the App csproj has no `<Compile` item, and `Services/Platform` is outside MAUI's per-TFM `Platforms/` exclusion. | repo | `grep -c '<Compile'` over `DungeonMaster.App.csproj` prints 0 at `de3753c`; architect's scratch rehearsal built `-f net10.0` and `-f net10.0-windows10.0.19041.0` clean |
| Does a `*.Unsupported.cs` file name carry meaning to MAUI? | No: the csproj conditions nothing on file names; the `#if !WINDOWS && !MACCATALYST` guard does the work. | repo | `DungeonMaster.App.csproj` (TargetFrameworks at :9, no filename conditions) |
| Which layout do the base list and the record parameters take? | §3/§6 as the repo already writes it: `<TAB><TAB>: ObservableObject` after a primary-constructor list, `<TAB>: X` after a bare declaration, one record parameter per line. | repo | `CreateDungeonViewModel.cs:14`, `ICommand.cs:9`, `UpdatePlacedObjectArgs.cs:20` |
| Does any source-text hygiene test list the moved types or files? | No: whole-tree scans use `RepoPaths.AppSourceFiles("*.cs")`, which recurses the App root minus obj/bin, so new files stay in scope; file-naming tests name only ViewModels, and none matches the moved lines. | repo | `RepoPaths.cs:57-68`; architect's read of FailureIsSurfaced, NavigationLoadIsObserved, ResultSentinelIsAbsent, NoEagerDmThemeRead tests |
| Does the UiTests project build in the worktree, and is it in the solution? | It builds clean on its own; it is not in `src/DungeonMaster.sln`. | repo | orchestrator probe: `dotnet build <WT>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj` exit 0, `0 Warning(s)`, `0 Error(s)`; `grep -c UiTests src/DungeonMaster.sln` prints 0 |
| Does a build diagnose `<see cref>` in moved doc comments? | No: `GenerateDocumentationFile` is unset, so the byte-for-byte move (verify-blocks) is the guard. | repo | lessons.md:28 |
| Is the summary text and indentation retyped? | No: every spec block was generated from the bytes at `de3753c`. | repo | `contracts/C1-measurement.md` §1 |
| Do new files carry a BOM? | No: 0 of the 32 existing owned files carries one. | repo | `bytes.pl` over the 32 files: `TOTAL OK=32 BAD=0 MISSING=0` |

## Contracts

- [`contracts/C1-measurement.md`](contracts/C1-measurement.md) — the census commands, controls, base figures, the two PlatformSeams options and the required line counts. Rules and instruments, not operations; end state `applied`.
- Instruments: [`contracts/verify-blocks.pl`](contracts/verify-blocks.pl), [`contracts/bytes.pl`](contracts/bytes.pl); specs [`C1-T1.spec`](contracts/C1-T1.spec), [`C1-T1-seams-split.spec`](contracts/C1-T1-seams-split.spec), [`C1-T2.spec`](contracts/C1-T2.spec), [`C1-T3.spec`](contracts/C1-T3.spec).

## Open questions

None. Gate 2 settled D1 (split) and D2 (defer to the backlog).
