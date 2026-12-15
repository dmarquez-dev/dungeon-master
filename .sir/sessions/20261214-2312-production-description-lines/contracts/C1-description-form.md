# C1: section 9 form for the description lines outside `<summary>` in four projects

Session 20261214-2312-production-description-lines. Frozen at Gate 2. Base `main` at `422d022` (`422d02203c3830476c2b9ddceeca36f610f10726`). Every figure below was measured by the architect in the worktree `C:/dm-wt/20261214-2312-production-description-lines` at that commit, or on a byte copy of it, with the command named beside it. `<C>` abbreviates this directory, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts`; `<WT>` abbreviates the worktree. A criterion always spells both out in full.

## 1. Scope: tasks and files

| Task | Project root | Files (relative to the root) |
|---|---|---|
| T1 | `<WT>/src/DungeonMaster.App.Core` | `Editor/FloorDropIndicator.cs` `Editor/FloorReorderDrop.cs` `Editor/FloorReorderKeys.cs` `Editor/FloorReorderNearest.cs` `Editor/MapEditorState.cs` `Editor/ToolChange.cs` `Interop/CapturedSubscription.cs` `Map/AreaOutlineGeometry.cs` `Map/MapDrawingSession.cs` `Map/MapHitTester.cs` `Map/TileDistance.cs` `Timing/ILongPressTimer.cs` `Timing/OptimisticGhostSequence.cs` (13) |
| T2 | `<WT>/src/DungeonMaster.Application` | `Common/Handlers/MutationOutcomeExtensions.cs` `Common/Interfaces/IDungeonReadRepository.cs` `Common/Results/ResultOfT.cs` `Common/Results/ValidationError.cs` `DependencyInjection.cs` (5) |
| T2 | `<WT>/src/DungeonMaster.Domain` | `Entities/Areas/Area.cs` `Entities/Areas/AreaMethods.cs` `Entities/Dungeons/Dungeon.cs` `Entities/Dungeons/DungeonMethods.cs` `ValueObjects/CanvasPoint.cs` `ValueObjects/PathSegment.cs` (6) |
| none | `<WT>/src/DungeonMaster.App.UiTests` | no file changes: its one out-of-form line is kept exception E2 (section 5) |

These are the 25 files of discussion.md's Context list: 24 change and `FloorSidebarAutomationTests.cs` does not. The list was re-measured: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py census <WT>/src`, filtered to the four projects' per-file lines with DTAB + DEND + DMID above 0, printed exactly these 25 paths with the discussion's per-file figures.

No other file of the four projects changes. The predictor of section 3 was run over all 129 `.cs` files of the four projects (the census's `FILES=23`, `76`, `21` and `9`) and changed exactly the 24 files above.

## 2. Rules

- **R1 form** (dotnet-format section 9: `disciplines/backend.md` heading at line 412, rules at lines 417, 418 and 420; the same rules in `disciplines/test.md` at lines 407, 412, 413 and 415): every description line outside `<summary>` is `///` followed by exactly two tabs and one complete sentence; no sentence runs across two `///` lines and no line holds two sentences. desc_shape.py measures it: DTAB 0, DMID 0, and DEND 0 except the kept exceptions of section 5.
- **R2 targets**: every rewritten line reads exactly its `+` line in `<C>/C1-targets.md`; summary_shape.py's DOCX (the fingerprint of every `///` line's exact bytes) equals the value in `<C>/shape-<group>-expected.txt`.
- **R3 words** (discussion D3): only line breaks and indentation move. Per file, summary_shape.py's DOCW and doc_tokens.py's DOCN and DOCT equal their base values. DOCW alone cannot see two words joined into one; DOCT can (selftest, and control c4 of section 6).
- **R4 code**: every non-`///` line stays byte-identical: per file CODE and CODEX equal their base values.
- **R5 bytes**: CRLF terminators kept (CR equal to LF), LONECR 0, BOM unchanged (0 in all 24 files at base), XMLBAD 0.
- **R6 tags**: no tag line moves, is added or is removed. The `<para>` lines of `CanvasPoint.cs` stay at `///` plus two tabs; only its 13 three-tab text lines lose one tab.

## 3. Targets

`<C>/C1-targets.md` lists every hunk: T1 64 hunks, 180 base lines to 129; T2 23 hunks, 45 base lines to 49; 87 hunks, 225 to 178 in all. Each target was produced by the architect's predictor, which joins the description lines of one text block (consecutive description lines outside `<summary>` at one indent) with one space and splits them again after every `.` that the DMID regex `\.\s+[A-Z0-9<("]` matches, writing each sentence as indent, `///`, two tabs. The architect read every split in the listing; each is a real sentence boundary, including the heading-style fragments that the base already wrote as sentences (`THE ONE-OWNER RULE.`, `WHY THIS EXISTS.`, `MASTER-166.`, `Escalation E6.`, `Single-threaded by design.`), which become lines of their own exactly as `FloorSidebarAutomationTests.cs` lines 20 and 45 already do (`WHAT IS DELIBERATELY NOT HERE, and it is the point of the class.`, `UNITS.`).

The predicted tip copies yield these frozen outputs (the base outputs are frozen beside them, measured on the worktree at `422d022`):

| Command (run in the worktree) | Expected output | Base output |
|---|---|---|
| T1 description: `python -I .../desc_shape.py shape <WT>/src/DungeonMaster.App.Core <13 T1 files>` | `<C>/desc-T1-expected.txt` (`TOTAL FILES=13 ONESPACE=0 I1=0 DESC=224 DTAB=0 DEND=1 DMID=0 FILESOUT=1`) | `<C>/desc-T1-base-422d022.txt` (`... DESC=275 DTAB=0 DEND=114 DMID=61 FILESOUT=13`) |
| T1 summary: `python -I .../summary_shape.py shape <WT>/src/DungeonMaster.App.Core <13 T1 files>` | `<C>/shape-T1-expected.txt` | `<C>/shape-T1-base-422d022.txt` |
| T1 tokens: `python -I <C>/doc_tokens.py shape <WT>/src/DungeonMaster.App.Core <13 T1 files>` | `<C>/tokens-T1-base-422d022.txt` (unchanged: `TOTAL FILES=13 DOCN=4963`) | the same file |
| T2 Application description / summary / tokens, root `<WT>/src/DungeonMaster.Application`, its 5 files | `<C>/desc-T2app-expected.txt` (`TOTAL FILES=5 ONESPACE=0 I1=0 DESC=46 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T2app-expected.txt`, `<C>/tokens-T2app-base-422d022.txt` (`TOTAL FILES=5 DOCN=1075`) | `<C>/desc-T2app-base-422d022.txt` (`... DESC=47 DTAB=0 DEND=6 DMID=5 FILESOUT=5`), `<C>/shape-T2app-base-422d022.txt` |
| T2 Domain description / summary / tokens, root `<WT>/src/DungeonMaster.Domain`, its 6 files | `<C>/desc-T2dom-expected.txt` (`TOTAL FILES=6 ONESPACE=0 I1=0 DESC=105 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T2dom-expected.txt`, `<C>/tokens-T2dom-base-422d022.txt` (`TOTAL FILES=6 DOCN=1898`) | `<C>/desc-T2dom-base-422d022.txt` (`... DESC=100 DTAB=13 DEND=6 DMID=11 FILESOUT=6`), `<C>/shape-T2dom-base-422d022.txt` |
| Project censuses: `python -I .../desc_shape.py census <WT>/src/<project>` | `<C>/desc-census-{appcore,application,domain,uitests}-expected.txt` | `<C>/desc-census-{appcore,application,domain,uitests}-base-422d022.txt` |
| `src` censuses (T3): `desc_shape.py census <WT>/src`, `summary_shape.py census <WT>/src` | `<C>/desc-census-expected-src.txt`, `<C>/census-expected-src.txt` | `<C>/desc-census-base-422d022-src.txt`, `<C>/census-base-422d022-src.txt` |
| Line changes (orchestrator): `git diff --minimal --numstat 422d022 HEAD -- src` in the worktree | `<C>/numstat-expected.txt` (24 lines, 178 added, 225 deleted; predicted with difflib, and the orchestrator's Gate 2 check matched it with `git diff --no-index --minimal --numstat` per file, worktree against the predicted tip; the git run after T3 confirms it at the committed tip) | none |

`...` stands for `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py` and `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py` respectively. Each `shape` command prints one line per file, in the order the files are named, then a `TOTAL` line; each `census` prints one line per file of the root in sorted order, then a `TOTAL` line. A criterion quoting either names the lines it means. File order in every command is the order of section 1.

The two base output files were checked against the worktree: `diff` between the worktree's own `desc_shape.py census <WT>/src` and `summary_shape.py census <WT>/src` outputs and `<C>/desc-census-base-422d022-src.txt` and `<C>/census-base-422d022-src.txt` printed nothing.

Must-fire control for each comparison: `diff --strip-trailing-cr <base file> <expected file> | grep -c '^[<>]'` prints desc-T1 28, desc-T2app 12, desc-T2dom 14, shape-T1 26, shape-T2app 10, shape-T2dom 12, census appcore 28, application 12, domain 14, uitests 0 (no change, by design), src desc 50, src summary 48.

## 4. Per-file figures

DESC / DTAB / DEND / DMID at base, then at the target, from the frozen desc files; LF from the frozen shape files. CR equals LF, LONECR 0 and BOM 0 in every row at both ends.

| File (under `src`) | Base | Target | LF base -> target |
|---|---|---|---|
| DungeonMaster.App.Core/Editor/FloorDropIndicator.cs | 10/0/0/2 | 12/0/0/0 | 102 -> 104 |
| DungeonMaster.App.Core/Editor/FloorReorderDrop.cs | 34/0/21/6 | 19/0/0/0 | 142 -> 127 |
| DungeonMaster.App.Core/Editor/FloorReorderKeys.cs | 22/0/14/7 | 15/0/0/0 | 91 -> 84 |
| DungeonMaster.App.Core/Editor/FloorReorderNearest.cs | 36/0/22/12 | 26/0/0/0 | 199 -> 189 |
| DungeonMaster.App.Core/Editor/MapEditorState.cs | 51/0/12/5 | 44/0/0/0 | 404 -> 397 |
| DungeonMaster.App.Core/Editor/ToolChange.cs | 5/0/2/2 | 5/0/0/0 | 21 -> 21 |
| DungeonMaster.App.Core/Interop/CapturedSubscription.cs | 24/0/15/5 | 15/0/1/0 | 114 -> 105 |
| DungeonMaster.App.Core/Map/AreaOutlineGeometry.cs | 21/0/0/7 | 29/0/0/0 | 200 -> 208 |
| DungeonMaster.App.Core/Map/MapDrawingSession.cs | 9/0/2/0 | 7/0/0/0 | 147 -> 145 |
| DungeonMaster.App.Core/Map/MapHitTester.cs | 30/0/9/7 | 28/0/0/0 | 177 -> 175 |
| DungeonMaster.App.Core/Map/TileDistance.cs | 7/0/2/1 | 6/0/0/0 | 42 -> 41 |
| DungeonMaster.App.Core/Timing/ILongPressTimer.cs | 9/0/4/2 | 7/0/0/0 | 47 -> 45 |
| DungeonMaster.App.Core/Timing/OptimisticGhostSequence.cs | 17/0/11/5 | 11/0/0/0 | 53 -> 47 |
| DungeonMaster.Application/Common/Handlers/MutationOutcomeExtensions.cs | 13/0/4/0 | 9/0/0/0 | 88 -> 84 |
| DungeonMaster.Application/Common/Interfaces/IDungeonReadRepository.cs | 11/0/2/1 | 10/0/0/0 | 59 -> 58 |
| DungeonMaster.Application/Common/Results/ResultOfT.cs | 14/0/0/1 | 15/0/0/0 | 144 -> 145 |
| DungeonMaster.Application/Common/Results/ValidationError.cs | 2/0/0/1 | 3/0/0/0 | 14 -> 15 |
| DungeonMaster.Application/DependencyInjection.cs | 7/0/0/2 | 9/0/0/0 | 220 -> 222 |
| DungeonMaster.Domain/Entities/Areas/Area.cs | 3/0/0/1 | 4/0/0/0 | 121 -> 122 |
| DungeonMaster.Domain/Entities/Areas/AreaMethods.cs | 7/0/1/2 | 8/0/0/0 | 60 -> 61 |
| DungeonMaster.Domain/Entities/Dungeons/Dungeon.cs | 2/0/0/1 | 3/0/0/0 | 58 -> 59 |
| DungeonMaster.Domain/Entities/Dungeons/DungeonMethods.cs | 53/0/1/3 | 55/0/0/0 | 471 -> 473 |
| DungeonMaster.Domain/ValueObjects/CanvasPoint.cs | 25/13/0/2 | 27/0/0/0 | 104 -> 106 |
| DungeonMaster.Domain/ValueObjects/PathSegment.cs | 10/0/4/2 | 8/0/0/0 | 90 -> 88 |
| DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs | 55/0/1/0 | 55/0/1/0 (unchanged) | 580 -> 580 |

Project totals, base -> target (DESC/DMID/DTAB/DEND/files out): App.Core 331/61/0/114/13 -> 280/0/0/1/1; Application 214/5/0/6/5 -> 213/0/0/0/0; Domain 156/11/13/6/6 -> 161/0/0/0/0; App.UiTests 149/0/0/1/1 -> 149/0/0/1/1. Each base figure equals discussion.md's.

## 5. DEND: every line read, and the kept exceptions

The base holds 127 DEND lines in scope (App.Core 114, Application 6, Domain 6, App.UiTests 1; the four project censuses). The architect read every one (scratch `dump.py`, listing each flagged line in its `///` run). 125 break a sentence in its middle (their last characters: letters, digits, `,`, `>`, an em dash, and one mid-sentence `:` at base `FloorReorderDrop.cs` line 49) and are joined by section 3's targets. The other two end a sentence without a `.`: base `CapturedSubscription.cs` line 19 (`resolvable."`, the last line of E1's sentence) and E2. After the joins exactly two DEND lines remain, E1 and E2, both kept (a scan of every description line's last character over the four projects: 127 DEND lines at base, last characters `"` 1, `:` 2, other 124; 2 at the predicted tip, `"` 1 and `:` 1). No line in scope needs rebuilding instead; no line in scope is a single-line element (DTAB is 0 in all four projects except `CanvasPoint.cs`'s 13 three-tab lines, none of which is a single-line element), a `<code>` body or a `<list>` body.

| Id | File | Line content (bytes after the indent; `<TAB>` is 0x09) | Line at base / target | Reason kept |
|---|---|---|---|---|
| E1 | `src/DungeonMaster.App.Core/Interop/CapturedSubscription.cs` | `///<TAB><TAB>That record's suggested direction is this type: "Capture the FrameworkElement in a field when subscribing and unsubscribe from the captured reference, clearing the field afterwards, so detach cannot depend on the handler still being resolvable."` | base lines 16-19 (a sentence across four lines) / target line 13 | The sentence ends with a period inside the closing quotation mark of a quoted record, so the line's last byte is `"`. Moving the period outside the quote changes punctuation, which D3 forbids. |
| E2 | `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` | `///<TAB><TAB>Contract C2 section 3 freezes this harness's scope, and two things sit outside it:` | line 21, unchanged | A list lead-in: the colon introduces the `<list type="bullet">` that follows its `</para>`. Ending it with `.` changes punctuation, which D3 forbids. The file does not change. |

Target DEND per file is therefore 0 everywhere except 1 in each of the two files above (section 4).

**Inverse hole.** A sentence split after an abbreviation (`e.g.`, `i.e.`, `etc.`) ends its first line in `.`, so neither DEND nor DMID sees it. `python -I <C>/abbrev_scan.py scan <WT>/src <the 129 files>` (selftest `SELFTEST PASS=4 FAIL=0`) lists every DESC line whose last `.` or any interior `.`+whitespace follows a listed abbreviation, a token holding an interior `.`, a one- or two-letter word, or `...`: `TOTAL DESCLINES=850 SUSPECTS=44` (frozen as `<C>/abbrev-base-422d022.txt`; 850 equals the four censuses' DESC 331 + 214 + 156 + 149). The architect read all 44: each is a real sentence end (`it.`, `to.`, `in.`, `is.`, `up.`, `by.`, `IN.`, `UI.`, `EF.`, `4.1.`, a file name such as `DungeonListPage.xaml.cs.`) except `CanvasPoint.cs` line 11's `...`, which sits inside a quotation and is followed by a lower-case word, so no split falls there. No abbreviation split exists in the four projects. The same scan over the predicted tip prints `TOTAL DESCLINES=803 SUSPECTS=44`. A further scan of every `///` line of the four projects at the predicted tip for `[?!]`, or `.` followed by a closing quote or bracket, then whitespace and a capital or `<`, found 0 lines, so no second sentence hides behind punctuation DMID does not read.

## 6. Must-fire controls

`<C>/ctl_run.py` is the operative definition: `python -I <C>/ctl_run.py <task> <finished file> <scratch dir>` copies the finished file into `<scratch dir>/tip/<rel>`, checks the three `shape` outputs against `<C>/ctl-<task>-tip-expected.txt`, then for each row writes `<scratch dir>/<cN>/<rel>` with the row's one replacement and checks the three outputs against `<C>/ctl-<task>-<cN>-expected.txt`. It never writes the worktree. Its last line on the predicted tips is `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1 and for T2; on the unchanged worktree files at `422d022` it is `CONTROLS TIP=DIFFER MATCH=0 DIFFER=3 NOTFOUND=5` (T1) and `CONTROLS TIP=DIFFER MATCH=0 DIFFER=4 NOTFOUND=4` (T2).

The bytes, as in `ctl_run.py` (`\r` 0x0D, `\n` 0x0A, `\t` 0x09; each old string occurs exactly once in the target file):

T1, `Editor/FloorReorderNearest.cs` under `src/DungeonMaster.App.Core`:

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `such a band is ignored entirely` | `such a band is ignored\r\n///\t\tentirely` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (and TOTAL FILESOUT). DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tThe drop target's height.\r\n///\t\tZero` | `///\t\tThe drop target's height. Zero` | two sentences on one line | LF, CR, DOCX; DESC, DMID (FILESOUT). DOCW, DOCT unchanged |
| c3 | `///\t\tWho acts on this drop.\r\n` | `///\t\t\tWho acts on this drop.\r\n` | three tabs instead of two | DOCX; DTAB (FILESOUT). DOCW, DOCT unchanged |
| c4 | `such a band is ignored entirely` | `such a band is ignoredentirely` | two words joined | DOCX; DOCN, DOCT. **DOCW unchanged** (the hole doc_tokens.py closes) |
| c5 | `Who acts on this drop.` | `Who acts on that drop.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public enum FloorListBandKind\r\n` | `public enum FloorListBandKind \r\n` | a code line's bytes changed | CODEX only (CODE unchanged: whitespace) |
| c7 | `///\t\tWho acts on this drop.\r\n` | `///\t\tWho acts on this drop.\n` | an LF terminator | CR (CR = LF - 1) |
| c8 | `/// </param>\r\n/// <param name="BandIndex">` | `/// <param name="BandIndex">` | a closing tag lost | LF, CR, XMLBAD (1), DOCW, DOCX; DOCN, DOCT |

T2, `ValueObjects/PathSegment.cs` under `src/DungeonMaster.Domain`:

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `and either control point is <see langword="null"/>, or` | `and either control point is\r\n///\t\t<see langword="null"/>, or` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (FILESOUT). DOCW, DOCT unchanged |
| c2 | `///\t\tThe first control point.\r\n///\t\tRequired` | `///\t\tThe first control point. Required` | two sentences on one line | LF, CR, DOCX; DESC, DMID (FILESOUT) |
| c3 | `///\t\tThe first control point.\r\n` | `///\t\t\tThe first control point.\r\n` | three tabs instead of two | DOCX; DTAB (FILESOUT) |
| c4 | `The first control point.` | `The firstcontrol point.` | two words joined | DOCX; DOCN, DOCT. **DOCW unchanged** |
| c5 | `The first control point.` | `The initial control point.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public record PathSegment(\r\n` | `public record PathSegment( \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tThe first control point.\r\n` | `///\t\tThe first control point.\n` | an LF terminator | CR |
| c8 | `/// </param>\r\n/// <param name="Ctrl2">` | `/// <param name="Ctrl2">` | a closing tag lost | LF, CR, XMLBAD (1), DOCW, DOCX; DOCN, DOCT |

The "fields that change" column was produced by the architect's scratch `controls.py`, comparing each control's three outputs field by field with the tip's. Every control runs on a byte copy in the caller's own scratch directory; **no control, and no injection of any kind, is made in the worktree.**

## 7. Instruments

- `desc_shape.py` (20261210-2300-app-tests-summary-shape, unchanged): `SELFTEST PASS=30 FAIL=0`.
- `summary_shape.py` (20261209-1756-app-summary-docs, unchanged): `SELFTEST PASS=29 FAIL=0`. Its DOCW is computed over the text after `///` on every `///` line (lines 39-43 of its docstring, lines 83-90 of its code), so it covers words outside `<summary>`; it removes all whitespace, so it cannot see two words joined or one word split.
- `<C>/doc_tokens.py` (new, this session): DOCN and DOCT, the whitespace-split token sequence of every `///` body with the six structural tags replaced by one space; `SELFTEST PASS=17 FAIL=0`, including a pair where summary_shape.py's DOCW is equal and DOCT differs on two joined words. Over all 129 files of the four projects, its output on the predicted tip equals its output at base (`TOTAL FILES=129 DOCN=19545`).
- `<C>/ctl_run.py` (new): section 6.
- `<C>/abbrev_scan.py` (new, an authoring measurement; no criterion runs it): section 5, `SELFTEST PASS=4 FAIL=0`.
- `doc_diag.py` (20261209-1756-app-summary-docs, unchanged): T3's documentation builds.
- `<C>/docctl.py` (new): T3's must-fire control for the documentation builds (section 10).

## 8. Hazards (every implementer and reviewer)

- **H1** `Edit` strips trailing whitespace (tabs and spaces) from `new_string` while reporting success; key each edit on whole lines and never end `new_string` on whitespace. Every target line ends in a visible character (`.`, `>`, `"` or `:`).
- **H2** `Edit` has been measured normalising every lone CR in the file it writes. Every file in scope has LONECR 0 at base (the shape base files), so there is nothing to lose; LONECR stays 0.
- **H3** `Write` emits LF: never use it on an existing file. `sed -i` rewrites CRLF to LF: never use it. A Python script that edits bytes is allowed if it writes the file's bytes back exactly, CRLF included.
- **H4** The Write and Edit tools turn a six-character backslash-u escape into the character it names. No target line contains a backslash (0 over every `///` line of the 24 target files, architect scan); the only non-ASCII character in them is the em dash U+2014 (23 occurrences, bytes E2 80 94), written as the character itself.
- **H5** Implementers and reviewers run no git command, not even a read. Every git measurement (numstat, `git cat-file --filters`) is the orchestrator's.
- **H6** T1 and T2 never build: see section 9. Their evidence is the instruments above, which read files and never build. Only T3 builds, after both have landed.
- **H7** A copy of a file for a control or a comparison goes in the caller's own scratch directory, never the worktree and never the shared scratch root.

## 9. Schedule facts

- **Build concurrency: no.** The tasks share one worktree. `src/DungeonMaster.App.Core/DungeonMaster.App.Core.csproj` lines 8-9 reference DungeonMaster.Domain and DungeonMaster.Application, and `src/DungeonMaster.Application/DungeonMaster.Application.csproj` line 4 references DungeonMaster.Domain, so two concurrent `dotnet build`s of T1's and T2's projects would write the same `src/DungeonMaster.Domain/obj` and `bin` (and Application's). `src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj` holds no ProjectReference (Grep over `src/**/*.csproj` for `ProjectReference`), so it shares no output with them. Resolution: T1 and T2 have no build criterion and run in parallel (`dependsOn: []`); every build and suite is T3's, and T3 `dependsOn` T1 and T2, so no build runs beside an editing task, and T3 runs its builds serially in this order: the `tasklist` app-lock precheck (`.sir/lessons.md` line 29), the fresh solution build with `--no-incremental` as its first build (line 74), `dotnet test --no-build`, the App.UiTests build with `--no-incremental`, the four documentation builds with `--no-incremental` (Domain, Application, App.Core, App.UiTests), then the control build in its own scratch copy.
- **Injected defects: none in the shared tree.** Every control of section 6 is a byte copy in the caller's scratch directory, and T3's documentation-build control (section 10) builds a copy in T3's scratch directory, with its own `obj` and `bin` (`Directory.Build.props` sets no output path; the architect's control build left its `obj` under the copy). No task owns a file it breaks. Nothing to order beyond T3's `dependsOn`.

## 10. Who verifies what at the tip

**T3** (owns no file, `dependsOn` T1 and T2, runs no git and no injection in the worktree; 15 criteria in `manifest.json`):

- the app-lock precheck, `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe"`: `INFO: No tasks are running which match the specified criteria.`
- the fresh solution build: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`, `EXIT=0`
- `dotnet test --no-build`, its full log saved first: `EXIT=0`, three `Passed!` lines, with DungeonMaster.Tests 1065, App.UnitTests 238 and App.Tests 152
- the App.UiTests build with `--no-incremental`: 0/0, `EXIT=0`
- the four documentation builds `--no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`, with doc_diag.py `TOTAL LINES=74 NON1591=0 APPSRC1591=0 APPCS1570=0` (Domain, Application, App.Core; all 74 lines are CS1591 in DungeonMaster.Domain.csproj) and `TOTAL LINES=48 NON1591=0 APPSRC1591=0 APPCS1570=0` (App.UiTests)
- the documentation-build must-fire control: `python -I <C>/docctl.py <WT> <T3 scratch>/docctl` copies the six root files and src/DungeonMaster.Domain, Application and App.Core (no bin, obj or TestResults) into T3's scratch directory and makes three byte replacements there:
  - d1, `src/DungeonMaster.App.Core/Editor/FloorReorderNearest.cs`: `/// </param>\r\n/// <param name="BandIndex">` becomes `/// <param name="BandIndex">`
  - d2, `src/DungeonMaster.Domain/ValueObjects/PathSegment.cs`: `/// </param>\r\n/// <param name="Ctrl2">` becomes `/// <param name="Ctrl2">`
  - d3, `src/DungeonMaster.Application/Common/Interfaces/IDungeonReadRepository.cs`: `<see cref="FloorDto"/>` becomes `<see cref="FloorDtoMissing"/>`

  Building the copy's App.Core project (it holds no XAML, so the long scratch path is harmless; App.Tests cannot build from a scratch copy, the MAX_PATH trap) gives doc_diag.py `CS1570 DungeonMaster.App.Core.csproj src 2`, `CS1570 DungeonMaster.Domain.csproj src 2`, `CS1574 DungeonMaster.Application.csproj src 2`, `CS1591 DungeonMaster.Domain.csproj src 74` and `TOTAL LINES=80 NON1591=6 APPSRC1591=0 APPCS1570=2`. The old strings are tag lines and one cref that no task rewrites, so they hold the same bytes at 422d022 and at the tip; the architect measured these exact lines on a copy of the worktree at 422d022 and on a copy of the predicted tip.
- `desc_shape.py census <WT>/src` equals `<C>/desc-census-expected-src.txt` (`TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3254 DTAB=171 DEND=1101 DMID=375 FILESOUT=110`; base `DESC=3301 DTAB=184 DEND=1226 DMID=452 FILESOUT=133`; control diff 50 lines).
- `summary_shape.py census <WT>/src` equals `<C>/census-expected-src.txt` (TOTAL unchanged `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2154 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; 24 per-file lines differ from base; control diff 48 lines).
- `desc_shape.py census <WT>/src/DungeonMaster.App.UiTests` equals `<C>/desc-census-uitests-expected.txt`, which is byte-identical to the base file, and E2 is its only DEND line.

Every T3 build, suite and documentation-build figure above was measured by the architect in the worktree at 422d022 and holds there as well: these are preserved standard gates, since no task changes a code line. The two `src` census criteria are the only T3 criteria that fail at 422d022 (50 and 48 differing lines).

**Orchestrator** (git evidence only, after T3 and before its review, handed to T3's reviewer; then Gate 3):

- `git diff --minimal --numstat 422d022 HEAD -- src` in the worktree prints the 24 lines of `<C>/numstat-expected.txt`, and every `+` or `-` line of `git diff --minimal -U0 422d022 HEAD -- src` is a `///` line.
- A byte comparison against a committed copy uses `git cat-file --filters <ref>:<path>`, never `git show` (lesson at `.sir/lessons.md` line 73).
- Gate 3 restates backlog row 41 for the projects left, from T3's tip `src` census summed by first path segment (DESC/DMID/DTAB/DEND/files out, all unchanged from base): App 778/123/9/377/38; App.Tests 305/56/60/191/29; App.UnitTests 251/57/0/159/12; DungeonMaster.Tests 1076/139/102/372/29 (sum 2410/375/171/1099/108); plus the two kept exceptions E1 and E2 (DEND 1 each), which make the `src` TOTAL's DEND 1101 and FILESOUT 110.
