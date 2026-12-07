# Convention-sweep follow-ups

Close the three `.sir/backlog.md` rows that 20261204-2106-app-convention-sweep carried at Gate 3, with no production behaviour change.

## Context

All three rows were re-measured at `fd0565c` (discussion.md, Context) and still hold:

- `src/DungeonMaster.App/Services/Platform/PlatformCanvasCursor.cs` `<remarks>` (lines 6-18) says the implementing declaration lives under `Platforms/Windows` and `Platforms/MacCatalyst`, that "Both target frameworks supply an implementing declaration", and that a third target framework without a third implementation is a compile error. `DungeonMaster.App.csproj:9` lists three target frameworks, and `PlatformCanvasCursor.Unsupported.cs`, guarded by `#if !WINDOWS && !MACCATALYST` at `:1`, supplies the body for every target that is neither, so a new one compiles with the no-op body. `PlatformCanvasCursor.Unsupported.cs:12-15` says `PlatformCanvasCursor` documents the CS8795 tripwire as the point of the pattern.
- `src/DungeonMaster.Tests/App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs:131-132` calls the comment-line fixture the shape of `Graphics/FloorMapDrawable.cs` line 291; `grep -c 'TODO(macOS)'` over that production file prints 0.
- `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs`'s `MovedAreas_AllocateNoMorePerFrameThanUnmovedOnes` compares one `BytesPerFrame` reading per side with an exact `moved <= unmoved`, and failed once in five App.Tests runs in 20261204-2106 (17209 against 17208).

## Definition of done

- [ ] D1 `PlatformCanvasCursor`'s `<remarks>` no longer says "Both target frameworks" supply an implementing declaration, nor that a third target framework without a third implementation is a compile error.
- [ ] D2 The `<remarks>` names the three implementing files: `PlatformCanvasCursor.Windows.cs`, `PlatformCanvasCursor.MacCatalyst.cs` and `PlatformCanvasCursor.Unsupported.cs`, and says how each is selected.
- [ ] D3 The `<remarks>` still documents the CS8795 tripwire, so the cross-reference at `PlatformCanvasCursor.Unsupported.cs:12-15` stays true.
- [ ] D4 The summary of `ScanG4ReportsNothingWhenTheOnlyBlockingCallIsInACommentLine` cites no production file or line: `grep -c 'FloorMapDrawable.cs'` over the test file prints 0 (1 at `fd0565c`).
- [ ] D5 That summary describes the fixture's commented blocking call.
- [ ] D6 `MovedAreas_AllocateNoMorePerFrameThanUnmovedOnes` compares the minimum of at least three measurement rounds per side, with no tolerance.
- [ ] D7 The test still fails with a per-point `TilePoint` allocation injected into `FloorMapDrawable`'s tile-offset path, and passes with a one-shot stray allocation inside one moved round (which fails its `fd0565c` form).
- [ ] D8 20 consecutive filtered runs of the test pass.
- [ ] D9 No production behaviour change: `FloorMapDrawable.cs` is byte-identical to `fd0565c`, T1 changes only the `<remarks>`, the solution builds with 0 warnings and 0 errors, and the full suite passes 238 / 1048 / 150.
- [ ] D10 Every edited file keeps CRLF line endings, checked at byte level.
- [ ] D11 Every edited file keeps tab indentation.
- [ ] D12 The three rows are removed from `.sir/backlog.md` at Gate 3, and no other row is changed by that removal.

## Scope

T1 owns `PlatformCanvasCursor.cs`, T2 owns `SyncOverAsyncIsAbsentTests.cs`, T3 owns `FloorMapDrawableAllocationTests.cs`; they run as a chain T1 → T2 → T3 because they share one worktree's `obj/` and `bin/`.

### Not in scope

- `///` lines outside the blocks these tasks rewrite that already break a sentence.
- The braceless `for` loops in `RepresentativeDrawable`, which T3 leaves unchanged.
- `FloorMapDrawableAllocationTests`' use of xUnit `Assert` rather than the assertion library.
- `PlatformCanvasCursor.Unsupported.cs`, which no task edits.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Can tasks build concurrently? | No; the tasks run as a chain T1 → T2 → T3 | repo | One worktree shares every `src/*/obj` and `bin`; App.Tests builds DungeonMaster.App; DungeonMaster.Tests reads App source text |
| Which tasks inject a defect into a production file? | T3 only, four injections into `FloorMapDrawable.cs`, each reverted and hash-checked; it runs last | repo | manifest T3 criterion 1 |
| Are contracts needed? | None | judgment | Each task owns one file and calls nothing of another's |
| Which domain is T1? | backend | repo | `.sir/sessions/20261204-2106-app-convention-sweep/manifest.json` put App code under backend |
| Does the 20-run check show the fix? | No: it printed `20 1` at `fd0565c`, so the one-shot stray-allocation pair (T3 criteria 6, 7) is the proof | repo (measured) | The T3 criterion 9 loop, run in the worktree at `fd0565c` |
| How many rounds per side? | At least three | judgment | With two, one stray round leaves a single clean reading |
| Is the per-point injection live under .NET 10 escape analysis? | Unknown in advance; T3 criterion 4 checks it against the `fd0565c` test form before any edit, and T3 escalates if it is inert | judgment | — |
| §9 layout for rewritten doc blocks | Two-tab indent, one sentence per line, checked by a perl script with fixture controls | repo | backend and test disciplines §9 |
| Are crefs diagnosed? | No, so an added cref names a type or member, never a file | repo | lessons.md:28 |

## Contracts

None.

## Open questions

None.
