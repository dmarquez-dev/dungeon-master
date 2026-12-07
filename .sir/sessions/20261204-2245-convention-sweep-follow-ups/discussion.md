# Convention-sweep follow-ups

Close the three `.sir/backlog.md` rows that 20261204-2106-app-convention-sweep appended at Gate 3 (lines 47, 48 and 49 at `fd0565c`), with no production behaviour change.

## Context

PR mode · gh ready (preflight at `fd0565c`; no CLAUDE.md or auto-memory override lines).

All three rows were re-measured at `fd0565c` during discuss and still hold:

- Row :47. `git grep -n -c 'Both target frameworks' HEAD -- src/DungeonMaster.App/Services/Platform/PlatformCanvasCursor.cs` printed `:1`. `src/DungeonMaster.App/DungeonMaster.App.csproj:9` lists `net10.0;net10.0-windows10.0.19041.0;net10.0-maccatalyst`. `git grep -l 'partial class PlatformCanvasCursor' HEAD -- src` lists four files: the declaration `src/DungeonMaster.App/Services/Platform/PlatformCanvasCursor.cs` and three implementing files, `src/DungeonMaster.App/Platforms/Windows/PlatformCanvasCursor.Windows.cs`, `src/DungeonMaster.App/Platforms/MacCatalyst/PlatformCanvasCursor.MacCatalyst.cs` and `src/DungeonMaster.App/Services/Platform/PlatformCanvasCursor.Unsupported.cs`. The `<remarks>` holds two paragraphs (lines 7-11 and 12-16 as printed by `sed -n '1,30p'` at `fd0565c`): the first says the implementing declaration lives under `Platforms/Windows` and `Platforms/MacCatalyst` and the single-project convention "compiles exactly one of them per target framework", which leaves out the Unsupported file the plain `net10.0` target compiles; the second says "Both target frameworks supply an implementing declaration" and that a third target framework without a third implementation is a compile error.
- Row :48. `git grep -n 'FloorMapDrawable.cs' HEAD -- src/DungeonMaster.Tests/App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs` printed one line, `:132`, `<c>Graphics/FloorMapDrawable.cs</c> line 291, which would otherwise be a false positive.`; `git grep -c 'TODO(macOS)' HEAD -- src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` printed nothing (no match).
- Row :49. `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` defines `BytesPerFrame` at `:63` and `MovedAreas_AllocateNoMorePerFrameThanUnmovedOnes` at `:94`, which compares one `BytesPerFrame` reading per side (`:96-97`). Whether the test fails at `fd0565c` was not measured in discuss.

## Decisions

- Track: Standard (Gate 1, approved). Branch type `chore`; proposed branch `chore/convention-sweep-follow-ups`.
- Scope is exactly backlog rows :47, :48 and :49 at `fd0565c`; each row's own check is part of its definition of done, and the three rows are removed from `.sir/backlog.md` at Gate 3.
- Row :47 covers both `<remarks>` paragraphs of `PlatformCanvasCursor.cs`, not only the second: the first paragraph's "compiles exactly one of them per target framework" is false for the same reason. The rewrite names the three implementing files.
- Row :48 describes the fixture's commented blocking call without citing any production file or line.
- Row :49 takes the row's recommended fix, the minimum of several measurement rounds per side, not a tolerance; the test must still fail with a per-point `TilePoint` allocation re-injected into `FloorMapDrawable`'s tile-offset path, and 20 consecutive filtered runs must pass.
- Edited files keep CRLF line endings and tab indentation, checked at byte level (lessons.md:20).
- Dispatch defaults accepted at Gate 1: implementers and reviewers on opus, sir-git on haiku.
