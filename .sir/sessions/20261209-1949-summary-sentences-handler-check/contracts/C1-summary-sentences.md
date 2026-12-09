# C1: Row 1, one sentence per `<summary>` text line, and its instruments

Session 20261209-1949-summary-sentences-handler-check. Frozen at Gate 2. Every figure below was measured by the architect in the worktree `C:/dm-wt/20261209-1949-summary-sentences-handler-check` at `9fc34d5`, or on the architect's scratch copies of the files with section 3's targets applied (named "predicted"), with the command beside it. Session-relative names: `C1` is this file, `C2` is `C2-startup-handler-check.md`, both in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/`. Every rule and instrument here is a rule whose end state is `applied`; none is an operation another task calls.

## 1. The rule

Source: dotnet-format section 9, "## 9. XML Documentation Comments" in this session's `disciplines/backend.md` (line 408 of that file): tag text on a new line indented `///` plus two tabs, complete sentences ending with a period, and "Line breaks occur only at sentence boundaries. Never break a sentence across multiple `///` lines. Each new `///` continuation line begins a new sentence."

- S1. Each of the 23 lines listed in section 3 is replaced by one line per sentence it holds. Each new line is `<indent>///<TAB><TAB><sentence>`, where `<indent>` is the indent of the line it came from (tabs only), CRLF-terminated, with no trailing whitespace.
- S2. A sentence boundary is a match of the backlog row's predicate `\.\s+[A-Z0-9<("]`. The architect read each of the 23 lines and every match on them is a real boundary; periods inside tokens (`0.25`, `4.0`, `1.0.`, `GoToAsync("..")`) are not followed by whitespace and are not matches. The period stays on the earlier line; the run of whitespace after it is replaced by the line break; the next sentence starts the next line after `///<TAB><TAB>`. One line, `Graphics/FloorMapDrawable.cs:380`, holds three sentences and becomes three lines; each other line holds two and becomes two (24 lines added over the 7 files).
- S3. Words, punctuation and inline tags are unchanged. Every sentence on the 23 lines already ends with a period, so no word is added, removed or reworded.
- S4. Nothing else changes: no other line of the 7 files, `///` or not, and no other file. Two-sentence lines in other elements (`<remarks>`, `<param>`, `<returns>`) are outside the backlog row and stay as they are.

Writing the files (`.sir/lessons.md` line 20 at `9fc34d5`): `Edit` only, never `Write` on an existing file and never `sed -i`; `Edit` strips trailing whitespace from `new_string`, so key each edit on text and never end a `new_string` on a tab. None of the 7 files holds a lone CR (LONECR=0 in section 4), so the lone-CR caution of that line does not fire, and LONECR=0 after the edit is a criterion.

## 2. The instruments

All run with the Python on the path, read no git, and are run against a root given as an argument.

### 2.1 First count: `summary_shape.py` MIDSENT

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py <mode> ...`, frozen by session 20261209-1756-app-summary-docs and reused here unchanged; its docstring defines every field. Its SUMBLOCKS regex is the backlog row's element regex verbatim (`^(\t*)/// <summary>\r\n(?:\1///\t\t\S[^\r\n]*\.\r\n)+\1/// </summary>\r\n`, multiline, on the CRLF bytes), and its MIDSENT field is the row's count: the text lines of those elements matching `\.\s+[A-Z0-9<("]`. Its `selftest` holds both of the row's controls, as fixtures `two sentences on one line: MIDSENT 1` (bytes `/// <summary>\r\n///\t\tOne. Two.\r\n/// </summary>\r\n`) and `e.g. followed by lowercase: MIDSENT 0` (bytes `/// <summary>\r\n///\t\tSmall (e.g. the sidebar) ones.\r\n/// </summary>\r\n`).

Measured at `9fc34d5`:

- `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py selftest` printed `SELFTEST PASS=29 FAIL=0`.
- `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py census C:/dm-wt/20261209-1949-summary-sentences-handler-check/src/DungeonMaster.App` printed 79 file lines and the last line `TOTAL FILES=79 SUMMARIES=460 SUMBLOCKS=460 NOTFORM=0 FILESNOTFORM=0 MIDSENT=23 XMLBAD=0`. The whole output is `census-base-9fc34d5.txt` beside this file (LF, 80 lines). Seven file lines carry MIDSENT above 0: the 7 files of section 3, 23 in all.

`census` walks every `*.cs` file under the root and skips directories named `bin` and `obj`, where the row names the files `git ls-files -- 'src/DungeonMaster.App/*.cs'` lists; Gate 1 counted 79 for the latter (`discussion.md` line 11) and the walk lists 79. Set equality is the orchestrator's to confirm, since no task runs git.

### 2.2 Second count: `sentence_lines.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py <mode> ...`, beside this file. It shares no code with `summary_shape.py` and does not require the element to be in the section 9 form: a hit is any line strictly between an exact `/// <summary>` line and the next exact `/// </summary>` line (after leading tabs) that matches the same predicate; a line holding three sentences is one hit. Measured at `9fc34d5`:

- `selftest` printed `SELFTEST PASS=6 FAIL=0`; its fixtures are the row's two controls (1 and 0), a three-sentence indented line (1), a sentence followed by `<see cref="X"/>` (1), one sentence per line (0) and a two-sentence line inside `<remarks>` (0).
- `count C:/dm-wt/20261209-1949-summary-sentences-handler-check/src/DungeonMaster.App` printed the 23 lines of section 3 and `COUNT 23`, agreeing with 2.1 line for line.

### 2.3 Words unchanged: `summary_shape.py` DOCW, CODE and CODEX

DOCW is the first 16 hex digits of a SHA-256 over the text after `///` on every `///` line of the file, with all whitespace removed (and six structural tags, none of which moves here). Splitting a line at a sentence boundary removes only whitespace, so DOCW is unchanged by S1 and S2; any word, punctuation mark or inline tag added, removed, altered or duplicated changes it (section 5, control b). CODE and CODEX hash the non-`///` lines (whitespace-free and exact), so they are unchanged by any doc-only edit and changed by any code byte. DOCX hashes every `///` line exactly, so it pins the exact target bytes of section 3.

## 3. Targets

The 23 base lines and the lines each becomes, generated from the architect's predicted copies (`<TAB>` is one tab byte; every line is CRLF-terminated). Line numbers are 1-based, base lines at `9fc34d5`, target lines in the predicted file.

### `Behaviors/HandCursorBehavior.cs`

Base line 5 becomes target lines 5-6:

```text
///<TAB><TAB>Defaults to <see cref="BehaviorCursorShape.Hand"/>.
///<TAB><TAB>Use <see cref="Shape"/> to select IBeam for text inputs.
```

### `Controls/DmSearchBar/DmSearchBar.xaml.cs`

Base line 22 becomes target lines 22-23:

```text
<TAB>///<TAB><TAB>Gets or sets the current search query text.
<TAB>///<TAB><TAB>Supports two-way data binding.
```

### `Graphics/FloorMapDrawable.cs`

Base line 111 becomes target lines 111-112:

```text
<TAB>///<TAB><TAB>True once <see cref="Dispose"/> has run.
<TAB>///<TAB><TAB>Never returns to false.
```

Base line 187 becomes target lines 188-189:

```text
<TAB>///<TAB><TAB>Must be called on the UI thread.
<TAB>///<TAB><TAB>Safe to call repeatedly; entries already cached are not reloaded.
```

Base line 258 becomes target lines 260-261:

```text
<TAB>///<TAB><TAB>The floor whose areas are rendered.
<TAB>///<TAB><TAB>When null only the grid is drawn.
```

Base line 275 becomes target lines 278-279:

```text
<TAB>///<TAB><TAB>The area currently being dragged.
<TAB>///<TAB><TAB>Its live delta is added on top of any pending offset.
```

Base line 280 becomes target lines 284-285:

```text
<TAB>///<TAB><TAB>The live drag delta for <see cref="DragPreviewAreaId"/>.
<TAB>///<TAB><TAB>Null when no drag is in progress.
```

Base line 375 becomes target lines 380-381:

```text
<TAB>///<TAB><TAB>Size of one tile in pixels.
<TAB>///<TAB><TAB>Defaults to 40.
```

Base line 380 becomes target lines 386-388:

```text
<TAB>///<TAB><TAB>Zoom multiplier.
<TAB>///<TAB><TAB>Clamped to [0.25, 4.0].
<TAB>///<TAB><TAB>Default 1.0.
```

Base line 385 becomes target lines 393-394:

```text
<TAB>///<TAB><TAB>Viewport pan offset in screen pixels.
<TAB>///<TAB><TAB>Default (0,0).
```

Base line 390 becomes target lines 399-400:

```text
<TAB>///<TAB><TAB>Object ID currently under the pointer for hover-glow rendering.
<TAB>///<TAB><TAB>Null when nothing is hovered.
```

Base line 395 becomes target lines 405-406:

```text
<TAB>///<TAB><TAB>Object currently being drag-moved.
<TAB>///<TAB><TAB>Rendered at <see cref="DraggingObjectTargetCanvas"/> instead of its stored position.
```

Base line 406 becomes target lines 417-418:

```text
<TAB>///<TAB><TAB>Active ghost object kind for the Place tool preview.
<TAB>///<TAB><TAB>Null when no object is selected.
```

Base line 411 becomes target lines 423-424:

```text
<TAB>///<TAB><TAB>Current ghost position in canvas-space pixels (absolute floor pixels).
<TAB>///<TAB><TAB>Null when cursor is off canvas.
```

Base line 426 becomes target lines 439-440:

```text
<TAB>///<TAB><TAB>Feet per tile used for phantom segment distance labels.
<TAB>///<TAB><TAB>Default 5 (standard D&amp;D).
```

### `Graphics/FloorMapPalette.cs`

Base line 73 becomes target lines 73-74:

```text
<TAB>///<TAB><TAB>Reads the live theme.
<TAB>///<TAB><TAB>Call this only from the draw path; see the remarks on this type.
```

### `Services/Navigation/INavigationService.cs`

Base line 25 becomes target lines 25-26:

```text
<TAB>///<TAB><TAB>Pops the current page.
<TAB>///<TAB><TAB>Implemented as <c>GoToAsync("..")</c>.
```

### `Services/Platform/CanvasCursorShape.cs`

Base line 17 becomes target lines 17-18:

```text
<TAB>///<TAB><TAB>The default pointer.
<TAB>///<TAB><TAB>Used by every tool that does not name another shape.
```

Base line 22 becomes target lines 23-24:

```text
<TAB>///<TAB><TAB>A precision crosshair.
<TAB>///<TAB><TAB>Used by the draw and erase tools.
```

Base line 27 becomes target lines 29-30:

```text
<TAB>///<TAB><TAB>Free movement in any direction.
<TAB>///<TAB><TAB>Used by the area move tool.
```

Base line 32 becomes target lines 35-36:

```text
<TAB>///<TAB><TAB>The surface can be grabbed and panned.
<TAB>///<TAB><TAB>Used by the pan tool at rest.
```

Base line 37 becomes target lines 41-42:

```text
<TAB>///<TAB><TAB>The surface is being panned right now.
<TAB>///<TAB><TAB>Used by the pan tool while dragging.
```

### `ViewModels/CreateDungeonViewModel.cs`

Base line 20 becomes target lines 20-21:

```text
<TAB>///<TAB><TAB>Gets or sets the dungeon name entered by the user.
<TAB>///<TAB><TAB>Required.
```

## 4. Per-file figures (T1)

The T1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-1949-summary-sentences-handler-check/src/DungeonMaster.App Behaviors/HandCursorBehavior.cs Controls/DmSearchBar/DmSearchBar.xaml.cs Graphics/FloorMapDrawable.cs Graphics/FloorMapPalette.cs Services/Navigation/INavigationService.cs Services/Platform/CanvasCursorShape.cs ViewModels/CreateDungeonViewModel.cs`

Base (measured at `9fc34d5`):

```text
Behaviors/HandCursorBehavior.cs LF=165 CR=165 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=c71c2e76c800b58f CODEX=3a42dc4c30960058 DOCW=829cab0ebf73fbec DOCX=cb281c6038e4177c
Controls/DmSearchBar/DmSearchBar.xaml.cs LF=37 CR=37 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=ff56b605a5eee4eb CODEX=17f3ba9dbfe543ad DOCW=f5721ef16b96560c DOCX=dd00170ccb7f50c7
Graphics/FloorMapDrawable.cs LF=854 CR=854 LONECR=0 BOM=0 SUMMARIES=38 SUMBLOCKS=38 NOTFORM=0 MIDSENT=13 XMLBAD=0 CODE=626c6877b862c90b CODEX=f0ea9411a7bda2d0 DOCW=73c20f5cbdc49413 DOCX=33892aa6e0321e34
Graphics/FloorMapPalette.cs LF=98 CR=98 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=36010ce3682b2c4f CODEX=05447cebd8ce2a94 DOCW=b65738a2310afb60 DOCX=007821af951736e1
Services/Navigation/INavigationService.cs LF=31 CR=31 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=949fbedca6735ffa CODEX=224e281b6f702e4e DOCW=821b155988a9a9ab DOCX=23973b97edf8fa77
Services/Platform/CanvasCursorShape.cs LF=40 CR=40 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=5 XMLBAD=0 CODE=8762bd7358805641 CODEX=0ff0eb36a2dce67e DOCW=1d52e792197a0cfa DOCX=2da45ff319d5cade
ViewModels/CreateDungeonViewModel.cs LF=83 CR=83 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=7fc1b8486f14f0dd CODEX=49e1f3e53b441e4f DOCW=543869d704f30cca DOCX=b1dc7c67935d22e4
TOTAL FILES=7 SUMMARIES=65 SUMBLOCKS=65 NOTFORM=0 FILESNOTFORM=0 MIDSENT=23 XMLBAD=0
```

Predicted after the task (the same command over the architect's predicted copies):

```text
Behaviors/HandCursorBehavior.cs LF=166 CR=166 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c71c2e76c800b58f CODEX=3a42dc4c30960058 DOCW=829cab0ebf73fbec DOCX=e6d4382a57972f5b
Controls/DmSearchBar/DmSearchBar.xaml.cs LF=38 CR=38 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff56b605a5eee4eb CODEX=17f3ba9dbfe543ad DOCW=f5721ef16b96560c DOCX=040ba6eac4beb531
Graphics/FloorMapDrawable.cs LF=868 CR=868 LONECR=0 BOM=0 SUMMARIES=38 SUMBLOCKS=38 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=626c6877b862c90b CODEX=f0ea9411a7bda2d0 DOCW=73c20f5cbdc49413 DOCX=9c5e59eab0c461f9
Graphics/FloorMapPalette.cs LF=99 CR=99 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=36010ce3682b2c4f CODEX=05447cebd8ce2a94 DOCW=b65738a2310afb60 DOCX=16e2405d06e1090f
Services/Navigation/INavigationService.cs LF=32 CR=32 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=949fbedca6735ffa CODEX=224e281b6f702e4e DOCW=821b155988a9a9ab DOCX=06b5fb50b11c2c89
Services/Platform/CanvasCursorShape.cs LF=45 CR=45 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8762bd7358805641 CODEX=0ff0eb36a2dce67e DOCW=1d52e792197a0cfa DOCX=035a17743dc89045
ViewModels/CreateDungeonViewModel.cs LF=84 CR=84 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7fc1b8486f14f0dd CODEX=49e1f3e53b441e4f DOCW=543869d704f30cca DOCX=47444ff68a85055f
TOTAL FILES=7 SUMMARIES=65 SUMBLOCKS=65 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

So, per file, the predicted line keeps the base CR=LF, LONECR, BOM, SUMMARIES, SUMBLOCKS, NOTFORM, XMLBAD, CODE, CODEX and DOCW; MIDSENT goes to 0; LF grows by 1, 1, 14, 1, 1, 5, 1 (24 in all); DOCX moves to the predicted value, which is the fingerprint of section 3's exact target bytes.

## 5. Controls on the finished `Services/Platform/CanvasCursorShape.cs`

Each control is a copy of the finished worktree file, made in the implementer's (or reviewer's) scratch directory under `<copy root>/Services/Platform/CanvasCursorShape.cs`, never the worktree, with exactly one byte replacement whose old bytes occur exactly once in the file, done in Python on bytes (never `sed` or `grep -v`, which strip CR). The architect ran all four on its predicted copy; since a finished file whose DOCX equals the predicted value is byte-identical in its `///` lines, the outputs below are the outputs the finished file must give.

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root> Services/Platform/CanvasCursorShape.cs` printed |
|---|---|---|---|
| a. re-join | `A precision crosshair.\r\n\t///\t\tUsed by` | `A precision crosshair. Used by` | `LF=44 CR=44 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=8762bd7358805641 CODEX=0ff0eb36a2dce67e DOCW=1d52e792197a0cfa DOCX=67436914a2794a73` |
| b. changed word | `Used by the draw and erase tools.` | `Used by the draw and fill tools.` | `LF=45 CR=45 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8762bd7358805641 CODEX=0ff0eb36a2dce67e DOCW=16ab3378f44ce53d DOCX=dd5fdfc3af8831a9` |
| c. sentence broken mid-line | `\t///\t\tUsed by the draw and erase tools.\r\n` | `\t///\t\tUsed by the draw\r\n\t///\t\tand erase tools.\r\n` | `LF=46 CR=46 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=5 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=8762bd7358805641 CODEX=0ff0eb36a2dce67e DOCW=1d52e792197a0cfa DOCX=f51ec459ca2280dd` |
| d. one LF terminator | `\t///\t\tUsed by the draw and erase tools.\r\n` | `\t///\t\tUsed by the draw and erase tools.\n` | `LF=45 CR=44 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=5 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=8762bd7358805641 CODEX=0ff0eb36a2dce67e DOCW=1d52e792197a0cfa DOCX=035a17743dc89045` |

(In the table, `\r`, `\n` and `\t` name the single bytes 0x0D, 0x0A and 0x09; every printed line begins `Services/Platform/CanvasCursorShape.cs `.) What each shows: (a) MIDSENT sees a re-joined line, and DOCW, being blind to whitespace, does not, which is why both are required; (b) DOCW sees a changed word; (c) NOTFORM sees a sentence broken across lines, which DOCW and MIDSENT do not; (d) CR=LF sees a lost CR. `sentence_lines.py count <copy root>` on control (a) printed `Services/Platform/CanvasCursorShape.cs:23: <T>///<T><T>A precision crosshair. Used by the draw and erase tools.` (the script shows each tab as `<T>`) and `COUNT 1`.

## 6. The whole App at the session tip (T3)

`census-expected.txt` beside this file is the `census` output the architect measured over a scratch copy of all 79 App `*.cs` files with section 3's targets applied to the 7 files and every other file byte-identical to `9fc34d5` (LF, 80 lines); it differs from `census-base-9fc34d5.txt` in exactly the 7 file lines of section 4 and the TOTAL line, whose expected value is `TOTAL FILES=79 SUMMARIES=460 SUMBLOCKS=460 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. `sentence_lines.py count` over that copy printed `COUNT 0`.

`MauiProgram.cs` is changed by T2 (C2), so its line is excluded from the line-for-line comparison, and the TOTAL line with it (T2 may add a `<summary>`). The comparison, as run by the architect on its simulated tip:

1. `grep -v -e '^MauiProgram.cs ' -e '^TOTAL ' <tip census> > <a>`
2. `grep -v -e '^MauiProgram.cs ' -e '^TOTAL ' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/census-expected.txt > <b>`
3. `diff --strip-trailing-cr <a> <b>` prints nothing and exits 0 (78 lines each).

Control: the same steps with `census-base-9fc34d5.txt` in place of the tip census printed 14 `<` or `>` lines (`diff ... | grep -c '^[<>]'`), the 7 lines of each side.
