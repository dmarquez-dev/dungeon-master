# Test-layer follow-ups

Close three test-layer rows of `.sir/backlog.md` (lines 45, 47 and 48 at `2bd6752`): add a XAML indentation guard test, and bring `FloorMapDrawableAllocationTests.cs` in line with dotnet-format §4 and §9. No production behaviour change.

## Context

PR mode · gh ready (preflight at `2bd6752`; no CLAUDE.md or auto-memory override lines).

All three rows were re-measured at `2bd6752` during discuss and still hold:

- Row :45. `git ls-files "src/*.xaml"` lists 27 files. `git grep -c -E "^ " HEAD -- "src/*.xaml"` printed nothing (exit 1: no space-led line at HEAD); its control `git grep -c -P "^\t" HEAD -- "src/*.xaml" | wc -l` printed 27 (every file has a tab-led line). `.editorconfig:38` is `[*.xaml]` and `:39` is `indent_style = tab` (`grep -n "indent_style = tab" .editorconfig` prints `:39`). A Grep-tool search of the test projects for a XAML indentation test found no file. `src/DungeonMaster.Tests/App/Accessibility/SemanticDescriptionTests.cs:146` locates the App's XAML through `RepoPaths.AppRoot` (`git grep -n "RepoPaths\." HEAD` over it, `FloorExpandToggleTests.cs` and `FloorDragHandleTests.cs` matched only that file).
- Row :47. `git grep -n "///" HEAD -- src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` shows the multi-sentence-per-line or wrapped-sentence blocks still at lines 8-9 (class summary), 12-16 (class remarks), 33-36 (`RepresentativeDrawable` summary), 131-133 and 153-154 (the two `PhantomDistanceLabel_*` summaries), exactly as the row cites at `f7e14d2`.
- Row :48. `git grep -n -A1 "for (var i = 0; i < drawable.Floor.Areas.Count" HEAD -- <that file>` prints the braceless loop at `:58` with its body at `:59`.

Rows passed over at this Gate 1: :10-:18 (App/UI rows, mostly human-check, profiling or design work), :25-:26 (build and tooling), :30 (audit citation sweep), :37 (permanently deferred), :41 (Visual Studio F5, a human check), :42 (AAA rule extension to Act blocks, test-layer but a rule change across three files plus a predicate), :43-:44 (audit record), :46 (App `<param>` measurement and reflow, larger).

## Decisions

- Track: Standard (Gate 1, approved). Dispatch defaults accepted at Gate 1: implementers and reviewers on opus, sir-git on haiku. Branch type `test`; proposed branch `test/test-layer-follow-ups`.
- Scope is exactly backlog rows :45, :47 and :48 at `2bd6752`; each row's own check is part of its definition of done, and the three rows are removed from `.sir/backlog.md` at Gate 3.
- Row :45's test lives in `DungeonMaster.Tests`, enumerates the tracked `src` XAML files (the 27 at `2bd6752`), skips a leading BOM on the first line, and fails on any line starting with a space; a space after a leading tab stays allowed. It must pass at the tip and fail on a fixture holding one space-led line.
- Row :47 reflows only the five cited blocks (one whole sentence per line, two tabs after `///`), changing no wording; row :48 adds braces to the one loop. The App.Tests suite still passes.
- Edited files keep CRLF line endings and tab indentation, checked at byte level (lessons.md:20); new `.cs` files are byte-checked for CRLF before anything builds them.
