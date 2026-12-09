# C1: summary form, LoadPackAsync wrap, MapEditorState provenance, and the instruments

Session 20261209-1756-app-summary-docs. Frozen at Gate 2. Every figure below was measured by the architect in the worktree `C:/dm-wt/20261209-1756-app-summary-docs` at `14c8570`, or on its own scratch copy of the files with this contract's targets applied (named "predicted"), with the command beside it. Session-relative names: `C1` is this file, `C2` is `C2-targets.md`, both in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/`.

## 1. The section 9 form of a `<summary>` element, as this repository applies it

Source: dotnet-format section 9, "## 9. XML Documentation Comments" in `disciplines/backend.md` of this session (lines 413-457 of that file). The rules, R1 to R8, bind every `<summary>` element T1 to T5 rewrite; R1 alone binds every line of doc text T6 adds, which section 3 places (Gate 2 D5).

- R1. Three kinds of line, all CRLF-terminated, with no trailing whitespace: the opener `<indent>/// <summary>`, one or more text lines `<indent>///<TAB><TAB><sentence>`, and the closer `<indent>/// </summary>`. `<indent>` is tabs only, the same on every line of the element, and is the element's indentation at the base, unchanged.
- R2. One sentence per text line. A sentence ends with a period, and the line ends with that period. Two sentences never share a line, and a sentence is never broken across lines ("Line breaks occur only at sentence boundaries. Never break a sentence across multiple `///` lines.").
- R3. No line-length limit applies. A long sentence stays on one line, however long; §9 forbids the break, and neither `disciplines/backend.md` nor `.editorconfig` sets a maximum line length (`grep -niE 'line length|max_line_length' <file>` exited 1 for each, at `14c8570`; the control `printf 'max_line_length = 120\nA line length rule\n' | grep -ciE 'line length|max_line_length'` printed 2). This is what session 20261208-2034-app-param-docs did with its re-broken `<param>` blocks (its `contracts/expected.md` §7 targets include single sentences well over 150 characters).
- R4. A sentence boundary is a period followed by whitespace and then the start of the next sentence: an uppercase letter, a digit, `<`, `(` or `"`. A period followed by a lowercase word is not a boundary: the one such case among the 145 elements is `(e.g. the 300px sidebar)` in `Controls/DmDivider/DmDivider.xaml.cs`, which stays inside its sentence. A period inside a token (`Tokens.xaml`, `<c>FloorReorderNearest.Resolve</c>`, `cref="DmTheme.ToPlatform"`) is not a boundary.
- R5. Inline tags (`<see cref="..."/>`, `<see langword="..."/>`, `<c>...</c>`, `<paramref name="..."/>`) are part of the sentence that holds them. A line is never broken inside or beside one; a sentence may begin with one (`<see cref="ScrollGoldLight"/> resolves a DIFFERENT key ...`), and then that tag starts the line.
- R6. Words, punctuation and inline tags are unchanged. The text lines of the base element are joined with one space where they broke, then broken after each sentence-ending period; any run of spaces at a boundary goes with the break (`object.  This` in `Platforms/Windows/App.xaml.cs` becomes two lines). No word is added, removed or reworded: every one of the 145 elements already ends each sentence with a period (the architect's reference reformatter flagged none without one), so none needs a word change. `summary_shape.py`'s DOCW field is the check.
- R7. A `<para>` inside a `<summary>` (4 elements: `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:170-189` and `:313-334`, `Theme/DmTheme.cs:468-480` and `:484-496`) cannot be in the section 9 form, because its `<para>` and `</para>` lines end in no period. Gate 2 decision D1 (default): the text before the first `<para>` stays in the `<summary>`; every `<para>` block moves, in order, with its `<para>` and `</para>` lines, into a new `<remarks>` element placed directly after `</summary>` (none of the four members has a `<remarks>` at the base). The moved lines take the repository's existing remarks form, `<indent>///<TAB><TAB><para>`, one sentence per line, `<indent>///<TAB><TAB></para>`, as `Behaviors/DispatcherLongPressTimer.cs:11-26` has it, and the element is closed by `<indent>/// </remarks>`. C2 gives each one's exact lines.
- R8. Nothing else changes: no other doc element (`<remarks>`, `<param>`, `<returns>`, ...), and no non-`///` line, except the one declaration of section 2.

C2 lists all 145 elements with their base and target lines, grouped by task. A target there is R1 to R7 applied; where an implementer reads a rule differently from C2, C2 is the frozen reading and the difference is an escalation, not a local choice.

## 2. The `LoadPackAsync` declaration (T1)

`src/DungeonMaster.App/Assets/ObjectAssets/ObjectPackRegistry.cs:26` at `14c8570` (Read tool) is the one line

```text
<TAB>public static async Task<PackLoadResult?> LoadPackAsync(string packId, CancellationToken cancellationToken = default)
```

and becomes, by dotnet-format section 3 ("Regular (body) constructor and method parameters: one per line when there are 2 or more", `disciplines/backend.md` line 118, and its `HandleAsync` example at lines 156-161), the three lines

```text
<TAB>public static async Task<PackLoadResult?> LoadPackAsync(
<TAB><TAB>string packId,
<TAB><TAB>CancellationToken cancellationToken = default)
```

CRLF-terminated, no trailing whitespace. The `{` on line 27 and the body are untouched. Two calls in the body take two or more arguments on one line (`:32` `DeserializeAsync<PackManifest>(stream, cancellationToken: ...)` and `:60` `new PackLoadResult(...)`), which section 3's "Method Call Arguments" would also wrap; they are outside this session's scope (Gate 1: the one declaration only) and stay as they are.

Measured: `grep -c 'LoadPackAsync(string packId, CancellationToken' <file>` prints 1 on the worktree file at `14c8570` and 0 on the architect's predicted copy. `summary_shape.py` CODE is `8574ff7ea94bfaaf` on both (a wrap changes only whitespace), and CODEX goes from `1f1f0ea1a5aea897` to `aba6f62ef13b1a68`, LF from 67 to 69.

## 3. MapEditorState provenance (T6)

Source of the mapping: `.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/contracts/app-core-editor.cs`, tracked; its `MapEditorState` declaration carries 18 `Was ...` notes (`grep -c 'Was \`' <that file>` prints 18 in the worktree at `14c8570`), one per member, lines 325-387. Gate 1 decision: the mapping goes into `src/DungeonMaster.App.Core/Editor/MapEditorState.cs`'s doc comments, and no comment there cites that contract's path or any `.sir/` or `.dir-sdlc/` path (`.sir/lessons.md` line 26).

Placement (repo evidence: the frozen contract put each note on its own member): one sentence per member, in that member's `<remarks>`.

- Where the member has no `<remarks>` (16 members), a new element goes directly after its `</summary>` line and before its declaration: `<TAB>/// <remarks>`, `<TAB>///<TAB><TAB><sentence>`, `<TAB>/// </remarks>`.
- Where it already has one (`SelectedFloorId`, `FocusedAreaId`: each has `A change raises <see cref="PropertyChanged"/> once, after the new value is stored.`), the sentence is one new line `<TAB>///<TAB><TAB><sentence>` directly before that element's `<TAB>/// </remarks>` line.
- No existing doc line in the file changes (Gate 1: the file's other App.Core comments are not reformatted; its 13 non-section-9 summaries stay as they are, `summary_shape.py` NOTFORM=13 before and after).

The 18 sentences, exactly (the old declaration is the contract's text verbatim, inside `<c>`):

| Member | Sentence |
|---|---|
| `ObjectDragThreshold` | `Replaces <c>DungeonDetailPage</c>'s former <c>private const float ObjectDragThreshold = 6f</c>.` |
| `SelectedFloorId` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_selectedFloorId</c>.` |
| `FocusedAreaId` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_focusedAreaId</c>.` |
| `DrawState` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_drawState</c>.` |
| `IsMoveDragging` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_isMoveDragging</c>.` |
| `DraggingAreaId` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_draggingAreaId</c>.` |
| `MoveGrabTile` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_moveGrabTile</c>.` |
| `PanAnchorScreen` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>PointF? _panAnchorScreen</c>.` |
| `GhostRotation` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_ghostRotation</c>.` |
| `HoveredObjectId` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_hoveredObjectId</c>.` |
| `SelectedObjectId` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_selectedObjectId</c>.` |
| `PopupBounds` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>RectF _popupBounds</c>.` |
| `LastTouchPoint` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>PointF _lastTouchPoint</c>.` |
| `PendingObjectClickId` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_pendingObjectClickId</c>.` |
| `ObjectDragAnchorScreen` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>PointF _objectDragAnchorScreen</c>.` |
| `IsObjectDragConfirmed` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_isObjectDragConfirmed</c>.` |
| `ObjectDragTargetCanvas` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_objectDragTargetCanvas</c>.` |
| `ObjectLongPressHandled` | `Replaces <c>DungeonDetailPage</c>'s former private field <c>_objectLongPressHandled</c>.` |

"Former" is measured: for each of the 17 field names and `ObjectDragThreshold`, `grep -c -- <name> src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` prints 0 in the worktree at `14c8570`, while the control `grep -c -- _viewModel <same file>` prints 112. `DungeonDetailPage` is written `<c>`, not `<see cref>`, because App.Core does not reference the App project (`src/DungeonMaster.App.Core/DungeonMaster.App.Core.csproj` lines 8-9 reference Domain and Application only).

Measured on the architect's predicted copy: 50 lines added (16 x 3 + 2), `grep -cF "Replaces <c>DungeonDetailPage</c>'s former" <file>` prints 18 (0 at the base), and `summary_shape.py` prints LF 364 to 414, CODE `ce356bfc8c88d1fc` and CODEX `059f754a44c42e3a` unchanged, DOCX `403079b6190582ef` to `c45bf0da689e3d5c`.

## 4. The instruments

Both live beside this file and run with the Python on the path; neither reads git.

### 4.1 `summary_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py <mode> ...`, modes `census <root>`, `shape <root> <rel>...` and `selftest`; its docstring defines every field. NOTFORM is the backlog row's census exactly: `<summary>` occurrences on `///` lines minus matches of the row's regex on the CRLF working-tree bytes.

`census` walks every `*.cs` file under `<root>` and skips directories named `bin` and `obj`, where the row named the files `git ls-files` lists. The two populations agree at `14c8570` by count: the walk lists 79 files under `src/DungeonMaster.App` (`find C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*' | wc -l` prints 79), and the orchestrator's `git ls-files` census printed 79. Set equality is the orchestrator's to confirm, since no task runs git.

Fixture controls (`selftest`, 29 cases, printed `SELFTEST PASS=29 FAIL=0` at authoring): a single-line `/// <summary>X.</summary>` counts NOTFORM 1 and a section 9 block counts 0 (the row's two controls); near-misses that must count 1: a sentence line without its period, one tab, one space instead of two tabs, a sentence broken across two lines, a `<para>` inside the summary, a trailing space after the period, a closer indented unlike its opener, an LF-only block, text on the opener line; MIDSENT 1 for two sentences on one line (which NOTFORM counts 0: the row's regex cannot see it) and for a sentence followed by `<see .../>`, MIDSENT 0 for `(e.g. the sidebar)`; XMLBAD 0 for a well-formed run and 1 for an unclosed summary and for a `<para>` moved without its closer; DOCW equal across a re-break and across a `<para>` moved into `<remarks>`, different for a changed word and a duplicated line; DOCX different across a re-break; CODE equal across a wrapped declaration and CODEX different; CODEX equal across a doc-only change; CODE different for a changed code token.

Second count of the census population: `grep -r --include='*.cs' --exclude-dir=bin --exclude-dir=obj -o '^[[:space:]]*///.*<summary>' C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App | wc -l` printed 460, equal to `census` SUMMARIES.

XMLBAD agrees with the compiler: on a scratch copy of App.Core (with Domain and Application) whose `MapEditorState.cs` lost the `///<TAB><TAB></para>` line closing its class remarks, the documentation build reported `warning CS1570` at `MapEditorState.cs(22,7)` and `(23,1)`, and `summary_shape.py shape` printed XMLBAD=1 for that file (0 at the base).

### 4.2 `doc_diag.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/doc_diag.py <log>` tallies the diagnostic lines of a build log and ends with `TOTAL LINES= NON1591= APPSRC1591= APPCS1570=`; its docstring defines them.

The documentation build, D-BUILD: `dotnet build C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App/DungeonMaster.App.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false > <log> 2>&1`. At `14c8570` it exited 0, `93 Warning(s)`, `0 Error(s)`, and `doc_diag.py` printed:

```text
CS1591 DungeonMaster.App.csproj obj 112
CS1591 DungeonMaster.Domain.csproj src 74
FILES CS1591 C:\dm-wt\20261209-1756-app-summary-docs\src\DungeonMaster.Domain\Entities\Floors\ObjectKind.cs
TOTAL LINES=186 NON1591=0 APPSRC1591=0 APPCS1570=0
```

So at the base every App and App.Core source file is clean, and the build also compiles App.Core with documentation on (its project reports nothing). Must-fire controls, both run on the scratch copy of App.Core named in 4.1 with `dotnet build <copy>/src/DungeonMaster.App.Core/DungeonMaster.App.Core.csproj -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: the missing `</para>` printed `TOTAL LINES=78 NON1591=4 APPSRC1591=0 APPCS1570=4`; deleting the four-line `<summary>` of `ObjectDragThreshold` printed `TOTAL LINES=2 NON1591=0 APPSRC1591=2 APPCS1570=0`. (The copy's path holds `\src\DungeonMaster.App.Core\`, which is what APPSRC1591 and APPCS1570 match.)

### 4.3 Solution build and tests (T7)

- S-BUILD: `dotnet build C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.sln > <log> 2>&1`; at `14c8570`, run after D-BUILD, it exited 0 with `0 Warning(s)` and `0 Error(s)`.
- S-TEST: `dotnet test C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.sln --no-build > <log> 2>&1`, run after S-BUILD; at `14c8570` it exited 0 and printed three summary lines: `Passed!  - Failed:     0, Passed:   238, Skipped:     0, Total:   238` (`DungeonMaster.App.UnitTests.dll`), `Passed:  1065 ... Total:  1065` (`DungeonMaster.Tests.dll`), `Passed:   150 ... Total:   150` (`DungeonMaster.App.Tests.dll`). No task adds or removes a test (every owned path is a non-test `.cs` file), so the totals must not move.

## 5. Per-task figures

A file's predicted line is its base line with the targets of C2 (T1 to T5) or section 3 (T6), and for T1 section 2, applied. For every T1 to T5 file the predicted line keeps the base CODE, CODEX (except `ObjectPackRegistry.cs`), DOCW, BOM, LONECR, XMLBAD and MIDSENT, and has NOTFORM=0, SUMBLOCKS=SUMMARIES, CR=LF; LF and DOCX move. Over the 42 files: base `TOTAL FILES=42 SUMMARIES=377 SUMBLOCKS=232 NOTFORM=145 FILESNOTFORM=41 MIDSENT=18 XMLBAD=0`, predicted `TOTAL FILES=42 SUMMARIES=377 SUMBLOCKS=377 NOTFORM=0 FILESNOTFORM=0 MIDSENT=18 XMLBAD=0`, LF delta -186.

### T1

Command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App App.xaml.cs Behaviors/CanvasLongPressDetector.cs Behaviors/DispatcherLongPressTimer.cs Behaviors/HandCursorBehavior.cs Behaviors/HoverOrLongPressBehavior.cs Converters/GuidEqualityConverter.cs Converters/NotNullConverter.cs DatabasePathSelection.cs MauiProgram.cs Platforms/Windows/App.xaml.cs Platforms/Windows/PlatformCanvasCursor.Windows.cs Services/Navigation/INavigationService.cs Assets/ObjectAssets/ObjectPackRegistry.cs`

Base (measured at `14c8570`):

```text
App.xaml.cs LF=44 CR=44 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=9276ca5064f2006e CODEX=e6554492c2316fdc DOCW=0b996500b58c5663 DOCX=a35f90b89ea41fc2
Behaviors/CanvasLongPressDetector.cs LF=111 CR=111 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=4 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=dfa688e996082c0e CODEX=6ad1f6cd35bbaa5b DOCW=0d4a72ae6d9fc118 DOCX=9d9f07cd2b89d33a
Behaviors/DispatcherLongPressTimer.cs LF=101 CR=101 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=0 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=30580d89f92799af CODEX=902cb0b54f4ea411 DOCW=c82a13f77a851990 DOCX=7f598e749bffa3bc
Behaviors/HandCursorBehavior.cs LF=169 CR=169 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=1 NOTFORM=3 MIDSENT=1 XMLBAD=0 CODE=c71c2e76c800b58f CODEX=3a42dc4c30960058 DOCW=829cab0ebf73fbec DOCX=6d2f6c6e3ebf45ca
Behaviors/HoverOrLongPressBehavior.cs LF=169 CR=169 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=4 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=f039b564afbad02b CODEX=5ee851f3d1ec4bfd DOCW=c8dab9ad79bad5b8 DOCX=a81de9714028c023
Converters/GuidEqualityConverter.cs LF=72 CR=72 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=0 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=f2d9e8fe2bc1a251 CODEX=762e3bb4afa34391 DOCW=8c9a2769bafd9ca8 DOCX=56b3171650d1ecc0
Converters/NotNullConverter.cs LF=71 CR=71 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=0 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=f284c435091118d2 CODEX=b9f8462d04197dd0 DOCW=064ffe1105b92af1 DOCX=7c3a54b848925c75
DatabasePathSelection.cs LF=139 CR=139 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=2 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=a14de1797eb7301b CODEX=36e7955990929ce0 DOCW=c790b5227a4b055b DOCX=7ff24bd139526c74
MauiProgram.cs LF=230 CR=230 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=2 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=ff99ca60d6609785 CODEX=f827b227dfd7e2a7 DOCW=db201d0933540041 DOCX=6e8fd89861aada4c
Platforms/Windows/App.xaml.cs LF=212 CR=212 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=1 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=7aae6988cb3f7421 CODEX=1e74d4314a0103e6 DOCW=1a70abd6489007a2 DOCX=99e49624f82e200d
Platforms/Windows/PlatformCanvasCursor.Windows.cs LF=73 CR=73 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=0 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=25efeeef8ab558ff CODEX=c27fc72b71f52f4d DOCW=d841870979325279 DOCX=86ad1d2694926342
Services/Navigation/INavigationService.cs LF=32 CR=32 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 MIDSENT=1 XMLBAD=0 CODE=949fbedca6735ffa CODEX=224e281b6f702e4e DOCW=821b155988a9a9ab DOCX=d1548031b0dc3c41
Assets/ObjectAssets/ObjectPackRegistry.cs LF=67 CR=67 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8574ff7ea94bfaaf CODEX=1f1f0ea1a5aea897 DOCW=a9a12c4565b517be DOCX=3bfc2424e096ebae
```

Predicted after the task (measured on the architect's scratch copy with C2's targets applied):

```text
App.xaml.cs LF=43 CR=43 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=9276ca5064f2006e CODEX=e6554492c2316fdc DOCW=0b996500b58c5663 DOCX=20b1a4229045ad58
Behaviors/CanvasLongPressDetector.cs LF=108 CR=108 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dfa688e996082c0e CODEX=6ad1f6cd35bbaa5b DOCW=0d4a72ae6d9fc118 DOCX=a7eea601a6054bd0
Behaviors/DispatcherLongPressTimer.cs LF=100 CR=100 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=30580d89f92799af CODEX=902cb0b54f4ea411 DOCW=c82a13f77a851990 DOCX=eedfacaebe3d68fe
Behaviors/HandCursorBehavior.cs LF=165 CR=165 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=c71c2e76c800b58f CODEX=3a42dc4c30960058 DOCW=829cab0ebf73fbec DOCX=cb281c6038e4177c
Behaviors/HoverOrLongPressBehavior.cs LF=166 CR=166 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f039b564afbad02b CODEX=5ee851f3d1ec4bfd DOCW=c8dab9ad79bad5b8 DOCX=fe376290ed21f641
Converters/GuidEqualityConverter.cs LF=66 CR=66 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f2d9e8fe2bc1a251 CODEX=762e3bb4afa34391 DOCW=8c9a2769bafd9ca8 DOCX=6c55aa77efeeae86
Converters/NotNullConverter.cs LF=67 CR=67 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f284c435091118d2 CODEX=b9f8462d04197dd0 DOCW=064ffe1105b92af1 DOCX=2ac151220bae5bf9
DatabasePathSelection.cs LF=138 CR=138 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a14de1797eb7301b CODEX=36e7955990929ce0 DOCW=c790b5227a4b055b DOCX=12e06d7a85cba4ec
MauiProgram.cs LF=227 CR=227 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff99ca60d6609785 CODEX=f827b227dfd7e2a7 DOCW=db201d0933540041 DOCX=3dfede299d6102bf
Platforms/Windows/App.xaml.cs LF=210 CR=210 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7aae6988cb3f7421 CODEX=1e74d4314a0103e6 DOCW=1a70abd6489007a2 DOCX=c1f24581b5bce3c0
Platforms/Windows/PlatformCanvasCursor.Windows.cs LF=72 CR=72 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=25efeeef8ab558ff CODEX=c27fc72b71f52f4d DOCW=d841870979325279 DOCX=cfcc1da97415c69c
Services/Navigation/INavigationService.cs LF=31 CR=31 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=949fbedca6735ffa CODEX=224e281b6f702e4e DOCW=821b155988a9a9ab DOCX=23973b97edf8fa77
Assets/ObjectAssets/ObjectPackRegistry.cs LF=69 CR=69 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8574ff7ea94bfaaf CODEX=aba6f62ef13b1a68 DOCW=a9a12c4565b517be DOCX=3bfc2424e096ebae
```

### T2

Command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs Controls/BookmarkTabShape.cs Controls/DmCard/DmCard.xaml.cs Controls/DmDivider/DmDivider.xaml.cs Controls/DmInlineEditor/DmInlineEditor.xaml.cs Controls/DmPopup/DmPopup.xaml.cs Controls/DmSearchBar/DmSearchBar.xaml.cs Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs Controls/NotebookAffordance.cs Controls/NotebookView/NotebookView.xaml.cs`

Base (measured at `14c8570`):

```text
Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs LF=261 CR=261 LONECR=0 BOM=0 SUMMARIES=17 SUMBLOCKS=13 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=b60bf3d646ee1e92 CODEX=d4ca61b2d7efd72d DOCW=b052483d1ac21f18 DOCX=9301cf68722d10ac
Controls/BookmarkTabShape.cs LF=54 CR=54 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=604a6113e149a505 CODEX=91e8e076f57b19c7 DOCW=f6719a1a5e2822db DOCX=6061f99f9917ce44
Controls/DmCard/DmCard.xaml.cs LF=225 CR=225 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=7 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=4eff728e174a3006 CODEX=663d26d255729ebd DOCW=1decaef4e2c59e8d DOCX=b66c387fd924a922
Controls/DmDivider/DmDivider.xaml.cs LF=39 CR=39 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=2 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=dc275ee8a4039480 CODEX=d6e0dc6eb88d7390 DOCW=1769975675fbcb51 DOCX=aa6dcb7916a97dae
Controls/DmInlineEditor/DmInlineEditor.xaml.cs LF=486 CR=486 LONECR=0 BOM=0 SUMMARIES=24 SUMBLOCKS=20 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=c8032fbdd7271797 CODEX=638a0ef5c9099113 DOCW=d7df0847043a5bda DOCX=c67b038a5fce819b
Controls/DmPopup/DmPopup.xaml.cs LF=178 CR=178 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=8 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=c5a1c46d20883212 CODEX=87ebb9802bbfa7d2 DOCW=99d98624838c1024 DOCX=153f053c6b8e9c85
Controls/DmSearchBar/DmSearchBar.xaml.cs LF=38 CR=38 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=1 XMLBAD=0 CODE=ff56b605a5eee4eb CODEX=17f3ba9dbfe543ad DOCW=f5721ef16b96560c DOCX=f0114428d5316781
Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs LF=553 CR=553 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=20 NOTFORM=10 MIDSENT=0 XMLBAD=0 CODE=cd09c20229b4284a CODEX=9eef0ff077da8593 DOCW=f8069d718b34dc67 DOCX=206c173e2f03b88f
Controls/NotebookAffordance.cs LF=54 CR=54 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=94b446281297e483 CODEX=0f585ad001bff47d DOCW=0aa882c7bd2cff2c DOCX=94a67e68e5251067
Controls/NotebookView/NotebookView.xaml.cs LF=515 CR=515 LONECR=0 BOM=0 SUMMARIES=18 SUMBLOCKS=13 NOTFORM=5 MIDSENT=0 XMLBAD=0 CODE=5603092508c11e27 CODEX=b6af81b4d471e6a5 DOCW=51a69f91f89ca7b2 DOCX=d86c974e17e38960
```

Predicted after the task (measured on the architect's scratch copy with C2's targets applied):

```text
Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs LF=254 CR=254 LONECR=0 BOM=0 SUMMARIES=17 SUMBLOCKS=17 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=b60bf3d646ee1e92 CODEX=d4ca61b2d7efd72d DOCW=b052483d1ac21f18 DOCX=1597489c33f85390
Controls/BookmarkTabShape.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=604a6113e149a505 CODEX=91e8e076f57b19c7 DOCW=f6719a1a5e2822db DOCX=f73308db1f8a8b6d
Controls/DmCard/DmCard.xaml.cs LF=222 CR=222 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=4eff728e174a3006 CODEX=663d26d255729ebd DOCW=1decaef4e2c59e8d DOCX=20e17f8a0d9e8868
Controls/DmDivider/DmDivider.xaml.cs LF=37 CR=37 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dc275ee8a4039480 CODEX=d6e0dc6eb88d7390 DOCW=1769975675fbcb51 DOCX=5929409ad9e5636a
Controls/DmInlineEditor/DmInlineEditor.xaml.cs LF=480 CR=480 LONECR=0 BOM=0 SUMMARIES=24 SUMBLOCKS=24 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c8032fbdd7271797 CODEX=638a0ef5c9099113 DOCW=d7df0847043a5bda DOCX=3a4527f8af439ccb
Controls/DmPopup/DmPopup.xaml.cs LF=174 CR=174 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c5a1c46d20883212 CODEX=87ebb9802bbfa7d2 DOCW=99d98624838c1024 DOCX=9b0b410d50fa066a
Controls/DmSearchBar/DmSearchBar.xaml.cs LF=37 CR=37 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=ff56b605a5eee4eb CODEX=17f3ba9dbfe543ad DOCW=f5721ef16b96560c DOCX=dd00170ccb7f50c7
Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs LF=529 CR=529 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=cd09c20229b4284a CODEX=9eef0ff077da8593 DOCW=f8069d718b34dc67 DOCX=f3e68ccdf90bd448
Controls/NotebookAffordance.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=94b446281297e483 CODEX=0f585ad001bff47d DOCW=0aa882c7bd2cff2c DOCX=38cfbc664216135b
Controls/NotebookView/NotebookView.xaml.cs LF=510 CR=510 LONECR=0 BOM=0 SUMMARIES=18 SUMBLOCKS=18 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=5603092508c11e27 CODEX=b6af81b4d471e6a5 DOCW=51a69f91f89ca7b2 DOCX=7a1f30ae25b8d649
```

### T3

Command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App Graphics/FloorMapDrawable.cs Graphics/FloorMapPalette.cs Theme/DmTheme.cs`

Base (measured at `14c8570`):

```text
Graphics/FloorMapDrawable.cs LF=863 CR=863 LONECR=0 BOM=0 SUMMARIES=38 SUMBLOCKS=26 NOTFORM=12 MIDSENT=13 XMLBAD=0 CODE=626c6877b862c90b CODEX=f0ea9411a7bda2d0 DOCW=73c20f5cbdc49413 DOCX=16b1d7a4cdd6d26f
Graphics/FloorMapPalette.cs LF=99 CR=99 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 MIDSENT=1 XMLBAD=0 CODE=36010ce3682b2c4f CODEX=05447cebd8ce2a94 DOCW=b65738a2310afb60 DOCX=21d66c8e4a67110f
Theme/DmTheme.cs LF=580 CR=580 LONECR=0 BOM=0 SUMMARIES=58 SUMBLOCKS=42 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=edde5c1157ca8337 CODEX=4a6ec450f223bceb DOCW=02e19a44f1653f4d DOCX=03e5b1d0a5b2b6b9
```

Predicted after the task (measured on the architect's scratch copy with C2's targets applied):

```text
Graphics/FloorMapDrawable.cs LF=854 CR=854 LONECR=0 BOM=0 SUMMARIES=38 SUMBLOCKS=38 NOTFORM=0 MIDSENT=13 XMLBAD=0 CODE=626c6877b862c90b CODEX=f0ea9411a7bda2d0 DOCW=73c20f5cbdc49413 DOCX=33892aa6e0321e34
Graphics/FloorMapPalette.cs LF=98 CR=98 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=36010ce3682b2c4f CODEX=05447cebd8ce2a94 DOCW=b65738a2310afb60 DOCX=007821af951736e1
Theme/DmTheme.cs LF=541 CR=541 LONECR=0 BOM=0 SUMMARIES=58 SUMBLOCKS=58 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=edde5c1157ca8337 CODEX=4a6ec450f223bceb DOCW=02e19a44f1653f4d DOCX=519147aa2cbf7167
```

### T4

Command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App ViewModels/CreateDungeonViewModel.cs ViewModels/DungeonDetailViewModel.cs ViewModels/DungeonHeaderViewModel.cs ViewModels/FloorListViewModel.cs ViewModels/IDungeonEditingContext.cs ViewModels/MapCanvasViewModel.cs ViewModels/RemovePlacedObjectArgs.cs ViewModels/UpdateAreaArgs.cs ViewModels/UpdateFloorArgs.cs ViewModels/UpdatePlacedObjectArgs.cs`

Base (measured at `14c8570`):

```text
ViewModels/CreateDungeonViewModel.cs LF=87 CR=87 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=4 NOTFORM=3 MIDSENT=1 XMLBAD=0 CODE=7fc1b8486f14f0dd CODEX=49e1f3e53b441e4f DOCW=543869d704f30cca DOCX=dea2aba8b413daca
ViewModels/DungeonDetailViewModel.cs LF=286 CR=286 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=9 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=542e2aeb3b91f3f4 CODEX=12f1fc25f534585f DOCW=b382e4b5af3bc69c DOCX=71959df14ef69612
ViewModels/DungeonHeaderViewModel.cs LF=98 CR=98 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=4 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=df40027393da7aff CODEX=df0315db73648fac DOCW=13180d92c5f34b07 DOCX=fbe03507d2888899
ViewModels/FloorListViewModel.cs LF=269 CR=269 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=6 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=0d53078d169bdfe6 CODEX=47bb94eb6e3ac022 DOCW=364aa5d107e1ab84 DOCX=1b7d302007d8ec1b
ViewModels/IDungeonEditingContext.cs LF=103 CR=103 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=0 NOTFORM=7 MIDSENT=0 XMLBAD=0 CODE=4f8ff2900f8a5ab1 CODEX=823ca84627d33c58 DOCW=7d19d27a88f77ae5 DOCX=e205639120eaa30c
ViewModels/MapCanvasViewModel.cs LF=382 CR=382 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=6 NOTFORM=6 MIDSENT=0 XMLBAD=0 CODE=7fd0fedc948f4b5c CODEX=0d38cb1e704e4eb9 DOCW=b9d6377e64b9ade5 DOCX=8eef6e867452d129
ViewModels/RemovePlacedObjectArgs.cs LF=15 CR=15 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=0 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=1837c96f770d86b6 CODEX=6331001b268590d7 DOCW=550e718c2522494f DOCX=502759b3fb6454db
ViewModels/UpdateAreaArgs.cs LF=27 CR=27 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=0 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=a31cb6e889be0bd5 CODEX=ea073bce9cea447d DOCW=90e92d70f4a15a7a DOCX=2a19de427d24de2a
ViewModels/UpdateFloorArgs.cs LF=23 CR=23 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=0 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=491919a1441e5f51 CODEX=ba035494c3102cd4 DOCW=92e53b22cd9e3ffe DOCX=823001ef6309202a
ViewModels/UpdatePlacedObjectArgs.cs LF=35 CR=35 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=0 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=8f0afda86ff53dcf CODEX=4daa1e661abb566a DOCW=cca1af6d40a88aee DOCX=ddcebb19e5feeef1
```

Predicted after the task (measured on the architect's scratch copy with C2's targets applied):

```text
ViewModels/CreateDungeonViewModel.cs LF=83 CR=83 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=7fc1b8486f14f0dd CODEX=49e1f3e53b441e4f DOCW=543869d704f30cca DOCX=b1dc7c67935d22e4
ViewModels/DungeonDetailViewModel.cs LF=283 CR=283 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=542e2aeb3b91f3f4 CODEX=12f1fc25f534585f DOCW=b382e4b5af3bc69c DOCX=766a2470dd4a083b
ViewModels/DungeonHeaderViewModel.cs LF=96 CR=96 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=df40027393da7aff CODEX=df0315db73648fac DOCW=13180d92c5f34b07 DOCX=32784c7be50943af
ViewModels/FloorListViewModel.cs LF=267 CR=267 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=0d53078d169bdfe6 CODEX=47bb94eb6e3ac022 DOCW=364aa5d107e1ab84 DOCX=e4af9204e6acfa3c
ViewModels/IDungeonEditingContext.cs LF=94 CR=94 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=4f8ff2900f8a5ab1 CODEX=823ca84627d33c58 DOCW=7d19d27a88f77ae5 DOCX=9071f01b0ea26635
ViewModels/MapCanvasViewModel.cs LF=377 CR=377 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7fd0fedc948f4b5c CODEX=0d38cb1e704e4eb9 DOCW=b9d6377e64b9ade5 DOCX=f3af18299401b343
ViewModels/RemovePlacedObjectArgs.cs LF=15 CR=15 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1837c96f770d86b6 CODEX=6331001b268590d7 DOCW=550e718c2522494f DOCX=681d6e6c560195d3
ViewModels/UpdateAreaArgs.cs LF=27 CR=27 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a31cb6e889be0bd5 CODEX=ea073bce9cea447d DOCW=90e92d70f4a15a7a DOCX=5c6d121c6c88d621
ViewModels/UpdateFloorArgs.cs LF=23 CR=23 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=491919a1441e5f51 CODEX=ba035494c3102cd4 DOCW=92e53b22cd9e3ffe DOCX=e12c5cb6932f4cb0
ViewModels/UpdatePlacedObjectArgs.cs LF=35 CR=35 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8f0afda86ff53dcf CODEX=4daa1e661abb566a DOCW=cca1af6d40a88aee DOCX=c60f2edc23198bec
```

### T5

Command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs Views/DungeonDetailPage/DrawSessionResultGuard.cs Views/DungeonDetailPage/DungeonDetailPage.xaml.cs Views/DungeonDetailPage/PaletteThumb.cs Views/DungeonDetailPage/ToolTileView.xaml.cs Views/DungeonDetailPage/ZoomLevelGuard.cs`

Base (measured at `14c8570`):

```text
Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs LF=66 CR=66 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=0 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=1a8f0a3df47d79cf CODEX=163e8257ba6d142d DOCW=49e4d58269d68dd2 DOCX=fdf602721600a1e2
Views/DungeonDetailPage/DrawSessionResultGuard.cs LF=48 CR=48 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=e5adad1973409562 CODEX=938df2812eef41bb DOCW=3be20e63daca672d DOCX=bf1b597fd1daefda
Views/DungeonDetailPage/DungeonDetailPage.xaml.cs LF=2762 CR=2762 LONECR=0 BOM=0 SUMMARIES=24 SUMBLOCKS=10 NOTFORM=14 MIDSENT=0 XMLBAD=0 CODE=d37e4c65bd1e7d89 CODEX=f462b3d83e96a533 DOCW=ffc7c01bbca11c16 DOCX=2eff7d67058314c3
Views/DungeonDetailPage/PaletteThumb.cs LF=159 CR=159 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=2 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=13f3573751849641 CODEX=c0622cfb29b10527 DOCW=b515239ac3d78a85 DOCX=fdc90ba24e62481c
Views/DungeonDetailPage/ToolTileView.xaml.cs LF=130 CR=130 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=6 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=33385bbc06d01630 CODEX=14be235053f53b71 DOCW=7c3468c4060a4279 DOCX=857cfe9da50a0006
Views/DungeonDetailPage/ZoomLevelGuard.cs LF=55 CR=55 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=4 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=ff9bf00916931f91 CODEX=4dacf6fee34628a3 DOCW=0b4bac5705b9d004 DOCX=a9ec8313e839d8b1
```

Predicted after the task (measured on the architect's scratch copy with C2's targets applied):

```text
Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs LF=64 CR=64 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1a8f0a3df47d79cf CODEX=163e8257ba6d142d DOCW=49e4d58269d68dd2 DOCX=9d329119fcd6680e
Views/DungeonDetailPage/DrawSessionResultGuard.cs LF=46 CR=46 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e5adad1973409562 CODEX=938df2812eef41bb DOCW=3be20e63daca672d DOCX=e6b443e452947abe
Views/DungeonDetailPage/DungeonDetailPage.xaml.cs LF=2748 CR=2748 LONECR=0 BOM=0 SUMMARIES=24 SUMBLOCKS=24 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=d37e4c65bd1e7d89 CODEX=f462b3d83e96a533 DOCW=ffc7c01bbca11c16 DOCX=9fa69d59df7b608f
Views/DungeonDetailPage/PaletteThumb.cs LF=152 CR=152 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=13f3573751849641 CODEX=c0622cfb29b10527 DOCW=b515239ac3d78a85 DOCX=a55b764b7e30bd4c
Views/DungeonDetailPage/ToolTileView.xaml.cs LF=127 CR=127 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=33385bbc06d01630 CODEX=14be235053f53b71 DOCW=7c3468c4060a4279 DOCX=43f688434eb3d247
Views/DungeonDetailPage/ZoomLevelGuard.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff9bf00916931f91 CODEX=4dacf6fee34628a3 DOCW=0b4bac5705b9d004 DOCX=810980e4cdcb8d93
```

### T6

Command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App.Core Editor/MapEditorState.cs`

Base (measured at `14c8570`):

```text
Editor/MapEditorState.cs LF=364 CR=364 LONECR=0 BOM=0 SUMMARIES=27 SUMBLOCKS=14 NOTFORM=13 MIDSENT=1 XMLBAD=0 CODE=ce356bfc8c88d1fc CODEX=059f754a44c42e3a DOCW=7d914e20ea0f73dd DOCX=403079b6190582ef
```

Predicted:

```text
Editor/MapEditorState.cs LF=414 CR=414 LONECR=0 BOM=0 SUMMARIES=27 SUMBLOCKS=14 NOTFORM=13 MIDSENT=1 XMLBAD=0 CODE=ce356bfc8c88d1fc CODEX=059f754a44c42e3a DOCW=3f8611fbd6cb2986 DOCX=c45bf0da689e3d5c
```

## 6. Whole-tree figures (T7)

`summary_shape.py census C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App`, last line: base `TOTAL FILES=79 SUMMARIES=460 SUMBLOCKS=315 NOTFORM=145 FILESNOTFORM=41 MIDSENT=23 XMLBAD=0`; predicted (on a scratch copy of all 79 files with C2's targets and section 2 applied) `TOTAL FILES=79 SUMMARIES=460 SUMBLOCKS=460 NOTFORM=0 FILESNOTFORM=0 MIDSENT=23 XMLBAD=0`. The 23 MIDSENT lines sit in summary elements already in the row's form at the base, which this session does not touch (Gate 2 question D2: whether to re-break them too).

The predicted `census` output in full follows. For the 37 files no task owns, each line is the base line unchanged (`diff` of the base and predicted outputs differs on exactly 43 lines: the 42 owned App files and TOTAL), so a line that differs from this listing at the tip is a change no task was meant to make.

```text
App.xaml.cs LF=43 CR=43 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=9276ca5064f2006e CODEX=e6554492c2316fdc DOCW=0b996500b58c5663 DOCX=20b1a4229045ad58
AppShell.xaml.cs LF=21 CR=21 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=01e8eb52b3f9238e CODEX=d588434b4a3cd0d3 DOCW=b48ee7159d0473da DOCX=d3fc334287e29a83
AssemblyInfo.cs LF=3 CR=3 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f527ff3e390f0b7d CODEX=1dee57151d8b7496 DOCW=e3b0c44298fc1c14 DOCX=e3b0c44298fc1c14
Assets/ObjectAssets/ObjectAssetCatalogue.cs LF=21 CR=21 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=02c91ab4e6a381de CODEX=061b0d8f93eff973 DOCW=677056a2d9787cfa DOCX=0f01cf68ecb468ce
Assets/ObjectAssets/ObjectKindInfo.cs LF=228 CR=228 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=aa6585151efaa215 CODEX=2bdfcc307a28e4ce DOCW=58e6e9369474ebe1 DOCX=c90dd079dba59904
Assets/ObjectAssets/ObjectPackRegistry.cs LF=69 CR=69 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8574ff7ea94bfaaf CODEX=aba6f62ef13b1a68 DOCW=a9a12c4565b517be DOCX=3bfc2424e096ebae
Assets/ObjectAssets/PackLoadResult.cs LF=24 CR=24 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=9e86e237a5afc1e9 CODEX=10b7b1e033e89463 DOCW=b7055c1db643dd32 DOCX=ba495b0a2ce97f25
Assets/ObjectAssets/PackManifest.cs LF=8 CR=8 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=225056fe7509bf94 CODEX=5a2211198194561b DOCW=e3b0c44298fc1c14 DOCX=e3b0c44298fc1c14
Assets/ObjectAssets/PackObjectEntry.cs LF=7 CR=7 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=46fce868f5f3e23f CODEX=8e8451773066298b DOCW=e3b0c44298fc1c14 DOCX=e3b0c44298fc1c14
Behaviors/BehaviorCursorShape.cs LF=22 CR=22 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a6695dae945b495b CODEX=837649c72c9163cb DOCW=acb2d3ad8bcf2e1b DOCX=a6fa4da6078e7ecf
Behaviors/CanvasLongPressDetector.cs LF=108 CR=108 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dfa688e996082c0e CODEX=6ad1f6cd35bbaa5b DOCW=0d4a72ae6d9fc118 DOCX=a7eea601a6054bd0
Behaviors/DispatcherLongPressTimer.cs LF=100 CR=100 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=30580d89f92799af CODEX=902cb0b54f4ea411 DOCW=c82a13f77a851990 DOCX=eedfacaebe3d68fe
Behaviors/HandCursorBehavior.cs LF=165 CR=165 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=c71c2e76c800b58f CODEX=3a42dc4c30960058 DOCW=829cab0ebf73fbec DOCX=cb281c6038e4177c
Behaviors/HoverOrLongPressBehavior.cs LF=166 CR=166 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f039b564afbad02b CODEX=5ee851f3d1ec4bfd DOCW=c8dab9ad79bad5b8 DOCX=fe376290ed21f641
Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs LF=254 CR=254 LONECR=0 BOM=0 SUMMARIES=17 SUMBLOCKS=17 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=b60bf3d646ee1e92 CODEX=d4ca61b2d7efd72d DOCW=b052483d1ac21f18 DOCX=1597489c33f85390
Controls/BookmarkTabShape.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=604a6113e149a505 CODEX=91e8e076f57b19c7 DOCW=f6719a1a5e2822db DOCX=f73308db1f8a8b6d
Controls/DmCard/DmCard.xaml.cs LF=222 CR=222 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=4eff728e174a3006 CODEX=663d26d255729ebd DOCW=1decaef4e2c59e8d DOCX=20e17f8a0d9e8868
Controls/DmConfirmPopup/DmConfirmPopup.xaml.cs LF=91 CR=91 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=3871cfcc5373f082 CODEX=30c4e97405e35b04 DOCW=9685793c68b98464 DOCX=0b778ed426ec263c
Controls/DmDivider/DmDivider.xaml.cs LF=37 CR=37 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dc275ee8a4039480 CODEX=d6e0dc6eb88d7390 DOCW=1769975675fbcb51 DOCX=5929409ad9e5636a
Controls/DmFlagBanner/DmFlagBanner.xaml.cs LF=34 CR=34 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=b2fa2222a60a2a9a CODEX=4b475e8964bed29c DOCW=6959b67d9dd12ad9 DOCX=58a649aba747e68b
Controls/DmInlineEditor/DmInlineEditor.xaml.cs LF=480 CR=480 LONECR=0 BOM=0 SUMMARIES=24 SUMBLOCKS=24 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c8032fbdd7271797 CODEX=638a0ef5c9099113 DOCW=d7df0847043a5bda DOCX=3a4527f8af439ccb
Controls/DmPopup/DmPopup.xaml.cs LF=174 CR=174 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c5a1c46d20883212 CODEX=87ebb9802bbfa7d2 DOCW=99d98624838c1024 DOCX=9b0b410d50fa066a
Controls/DmSearchBar/DmSearchBar.xaml.cs LF=37 CR=37 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=ff56b605a5eee4eb CODEX=17f3ba9dbfe543ad DOCW=f5721ef16b96560c DOCX=dd00170ccb7f50c7
Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs LF=529 CR=529 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=cd09c20229b4284a CODEX=9eef0ff077da8593 DOCW=f8069d718b34dc67 DOCX=f3e68ccdf90bd448
Controls/NotebookAffordance.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=94b446281297e483 CODEX=0f585ad001bff47d DOCW=0aa882c7bd2cff2c DOCX=38cfbc664216135b
Controls/NotebookView/NotebookKind.cs LF=22 CR=22 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6b729a19aa19a017 CODEX=06d38f3eca5a5b97 DOCW=41725c5907aa2786 DOCX=ee675cf85ba3a0c8
Controls/NotebookView/NotebookSaveArgs.cs LF=30 CR=30 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=06af19116da686cc CODEX=a46d1a064dad0d69 DOCW=d6bfd6d4025d907c DOCX=29b814cbc7b716c0
Controls/NotebookView/NotebookTarget.cs LF=31 CR=31 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=86bb4bef681bda14 CODEX=5ee4eb718c664e9d DOCW=c6b52fa1870d2e19 DOCX=87a1fdfff04ef213
Controls/NotebookView/NotebookView.xaml.cs LF=510 CR=510 LONECR=0 BOM=0 SUMMARIES=18 SUMBLOCKS=18 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=5603092508c11e27 CODEX=b6af81b4d471e6a5 DOCW=51a69f91f89ca7b2 DOCX=7a1f30ae25b8d649
Converters/GuidEqualityConverter.cs LF=66 CR=66 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f2d9e8fe2bc1a251 CODEX=762e3bb4afa34391 DOCW=8c9a2769bafd9ca8 DOCX=6c55aa77efeeae86
Converters/NotNullConverter.cs LF=67 CR=67 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f284c435091118d2 CODEX=b9f8462d04197dd0 DOCW=064ffe1105b92af1 DOCX=2ac151220bae5bf9
DatabasePathSelection.cs LF=138 CR=138 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a14de1797eb7301b CODEX=36e7955990929ce0 DOCW=c790b5227a4b055b DOCX=12e06d7a85cba4ec
Extensions/NavigationExtensions.cs LF=58 CR=58 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=5f22adab5c2b8275 CODEX=a549b2e745f3b104 DOCW=b79e3b0441aa84a9 DOCX=bffb078601098ecd
Graphics/FloorMapDrawable.cs LF=854 CR=854 LONECR=0 BOM=0 SUMMARIES=38 SUMBLOCKS=38 NOTFORM=0 MIDSENT=13 XMLBAD=0 CODE=626c6877b862c90b CODEX=f0ea9411a7bda2d0 DOCW=73c20f5cbdc49413 DOCX=33892aa6e0321e34
Graphics/FloorMapPalette.cs LF=98 CR=98 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=36010ce3682b2c4f CODEX=05447cebd8ce2a94 DOCW=b65738a2310afb60 DOCX=007821af951736e1
MauiProgram.cs LF=227 CR=227 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff99ca60d6609785 CODEX=f827b227dfd7e2a7 DOCW=db201d0933540041 DOCX=3dfede299d6102bf
Platforms/MacCatalyst/AppDelegate.cs LF=13 CR=13 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=08db298a3484c49e CODEX=71a35196819906a3 DOCW=adad26bd6402d1ec DOCX=704280a763d8e445
Platforms/MacCatalyst/PlatformCanvasCursor.MacCatalyst.cs LF=40 CR=40 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1c9548a29cf69274 CODEX=1cc9b474a90cd01b DOCW=7dd403be1a03ed0c DOCX=b34a739bce1efccc
Platforms/MacCatalyst/PlatformPointer.MacCatalyst.cs LF=22 CR=22 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6d9dfcdbb7759ccd CODEX=ebc8f991b5cd7c1d DOCW=9cc6363061eb874f DOCX=b8f11052510076b1
Platforms/MacCatalyst/Program.cs LF=18 CR=18 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a49cc0169c8fc2c9 CODEX=555822398dbd8886 DOCW=10a1c127ed4cfd05 DOCX=cbcde08ee62ad7f0
Platforms/Windows/App.xaml.cs LF=210 CR=210 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7aae6988cb3f7421 CODEX=1e74d4314a0103e6 DOCW=1a70abd6489007a2 DOCX=c1f24581b5bce3c0
Platforms/Windows/PlatformCanvasCursor.Windows.cs LF=72 CR=72 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=25efeeef8ab558ff CODEX=c27fc72b71f52f4d DOCW=d841870979325279 DOCX=cfcc1da97415c69c
Platforms/Windows/PlatformPointer.Windows.cs LF=20 CR=20 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6cc20f3d04934f9d CODEX=643da32d374ea4ea DOCW=56ec4d099bbd4bdf DOCX=be7d96570998e0c8
Services/Navigation/INavigationService.cs LF=31 CR=31 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=949fbedca6735ffa CODEX=224e281b6f702e4e DOCW=821b155988a9a9ab DOCX=23973b97edf8fa77
Services/Navigation/ShellNavigationService.cs LF=43 CR=43 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ea94df82c0168c38 CODEX=c5410197fe2436fc DOCW=ee19ed2bed578dfe DOCX=eebc263cdd2c7cbd
Services/Navigation/ShellRoutes.cs LF=19 CR=19 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=757666b38bcc5840 CODEX=e684e66524c585d3 DOCW=4cad5f341521ede6 DOCX=389a4e0c62a95e08
Services/Platform/CanvasCursorShape.cs LF=40 CR=40 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=5 XMLBAD=0 CODE=8762bd7358805641 CODEX=0ff0eb36a2dce67e DOCW=1d52e792197a0cfa DOCX=2da45ff319d5cade
Services/Platform/PlatformCanvasCursor.Unsupported.cs LF=47 CR=47 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=03666ff20060d6d4 CODEX=466e019d1ab3a91a DOCW=7acb6eda4f6d57af DOCX=faf0439e3d19fabb
Services/Platform/PlatformCanvasCursor.cs LF=31 CR=31 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=0725d20141fe4b03 CODEX=b8f95644397714fb DOCW=e9b3375415d8eac4 DOCX=a8879f0a63c5f282
Services/Platform/PlatformPointer.Unsupported.cs LF=20 CR=20 LONECR=0 BOM=0 SUMMARIES=0 SUMBLOCKS=0 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7cf7d5dbecba86c8 CODEX=61f947489837bfd6 DOCW=5ba49bffc6842757 DOCX=a6a0b7faef9e8047
Services/Platform/PlatformPointer.cs LF=28 CR=28 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7c8d8d26e465eaf4 CODEX=b9eeec0007c007ae DOCW=c5b03a1981edd19a DOCX=7a39b54f96c45464
Theme/DmTheme.cs LF=541 CR=541 LONECR=0 BOM=0 SUMMARIES=58 SUMBLOCKS=58 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=edde5c1157ca8337 CODEX=4a6ec450f223bceb DOCW=02e19a44f1653f4d DOCX=519147aa2cbf7167
ViewModels/AddAreaWithOutlineArgs.cs LF=16 CR=16 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=af54a0cce46a967a CODEX=613cdbe123c968c8 DOCW=9260de5130b8a870 DOCX=a5b9d7616c7c17bf
ViewModels/CreateDungeonViewModel.cs LF=83 CR=83 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=7fc1b8486f14f0dd CODEX=49e1f3e53b441e4f DOCW=543869d704f30cca DOCX=b1dc7c67935d22e4
ViewModels/DungeonDetailViewModel.cs LF=283 CR=283 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=542e2aeb3b91f3f4 CODEX=12f1fc25f534585f DOCW=b382e4b5af3bc69c DOCX=766a2470dd4a083b
ViewModels/DungeonHeaderViewModel.cs LF=96 CR=96 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=df40027393da7aff CODEX=df0315db73648fac DOCW=13180d92c5f34b07 DOCX=32784c7be50943af
ViewModels/DungeonListViewModel.cs LF=115 CR=115 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e5bb91a9bf465a4c CODEX=f62ad85734bb2937 DOCW=37772303aec650ca DOCX=1423a13def360ebc
ViewModels/FloorListViewModel.cs LF=267 CR=267 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=0d53078d169bdfe6 CODEX=47bb94eb6e3ac022 DOCW=364aa5d107e1ab84 DOCX=e4af9204e6acfa3c
ViewModels/IDungeonEditingContext.cs LF=94 CR=94 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=4f8ff2900f8a5ab1 CODEX=823ca84627d33c58 DOCW=7d19d27a88f77ae5 DOCX=9071f01b0ea26635
ViewModels/MapCanvasViewModel.cs LF=377 CR=377 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7fd0fedc948f4b5c CODEX=0d38cb1e704e4eb9 DOCW=b9d6377e64b9ade5 DOCX=f3af18299401b343
ViewModels/MoveAreaOutlineArgs.cs LF=20 CR=20 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a95232141028b342 CODEX=9891a8c794648391 DOCW=5273ab647b690a8e DOCX=d87a09ac481c79b7
ViewModels/PlaceObjectArgs.cs LF=29 CR=29 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=fa545e9b03e73186 CODEX=1c07c15788a62996 DOCW=4dcc3f8563c5c3b6 DOCX=b225c2cca55e368e
ViewModels/RemoveAreaArgs.cs LF=14 CR=14 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=88f1dcb0082d381e CODEX=6a5f5d47fd27926b DOCW=1fe48c21acf015e2 DOCX=1eece9ef118a0bf2
ViewModels/RemovePlacedObjectArgs.cs LF=15 CR=15 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1837c96f770d86b6 CODEX=6331001b268590d7 DOCW=550e718c2522494f DOCX=681d6e6c560195d3
ViewModels/ReorderFloorArgs.cs LF=14 CR=14 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c9c61a4e9f875520 CODEX=44f291748fb47676 DOCW=17398df6a417fd24 DOCX=c2d4e73a32b332ac
ViewModels/UpdateAreaArgs.cs LF=27 CR=27 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a31cb6e889be0bd5 CODEX=ea073bce9cea447d DOCW=90e92d70f4a15a7a DOCX=5c6d121c6c88d621
ViewModels/UpdateFloorArgs.cs LF=23 CR=23 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=491919a1441e5f51 CODEX=ba035494c3102cd4 DOCW=92e53b22cd9e3ffe DOCX=e12c5cb6932f4cb0
ViewModels/UpdatePlacedObjectArgs.cs LF=35 CR=35 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8f0afda86ff53dcf CODEX=4daa1e661abb566a DOCW=cca1af6d40a88aee DOCX=c60f2edc23198bec
Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs LF=64 CR=64 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1a8f0a3df47d79cf CODEX=163e8257ba6d142d DOCW=49e4d58269d68dd2 DOCX=9d329119fcd6680e
Views/DungeonDetailPage/ControlsPaletteView.xaml.cs LF=54 CR=54 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ac0e00868c6ccedc CODEX=7fe2a40b3bc98f1b DOCW=ac360a0e6bf403ef DOCX=dcfcc0989664ef51
Views/DungeonDetailPage/DrawSessionResultGuard.cs LF=46 CR=46 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e5adad1973409562 CODEX=938df2812eef41bb DOCW=3be20e63daca672d DOCX=e6b443e452947abe
Views/DungeonDetailPage/DungeonDetailPage.xaml.cs LF=2748 CR=2748 LONECR=0 BOM=0 SUMMARIES=24 SUMBLOCKS=24 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=d37e4c65bd1e7d89 CODEX=f462b3d83e96a533 DOCW=ffc7c01bbca11c16 DOCX=9fa69d59df7b608f
Views/DungeonDetailPage/KeyChord.cs LF=23 CR=23 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=0134674f4abbd2eb CODEX=4192a4efde2065ed DOCW=b5f2aa49ba627401 DOCX=a6e6d6e54ca45731
Views/DungeonDetailPage/ObjectPaletteView.xaml.cs LF=410 CR=410 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=860953fe03db23fa CODEX=66e97d4282392205 DOCW=22da94a05df046e0 DOCX=ddd392a64ff64701
Views/DungeonDetailPage/PaletteThumb.cs LF=152 CR=152 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=13f3573751849641 CODEX=c0622cfb29b10527 DOCW=b515239ac3d78a85 DOCX=a55b764b7e30bd4c
Views/DungeonDetailPage/SecondaryPaletteView.xaml.cs LF=67 CR=67 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=d0f2c4c91441f688 CODEX=131ec4e7d6d47c41 DOCW=e8d0a56eb5c3801a DOCX=4e6ec52ce7062a94
Views/DungeonDetailPage/ToolTileView.xaml.cs LF=127 CR=127 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=33385bbc06d01630 CODEX=14be235053f53b71 DOCW=7c3468c4060a4279 DOCX=43f688434eb3d247
Views/DungeonDetailPage/ZoomLevelGuard.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff9bf00916931f91 CODEX=4dacf6fee34628a3 DOCW=0b4bac5705b9d004 DOCX=810980e4cdcb8d93
Views/DungeonListPage/DungeonListPage.xaml.cs LF=186 CR=186 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=9c74b7e5ffb24208 CODEX=dc0ad51feebf116c DOCW=96d1fb486d31d58b DOCX=2c34f573541469d6
TOTAL FILES=79 SUMMARIES=460 SUMBLOCKS=460 NOTFORM=0 FILESNOTFORM=0 MIDSENT=23 XMLBAD=0
```

## 7. Schedule facts

- Concurrent builds: no. Every project in `src/DungeonMaster.sln` builds into its own `bin/` and `obj/` inside the one worktree the tasks share, so two builds race on the same outputs; and `dotnet test --no-build` reads what the last build wrote. T1 to T6 therefore run no build and no test: their criteria are `summary_shape.py` and `grep` over files they own, plus scratch copies. T7 alone builds and tests, and depends on T1 to T6.
- Injected defects: none in the shared tree. Every must-fail control of T1 to T6 runs on a copy in the implementer's own scratch directory, and T7's on a scratch copy of App.Core; no criterion asks anyone to break a worktree file. Nothing to order for this.
