# app-convention-sweep

Close two App-layer convention rows carried from 2026-10-09-uikit-layer-batch: one top-level type per file in `DungeonMaster.App` (`.sir/backlog.md:18` at `de3753c`), and the mechanical `dm-conventions/backend/dotnet-format.md` layout fixes of `.sir/backlog.md:19` at `de3753c`.

## Context

- PR mode, `gh` ready; preflight at base `main` = `de3753ccfa7c1123f343f6c7cab942f7b03ffbbd`; no CLAUDE.md or auto-memory override lines.
- Row :18, re-measured at `de3753c` with a `git grep` over `src/DungeonMaster.App/*.cs` for unindented type declarations (any modifier, `readonly` included; the control `FloorMapPalette` matched): 4 files declare a top-level type not named after the file:
  - `src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` — `FloorMapPalette` (`public readonly record struct`)
  - `src/DungeonMaster.App/Assets/ObjectAssets/ObjectPackRegistry.cs` — `PackLoadResult` (`public sealed record`)
  - `src/DungeonMaster.App/Assets/ObjectAssets/PackManifest.cs` — `PackObjectEntry` (`internal sealed record`)
  - `src/DungeonMaster.App/Services/Platform/PlatformSeams.Unsupported.cs` — `PlatformCanvasCursor` and `PlatformPointer` (`internal static partial class`, the unsupported-platform halves; the Windows and MacCatalyst halves live in `Platforms/*/PlatformCanvasCursor.*.cs` and `PlatformPointer.*.cs`).
- Row :19, re-measured at `de3753c`:
  - `git grep -c -E '/// <summary>.*</summary>' -- 'src/*.cs'`: 75 lines in 19 files — 35 in `DungeonMaster.App` (8 files), 30 in `DungeonMaster.App.UiTests` (6 files), 7 in `DungeonMaster.App.Tests` (4 files), 3 in `DungeonMaster.App.Core` (`Editor/DrawState.cs`). The row's 70 was at `4d874be`; UiTests drifted 25 → 30.
  - `git grep -n -E 'record [A-Za-z]+Args[(][A-Za-z]' -- 'src/*.cs'`: 8 one-line records, all in `src/DungeonMaster.App/ViewModels/` (`AddAreaWithOutlineArgs`, `MoveAreaOutlineArgs`, `PlaceObjectArgs`, `RemoveAreaArgs`, `RemovePlacedObjectArgs`, `ReorderFloorArgs`, `UpdateAreaArgs`, `UpdateFloorArgs`).
  - The row's `grep -F` checks print `DungeonDetailViewModel.cs:23` (base list), `:54` (two-parameter constructor) and `DungeonListViewModel.cs:17` (base list after a primary-constructor parameter list).
- `FloorMapDrawable.cs` carries both a row-18 type move and 10 of the row-19 summaries, so the spec must sequence or co-own it.
- Memory rule: read `C:\Users\dmarq\Development\Repos\dm-conventions\backend\dotnet-format.md` before any formatting sweep.

## Decisions

- Track: Standard (Gate 1, approved).
- Branch: `chore/app-convention-sweep` (`branchType` `chore`).
- E1 (ambiguous, raised and answered at Gate 1): row :19's `<param>` half — measure the public `DungeonMaster.App` members lacking a `<param>` tag and document them with the other undocumented public sites — is **split off** as its own new backlog row at Gate 3, not done in this session. Carry E1 into `state.json` at spec setup with this answer.
- Row :19's other three populations are in scope whole: the 75 single-line summaries across all four projects (not only `DungeonMaster.App`), the 8 `*Args` records, and the two base lists plus the constructor.
- Row :18: each extra type moves into a file named after it, or the file records beside it why it stays. `PlatformSeams.Unsupported.cs` is examined, not assumed: the spec decides from the csproj's compile conditions and the per-platform partial pattern whether splitting it into two files is right or a recorded reason is.
- No behaviour change; no human checks expected. Proof is the rows' own checks (row :18's census re-run with a `FloorMapPalette` control lists only files recorded as staying; row :19's greps print nothing), a 0-warning `dotnet build src/DungeonMaster.sln`, and a full `dotnet test`.
- On close, rows :18 and :19 are deleted from `.sir/backlog.md` and the split-off `<param>` row is appended.
- Line-ending discipline: keep CRLF and tab indentation; no `Write` on an existing file, no `sed -i`; Edit's trailing-whitespace and lone-CR hazards per `.sir/lessons.md:20`.
- Dispatch models: implementers and reviewer `opus`, `sir-git` `haiku`.
