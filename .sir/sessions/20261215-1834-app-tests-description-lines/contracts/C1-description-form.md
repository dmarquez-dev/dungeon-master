# C1: section 9 form for the description lines outside `<summary>` in src/DungeonMaster.App.Tests

Session 20261215-1834-app-tests-description-lines. Frozen at Gate 2. Base `main` at `6a63533` (`6a635339d2589c19bfd4bffd9e40292dac759c65`). Every figure below was measured by the architect in the worktree `C:/dm-wt/20261215-1834-app-tests-description-lines` at that commit, or on a byte copy of it in the architect's scratch directory, with the command named beside it; the solution build and suite figures of section 10 are the orchestrator's probe at `6a63533` (session `state.json` `verification`), and are labelled so. `<C>` abbreviates this directory, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261215-1834-app-tests-description-lines/contracts`; `<WT>` abbreviates the worktree and `<AT>` abbreviates `<WT>/src/DungeonMaster.App.Tests`. A criterion always spells all three out in full. This contract mirrors C1 of session 20261215-1717-app-description-lines, the App slice of the same backlog row.

## 1. Scope: tasks and files

Every file is under `<AT>`, the project src/DungeonMaster.App.Tests, and only these 28 files change.

| Task | Files (relative to `<AT>`, in command order) |
|---|---|
| T1 | `Behaviors/CanvasLongPressDetectorTests.cs` `Behaviors/FakeLongPressTimer.cs` `Behaviors/HoverOrLongPressBehaviorTests.cs` `Behaviors/LongPressTimerTests.cs` `Graphics/FakeAssetSource.cs` `Graphics/FloorMapDrawableAreaAlphaTests.cs` `Graphics/FloorMapDrawableDisposalTests.cs` `Graphics/FloorMapDrawableGeometryTests.cs` `Graphics/FloorMapDrawableNonFiniteTests.cs` `Graphics/FloorMapDrawableStateTests.cs` `Graphics/MapTestScene.cs` `Graphics/RecordingCanvas.cs` `Graphics/RecordingImage.cs` `Graphics/ShippedPackKindsTests.cs` (14) |
| T2 | `Hosting/HandledExceptionsRecorderTests.cs` `Hosting/MauiHostFixture.cs` `Hosting/MauiHostFixtureTests.cs` `Interop/CapturedSubscriptionTests.cs` (4) |
| T3 | `Views/DrawSessionResultGuardTests.cs` `Views/DungeonDetailPageFloorListTests.cs` `Views/DungeonDetailPageTeardownTests.cs` `Views/FloorDragIndicatorPageTests.cs` `Views/FloorReorderCommandArgsTests.cs` `Views/FloorReorderDropRoundTripTests.cs` `Views/FloorSidebarItemKeyboardFocusTests.cs` `Views/FloorSidebarItemNameToolTipTests.cs` `Views/FloorSidebarItemSelectionTests.cs` `Views/StartSessionButtonTests.cs` (10) |
| T4 | no file: verification of the tip (section 10) |

The split is by folder: T1 Behaviors and Graphics (118 base lines to rewrite, 31 hunks); T2 Hosting and Interop (70 lines, 14 hunks), which holds all 60 DTAB lines and both `<see .../>`-only lines; T3 Views (63 lines, 18 hunks), counted from section 3's hunks.

Re-measured: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py census <AT>` printed 38 lines ending `TOTAL FILES=37 ONESPACE=0 I1=0 DESC=305 DTAB=60 DEND=191 DMID=56 FILESOUT=29`, frozen as `<C>/desc-census-apptests-base-6a63533.txt`; its per-file lines with DTAB + DEND + DMID above 0 are discussion.md's 29 paths with discussion.md's per-file figures. **28 of the 29 change; the 29th, `Graphics/FloorMapDrawableAllocationTests.cs`, does not**: its one counted line is kept exception K5 (section 5), and no task owns it. The predictor of section 3 was run over all 37 files the census lists and changed exactly the 28 of the table above (a byte comparison of each predicted file against the worktree file).

## 2. Rules

- **R1 form** (dotnet-format section 9: `disciplines/test.md` heading at line 407, rules at lines 412 (tag descriptions on a new line, two tabs from `///`), 413 (complete sentences ending with a period), 414 and 415 (line breaks only at sentence boundaries, never a sentence across `///` lines); the same rules in `disciplines/backend.md` heading at line 412, rules at lines 417-420): every description line outside `<summary>` is `///` followed by exactly two tabs and one complete sentence; no sentence runs across two `///` lines and no line holds two sentences. desc_shape.py measures it: DTAB 0 and DMID 0 over all of src/DungeonMaster.App.Tests; DEND 0 except the kept exceptions of section 5.
- **R2 targets**: every rewritten line reads exactly its `+` line in `<C>/C1-targets.md`; summary_shape.py's DOCX (the fingerprint of every `///` line's exact bytes) equals the value in `<C>/shape-<task>-expected.txt`.
- **R3 words** (discussion D3): only line breaks and indentation move. Per file, summary_shape.py's DOCW and doc_tokens.py's DOCN and DOCT equal their base values. DOCW alone cannot see two words joined into one; DOCT can (control c4 of section 6).
- **R4 code**: every non-`///` line stays byte-identical: per file CODE and CODEX equal their base values.
- **R5 bytes**: CRLF terminators kept (CR equal to LF), LONECR 0, BOM unchanged (0 in all 28 files at base and at the target), XMLBAD 0.
- **R6 tags**: no tag line moves, is added or is removed. The 60 DTAB lines of the three `Hosting/` files (three-tab text lines, and five-tab text lines inside `MauiHostFixture.cs`'s `<list>` `<item>` `<description>` elements) become two-tab lines; the `<para>`, `<list>`, `<item>` and `<description>` tag lines around them keep their bytes, as `ToolTileView.xaml.cs`'s `<para>` lines did in the App slice. The two lines whose body is one self-closing `<see cref=".../>` (base `MauiHostFixture.cs` 134 and `MauiHostFixtureTests.cs` 66) are inline text in the middle of a sentence, not tag lines, and join their sentence.

## 3. Targets

`<C>/C1-targets.md` lists every hunk: T1 31 hunks, 118 base lines to 59; T2 14 hunks, 70 to 31; T3 18 hunks, 63 to 33; 63 hunks, 251 base lines to 123, in 28 files. Each target was produced by the architect's predictor, which joins the description lines of one text block (consecutive description lines outside `<summary>` at one indent, ending at a structural tag line; a `<see .../>`-only line is text) with one space and splits them again after every `.`, `.)` or `."` followed by whitespace, except after `e.g.`, `i.e.`, `etc.`, `vs.` or `cf.` and except inside a tag, writing each sentence as indent, `///`, two tabs. A line holding a structural tag (`<item>`, `<para>`, `<list>`, `<description>` and the like) is never joined. That is desc_shape.py's DMID regex `\.\s+[A-Z0-9<("]` widened to any following character; every split it makes beyond DMID's was read:

- **Hidden boundary**: base `Hosting/MauiHostFixtureTests.cs` line 80 holds `<c>Tick</c> raise does reach the recorder. contracts/anti-vacuity.md section 4.2.`, two sentences that DMID cannot separate because a lowercase `c` is outside its class. The citation `contracts/anti-vacuity.md section 4.2.` becomes target line 72 of its own. A scan of every DESC line of the 37 files for `\.[)"]?\s+[^A-Z0-9<("\s]` (a `.` then whitespace then anything DMID does not open on; scratch `hidden.py`) finds that one line at base (305 DESC lines scanned) and 0 lines on the predicted tip (179 DESC lines scanned, equal to the tip census DESC). The same script's scan for `.)` or `."` followed by whitespace and a DMID opener finds 0 at both ends.
- **Abbreviations**: no `e.g.`, `i.e.`, `etc.`, `vs.` or `cf.` occurs in any rewritten block (section 5, inverse hole).

An independent applier of `C1-targets.md` (scratch `apply_targets.py`: parse each hunk's `-` and `+` lines, `<TAB>` read as 0x09, require the `-` block CRLF-joined to occur exactly once in the worktree file, replace it with the `+` block) reproduced the predicted tip byte for byte: `APPLIED FILES=28 IDENTICAL=28 DIFFERENT=0`.

The architect read every `+` line of the listing (123) and each split is a real sentence boundary, including the short ones the base already wrote inside longer lines (`Host-free on purpose.`, `A dedicated background STA thread.`, `These facts are host-free and clock-free.`).

The predicted tip copies yield these frozen outputs (the base outputs beside them were measured on the worktree at `6a63533`). All expected and base files in `<C>` are written with LF terminators; every comparison uses `diff --strip-trailing-cr`, and `ctl_run.py` reads them with CRLF folded to LF.

| Command (run in the worktree) | Expected output | Base output |
|---|---|---|
| T1 description: `python -I .../desc_shape.py shape <AT> <14 T1 files>` | `<C>/desc-T1-expected.txt` (15 lines, `TOTAL FILES=14 ONESPACE=0 I1=0 DESC=91 DTAB=0 DEND=6 DMID=0 FILESOUT=1`) | `<C>/desc-T1-base-6a63533.txt` (`TOTAL FILES=14 ONESPACE=0 I1=0 DESC=150 DTAB=0 DEND=93 DMID=28 FILESOUT=14`) |
| T1 summary: `python -I .../summary_shape.py shape <AT> <14 T1 files>` | `<C>/shape-T1-expected.txt` (15 lines, TOTAL `TOTAL FILES=14 SUMMARIES=115 SUMBLOCKS=115 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`, as at base) | `<C>/shape-T1-base-6a63533.txt` |
| T1 tokens: `python -I .../doc_tokens.py shape <AT> <14 T1 files>` | `<C>/tokens-T1-base-6a63533.txt` (unchanged: 15 lines, `TOTAL FILES=14 DOCN=4900`) | the same file |
| T2 description / summary / tokens, its 4 files | `<C>/desc-T2-expected.txt` (5 lines, `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=32 DTAB=0 DEND=1 DMID=0 FILESOUT=1`), `<C>/shape-T2-expected.txt` (TOTAL `TOTAL FILES=4 SUMMARIES=22 SUMBLOCKS=22 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T2-base-6a63533.txt` (`TOTAL FILES=4 DOCN=1337`) | `<C>/desc-T2-base-6a63533.txt` (`TOTAL FILES=4 ONESPACE=0 I1=0 DESC=69 DTAB=60 DEND=54 DMID=15 FILESOUT=4`), `<C>/shape-T2-base-6a63533.txt` |
| T3 description / summary / tokens, its 10 files | `<C>/desc-T3-expected.txt` (11 lines, `TOTAL FILES=10 ONESPACE=0 I1=0 DESC=33 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T3-expected.txt` (TOTAL `TOTAL FILES=10 SUMMARIES=53 SUMBLOCKS=53 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T3-base-6a63533.txt` (`TOTAL FILES=10 DOCN=2051`) | `<C>/desc-T3-base-6a63533.txt` (`TOTAL FILES=10 ONESPACE=0 I1=0 DESC=63 DTAB=0 DEND=43 DMID=13 FILESOUT=10`), `<C>/shape-T3-base-6a63533.txt` |
| App.Tests census (T4): `python -I .../desc_shape.py census <AT>` | `<C>/desc-census-apptests-expected.txt` (38 lines, `TOTAL FILES=37 ONESPACE=0 I1=0 DESC=179 DTAB=0 DEND=8 DMID=0 FILESOUT=3`) | `<C>/desc-census-apptests-base-6a63533.txt` (`... DESC=305 DTAB=60 DEND=191 DMID=56 FILESOUT=29`) |
| `src` censuses (T4): `desc_shape.py census <WT>/src`, `summary_shape.py census <WT>/src` | `<C>/desc-census-expected-src.txt` (419 lines, `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=2879 DTAB=102 DEND=544 DMID=197 FILESOUT=50`), `<C>/census-expected-src.txt` (419 lines, `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2154 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`) | `<C>/desc-census-base-6a63533-src.txt` (`TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3005 DTAB=162 DEND=727 DMID=253 FILESOUT=76`, equal to discussion.md's), `<C>/census-base-6a63533-src.txt` (the same TOTAL as expected) |
| Line changes (orchestrator): `git diff --minimal --numstat 6a63533 HEAD -- src` in the worktree | `<C>/numstat-expected.txt` (28 lines, 123 added, 251 deleted) | none |
| Doc-only lines (orchestrator): `git diff --minimal -U0 6a63533 HEAD -- src` saved, then `python -I <C>/doc_only.py check <saved diff>` | exactly one line, `FILES=28 ADDED=123 DELETED=251 DOC=374 NONDOC=0` | none |

`...` stands for `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py`, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py` and `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/doc_tokens.py` respectively. Each `shape` command prints one line per file, in the order the files are named, then a `TOTAL` line; each `census` prints one line per `.cs` file of the root in sorted order (skipping `bin` and `obj`), then a `TOTAL` line. A criterion quoting either names the lines it means. File order in every command is section 1's.

The `src` expected files were measured on a scratch mirror of `<WT>` (the six root files and `src`, skipping `bin`, `obj` and `TestResults`; 418 `.cs` files) with the 37 App.Tests files replaced by their predicted copies; against the base files every differing line is a `DungeonMaster.App.Tests/` line or the TOTAL line (`diff --strip-trailing-cr <base> <expected> | grep '^[<>]' | grep -vc 'DungeonMaster.App.Tests/\|TOTAL'` printed 0 for both). The base files are the worktree's own census outputs at `6a63533`. Over all 37 App.Tests files, `doc_tokens.py shape` prints `TOTAL FILES=37 DOCN=9922` on both the worktree and the predicted copy.

Must-fire control for each comparison: `diff --strip-trailing-cr <base file> <expected file> | grep -c '^[<>]'` prints desc-T1 30, desc-T2 10, desc-T3 22, shape-T1 28, shape-T2 8, shape-T3 20, App.Tests census 58, `src` desc census 58, `src` summary census 56.

The numstat file was predicted with difflib on each file's text split on LF (CR kept); for every file its matched-line count equals the longest common subsequence (computed separately by dynamic programming), which is what `--minimal` reports (`.sir/lessons.md` line 64). The doc-only figure was measured by running `doc_only.py check` over a unified `-U0` diff of the base and predicted copies written from the same difflib opcodes: `FILES=28 ADDED=123 DELETED=251 DOC=374 NONDOC=0`. The architect runs no git (agent rule), so neither figure was measured with git; the orchestrator may confirm both before the freeze with `git diff --no-index --minimal --numstat` over the worktree's App.Tests files and the architect's predicted copies, and confirms both against git at the tip (section 10).

## 4. Per-file figures

DESC / DTAB / DEND / DMID at base, then at the target, from the frozen desc files; LF from the frozen shape files. CR equals LF, LONECR 0 and BOM 0 in every row at both ends; CODE, CODEX, DOCW, XMLBAD (0), SUMMARIES and SUMBLOCKS are equal at both ends in every row (the frozen shape files; field-by-field comparison by the architect: only LF, CR and DOCX differ, in all 28).

| Task | File (under `src/DungeonMaster.App.Tests`) | Base | Target | LF base -> target |
|---|---|---|---|---|
| T1 | Behaviors/CanvasLongPressDetectorTests.cs | 11/0/8/2 | 5/0/0/0 | 147 -> 141 |
| T1 | Behaviors/FakeLongPressTimer.cs | 2/0/1/0 | 1/0/0/0 | 66 -> 65 |
| T1 | Behaviors/HoverOrLongPressBehaviorTests.cs | 18/0/13/4 | 9/0/0/0 | 269 -> 260 |
| T1 | Behaviors/LongPressTimerTests.cs | 15/0/10/4 | 9/0/0/0 | 237 -> 231 |
| T1 | Graphics/FakeAssetSource.cs | 23/0/18/6 | 11/0/0/0 | 172 -> 160 |
| T1 | Graphics/FloorMapDrawableAreaAlphaTests.cs | 5/0/4/1 | 2/0/0/0 | 104 -> 101 |
| T1 | Graphics/FloorMapDrawableDisposalTests.cs | 10/0/7/2 | 5/0/0/0 | 307 -> 302 |
| T1 | Graphics/FloorMapDrawableGeometryTests.cs | 6/0/5/1 | 2/0/0/0 | 130 -> 126 |
| T1 | Graphics/FloorMapDrawableNonFiniteTests.cs | 32/0/6/1 | 33/0/6/0 | 169 -> 170 |
| T1 | Graphics/FloorMapDrawableStateTests.cs | 5/0/4/1 | 2/0/0/0 | 183 -> 180 |
| T1 | Graphics/MapTestScene.cs | 5/0/4/1 | 2/0/0/0 | 160 -> 157 |
| T1 | Graphics/RecordingCanvas.cs | 5/0/4/1 | 2/0/0/0 | 204 -> 201 |
| T1 | Graphics/RecordingImage.cs | 4/0/3/2 | 3/0/0/0 | 74 -> 73 |
| T1 | Graphics/ShippedPackKindsTests.cs | 9/0/6/2 | 5/0/0/0 | 77 -> 73 |
| T2 | Hosting/HandledExceptionsRecorderTests.cs | 8/8/6/1 | 3/0/0/0 | 88 -> 83 |
| T2 | Hosting/MauiHostFixture.cs | 40/36/30/6 | 17/0/1/0 | 299 -> 275 |
| T2 | Hosting/MauiHostFixtureTests.cs | 16/16/14/6 | 9/0/0/0 | 103 -> 95 |
| T2 | Interop/CapturedSubscriptionTests.cs | 5/0/4/2 | 3/0/0/0 | 147 -> 145 |
| T3 | Views/DrawSessionResultGuardTests.cs | 4/0/3/2 | 3/0/0/0 | 59 -> 58 |
| T3 | Views/DungeonDetailPageFloorListTests.cs | 9/0/6/1 | 4/0/0/0 | 372 -> 367 |
| T3 | Views/DungeonDetailPageTeardownTests.cs | 7/0/4/0 | 3/0/0/0 | 114 -> 110 |
| T3 | Views/FloorDragIndicatorPageTests.cs | 9/0/7/1 | 3/0/0/0 | 271 -> 265 |
| T3 | Views/FloorReorderCommandArgsTests.cs | 9/0/7/4 | 6/0/0/0 | 112 -> 109 |
| T3 | Views/FloorReorderDropRoundTripTests.cs | 11/0/7/2 | 6/0/0/0 | 111 -> 106 |
| T3 | Views/FloorSidebarItemKeyboardFocusTests.cs | 2/0/1/0 | 1/0/0/0 | 69 -> 68 |
| T3 | Views/FloorSidebarItemNameToolTipTests.cs | 3/0/2/1 | 2/0/0/0 | 88 -> 87 |
| T3 | Views/FloorSidebarItemSelectionTests.cs | 2/0/1/0 | 1/0/0/0 | 120 -> 119 |
| T3 | Views/StartSessionButtonTests.cs | 7/0/5/2 | 4/0/0/0 | 198 -> 195 |
| none | Graphics/FloorMapDrawableAllocationTests.cs (unchanged, K5) | 11/0/1/0 | 11/0/1/0 | 180 -> 180 (by `summary_shape.py shape <AT> Graphics/FloorMapDrawableAllocationTests.cs` at `6a63533`) |

`FloorMapDrawableNonFiniteTests.cs` gains one line: its one change is the split of base line 31's two sentences (DMID 1 to 0), and its six DEND lines are K7-K12.

Project totals, base -> target (DESC/DMID/DTAB/DEND/files out): src/DungeonMaster.App.Tests 305/56/60/191/29 -> 179/0/0/8/3. Every other project of `src` is unchanged.

## 5. DEND and DMID: every line read, and the kept exceptions

The base holds 191 DEND lines in the 29 files (the App.Tests census). The architect read every one, each in its `///` run (scratch `dump.py`), and classified each by whether its own end is still a line end on the predicted tip (scratch classification script):

- **183 break a sentence in its middle** and are joined by section 3's targets. Their last characters: a letter or digit 163, `,` 7, `>` 7, em dash 2, `:` 1, `/` 1, `-` 1, `)` 1 (the eight figures sum to 183). The `:` line (`LongPressTimerTests.cs` base 17, `no test can:`) continues its sentence on the next line, as do the `/` line (`HoverOrLongPressBehaviorTests.cs` base 103, `<c>SendPanStarted</c> /`), the `-` line (`MauiHostFixtureTests.cs` base 62, an aside opened by ` - `) and the `)` line (`MauiHostFixtureTests.cs` base 77, `(<c>Dispatcher.Dispatch</c>)`).
- **8 end a sentence or an element without a `.` as the line's last byte** and keep that end: K5-K12 below.

All 56 DMID lines are split by the targets; DMID is 0 over src/DungeonMaster.App.Tests at the tip, so no DMID exception is kept (the App slice kept one, K2).

Single-line elements and lists: `grep -rcE --include=*.cs '^\s*///\s*<(param|returns|exception|typeparam|value|remarks|content|para|item|description|term|summary)( [^>]*)?>.*</(param|returns|exception|typeparam|value|remarks|content|para|item|description|term|summary)>' <AT> --exclude-dir=bin --exclude-dir=obj`, its non-zero per-file counts listed, prints only `.../Graphics/FloorMapDrawableNonFiniteTests.cs:6` (the same pattern with `grep -cE` on a fixture holding `/// <returns>Two.</returns>`, `///<TAB><TAB><item>One.</item>`, `/// <param name="x">One.</param>`, a `<paramref .../>` text line and a bare `/// <returns>` prints 3). Those six are K7-K12. The tag-only lines of App.Tests, by tag name (`grep -rhoE` of `^\s*///\s*<[^<>]*>\s*$` over `<AT>`, counted): `summary` 478, `para` 104, `remarks` 88, `inheritdoc` 60, `description` 6, `item` 6, `list` 4, `exception` 2, `see` 2; the two `see` lines are R6's inline lines.

After the joins, eight DEND lines remain. Each is kept, because ending it in `.` would change punctuation or words, or (K7-K12) move tags, which discussion D3 and rule R6 forbid; Gate 2 kept K5 and K6 (D1) and K7-K12 (D2) as recorded exceptions.

| Id | File (under `<AT>`) | Line content (bytes after the indent; `<TAB>` is 0x09) | Base / target line | Measure | Reason kept |
|---|---|---|---|---|---|
| K5 | `Graphics/FloorMapDrawableAllocationTests.cs` (unchanged) | `///<TAB><TAB>UIKIT-009 asks for a number rather than an argument: "Measure before and after -- this is the kind of change that should be justified by a number."` | 11 / 11 | DEND 1 | A sentence closing on a quoted sentence: its period sits inside the closing quotation mark, so the line's last byte is `"`, as K1's and K3's is `)`. |
| K6 | `Hosting/MauiHostFixture.cs` | `///<TAB><TAB>Three things are required and each was measured necessary by removing it and watching the host die (spike-host-report.md, sections 2b and 2d):` | 15-16 / 15 | DEND 1 | A lead-in: the colon introduces the numbered `<list>` that follows its `</para>`, as K4 and row 41's E2 do. |
| K7-K12 | `Graphics/FloorMapDrawableNonFiniteTests.cs` | six single-line list items, each `///<TAB><TAB><item>` + one sentence ending `.` + `</item>`; K7 opens `<item><c>src/DungeonMaster.App/Graphics/FloorMapDrawable.cs:455</c>` and K12 opens `<item><c>src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1790-1792</c>` | 40-45 / 41-46 | DEND 6 | Single-line elements: each sentence ends in `.`, and the line's last bytes are the closing `</item>`. Putting `<item>` and `</item>` on lines of their own would move tags (R6) and change DOCN and DOCT (section 11, the option Gate 2 D2 declined). |

Target DEND per file is therefore 0 except 1 in K5's and K6's files and 6 in K7-K12's, and DMID 0 in every file (section 4). Row 41's earlier kept exceptions K1-K4 (src/DungeonMaster.App), E1 (src/DungeonMaster.App.Core) and E2 (src/DungeonMaster.App.UiTests) are outside this session's files and unchanged.

**Inverse hole.** A sentence split after an abbreviation (`e.g.`, `i.e.`, `etc.`) ends its first line in `.`, so neither DEND nor DMID sees it. `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/abbrev_scan.py scan <AT> <the 37 files>` (unchanged; selftest `SELFTEST PASS=4 FAIL=0`) printed `TOTAL DESCLINES=305 SUSPECTS=7` (frozen as `<C>/abbrev-base-6a63533.txt`; 305 equals the App.Tests census DESC). The architect read all 7: each is a real sentence end (`go.`, `in.`, `testhost.exe.`, `4.2.`, `it.` twice, and `(<c>FloorListViewModel.cs:190</c>).`, which the targets split after). No sentence in App.Tests is split after an abbreviation. The same scan over the predicted tip prints `TOTAL DESCLINES=179 SUSPECTS=7`.

**Other end punctuation.** No `?` or `!` occurs on any `///` line of src/DungeonMaster.App.Tests: `grep -rn --include=*.cs -E '^\s*///.*[?!]' <AT>` printed nothing.

## 6. Must-fire controls

`<C>/ctl_run.py` is the operative definition: `python -I <C>/ctl_run.py <task> <finished file> <scratch dir>` copies the finished file into `<scratch dir>/tip/<rel>`, checks the three `shape` outputs against `<C>/ctl-<task>-tip-expected.txt`, then for each row writes `<scratch dir>/<cN>/<rel>` with the row's one replacement and checks the three outputs against `<C>/ctl-<task>-<cN>-expected.txt`. It never writes the worktree. It is the runner of sessions 20261214-2312-production-description-lines and 20261215-1717-app-description-lines with this session's rows; its measuring code (from `def run` to the end) is identical to the latter's (CRLF folded), and it runs the former's `doc_tokens.py` by its absolute path. Its last line on the predicted tips is `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1, T2 and T3; on the unchanged worktree files at `6a63533` it is `CONTROLS TIP=DIFFER MATCH=0 DIFFER=3 NOTFOUND=5` (T1), `CONTROLS TIP=DIFFER MATCH=0 DIFFER=3 NOTFOUND=5` (T2) and `CONTROLS TIP=DIFFER MATCH=0 DIFFER=5 NOTFOUND=3` (T3). Measured by the architect on the predicted tip copies and on the worktree files.

The bytes, as in `ctl_run.py` (`\r` 0x0D, `\n` 0x0A, `\t` 0x09; each old string occurs exactly once in the target file). The "fields that change" column was produced by the architect's comparison of each control's three outputs, field by field, with the tip's.

T1, `Graphics/FakeAssetSource.cs` (tip: LF 160, DESC 11, DEND 0, DMID 0, DOCN 477):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `every disposal fact would pass vacuously` | `every disposal fact\r\n///\t\twould pass vacuously` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1), FILESOUT. DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tThis is the test side of the drawable's two load seams.\r\n///\t\tThe real ones` | `///\t\tThis is the test side of the drawable's two load seams. The real ones` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1), FILESOUT. DOCW, DOCT unchanged |
| c3 | `///\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\r\n` | `///\t\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1), FILESOUT |
| c4 | `every disposal fact would pass vacuously` | `every disposal fact wouldpass vacuously` | two words joined | DOCX; DOCN (477 to 476), DOCT. **DOCW unchanged** |
| c5 | `two load seams.` | `two load hooks.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `internal sealed class FakeAssetSource\r\n` | `internal sealed class FakeAssetSource \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\r\n` | `///\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\n` | an LF terminator | CR (CR = LF - 1) |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tThe catalogue is process-wide` | `///\t\t<para>\r\n///\t\tThe catalogue is process-wide` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

T2, `Hosting/MauiHostFixture.cs` (tip: LF 275, DESC 17, DEND 1 (K6), DMID 0, DOCN 544):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `so no test run touches the user's real database` | `so no test run\r\n///\t\ttouches the user's real database` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (1 to 2) |
| c2 | `///\t\tA dedicated background STA thread.\r\n///\t\tThe xunit test thread` | `///\t\tA dedicated background STA thread. The xunit test thread` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1) |
| c3 | `///\t\tA dedicated background STA thread.\r\n` | `///\t\t\tA dedicated background STA thread.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1) |
| c4 | `so no test run touches the user's real database` | `so no test runtouches the user's real database` | two words joined | DOCX; DOCN (544 to 543), DOCT. **DOCW unchanged** |
| c5 | `A dedicated background STA thread.` | `A dedicated background MTA thread.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public sealed class MauiHostFixture : IDisposable\r\n` | `public sealed class MauiHostFixture : IDisposable \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tA dedicated background STA thread.\r\n` | `///\t\tA dedicated background STA thread.\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<list type="number">` | `///\t\t<list type="number">` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

FILESOUT stays 1 in every T2 row, since K6 already counts.

T3, `Views/FloorReorderDropRoundTripTests.cs` (tip: LF 106, DESC 6, DEND 0, DMID 0, DOCN 296):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `writing the data package to` | `writing the data\r\n///\t\tpackage to` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1), FILESOUT |
| c2 | `///\t\tThe two handlers are private and are reached by reflection on purpose.\r\n///\t\tThey are` | `///\t\tThe two handlers are private and are reached by reflection on purpose. They are` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1), FILESOUT |
| c3 | `///\t\tThe two handlers are private and are reached by reflection on purpose.\r\n` | `///\t\t\tThe two handlers are private and are reached by reflection on purpose.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1), FILESOUT |
| c4 | `writing the data package to` | `writing the datapackage to` | two words joined | DOCX; DOCN (296 to 295), DOCT. **DOCW unchanged** |
| c5 | `reached by reflection on purpose.` | `reached by reflection on design.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public sealed class FloorReorderDropRoundTripTests(MauiHostFixture host)\r\n` | `public sealed class FloorReorderDropRoundTripTests(MauiHostFixture host) \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tThe two handlers are private and are reached by reflection on purpose.\r\n` | `///\t\tThe two handlers are private and are reached by reflection on purpose.\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tA host is required` | `///\t\t<para>\r\n///\t\tA host is required` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

Every control runs on a byte copy in the caller's own scratch directory; **no control, and no injection of any kind, is made in the worktree.**

## 7. Instruments

- `desc_shape.py` (20261210-2300-app-tests-summary-shape, unchanged; discussion D5 needs no extension): `SELFTEST PASS=30 FAIL=0`.
- `summary_shape.py` (20261209-1756-app-summary-docs, unchanged): `SELFTEST PASS=29 FAIL=0`. Its DOCW covers the text after `///` on every `///` line, so words outside `<summary>` too; it removes all whitespace, so it cannot see two words joined.
- `doc_tokens.py` (20261214-2312-production-description-lines, unchanged, by its absolute path): DOCN and DOCT; `SELFTEST PASS=17 FAIL=0`.
- `abbrev_scan.py` (20261214-2312-production-description-lines, unchanged; an authoring measurement, no criterion runs it): section 5.
- `doc_diag.py` (20261209-1756-app-summary-docs, unchanged): T4's documentation builds. **Its APPSRC1591 and APPCS1570 fields do not count src/DungeonMaster.App.Tests**: its `APP_DIRS` are `\src\DungeonMaster.App\` and `\src\DungeonMaster.App.Core\`, and a `\src\DungeonMaster.App.Tests\` path does not contain the first (the character after `App` is `.`). Measured: with the three App.Tests injections of section 10 the control build prints `APPCS1570=0`. The control's counters are therefore NON1591, which counts every non-CS1591 diagnostic line of any project, and the per-(code, project, place) lines, which key App.Tests by its `.csproj` (`CS1570 DungeonMaster.App.Tests.csproj src 8`); both fire (section 10). No new counter is needed, so none is added.
- `<C>/ctl_run.py` (new, this session): section 6.
- `<C>/docctl_tests.py` (new): T4's must-fire control for the src/DungeonMaster.App.Tests documentation build (section 10); `docctl_app.py` of 20261215-1717-app-description-lines with this session's project set and injections, its copying code unchanged.
- `<C>/doc_only.py` (new; the orchestrator runs it, no task does): the every-changed-line-is-a-`///`-line check over a saved diff, 20261215-1717-app-description-lines' with this session's base; `SELFTEST PASS=6 FAIL=0`, including a fixture where one code line changes and NONDOC is 2.

Run every Python with `-I` or `-B`, so nothing writes a `__pycache__` into a session's `contracts/`.

## 8. Hazards (every implementer and reviewer)

- **H1** `Edit` strips trailing whitespace (tabs and spaces) from `new_string` while reporting success; key each edit on whole lines and never end `new_string` on whitespace. Every target line ends in a visible character (`.` in 122 of the 123 `+` lines, `:` in K6's; 0 with trailing whitespace).
- **H2** `Edit` has been measured normalising every lone CR in the file it writes. Every file in scope has LONECR 0 at base (the shape base files), so there is nothing to lose; LONECR stays 0.
- **H3** `Write` emits LF: never use it on an existing file. `sed -i` rewrites CRLF to LF: never use it. A Python script that edits bytes is allowed if it writes the file's bytes back exactly, CRLF included.
- **H4** The Write and Edit tools turn a six-character backslash-u escape into the character it names. No target line contains a backslash (0 over the 123 `+` lines, architect scan). The only non-ASCII character in them is the em dash U+2014 (6 occurrences, bytes E2 80 94), written as the character itself.
- **H5** Implementers and reviewers run no git command, not even a read. Every git measurement (numstat, the doc-only diff, `git cat-file --filters`) is the orchestrator's.
- **H6** T1, T2 and T3 never build: see section 9. Their evidence is the instruments above, which read files and never build. Only T4 builds, after all three have landed.
- **H7** A copy of a file for a control or a comparison goes in the caller's own scratch directory, never the worktree and never the shared scratch root.
- **H8** `&lt;` and `&gt;` in `MauiHostFixture.cs` (`<c>&lt;WindowsAppSdkBootstrapInitialize&gt;true&lt;/WindowsAppSdkBootstrapInitialize&gt;</c>`) are XML escapes and stay exactly as they are.
- **H9** The `<see cref="..."/>`-only lines of base `MauiHostFixture.cs` 134 and `MauiHostFixtureTests.cs` 66 join the sentence around them (R6); the `<list>`, `<item>` and `<description>` tag lines of `MauiHostFixture.cs` keep their three- and four-tab bytes while the text lines inside them take two tabs.

## 9. Schedule facts

- **Build concurrency: no.** The tasks share one worktree, and all 28 files belong to one project, src/DungeonMaster.App.Tests, so any build of their work writes the same `src/DungeonMaster.App.Tests/obj` and `bin` and those of the five projects it compiles against (`src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj` references `..\DungeonMaster.App\DungeonMaster.App.csproj`, which references Application, App.Core and Infrastructure, `src/DungeonMaster.App/DungeonMaster.App.csproj` lines 135-137). Resolution: T1, T2 and T3 have no build criterion and run in parallel (`dependsOn: []`); every build and suite is T4's, and T4 `dependsOn` T1, T2 and T3, so no build runs beside an editing task. T4 runs its builds serially in this order: the `tasklist` app-lock precheck (`.sir/lessons.md` line 29), the solution build with `--no-incremental` as its first build (line 74), `dotnet test --no-build` with its full log saved first (line 38), the App.Tests documentation build with `--no-incremental`, then the control build in its own scratch copy, then the censuses.
- **Injected defects: none in the shared tree.** Every control of section 6 is a byte copy in the caller's scratch directory (rows c1-c8 of T1, T2 and T3), and T4's documentation-build control (section 10, injections d1-d3) builds a copy in T4's scratch directory, with its own `obj` and `bin` (`Directory.Build.props` sets no output path; the architect's control builds left their `obj` and `bin` under the copies). No task owns a file it breaks. Nothing to order beyond T4's `dependsOn`.

## 10. Who verifies what at the tip

**T4** (owns no file, `dependsOn` T1, T2 and T3, runs no git and no injection in the worktree; 12 criteria in `manifest.json`). The solution build, suite and App.Tests documentation-build figures are the orchestrator's probe in this worktree at `6a63533` (session `state.json` `verification`: build `0 Warning(s) 0 Error(s)`; tests App.UnitTests 238, DungeonMaster.Tests 1065, App.Tests 152; documentation build exit 0, `65 Warning(s) 0 Error(s)`, doc_diag `CS1591 DungeonMaster.App.csproj obj 56`, `CS1591 DungeonMaster.Domain.csproj src 74`, `TOTAL LINES=130 NON1591=0 APPSRC1591=0 APPCS1570=0`; git status clean after each). They hold at base as well, since no task changes a code line; the architect's build of the predicted tip copy's App.Tests documentation build printed the same `65 Warning(s)`, `0 Error(s)` and doc_diag lines.

- the app-lock precheck, `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe"`: `INFO: No tasks are running which match the specified criteria.` (the architect's run at `6a63533` printed it)
- the fresh solution build: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`, `EXIT=0`
- `dotnet test --no-build`, its full log saved first: `EXIT=0`, three `Passed!` lines, with DungeonMaster.Tests 1065, App.UnitTests 238 and App.Tests 152
- the App.Tests documentation build, `dotnet build <AT>/DungeonMaster.App.Tests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`, with doc_diag.py `CS1591 DungeonMaster.App.csproj obj 56`, `CS1591 DungeonMaster.Domain.csproj src 74` and last line `TOTAL LINES=130 NON1591=0 APPSRC1591=0 APPCS1570=0`
- the documentation-build must-fire control, injected into src/DungeonMaster.App.Tests itself (`.sir/lessons.md` line 84): `python -I <C>/docctl_tests.py <WT> <T4 scratch>/dc` copies the six root files and src/DungeonMaster.App.Tests, App, App.Core, Application, Domain and Infrastructure (no bin, obj or TestResults) into T4's scratch directory and makes three byte replacements there, one in a file of each editing task:
  - d1, `src/DungeonMaster.App.Tests/Graphics/FakeAssetSource.cs` (T1): `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tThe catalogue is process-wide` becomes `///\t\t<para>\r\n///\t\tThe catalogue is process-wide` (CS1570)
  - d2, `src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs` (T2): `<see cref="MauiProgram.DatabasePathOverride"/> at a fresh` becomes `<see cref="MauiProgram.NoSuchMember"/> at a fresh` (CS1574)
  - d3, `src/DungeonMaster.App.Tests/Views/FloorReorderDropRoundTripTests.cs` (T3): `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tA host is required` becomes `///\t\t<para>\r\n///\t\tA host is required` (CS1570)

  Building the copy's App.Tests project (`dotnet build <T4 scratch>/dc/src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`; App.Tests has the one TFM `net10.0-windows10.0.19041.0`, so no `-f` is given) exits 0 with `70 Warning(s)` and `0 Error(s)`, and doc_diag.py prints `CS1570 DungeonMaster.App.Tests.csproj src 8`, `CS1574 DungeonMaster.App.Tests.csproj src 2`, `CS1591 DungeonMaster.App.csproj obj 56`, `CS1591 DungeonMaster.Domain.csproj src 74`, three `FILES CS157x` lines ending in the three injected files (`FILES CS1570 ...\src\DungeonMaster.App.Tests\Graphics\FakeAssetSource.cs`, `FILES CS1570 ...\src\DungeonMaster.App.Tests\Views\FloorReorderDropRoundTripTests.cs`, `FILES CS1574 ...\src\DungeonMaster.App.Tests\Hosting\MauiHostFixture.cs`), and last line `TOTAL LINES=140 NON1591=10 APPSRC1591=0 APPCS1570=0`. Measured by the architect on a copy of the worktree at `6a63533` and on a copy of the predicted tip: identical. The same build of the predicted tip copy without injections printed `65 Warning(s)`, `0 Error(s)` and `TOTAL LINES=130 NON1591=0 APPSRC1591=0 APPCS1570=0`, so the ten non-CS1591 lines are the injections'. APPCS1570 stays 0 by doc_diag's definition (section 7); the per-project lines and NON1591 are the counters. The copy builds the App project for its Windows TFM, so the WinUI XAML compiler runs under the scratch path: the architect's copy root was 126 characters long and the longest path under it after its build was 286 characters, and the build succeeded; a path-length failure in T4's copy is reported, never worked around by building the copy outside T4's scratch. The old strings are a tag line pair with the first words of the line after it, and a cref with its next words, none of which a task splits, so they hold the same bytes at `6a63533` and at the tip.
- `desc_shape.py census <AT>` equals `<C>/desc-census-apptests-expected.txt` (`TOTAL FILES=37 ONESPACE=0 I1=0 DESC=179 DTAB=0 DEND=8 DMID=0 FILESOUT=3`; control diff 58 lines), and its per-file lines with DEND or DMID above 0 are exactly K5-K12's three files (`grep -E 'DEND=[1-9]|DMID=[1-9]'` prints 4 lines with the TOTAL line; 30 at base).
- `desc_shape.py census <WT>/src` equals `<C>/desc-census-expected-src.txt` (control diff 58 lines).
- `summary_shape.py census <WT>/src` equals `<C>/census-expected-src.txt` (TOTAL unchanged; 28 per-file lines differ from base; control diff 56 lines).

The three census criteria are the only T4 criteria that fail at `6a63533`.

**Orchestrator** (git evidence only, after T4 and before its review, handed to T4's reviewer and recorded in `reviews/T4.md`; then Gate 3):

- `git diff --minimal --numstat 6a63533 HEAD -- src` in the worktree, saved, then `diff --strip-trailing-cr <saved> <C>/numstat-expected.txt` prints nothing (28 lines, 123 added, 251 deleted).
- `git diff --minimal -U0 6a63533 HEAD -- src` in the worktree, saved, then `python -I <C>/doc_only.py check <saved>` prints exactly one line, `FILES=28 ADDED=123 DELETED=251 DOC=374 NONDOC=0`.
- A byte comparison against a committed copy uses `git cat-file --filters <ref>:<path>`, never `git show` (`.sir/lessons.md` line 73).
- Gate 3 trims backlog row 41 (discussion D9), restating it from T4's tip `src` census summed by first path segment (DESC/DMID/DTAB/DEND/files out, measured on `<C>/desc-census-expected-src.txt`): src/DungeonMaster.App.Tests 179/0/0/8/3 done (kept exceptions K5-K12), src/DungeonMaster.App 529/1/0/3/4 done (K1-K4), App.Core 280/0/0/1/1 (E1) and App.UiTests 149/0/0/1/1 (E2), and still open src/DungeonMaster.App.UnitTests 251/57/0/159/12 and src/DungeonMaster.Tests 1076/139/102/372/29; the tip `src` TOTAL is `DESC=2879 DTAB=102 DEND=544 DMID=197 FILESOUT=50`.

## 11. The Gate 2 option declined for K7-K12

Gate 2 D2 declined this option and kept K7-K12 as recorded exceptions; the measurement is kept as the record of what it would have cost. Measured on a scratch copy of the predicted `FloorMapDrawableNonFiniteTests.cs` with each `///<TAB><TAB><item>X</item>` line written as the three lines `///<TAB><TAB><item>`, `///<TAB><TAB>X` and `///<TAB><TAB></item>`: desc_shape.py `DESC=33 DTAB=0 DEND=0 DMID=0`, summary_shape.py `LF=182 XMLBAD=0` with DOCW unchanged (`1ac24b3641b62dcf`), and doc_tokens.py `DOCN=1057` against the tip's 1045 with DOCT changed (each `<item>` and `</item>` stops touching its text, 12 more tokens). Choosing it changes T1's NonFinite figures, rule R6, and that file's DOCT criterion, and the architect re-freezes the affected files before the freeze.
