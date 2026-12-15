# C1: section 9 form for the description lines outside `<summary>` in src/DungeonMaster.App

Session 20261215-1717-app-description-lines. Frozen at Gate 2. Base `main` at `97dbf47` (`97dbf47e85a475880b634649a66f4f32802d7c4a`). Every figure below was measured by the architect in the worktree `C:/dm-wt/20261215-1717-app-description-lines` at that commit, or on a byte copy of it in the architect's scratch directory, with the command named beside it; the build and suite figures of section 10 are the orchestrator's probe at `97dbf47`, and are labelled so. `<C>` abbreviates this directory, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261215-1717-app-description-lines/contracts`; `<WT>` abbreviates the worktree and `<APP>` abbreviates `<WT>/src/DungeonMaster.App`. A criterion always spells all three out in full.

## 1. Scope: tasks and files

Every file is under `<APP>`, the project src/DungeonMaster.App, and only these 38 files change.

| Task | Files (relative to `<APP>`, in command order) |
|---|---|
| T1 | `Behaviors/CanvasLongPressDetector.cs` `Behaviors/DispatcherLongPressTimer.cs` `Behaviors/HoverOrLongPressBehavior.cs` `Controls/BookmarkTabShape.cs` `Controls/DmCard/DmCard.xaml.cs` `Controls/DmInlineEditor/DmInlineEditor.xaml.cs` `Controls/DmPopup/DmPopup.xaml.cs` `Controls/NotebookAffordance.cs` `Controls/NotebookView/NotebookView.xaml.cs` `Converters/GuidEqualityConverter.cs` `Converters/NotNullConverter.cs` `Graphics/FloorMapDrawable.cs` `Graphics/FloorMapPalette.cs` (13) |
| T2 | `DatabasePathSelection.cs` `MauiProgram.cs` `Platforms/MacCatalyst/PlatformCanvasCursor.MacCatalyst.cs` `Platforms/Windows/App.xaml.cs` `Platforms/Windows/PlatformCanvasCursor.Windows.cs` `Services/Navigation/ShellNavigationService.cs` `Services/Platform/CanvasCursorShape.cs` `Services/Platform/PlatformCanvasCursor.Unsupported.cs` `Services/Platform/PlatformPointer.Unsupported.cs` `Services/Platform/PlatformPointer.cs` `Theme/DmTheme.cs` (11) |
| T3 | `ViewModels/CreateDungeonViewModel.cs` `ViewModels/DungeonDetailViewModel.cs` `ViewModels/DungeonHeaderViewModel.cs` `ViewModels/FloorListViewModel.cs` `ViewModels/IDungeonEditingContext.cs` `ViewModels/MapCanvasViewModel.cs` `ViewModels/UpdatePlacedObjectArgs.cs` `Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs` `Views/DungeonDetailPage/DrawSessionResultGuard.cs` `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` `Views/DungeonDetailPage/PaletteThumb.cs` `Views/DungeonDetailPage/ToolTileView.xaml.cs` `Views/DungeonDetailPage/ZoomLevelGuard.cs` `Views/DungeonListPage/DungeonListPage.xaml.cs` (14) |
| T4 | no file: verification of the tip (section 10) |

The split is by folder: T1 Behaviors, Controls, Converters and Graphics (159 base lines to rewrite); T2 the two root files, Platforms, Services and Theme (152); T3 ViewModels and Views (184), counted from section 3's hunks.

These are the 38 files of discussion.md's Context list. Re-measured: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py census <APP>` printed 80 lines ending `TOTAL FILES=79 ONESPACE=0 I1=0 DESC=778 DTAB=9 DEND=377 DMID=123 FILESOUT=38`, and its per-file lines with DTAB + DEND + DMID above 0 are exactly these 38 paths with the discussion's per-file figures (frozen as `<C>/desc-census-app-base-97dbf47.txt`). The predictor of section 3 was run over all 79 files the census lists and changed exactly these 38 (a `cmp` of each predicted file against the worktree file).

## 2. Rules

- **R1 form** (dotnet-format section 9: `disciplines/backend.md` heading at line 412, rules at lines 417 (tag descriptions on a new line, two tabs from `///`), 418 (complete sentences ending with a period), 419 and 420 (line breaks only at sentence boundaries, never a sentence across `///` lines); the same rules in `disciplines/test.md` heading at line 407, rules at lines 412-415): every description line outside `<summary>` is `///` followed by exactly two tabs and one complete sentence; no sentence runs across two `///` lines and no line holds two sentences. desc_shape.py measures it: DTAB 0; DEND and DMID 0 except the kept exceptions of section 5.
- **R2 targets**: every rewritten line reads exactly its `+` line in `<C>/C1-targets.md`; summary_shape.py's DOCX (the fingerprint of every `///` line's exact bytes) equals the value in `<C>/shape-<task>-expected.txt`.
- **R3 words** (discussion D3): only line breaks and indentation move. Per file, summary_shape.py's DOCW and doc_tokens.py's DOCN and DOCT equal their base values. DOCW alone cannot see two words joined into one; DOCT can (control c4 of section 6).
- **R4 code**: every non-`///` line stays byte-identical: per file CODE and CODEX equal their base values.
- **R5 bytes**: CRLF terminators kept (CR equal to LF), LONECR 0, BOM unchanged (0 in all 38 files at base and at the target), XMLBAD 0.
- **R6 tags**: no tag line moves, is added or is removed. ToolTileView.xaml.cs's 9 three-tab text lines become two-tab lines; its `<para>` lines do not move.

## 3. Targets

`<C>/C1-targets.md` lists every hunk: T1 37 hunks, 159 base lines to 87; T2 31 hunks, 152 to 74; T3 46 hunks, 184 to 85; 114 hunks, 495 base lines to 246, in 38 files. Each target was produced by the architect's predictor, which joins the description lines of one text block (consecutive description lines outside `<summary>` at one indent) with one space and splits them again after every `.` (or `.)` or `."`) followed by whitespace and then an uppercase letter, a digit, `<`, `(`, `"` or `_`, except after `e.g.`, writing each sentence as indent, `///`, two tabs. That is desc_shape.py's DMID regex `\.\s+[A-Z0-9<("]` widened three ways, each for a line the architect read:

- `.)` + space: base `NotebookView.xaml.cs` line 77 holds `the 35 does not.) The likely cause is ownership:`; the parenthesised sentence `(Measured 2026-08-28 ... does not.)` becomes target line 68 (kept exception K1, section 5).
- `_` opener: base `FloorMapDrawable.cs` line 194 holds `a Parallel call. _imageCache is a plain Dictionary`, two sentences that DMID cannot separate because `_` is outside its class; they become target lines 184 and 185. A scan of every DESC line of the 79 files for `\.[)"]?\s+[^A-Z0-9<("[:space:]]` (a `.` then whitespace then anything DMID does not open on) finds that one line at base and 0 lines on the predicted tip (529 DESC lines scanned, equal to the tip census DESC).
- `e.g.`: base `DmPopup.xaml.cs` line 23 holds `bind, e.g. <c>ColumnSpacing=...`, which DMID counts as a boundary and is not one; it is not split (kept exception K2, section 5).

The architect read every `+` line of the listing (246) and each split is a real sentence boundary, including the heading-style fragments that the base already writes as sentences (`CALL SITE IS DELIBERATE.`, `THE ONLY REASON THIS EXISTS.`, `ESCALATION E6.`, `FORMATTING IS OWNED HERE, not by each popup.`, `FLOOR-SCOPED MUTATIONS REFRESH THEIR FLOOR.`), which become lines of their own as `FloorSidebarAutomationTests.cs` lines 20 and 45 already do.

The predicted tip copies yield these frozen outputs (the base outputs beside them were measured on the worktree at `97dbf47`):

| Command (run in the worktree) | Expected output | Base output |
|---|---|---|
| T1 description: `python -I .../desc_shape.py shape <APP> <13 T1 files>` | `<C>/desc-T1-expected.txt` (`TOTAL FILES=13 ONESPACE=0 I1=0 DESC=153 DTAB=0 DEND=1 DMID=1 FILESOUT=2`) | `<C>/desc-T1-base-97dbf47.txt` (`TOTAL FILES=13 ONESPACE=0 I1=0 DESC=225 DTAB=0 DEND=121 DMID=47 FILESOUT=13`) |
| T1 summary: `python -I .../summary_shape.py shape <APP> <13 T1 files>` | `<C>/shape-T1-expected.txt` (TOTAL `TOTAL FILES=13 SUMMARIES=132 SUMBLOCKS=132 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`, as at base) | `<C>/shape-T1-base-97dbf47.txt` |
| T1 tokens: `python -I .../doc_tokens.py shape <APP> <13 T1 files>` | `<C>/tokens-T1-base-97dbf47.txt` (unchanged: `TOTAL FILES=13 DOCN=5161`) | the same file |
| T2 description / summary / tokens, its 11 files | `<C>/desc-T2-expected.txt` (`TOTAL FILES=11 ONESPACE=0 I1=0 DESC=106 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T2-expected.txt` (TOTAL `TOTAL FILES=11 SUMMARIES=82 SUMBLOCKS=82 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T2-base-97dbf47.txt` (`TOTAL FILES=11 DOCN=3737`) | `<C>/desc-T2-base-97dbf47.txt` (`TOTAL FILES=11 ONESPACE=0 I1=0 DESC=184 DTAB=0 DEND=116 DMID=38 FILESOUT=11`), `<C>/shape-T2-base-97dbf47.txt` |
| T3 description / summary / tokens, its 14 files | `<C>/desc-T3-expected.txt` (`TOTAL FILES=14 ONESPACE=0 I1=0 DESC=164 DTAB=0 DEND=2 DMID=0 FILESOUT=2`), `<C>/shape-T3-expected.txt` (TOTAL `TOTAL FILES=14 SUMMARIES=104 SUMBLOCKS=104 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T3-base-97dbf47.txt` (`TOTAL FILES=14 DOCN=5534`) | `<C>/desc-T3-base-97dbf47.txt` (`TOTAL FILES=14 ONESPACE=0 I1=0 DESC=263 DTAB=9 DEND=140 DMID=38 FILESOUT=14`), `<C>/shape-T3-base-97dbf47.txt` |
| App census (T4): `python -I .../desc_shape.py census <APP>` | `<C>/desc-census-app-expected.txt` (80 lines, `TOTAL FILES=79 ONESPACE=0 I1=0 DESC=529 DTAB=0 DEND=3 DMID=1 FILESOUT=4`) | `<C>/desc-census-app-base-97dbf47.txt` (`... DESC=778 DTAB=9 DEND=377 DMID=123 FILESOUT=38`) |
| `src` censuses (T4): `desc_shape.py census <WT>/src`, `summary_shape.py census <WT>/src` | `<C>/desc-census-expected-src.txt` (`TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3005 DTAB=162 DEND=727 DMID=253 FILESOUT=76`), `<C>/census-expected-src.txt` (`TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2154 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`) | `<C>/desc-census-base-97dbf47-src.txt` (`TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3254 DTAB=171 DEND=1101 DMID=375 FILESOUT=110`, equal to discussion.md's), `<C>/census-base-97dbf47-src.txt` (the same TOTAL as expected) |
| Line changes (orchestrator): `git diff --minimal --numstat 97dbf47 HEAD -- src` in the worktree | `<C>/numstat-expected.txt` (38 lines, 246 added, 495 deleted) | none |
| Doc-only lines (orchestrator): `git diff --minimal -U0 97dbf47 HEAD -- src` saved, then `python -I <C>/doc_only.py check <saved diff>` | last line `FILES=38 ADDED=246 DELETED=495 DOC=741 NONDOC=0` | none |

`...` stands for `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py`, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py` and `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/doc_tokens.py` respectively. Each `shape` command prints one line per file, in the order the files are named, then a `TOTAL` line; each `census` prints one line per `.cs` file of the root in sorted order (skipping `bin` and `obj`), then a `TOTAL` line. A criterion quoting either names the lines it means. File order in every command is section 1's.

The `src` expected files were measured on a scratch mirror of every `.cs` file of `<WT>/src` (418, skipping `bin` and `obj`) with the 79 App files replaced by their predicted copies; against the base files every differing line is a `DungeonMaster.App/` line or the TOTAL line (`diff ... | grep '^[<>]' | grep -vc 'DungeonMaster.App/\|TOTAL'` printed 0 for both). The base files are the worktree's own census outputs at `97dbf47`.

Must-fire control for each comparison: `diff --strip-trailing-cr <base file> <expected file> | grep -c '^[<>]'` prints desc-T1 28, desc-T2 24, desc-T3 30, shape-T1 26, shape-T2 22, shape-T3 28, App census 78, `src` desc census 78, `src` summary census 76.

The numstat file was predicted with difflib; for every file its matched-line count equals the longest common subsequence (computed separately), which is what `--minimal` reports (`.sir/lessons.md` line 64). The doc-only figure was measured by running `doc_only.py check` over a unified `-U0` diff of the base and predicted copies written with Python's difflib: `FILES=38 ADDED=246 DELETED=495 DOC=741 NONDOC=0`. The orchestrator confirms both against git at the tip (section 10).

## 4. Per-file figures

DESC / DTAB / DEND / DMID at base, then at the target, from the frozen desc files; LF from the frozen shape files. CR equals LF, LONECR 0 and BOM 0 in every row at both ends; CODE, CODEX, DOCW, XMLBAD (0), SUMMARIES and SUMBLOCKS are equal at both ends in every row (the frozen shape files; field-by-field comparison by the architect).

| Task | File (under `src`) | Base | Target | LF base -> target |
|---|---|---|---|---|
| T1 | DungeonMaster.App/Behaviors/CanvasLongPressDetector.cs | 12/0/7/3 | 8/0/0/0 | 108 -> 104 |
| T1 | DungeonMaster.App/Behaviors/DispatcherLongPressTimer.cs | 11/0/5/3 | 10/0/0/0 | 100 -> 99 |
| T1 | DungeonMaster.App/Behaviors/HoverOrLongPressBehavior.cs | 15/0/9/3 | 9/0/0/0 | 166 -> 160 |
| T1 | DungeonMaster.App/Controls/BookmarkTabShape.cs | 4/0/1/0 | 3/0/0/0 | 53 -> 52 |
| T1 | DungeonMaster.App/Controls/DmCard/DmCard.xaml.cs | 8/0/7/2 | 3/0/0/0 | 222 -> 217 |
| T1 | DungeonMaster.App/Controls/DmInlineEditor/DmInlineEditor.xaml.cs | 6/0/5/2 | 3/0/0/0 | 480 -> 477 |
| T1 | DungeonMaster.App/Controls/DmPopup/DmPopup.xaml.cs | 12/0/9/6 | 8/0/0/1 | 174 -> 170 |
| T1 | DungeonMaster.App/Controls/NotebookAffordance.cs | 14/0/9/3 | 8/0/0/0 | 53 -> 47 |
| T1 | DungeonMaster.App/Controls/NotebookView/NotebookView.xaml.cs | 40/0/29/9 | 21/0/1/0 | 510 -> 491 |
| T1 | DungeonMaster.App/Converters/GuidEqualityConverter.cs | 11/0/1/0 | 10/0/0/0 | 66 -> 65 |
| T1 | DungeonMaster.App/Converters/NotNullConverter.cs | 11/0/1/0 | 10/0/0/0 | 67 -> 66 |
| T1 | DungeonMaster.App/Graphics/FloorMapDrawable.cs | 62/0/32/14 | 45/0/0/0 | 868 -> 851 |
| T1 | DungeonMaster.App/Graphics/FloorMapPalette.cs | 19/0/6/2 | 15/0/0/0 | 99 -> 95 |
| T2 | DungeonMaster.App/DatabasePathSelection.cs | 22/0/9/2 | 15/0/0/0 | 138 -> 131 |
| T2 | DungeonMaster.App/MauiProgram.cs | 17/0/6/2 | 13/0/0/0 | 252 -> 248 |
| T2 | DungeonMaster.App/Platforms/MacCatalyst/PlatformCanvasCursor.MacCatalyst.cs | 5/0/3/1 | 3/0/0/0 | 40 -> 38 |
| T2 | DungeonMaster.App/Platforms/Windows/App.xaml.cs | 32/0/27/11 | 16/0/0/0 | 210 -> 194 |
| T2 | DungeonMaster.App/Platforms/Windows/PlatformCanvasCursor.Windows.cs | 7/0/5/2 | 4/0/0/0 | 72 -> 69 |
| T2 | DungeonMaster.App/Services/Navigation/ShellNavigationService.cs | 5/0/4/1 | 2/0/0/0 | 43 -> 40 |
| T2 | DungeonMaster.App/Services/Platform/CanvasCursorShape.cs | 6/0/5/2 | 3/0/0/0 | 45 -> 42 |
| T2 | DungeonMaster.App/Services/Platform/PlatformCanvasCursor.Unsupported.cs | 19/0/14/7 | 12/0/0/0 | 47 -> 40 |
| T2 | DungeonMaster.App/Services/Platform/PlatformPointer.Unsupported.cs | 4/0/3/1 | 2/0/0/0 | 20 -> 18 |
| T2 | DungeonMaster.App/Services/Platform/PlatformPointer.cs | 10/0/7/1 | 4/0/0/0 | 28 -> 22 |
| T2 | DungeonMaster.App/Theme/DmTheme.cs | 57/0/33/8 | 32/0/0/0 | 541 -> 516 |
| T3 | DungeonMaster.App/ViewModels/CreateDungeonViewModel.cs | 5/0/3/1 | 3/0/0/0 | 84 -> 82 |
| T3 | DungeonMaster.App/ViewModels/DungeonDetailViewModel.cs | 28/0/11/3 | 20/0/0/0 | 283 -> 275 |
| T3 | DungeonMaster.App/ViewModels/DungeonHeaderViewModel.cs | 10/0/6/2 | 7/0/1/0 | 96 -> 93 |
| T3 | DungeonMaster.App/ViewModels/FloorListViewModel.cs | 29/0/11/2 | 20/0/0/0 | 267 -> 258 |
| T3 | DungeonMaster.App/ViewModels/IDungeonEditingContext.cs | 31/0/21/6 | 17/0/1/0 | 94 -> 80 |
| T3 | DungeonMaster.App/ViewModels/MapCanvasViewModel.cs | 27/0/5/2 | 24/0/0/0 | 377 -> 374 |
| T3 | DungeonMaster.App/ViewModels/UpdatePlacedObjectArgs.cs | 8/0/2/0 | 6/0/0/0 | 35 -> 33 |
| T3 | DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs | 7/0/5/1 | 3/0/0/0 | 64 -> 60 |
| T3 | DungeonMaster.App/Views/DungeonDetailPage/DrawSessionResultGuard.cs | 6/0/3/0 | 3/0/0/0 | 46 -> 43 |
| T3 | DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs | 67/0/45/13 | 36/0/0/0 | 2748 -> 2717 |
| T3 | DungeonMaster.App/Views/DungeonDetailPage/PaletteThumb.cs | 17/0/10/3 | 10/0/0/0 | 152 -> 145 |
| T3 | DungeonMaster.App/Views/DungeonDetailPage/ToolTileView.xaml.cs | 9/9/7/2 | 4/0/0/0 | 127 -> 122 |
| T3 | DungeonMaster.App/Views/DungeonDetailPage/ZoomLevelGuard.cs | 5/0/2/0 | 3/0/0/0 | 53 -> 51 |
| T3 | DungeonMaster.App/Views/DungeonListPage/DungeonListPage.xaml.cs | 14/0/9/3 | 8/0/0/0 | 186 -> 180 |

Project totals, base -> target (DESC/DMID/DTAB/DEND/files out): src/DungeonMaster.App 778/123/9/377/38 -> 529/1/0/3/4. Every other project of `src` is unchanged.

## 5. DEND and DMID: every line read, and the kept exceptions

The base holds 377 DEND lines in the 38 files (the App census). The architect read every one, each in its `///` run (scratch `dump.py`), and classified each by whether its own end is still a line end on the predicted tip:

- **375 break a sentence in its middle** and are joined by section 3's targets. Their last characters: a letter or digit 343, `,` 14, `:` 5, em dash 5, `>` 4, `;` 3, `)` 1 (scratch `classify.py`; the seven figures sum to 375). The five `:` lines continue their sentence on the next line (base `NotebookView.xaml.cs` 77, `App.xaml.cs` 39, `DmTheme.cs` 13, `IDungeonEditingContext.cs` 23, `PaletteThumb.cs` 59), as do the three `;` lines (`DmTheme.cs` 20, `IDungeonEditingContext.cs` 43, and one in `DungeonListPage.xaml.cs` 45) and the one `)` line (`IDungeonEditingContext.cs` 17).
- **2 end a sentence without a `.`** and keep that end: base `DungeonHeaderViewModel.cs` line 64 (`... before the write.)`, a period inside a closing parenthesis) and base `IDungeonEditingContext.cs` line 13 (`... decided by the shape of the change:`, a lead-in closing its `<para>`).

No line in scope is a single-line element, a `<code>` body or a `<list>` body: `grep -rcE --include=*.cs '^\s*///\s*<(param|returns|exception|typeparam|value|remarks|content|para)( [^>]*)?>.*</(param|returns|exception|typeparam|value|remarks|content|para)>' <WT>/src --exclude-dir=bin --exclude-dir=obj`, its per-file counts summed, is 0 over all of `src` (the same pattern with `grep -cE` on a fixture holding `<returns>Two.</returns>`, `<param name="x">One.</param>`, a `<paramref .../>` line and a bare `<returns>` prints 2); `grep -rnE --include=*.cs '^\s*///.*<(code|list|item|term|description)[ >]' <APP> --exclude-dir=bin --exclude-dir=obj` prints nothing (on a fixture holding `<code>`, `<list type="bullet">` and `<c>x</c>` lines it counts 2); and DTAB's 9 lines are all ToolTileView.xaml.cs's three-tab text lines. So nothing in scope can be rebuilt into form by moving a tag.

After the joins, three DEND lines and one DMID line remain. Each is kept, because ending it in form would change punctuation or words, which discussion D3 forbids.

| Id | File (under `<APP>`) | Line content (bytes after the indent; `<TAB>` is 0x09) | Base / target line | Measure | Reason kept |
|---|---|---|---|---|---|
| K1 | `Controls/NotebookView/NotebookView.xaml.cs` | `///<TAB><TAB>(Measured 2026-08-28 by screen-capturing the ribbon strip from both builds and comparing pixel by pixel; the capture noise floor, two captures of one build in one state, is 0-1 pixels at 1 per channel, so the 2-3 sits at the floor and the 35 does not.)` | base 74-77 (from the middle of 74 to the middle of 77) / target 68 | DEND 1 | A parenthesised sentence: its period sits inside the closing parenthesis, so the line's last byte is `)`. |
| K2 | `Controls/DmPopup/DmPopup.xaml.cs` | `///<TAB><TAB>It is offered for the host to bind, e.g. <c>ColumnSpacing="{Binding ButtonRowSpacing, Source={x:Reference Chrome}}"</c>.` | base 22-23 / target 19 | DMID 1 | One sentence. DMID's regex reads `e.g. <c>` as a boundary; splitting there would break the sentence, and rewording `e.g.` changes words. |
| K3 | `ViewModels/DungeonHeaderViewModel.cs` | `///<TAB><TAB>(Before the reload policy was introduced the save did not reload at all, leaving the page showing the values it had before the write.)` | base 63-64 / target 61 | DEND 1 | As K1: a parenthesised sentence ending `.)`. |
| K4 | `ViewModels/IDungeonEditingContext.cs` | `///<TAB><TAB>Every mutating command that succeeds now awaits exactly one of two members, and which one is decided by the shape of the change:` | base 12-13 / target 12 | DEND 1 | A lead-in: the colon introduces the two `<para>` blocks that follow its `</para>`, as row 41's E2 does. |

Target DEND per file is therefore 0 except 1 in K1's, K3's and K4's files, and DMID 0 except 1 in K2's file (section 4). Row 41's earlier kept exceptions E1 (src/DungeonMaster.App.Core) and E2 (src/DungeonMaster.App.UiTests) are outside this session's files and unchanged.

**Inverse hole.** A sentence split after an abbreviation (`e.g.`, `i.e.`, `etc.`) ends its first line in `.`, so neither DEND nor DMID sees it. `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/abbrev_scan.py scan <APP> <the 79 files>` (unchanged; selftest `SELFTEST PASS=4 FAIL=0`) printed `TOTAL DESCLINES=778 SUSPECTS=29` (frozen as `<C>/abbrev-base-97dbf47.txt`; 778 equals the App census DESC). The architect read all 29: 28 are real sentence ends (`it.`, `up.`, `to.`, `on.`, `by.`, `Tokens.xaml.`), and the 29th is K2's `e.g.`, followed by `<c>`, inside its sentence. No sentence in the App is split after an abbreviation. The same scan over the predicted tip prints `TOTAL DESCLINES=529 SUSPECTS=29`.

**Hidden boundary.** Section 3's scan for a `.` followed by whitespace and a character DMID does not open on finds 1 line at base (`FloorMapDrawable.cs` 194, split by the targets) and 0 on the predicted tip. A scan of every target line for `.)` or `."` followed by whitespace and a DMID opener finds 0. No `?` or `!` ends a sentence in the App's description lines (a grep of every `///` line of the 79 files for `[?!]` printed 10 lines, all inside code, a cref or a quoted glyph).

## 6. Must-fire controls

`<C>/ctl_run.py` is the operative definition: `python -I <C>/ctl_run.py <task> <finished file> <scratch dir>` copies the finished file into `<scratch dir>/tip/<rel>`, checks the three `shape` outputs against `<C>/ctl-<task>-tip-expected.txt`, then for each row writes `<scratch dir>/<cN>/<rel>` with the row's one replacement and checks the three outputs against `<C>/ctl-<task>-<cN>-expected.txt`. It never writes the worktree. It is the 20261214-2312-production-description-lines runner with this session's rows; it runs that session's `doc_tokens.py` by its absolute path. Its last line on the predicted tips is `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1, T2 and T3; on the unchanged worktree files at `97dbf47` it is `CONTROLS TIP=DIFFER MATCH=0 DIFFER=5 NOTFOUND=3` (T1), `CONTROLS TIP=DIFFER MATCH=0 DIFFER=5 NOTFOUND=3` (T2) and `CONTROLS TIP=DIFFER MATCH=0 DIFFER=4 NOTFOUND=4` (T3).

The bytes, as in `ctl_run.py` (`\r` 0x0D, `\n` 0x0A, `\t` 0x09; each old string occurs exactly once in the target file). The "fields that change" column was produced by the architect's scratch `gen_ctl.py`, comparing each control's three outputs field by field with the tip's.

T1, `Graphics/FloorMapDrawable.cs`:

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `stays usable in the degraded sense` | `stays usable in the\r\n\t///\t\tdegraded sense` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND, FILESOUT. DOCW, DOCN, DOCT unchanged |
| c2 | `\t///\t\tIdempotent, and never throws.\r\n\t///\t\tAfter it runs` | `\t///\t\tIdempotent, and never throws. After it runs` | two sentences on one line | LF, CR, DOCX; DESC, DMID, FILESOUT. DOCW, DOCT unchanged |
| c3 | `\t///\t\tIdempotent, and never throws.\r\n` | `\t///\t\t\tIdempotent, and never throws.\r\n` | three tabs instead of two | DOCX; DTAB, FILESOUT |
| c4 | `stays usable in the degraded sense` | `stays usable in thedegraded sense` | two words joined | DOCX; DOCN, DOCT. **DOCW unchanged** |
| c5 | `Idempotent, and never throws.` | `Idempotent, and never fails.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public sealed class FloorMapDrawable : IDrawable, IDisposable\r\n` | `public sealed class FloorMapDrawable : IDrawable, IDisposable \r\n` | a code line's bytes changed | CODEX only |
| c7 | `\t///\t\tIdempotent, and never throws.\r\n` | `\t///\t\tIdempotent, and never throws.\n` | an LF terminator | CR (CR = LF - 1) |
| c8 | `\t/// </param>\r\n\t/// <param name="imageFactory">` | `\t/// <param name="imageFactory">` | a closing tag lost | LF, CR, XMLBAD (1), DOCW, DOCX; DOCN, DOCT |

T2, `Theme/DmTheme.cs`:

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `had nowhere to go and read` | `had nowhere to go\r\n\t///\t\tand read` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND, FILESOUT |
| c2 | `\t///\t\tTHE ONLY REASON THIS EXISTS.\r\n\t///\t\tEvery other` | `\t///\t\tTHE ONLY REASON THIS EXISTS. Every other` | two sentences on one line | LF, CR, DOCX; DESC, DMID, FILESOUT |
| c3 | `\t///\t\tIt is <c>internal</c> deliberately.\r\n` | `\t///\t\t\tIt is <c>internal</c> deliberately.\r\n` | three tabs instead of two | DOCX; DTAB, FILESOUT |
| c4 | `had nowhere to go and read` | `had nowhere to goand read` | two words joined | DOCX; DOCN, DOCT. **DOCW unchanged** |
| c5 | `It is <c>internal</c> deliberately.` | `It is <c>internal</c> intentionally.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `internal static Color ColorByKey(string key)\r\n` | `internal static Color ColorByKey(string key) \r\n` | a code line's bytes changed | CODEX only |
| c7 | `\t///\t\tIt is <c>internal</c> deliberately.\r\n` | `\t///\t\tIt is <c>internal</c> deliberately.\n` | an LF terminator | CR |
| c8 | `\t/// </param>\r\n\t/// <returns>\r\n\t///\t\tThe equivalent` | `\t/// <returns>\r\n\t///\t\tThe equivalent` | a closing tag lost | LF, CR, XMLBAD (1), DOCW, DOCX; DOCN, DOCT |

T3, `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs`:

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `share one <c>Auto</c> row` | `share one\r\n\t///\t\t<c>Auto</c> row` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND, FILESOUT |
| c2 | `\t///\t\tOpacity rather than <c>IsVisible</c>, on purpose.\r\n\t///\t\tThe toolbar` | `\t///\t\tOpacity rather than <c>IsVisible</c>, on purpose. The toolbar` | two sentences on one line | LF, CR, DOCX; DESC, DMID, FILESOUT |
| c3 | `\t///\t\tESCALATION E6.\r\n` | `\t///\t\t\tESCALATION E6.\r\n` | three tabs instead of two | DOCX; DTAB, FILESOUT |
| c4 | `the sidebar dungeon card` | `the sidebardungeon card` | two words joined | DOCX; DOCN, DOCT. **DOCW unchanged** |
| c5 | `ESCALATION E6.` | `ESCALATION E7.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public partial class DungeonDetailPage : ContentPage\r\n` | `public partial class DungeonDetailPage : ContentPage \r\n` | a code line's bytes changed | CODEX only |
| c7 | `\t///\t\tESCALATION E6.\r\n` | `\t///\t\tESCALATION E6.\n` | an LF terminator | CR |
| c8 | `\t/// </param>\r\n\t/// <remarks>\r\n\t///\t\tOpacity` | `\t/// <remarks>\r\n\t///\t\tOpacity` | a closing tag lost | LF, CR, XMLBAD (1), DOCW, DOCX; DOCN, DOCT |

Every control runs on a byte copy in the caller's own scratch directory; **no control, and no injection of any kind, is made in the worktree.**

## 7. Instruments

- `desc_shape.py` (20261210-2300-app-tests-summary-shape, unchanged): `SELFTEST PASS=30 FAIL=0`.
- `summary_shape.py` (20261209-1756-app-summary-docs, unchanged): `SELFTEST PASS=29 FAIL=0`. Its DOCW covers the text after `///` on every `///` line, so words outside `<summary>` too; it removes all whitespace, so it cannot see two words joined.
- `doc_tokens.py` (20261214-2312-production-description-lines, unchanged, by its absolute path): DOCN and DOCT; `SELFTEST PASS=17 FAIL=0`. Over all 79 App files its output on the predicted tip equals its output at base (`TOTAL FILES=79 DOCN=18729`).
- `abbrev_scan.py` (20261214-2312-production-description-lines, unchanged; an authoring measurement, no criterion runs it): section 5.
- `doc_diag.py` (20261209-1756-app-summary-docs, unchanged): T4's documentation builds.
- `<C>/ctl_run.py` (new, this session): section 6.
- `<C>/docctl_app.py` (new): T4's must-fire control for the src/DungeonMaster.App documentation build (section 10).
- `<C>/doc_only.py` (new; the orchestrator runs it, no task does): the every-changed-line-is-a-`///`-line check over a saved diff; `SELFTEST PASS=6 FAIL=0`, including a fixture where one code line changes and NONDOC is 2 (its `-` and `+` lines).

Run every Python with `-I` or `-B`, so nothing writes a `__pycache__` into a session's `contracts/`.

## 8. Hazards (every implementer and reviewer)

- **H1** `Edit` strips trailing whitespace (tabs and spaces) from `new_string` while reporting success; key each edit on whole lines and never end `new_string` on whitespace. Every target line ends in a visible character (`.`, `)` or `:`).
- **H2** `Edit` has been measured normalising every lone CR in the file it writes. Every file in scope has LONECR 0 at base (the shape base files), so there is nothing to lose; LONECR stays 0.
- **H3** `Write` emits LF: never use it on an existing file. `sed -i` rewrites CRLF to LF: never use it. A Python script that edits bytes is allowed if it writes the file's bytes back exactly, CRLF included.
- **H4** The Write and Edit tools turn a six-character backslash-u escape into the character it names. No target line contains a backslash (0 over the 246 `+` lines, architect scan). The only non-ASCII characters in them are the em dash U+2014 (58 occurrences, bytes E2 80 94) and the horizontal ellipsis U+2026 (6, bytes E2 80 A6), written as the characters themselves.
- **H5** Implementers and reviewers run no git command, not even a read. Every git measurement (numstat, the doc-only diff, `git cat-file --filters`) is the orchestrator's.
- **H6** T1, T2 and T3 never build: see section 9. Their evidence is the instruments above, which read files and never build. Only T4 builds, after all three have landed.
- **H7** A copy of a file for a control or a comparison goes in the caller's own scratch directory, never the worktree and never the shared scratch root.
- **H8** `&lt;` and `&gt;` in `PlatformCanvasCursor.Unsupported.cs` (`<c>Services/Platform/&lt;Seam&gt;.Unsupported.cs</c>`) are XML escapes and stay exactly as they are.

## 9. Schedule facts

- **Build concurrency: no.** The tasks share one worktree, and all 38 files belong to one project, src/DungeonMaster.App, so any build of their work writes the same `src/DungeonMaster.App/obj` and `bin` (and those of the projects it references, `src/DungeonMaster.App/DungeonMaster.App.csproj` lines 135-137). Resolution: T1, T2 and T3 have no build criterion and run in parallel (`dependsOn: []`); every build and suite is T4's, and T4 `dependsOn` T1, T2 and T3, so no build runs beside an editing task. T4 runs its builds serially in this order: the `tasklist` app-lock precheck (`.sir/lessons.md` line 29), the solution build with `--no-incremental` as its first build (line 74), `dotnet test --no-build` with its full log saved first (line 38), the App documentation build with `--no-incremental`, then the control build in its own scratch copy, then the censuses.
- **Injected defects: none in the shared tree.** Every control of section 6 is a byte copy in the caller's scratch directory, and T4's documentation-build control (section 10) builds a copy in T4's scratch directory, with its own `obj` and `bin` (`Directory.Build.props` sets no output path; the architect's control builds left their `obj` under the copies). No task owns a file it breaks. Nothing to order beyond T4's `dependsOn`.

## 10. Who verifies what at the tip

**T4** (owns no file, `dependsOn` T1, T2 and T3, runs no git and no injection in the worktree; 12 criteria in `manifest.json`). The build, suite and documentation-build figures are the orchestrator's probe in this worktree at `97dbf47` (git status clean after each); they hold at base as well, since no task changes a code line.

- the app-lock precheck, `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe"`: `INFO: No tasks are running which match the specified criteria.`
- the fresh solution build: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`, `EXIT=0`
- `dotnet test --no-build`, its full log saved first: `EXIT=0`, three `Passed!` lines, with DungeonMaster.Tests 1065, App.UnitTests 238 and App.Tests 152
- the App documentation build, `dotnet build <APP>/DungeonMaster.App.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`, with doc_diag.py `CS1591 DungeonMaster.App.csproj obj 112`, `CS1591 DungeonMaster.Domain.csproj src 74` and last line `TOTAL LINES=186 NON1591=0 APPSRC1591=0 APPCS1570=0`
- the documentation-build must-fire control, injected into src/DungeonMaster.App itself (`.sir/lessons.md` line 84): `python -I <C>/docctl_app.py <WT> <T4 scratch>/dc` copies the six root files and src/DungeonMaster.App, App.Core, Application, Domain and Infrastructure (no bin, obj or TestResults) into T4's scratch directory and makes three byte replacements there, one in a file of each editing task:
  - d1, `src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` (T1): `\t/// </param>\r\n\t/// <param name="streamSource">` becomes `\t/// <param name="streamSource">` (CS1570)
  - d2, `src/DungeonMaster.App/Theme/DmTheme.cs` (T2): `<see cref="Resolve{T}"/> raises` becomes `<see cref="ResolveMissing{T}"/> raises` (CS1574)
  - d3, `src/DungeonMaster.App/ViewModels/FloorListViewModel.cs` (T3): `\t/// </param>\r\n\t/// <param name="floor">` becomes `\t/// <param name="floor">` (CS1570)

  Building the copy's App project with `-f net10.0`, the App's plain TFM, which runs no WinUI XAML compiler (so the scratch path does not meet the MAX_PATH trap that the worktrees under `C:/dm-wt` exist to avoid), gives doc_diag.py `CS1570 DungeonMaster.App.csproj src 4`, `CS1574 DungeonMaster.App.csproj src 2`, `CS1591 DungeonMaster.App.csproj obj 28`, `CS1591 DungeonMaster.Domain.csproj src 74`, three `FILES CS157x` lines ending in the three injected files, and last line `TOTAL LINES=108 NON1591=6 APPSRC1591=0 APPCS1570=6`. Measured by the architect on a copy of the worktree at `97dbf47` and on a copy of the predicted tip: identical. The same build of the predicted tip copy without injections printed `TOTAL LINES=102 NON1591=0 APPSRC1591=0 APPCS1570=0`, so the six non-CS1591 lines are the injections'. The architect's copy roots were 123 characters long and the longest path under one after its build was 245 characters; T4's copy root, `<T4 scratch>/dc`, should be no longer, and a path-length failure is reported, never worked around by building the copy outside T4's scratch. The old strings are tag line pairs and a cref with its next word, none of which a task splits, so they hold the same bytes at `97dbf47` and at the tip. The control covers the plain TFM only; the platform TFMs compile the same files, and are covered by the App documentation build above reading clean.
- `desc_shape.py census <APP>` equals `<C>/desc-census-app-expected.txt` (`TOTAL FILES=79 ONESPACE=0 I1=0 DESC=529 DTAB=0 DEND=3 DMID=1 FILESOUT=4`; control diff 78 lines), and its per-file lines with DEND or DMID above 0 are exactly K1-K4's four files (`grep -E 'DEND=[1-9]|DMID=[1-9]'` prints 5 lines with the TOTAL line; 39 at base).
- `desc_shape.py census <WT>/src` equals `<C>/desc-census-expected-src.txt` (control diff 78 lines).
- `summary_shape.py census <WT>/src` equals `<C>/census-expected-src.txt` (TOTAL unchanged; 38 per-file lines differ from base; control diff 76 lines).

The three census criteria are the only T4 criteria that fail at `97dbf47`.

**Orchestrator** (git evidence only, after T4 and before its review, handed to T4's reviewer and recorded in `reviews/T4.md`; then Gate 3):

- `git diff --minimal --numstat 97dbf47 HEAD -- src` in the worktree, saved, then `diff --strip-trailing-cr <saved> <C>/numstat-expected.txt` prints nothing (38 lines, 246 added, 495 deleted).
- `git diff --minimal -U0 97dbf47 HEAD -- src` in the worktree, saved, then `python -I <C>/doc_only.py check <saved>` prints exactly one line, `FILES=38 ADDED=246 DELETED=495 DOC=741 NONDOC=0`.
- A byte comparison against a committed copy uses `git cat-file --filters <ref>:<path>`, never `git show` (`.sir/lessons.md` line 73).
- Gate 3 trims backlog row 41 (discussion D9), restating it from T4's tip `src` census summed by first path segment (DESC/DMID/DTAB/DEND/files out): src/DungeonMaster.App 529/1/0/3/4 (K1-K4), and unchanged from base App.Tests 305/56/60/191/29, App.UnitTests 251/57/0/159/12, DungeonMaster.Tests 1076/139/102/372/29, App.Core 280/0/0/1/1 (E1) and App.UiTests 149/0/0/1/1 (E2); the tip `src` TOTAL is `DESC=3005 DTAB=162 DEND=727 DMID=253 FILESOUT=76`.
