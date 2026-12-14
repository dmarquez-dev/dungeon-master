# C1: Section 9 form for the DungeonMaster.Tests summaries and the eight I1 description lines, and the instruments

Session 20261214-1743-dungeonmaster-tests-summary-shape. Drafted for Gate 2. Every figure below was measured by the architect against a byte copy of the worktree `C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape` at `52af12f` (named "base"), or on the architect's scratch copy of that tree with section 3's targets applied (named "predicted"), with the command beside it. The architect ran no git: the base copy is a Python `shutil.copytree` of the worktree's `src` and `docs` (directories named `bin`, `obj` and `TestResults` skipped; 517 files under `src` by `find <copy>/src -type f | wc -l`) and six root files (`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig`, `.gitattributes`); `summary_shape.py census` over the worktree's `src` equals the same command over the base copy's (`diff` exit 0). The predicted copy differs from the base copy in exactly the 64 files that tasks T1-T6 own (the DOCX control of section 6 prints 128, two lines per file, and the path, LONECR, BOM, CODE, CODEX and DOCW columns of all 418 `.cs` files are identical). Session-relative name: `C1` is this file, in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-1743-dungeonmaster-tests-summary-shape/contracts/`, beside `C1-targets.md` (section 3), `i1.awk` (section 2.5) and the LF figure files named in sections 4, 6 and 8. Every rule and instrument here is a rule whose end state is `applied`; none is an operation another task calls (`.sir/lessons.md` lines 52 and 61).

The drafted options of section 9 (D8-D15) are the ones sections 3 to 8 and the LF files were measured on. Gate 2 decided D8, D11 and D12 on option 1 as drafted, and the user signed D9, D10, D13, D14 and D15 as drafted (option 1) in the spec's Assumptions, so every target byte here stands as measured.

## 1. The rules

Source: dotnet-format section 9, "## 9. XML Documentation Comments": heading at line 403 of this session's `disciplines/test.md`, rules at its lines 408 ("Tag descriptions go on a **new line**, indented with **two tabs** from the `///` marker"), 409 ("All descriptions are complete sentences ending with a period") and 411 ("**Line breaks occur only at sentence boundaries.** Never break a sentence across multiple `///` lines. Each new `///` continuation line begins a new sentence."); the same text at lines 408, 413, 414 and 416 of `disciplines/backend.md` (`grep -n` over each file). Rules R1-R4, R6 and W1 are those of `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/C1-summary-desc-form.md` section 1 (frozen by that session), applied to this session's population.

- R1. Summary form (DungeonMaster.Tests). Three kinds of line in a `<summary>` element, all CRLF-terminated, with no trailing whitespace: the opener `<indent>/// <summary>`, one or more text lines `<indent>///<TAB><TAB><sentence>`, and the closer `<indent>/// </summary>`. `<indent>` is tabs only (none or one here), the same on every line of the element, and is the element's indentation at the base. At the base every one of the 367 rewritten elements has exactly that opener and closer (asserted by the architect's predictor for each element), so the opener and closer lines keep their bytes; text lines change, and under R6 lines move into a `<remarks>`.
- R2. One sentence per text line; the line ends with its sentence's last character (a period, or a colon under R9). No line-length limit applies.
- R3. A sentence boundary is a period followed by whitespace and then an uppercase letter, a digit, `<`, `(` or `"` (the regex `\.\s+[A-Z0-9<("]`, that of `summary_shape.py`'s MIDSENT, of `sentence_lines.py` and of the two-sentence backlog row filed by 20261209-1949-summary-sentences-handler-check), plus the five sites of R11 (Gate 2 decision D13). The text lines of one run (the summary's lead text, one `<para>` body, one `<description>` body) are joined with one space and broken after every boundary. Checked over every rewritten text: no period is followed by an abbreviation-shaped token and then a boundary (`\b(e\.g|i\.e|etc|vs|cf|approx|no|No|fig|Fig|al|Mr|Dr|St)\.\s+[A-Z0-9<("]` matched nothing over the joined runs); no base text line in the 367 elements ends in a hyphen that splits a word (`[^ \-]-\s*$` over the base lines of every hunk matched 0); every target line that ends on a single letter, a digit or an abbreviation (13 lines, `grep -ciE '(\b(e\.g|i\.e|etc|vs|no|approx|cf|al|mr|dr|st|fig|sec|ch|v)|\b[A-Za-z]|[0-9])\.$'` over the target lines, control `See e.g.`, `One X.`, `At 3.`, `Fine.` printing 3) was read: each ends a sentence (for example `... per <c>contracts/anti-vacuity.md</c> section 2.` and `MASTER-109.`).
- R4. Words, punctuation and inline tags are unchanged. The text after `///` and its prefix whitespace on each base text line is kept byte for byte (trailing spaces and tabs dropped; no base text line has any); consecutive lines of one sentence are joined with exactly one space (0x20); whitespace at a boundary inside a line is dropped where the line breaks.
- R5. The population: every `<summary>` element that `summary_shape.py census` counts NOTFORM in `src/DungeonMaster.Tests` (345 in 55 files), plus every element already in the section 9 shape that holds a text line with a sentence boundary (22 elements holding 23 such lines, MIDSENT=23; 14 of the lines in 7 files whose NOTFORM is 0): 367 elements in 62 files. Together they hold all 325 lines of the two-sentence row's count (`sentence_lines.py count` over `src/DungeonMaster.Tests` printed `COUNT 325`, and `COUNT 325` over `src`). No element needs a word changed (DOCW is unchanged on every file of the predicted copy, section 6).
- R6. A `<summary>` holding block content (Gate 2 decision D8, the 20261210-2300-app-tests-summary-shape Gate 2 D8, applied to the 87 elements in 29 files that hold `<para>` blocks, and by D10 and D11 to two more that hold a colon sentence; 89 elements, listed in section 1.1 as `MOVE` and `MOVE-MERGE`): the summary keeps its lead text (the text lines before the first tag-only line) and closes after it; everything from the first `<para>` (or, under R9, the colon sentence) moves, in order, into a `<remarks>` placed directly after `</summary>`: a new `<indent>/// <remarks>` ... `<indent>/// </remarks>` pair in 86 elements, or the existing `<remarks>` that already follows `</summary>` in 3 elements (D9, `MOVE-MERGE`: the moved lines go directly after its `<indent>/// <remarks>` line, before its own content, which keeps its bytes). In the moved lines: tag-only lines (`<para>`, `</para>`, `<list type="bullet">`, `<item>`, `<description>` and their closers) keep their base bytes (every `<para>` and `</para>` line of the 87 elements is `<indent>///<TAB><TAB><para>` or `<indent>///<TAB><TAB></para>` at the base, asserted by the predictor); each text run is rebuilt under R2-R4 as `<indent>///<TAB><TAB><sentence>` lines, whatever its base prefix (D15: the three-tab text of three Infrastructure elements and the five-tab `<description>` text of one take two tabs). No `<para>` is added or lost: per file, `grep -o '<para>' <file> | wc -l` and the same for `</para>` print the same figure at the base and on the predicted copy (section 4.3), and `<remarks>` and `</remarks>` each rise by the file's new `<remarks>` count (86 across the 64 files).
- R7. The eight I1 lines (discussion D4; the I1 program of section 2.5). In App.UiTests: `AppSession.cs:135` (single-line `<returns>`) and `UiaFocus.cs:35` (single-line `<param name="pageSource">`) each become the opening tag line `<indent>/// <tag ...>`, one `<indent>///<TAB><TAB><sentence>` line per sentence, and the closing tag line `<indent>/// </tag>`; `AppSession.cs:137-138` (the text of `<exception cref="ArgumentException">`) is rebuilt as two `<indent>///<TAB><TAB>` lines, one per sentence, its tag lines 136 and 139 keeping their bytes. In DungeonMaster.Tests: `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:129` and `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:199` (each a single-line `<param name="context">`) are split the same way; `App/Theme/ThemeHygieneTests.cs:105-106` (the two table lines, `///<TAB><TAB>` then two spaces) keep their text and take the prefix exactly `<TAB><TAB>` (the two spaces dropped), each on its own line inside the `<remarks>` of D11. After the change `desc_shape.py` counts I1=0 in each of the five files (section 4.4) and `i1.awk` prints nothing for them.
- R8. A period-ended fragment that is not a full sentence sits on its own line where R3 finds a boundary beside it (Gate 2 decision D14, as D9 of 20261210-2300-app-tests-summary-shape): the lines listed in D14.
- R9. A sentence that ends on a colon keeps its colon, words unchanged (discussion D3; as D10 of 20261210-2300-app-tests-summary-shape). Where it would be the last line of a summary, it cannot stay there (R1's text line ends in a period), so it moves with what follows into the `<remarks>` (Gate 2 decision D10): `App/Theme/TrueTypeCmapTests.cs:257-258` (`Four segments, each present for a reason a shifted array would break:`, into the existing `<remarks>` at line 260 that holds the four segments), `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:16` (`The three non-finite values do <b>not</b> behave alike, so no single statement covers them:`, with its `<list>`), and `App/Theme/ThemeHygieneTests.cs:103` (D11). Two colon-ended sentences sit inside `<para>` blocks and move with them, colon kept: `App/Theme/ConfirmButtonStateParityTests.cs:23-24` and `App/Theme/TokenTypeMatchesTargetPropertyTests.cs:187`.
- R10. Nothing else changes: no element already in form other than R5's 22, no other doc element, no non-`///` line, no other file. CRLF terminators throughout; no file gains or loses a BOM (BOM=0 on every line of section 4); LONECR=0 before and after.
- R11. The boundaries R3's regex misses (Gate 2 decision D13, option 1): a period that closes a bold span and is followed by whitespace and a capital (`.</b> ` at `Infrastructure/Async/ConfigureAwaitDisciplineTests.cs:16`, `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:44` and `:55`; the break falls after `</b>`), and a period followed by whitespace and a sentence that opens on a lowercase path (`. contracts/` at `App/Theme/GeometryScaleTests.cs:33` and `App/Theme/ThemeDictionaryTests.cs:493`). All five sit in `<para>` text that R6 moves into a `<remarks>`, so no summary instrument sees them; only DOCX does.
- W1. Writing the files (`.sir/lessons.md` lines 20 and 68 at `52af12f`): `Edit` only, never `Write` on an existing file and never `sed -i`; `Edit` strips trailing whitespace from `new_string`, so never end a `new_string` on whitespace and key each edit on text. No target line ends on whitespace (a Python check over the `///` lines of the 64 predicted files counted 0). No doc line of the 64 files holds a backslash-u escape (the same check counted 0) and no file of the 64 holds a lone CR (LONECR=0 on every line of section 4). Non-ASCII text is kept as it stands; the `///` lines of the 64 predicted files hold U+2014 EM DASH (UTF-8 `E2 80 94`, 180 occurrences in 33 files), U+2026 HORIZONTAL ELLIPSIS (`E2 80 A6`, 17 in 7), U+2192 RIGHTWARDS ARROW (`E2 86 92`, 13 in 1), U+00A7 SECTION SIGN (`C2 A7`, 7 in 4) and U+2013 EN DASH (`E2 80 93`, 3 in 2) (a Python census of characters above U+007F). `sentence_lines.py` prints its hit lines in the console code page (cp1252 under Git Bash), so a hit line holding one of these characters prints differently from its UTF-8 bytes; every hit line a control in section 5 quotes is ASCII.

### 1.1 Why each element is out of form

The predictor (architect scratch `predict.py`, run over the base copy) prints one `CLASS` line per rewritten element and per I1 site, 372 in all; `awk '{print $1}' | sort | uniq -c` over them printed:

```text
      4 I1-ONELINE
      1 I1-RUN
     22 MIDSENT-ONLY
     86 MOVE
      3 MOVE-MERGE
    256 WRAP
```

- WRAP (256): one or more sentences, at least one wrapped across `///` lines or two on one line; summary text only.
- MOVE (86): R6 with a new `<remarks>`; 85 hold `<para>` blocks (one of them, `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:12-64`, also a `<list>` and a colon lead-in, D12), plus `App/Theme/ThemeHygieneTests.cs:95-114` (D11), which holds no `<para>`.
- MOVE-MERGE (3): R6 into the existing `<remarks>` (D9): `App/Theme/ThemeTokenNotFoundException.cs:3-12` and `App/Theme/TokenTypeMatchesTargetPropertyTests.cs:6-25` (each holding `<para>` blocks), and `App/Theme/TrueTypeCmapTests.cs:256-259` (a colon sentence only, D10).
- MIDSENT-ONLY (22): already in the section 9 shape, one text line (one element: two lines) holding two sentences.
- I1-ONELINE (4) and I1-RUN (1): R7's App.UiTests and Infrastructure sites (the two ThemeHygieneTests table lines are inside the D11 MOVE element).

The 372 lines, `class relpath:first-last lines=<base text lines> summary=<sentence lines in the summary> remarks=<lines placed in the remarks>` (base line numbers; DungeonMaster.Tests paths relative to `src/DungeonMaster.Tests`; I1 lines name their path under `src`):

```text
WRAP App/Accessibility/FloorExpandToggleTests.cs:7-10 lines=2 summary=1 remarks=0
WRAP App/Accessibility/FloorExpandToggleTests.cs:59-62 lines=2 summary=1 remarks=0
WRAP App/Accessibility/FloorExpandToggleTests.cs:92-95 lines=2 summary=1 remarks=0
WRAP App/Accessibility/FloorExpandToggleTests.cs:134-138 lines=3 summary=1 remarks=0
WRAP App/Accessibility/FloorExpandToggleTests.cs:165-168 lines=2 summary=1 remarks=0
WRAP App/Accessibility/FloorExpandToggleTests.cs:213-217 lines=3 summary=2 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:37-42 lines=4 summary=2 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:58-62 lines=3 summary=2 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:70-74 lines=3 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:98-101 lines=2 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:128-131 lines=2 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:187-190 lines=2 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:235-238 lines=2 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:330-333 lines=2 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:386-390 lines=3 summary=2 remarks=0
MIDSENT-ONLY App/Accessibility/SemanticDescriptionTests.cs:411-413 lines=1 summary=2 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:464-467 lines=2 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:509-512 lines=2 summary=1 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:557-562 lines=4 summary=2 remarks=0
WRAP App/Accessibility/SemanticDescriptionTests.cs:590-593 lines=2 summary=1 remarks=0
MOVE App/AsyncDiscipline/AsyncDisciplineScanner.cs:5-16 lines=10 summary=1 remarks=5
WRAP App/AsyncDiscipline/AsyncDisciplineScanner.cs:19-22 lines=2 summary=1 remarks=0
WRAP App/AsyncDiscipline/AsyncDisciplineScanner.cs:28-31 lines=2 summary=2 remarks=0
WRAP App/AsyncDiscipline/AsyncDisciplineScanner.cs:37-42 lines=4 summary=3 remarks=0
MOVE App/AsyncDiscipline/AsyncDisciplineScanner.cs:92-103 lines=10 summary=1 remarks=5
WRAP App/AsyncDiscipline/AsyncDisciplineScanner.cs:120-124 lines=3 summary=2 remarks=0
WRAP App/AsyncDiscipline/AsyncDisciplineScanner.cs:161-166 lines=4 summary=2 remarks=0
WRAP App/AsyncDiscipline/AsyncDisciplineScanner.cs:192-197 lines=4 summary=2 remarks=0
MOVE App/AsyncDiscipline/AsyncVoidIsSignatureForcedTests.cs:6-19 lines=12 summary=1 remarks=7
MIDSENT-ONLY App/AsyncDiscipline/AsyncVoidIsSignatureForcedTests.cs:113-115 lines=1 summary=2 remarks=0
MOVE App/AsyncDiscipline/AsyncVoidUnitsAreGuardedTests.cs:6-20 lines=13 summary=1 remarks=8
WRAP App/AsyncDiscipline/AsyncVoidUnitsAreGuardedTests.cs:150-153 lines=2 summary=2 remarks=0
MOVE App/AsyncDiscipline/DiscardedTasksAreAbsentTests.cs:6-21 lines=14 summary=2 remarks=8
WRAP App/AsyncDiscipline/DiscardedTasksAreAbsentTests.cs:121-125 lines=3 summary=2 remarks=0
MIDSENT-ONLY App/AsyncDiscipline/DiscardedTasksAreAbsentTests.cs:141-143 lines=1 summary=2 remarks=0
MOVE App/AsyncDiscipline/MapCanvasHandlerChangedIsGuardedTests.cs:6-22 lines=15 summary=1 remarks=8
WRAP App/AsyncDiscipline/MapCanvasHandlerChangedIsGuardedTests.cs:54-58 lines=3 summary=2 remarks=0
WRAP App/AsyncDiscipline/MapCanvasHandlerChangedIsGuardedTests.cs:81-84 lines=2 summary=2 remarks=0
MOVE App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs:6-19 lines=12 summary=1 remarks=7
WRAP App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs:148-151 lines=2 summary=2 remarks=0
MIDSENT-ONLY App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs:167-169 lines=1 summary=2 remarks=0
WRAP App/Layout/FloorDragHandleDropTargetTests.cs:6-9 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleDropTargetTests.cs:85-88 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleTests.cs:7-10 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleTests.cs:55-58 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleTests.cs:148-151 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleTests.cs:203-206 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleTests.cs:250-253 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleTests.cs:302-305 lines=2 summary=1 remarks=0
WRAP App/Layout/FloorDragHandleTests.cs:335-339 lines=3 summary=2 remarks=0
WRAP App/Theme/BindablePropertyDefaultsMatchTokensTests.cs:7-10 lines=2 summary=1 remarks=0
WRAP App/Theme/BindablePropertyDefaultsMatchTokensTests.cs:39-46 lines=6 summary=2 remarks=0
MOVE App/Theme/ConfirmButtonStateParityTests.cs:7-48 lines=40 summary=1 remarks=24
MOVE App/Theme/ConfirmButtonStateParityTests.cs:71-84 lines=12 summary=1 remarks=5
MOVE App/Theme/ConfirmButtonStateParityTests.cs:111-121 lines=9 summary=1 remarks=4
WRAP App/Theme/ConfirmButtonStateParityTests.cs:142-146 lines=3 summary=1 remarks=0
WRAP App/Theme/ConfirmButtonStateParityTests.cs:167-171 lines=3 summary=1 remarks=0
MOVE App/Theme/ConfirmButtonStateParityTests.cs:213-224 lines=10 summary=1 remarks=4
WRAP App/Theme/ConfirmButtonStateParityTests.cs:311-315 lines=3 summary=2 remarks=0
WRAP App/Theme/ConfirmButtonStateParityTests.cs:331-334 lines=2 summary=1 remarks=0
WRAP App/Theme/DmThemeKeysResolveTests.cs:6-10 lines=3 summary=2 remarks=0
MOVE App/Theme/DmThemeKeysResolveTests.cs:65-76 lines=10 summary=3 remarks=3
WRAP App/Theme/DmThemeKeysResolveTests.cs:93-98 lines=4 summary=2 remarks=0
WRAP App/Theme/DmThemeKeysResolveTests.cs:107-112 lines=4 summary=2 remarks=0
WRAP App/Theme/DmThemeKeysResolveTests.cs:139-147 lines=7 summary=3 remarks=0
WRAP App/Theme/DmThemeKeysResolveTests.cs:187-202 lines=14 summary=5 remarks=0
WRAP App/Theme/DmThemeKeysResolveTests.cs:270-274 lines=3 summary=2 remarks=0
MOVE App/Theme/DmThemeKeysResolveTests.cs:292-304 lines=11 summary=2 remarks=3
MOVE App/Theme/GeometryScaleTests.cs:8-42 lines=33 summary=1 remarks=18
MOVE App/Theme/GeometryScaleTests.cs:45-57 lines=11 summary=2 remarks=5
WRAP App/Theme/GeometryScaleTests.cs:60-63 lines=2 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:191-197 lines=5 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:223-229 lines=5 summary=3 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:235-240 lines=4 summary=3 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:246-253 lines=6 summary=3 remarks=0
MOVE App/Theme/GeometryScaleTests.cs:259-267 lines=7 summary=1 remarks=3
WRAP App/Theme/GeometryScaleTests.cs:282-286 lines=3 summary=2 remarks=0
MOVE App/Theme/GeometryScaleTests.cs:300-312 lines=11 summary=3 remarks=3
MOVE App/Theme/GeometryScaleTests.cs:327-356 lines=28 summary=2 remarks=12
MOVE App/Theme/GeometryScaleTests.cs:363-385 lines=21 summary=2 remarks=10
WRAP App/Theme/GeometryScaleTests.cs:402-407 lines=4 summary=2 remarks=0
MOVE App/Theme/GeometryScaleTests.cs:416-451 lines=34 summary=1 remarks=21
MOVE App/Theme/GeometryScaleTests.cs:485-494 lines=8 summary=1 remarks=4
MOVE App/Theme/GeometryScaleTests.cs:510-520 lines=9 summary=1 remarks=4
WRAP App/Theme/GeometryScaleTests.cs:530-533 lines=2 summary=2 remarks=0
MOVE App/Theme/GeometryScaleTests.cs:543-555 lines=11 summary=1 remarks=6
MOVE App/Theme/GeometryScaleTests.cs:570-578 lines=7 summary=1 remarks=3
MOVE App/Theme/GeometryScaleTests.cs:610-618 lines=7 summary=1 remarks=4
WRAP App/Theme/GeometryScaleTests.cs:658-663 lines=4 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:695-700 lines=4 summary=2 remarks=0
MOVE App/Theme/GeometryScaleTests.cs:749-759 lines=9 summary=2 remarks=3
WRAP App/Theme/GeometryScaleTests.cs:861-864 lines=2 summary=1 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:874-877 lines=2 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:1069-1073 lines=3 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:1083-1087 lines=3 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:1093-1096 lines=2 summary=1 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:1162-1166 lines=3 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:1199-1202 lines=2 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:1220-1223 lines=2 summary=2 remarks=0
WRAP App/Theme/GeometryScaleTests.cs:1251-1255 lines=3 summary=1 remarks=0
MOVE App/Theme/IconButtonStyleParityTests.cs:7-33 lines=25 summary=1 remarks=14
WRAP App/Theme/IconButtonStyleParityTests.cs:71-75 lines=3 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:78-81 lines=2 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:101-106 lines=4 summary=2 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:165-168 lines=2 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:184-189 lines=4 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:256-260 lines=3 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:287-291 lines=3 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:345-348 lines=2 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:361-364 lines=2 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:390-393 lines=2 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:416-419 lines=2 summary=1 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:461-465 lines=3 summary=2 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:482-486 lines=3 summary=2 remarks=0
WRAP App/Theme/IconButtonStyleParityTests.cs:502-505 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:6-9 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:55-58 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:78-81 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:113-116 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:126-129 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:143-146 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:161-164 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:179-184 lines=4 summary=2 remarks=0
WRAP App/Theme/IconFontCoverageTests.cs:196-200 lines=3 summary=2 remarks=0
WRAP App/Theme/IconFontFixture.cs:25-28 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontFixture.cs:46-50 lines=3 summary=2 remarks=0
WRAP App/Theme/IconFontFixture.cs:53-56 lines=2 summary=1 remarks=0
MIDSENT-ONLY App/Theme/IconFontFixture.cs:100-102 lines=1 summary=2 remarks=0
MIDSENT-ONLY App/Theme/IconFontFixture.cs:105-107 lines=1 summary=2 remarks=0
WRAP App/Theme/IconFontFixture.cs:110-114 lines=3 summary=2 remarks=0
WRAP App/Theme/IconFontFixture.cs:166-170 lines=3 summary=1 remarks=0
WRAP App/Theme/IconFontFixtureTests.cs:16-19 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontFixtureTests.cs:43-46 lines=2 summary=1 remarks=0
WRAP App/Theme/IconFontFixtureTests.cs:66-69 lines=2 summary=1 remarks=0
MOVE App/Theme/ImplicitStyleTests.cs:6-23 lines=16 summary=3 remarks=5
WRAP App/Theme/ImplicitStyleTests.cs:26-29 lines=2 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:32-36 lines=3 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:56-59 lines=2 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:73-77 lines=3 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:95-98 lines=2 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:110-115 lines=4 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:123-126 lines=2 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:151-155 lines=3 summary=2 remarks=0
MOVE App/Theme/ImplicitStyleTests.cs:186-194 lines=7 summary=1 remarks=4
WRAP App/Theme/ImplicitStyleTests.cs:204-207 lines=2 summary=1 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:246-252 lines=5 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:291-296 lines=4 summary=2 remarks=0
MOVE App/Theme/ImplicitStyleTests.cs:334-351 lines=16 summary=1 remarks=8
WRAP App/Theme/ImplicitStyleTests.cs:380-383 lines=2 summary=1 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:397-401 lines=3 summary=1 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:424-427 lines=2 summary=1 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:440-444 lines=3 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:460-463 lines=2 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:482-486 lines=3 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:501-507 lines=5 summary=3 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:530-534 lines=3 summary=2 remarks=0
WRAP App/Theme/ImplicitStyleTests.cs:565-568 lines=2 summary=1 remarks=0
WRAP App/Theme/RepoPaths.cs:8-15 lines=6 summary=3 remarks=0
WRAP App/Theme/RepoPaths.cs:21-26 lines=4 summary=2 remarks=0
WRAP App/Theme/RepoPaths.cs:76-79 lines=2 summary=1 remarks=0
WRAP App/Theme/RepoPaths.cs:99-102 lines=2 summary=1 remarks=0
WRAP App/Theme/RepoPaths.cs:118-121 lines=2 summary=1 remarks=0
WRAP App/Theme/RepoPaths.cs:170-173 lines=2 summary=1 remarks=0
WRAP App/Theme/RepoPaths.cs:211-216 lines=4 summary=2 remarks=0
WRAP App/Theme/RepoPaths.cs:273-277 lines=3 summary=2 remarks=0
MOVE App/Theme/RepoPathsSourceReaderTests.cs:5-20 lines=14 summary=1 remarks=6
MOVE App/Theme/RepoPathsTests.cs:5-18 lines=12 summary=1 remarks=7
WRAP App/Theme/RepoPathsTests.cs:259-262 lines=2 summary=1 remarks=0
MOVE App/Theme/ThemeDictionaryTests.cs:6-16 lines=9 summary=1 remarks=4
WRAP App/Theme/ThemeDictionaryTests.cs:24-27 lines=2 summary=2 remarks=0
MOVE App/Theme/ThemeDictionaryTests.cs:115-124 lines=8 summary=1 remarks=5
WRAP App/Theme/ThemeDictionaryTests.cs:135-139 lines=3 summary=1 remarks=0
WRAP App/Theme/ThemeDictionaryTests.cs:170-175 lines=4 summary=2 remarks=0
WRAP App/Theme/ThemeDictionaryTests.cs:223-230 lines=6 summary=3 remarks=0
WRAP App/Theme/ThemeDictionaryTests.cs:252-261 lines=8 summary=4 remarks=0
MOVE App/Theme/ThemeDictionaryTests.cs:336-369 lines=32 summary=1 remarks=18
WRAP App/Theme/ThemeDictionaryTests.cs:419-423 lines=3 summary=2 remarks=0
WRAP App/Theme/ThemeDictionaryTests.cs:442-448 lines=5 summary=3 remarks=0
MOVE App/Theme/ThemeDictionaryTests.cs:488-498 lines=9 summary=1 remarks=4
MOVE App/Theme/ThemeHygieneTests.cs:9-23 lines=13 summary=2 remarks=6
MOVE App/Theme/ThemeHygieneTests.cs:26-38 lines=11 summary=1 remarks=8
WRAP App/Theme/ThemeHygieneTests.cs:41-45 lines=3 summary=3 remarks=0
MOVE App/Theme/ThemeHygieneTests.cs:95-114 lines=18 summary=3 remarks=8
MOVE App/Theme/ThemeHygieneTests.cs:117-125 lines=7 summary=1 remarks=4
WRAP App/Theme/ThemeHygieneTests.cs:135-138 lines=2 summary=2 remarks=0
WRAP App/Theme/ThemeHygieneTests.cs:160-164 lines=3 summary=2 remarks=0
WRAP App/Theme/ThemeHygieneTests.cs:177-181 lines=3 summary=2 remarks=0
WRAP App/Theme/ThemeHygieneTests.cs:349-354 lines=4 summary=2 remarks=0
MOVE App/Theme/ThemeHygieneTests.cs:363-385 lines=21 summary=2 remarks=12
WRAP App/Theme/ThemeHygieneTests.cs:468-472 lines=3 summary=1 remarks=0
WRAP App/Theme/ThemeHygieneTests.cs:489-492 lines=2 summary=2 remarks=0
WRAP App/Theme/ThemeHygieneTests.cs:512-515 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeHygieneTests.cs:715-718 lines=2 summary=2 remarks=0
WRAP App/Theme/ThemeHygieneTests.cs:800-804 lines=3 summary=2 remarks=0
MOVE App/Theme/ThemeSource.cs:54-66 lines=11 summary=2 remarks=5
WRAP App/Theme/ThemeSource.cs:69-72 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSource.cs:93-97 lines=3 summary=2 remarks=0
MOVE App/Theme/ThemeSource.cs:103-116 lines=12 summary=1 remarks=5
WRAP App/Theme/ThemeSource.cs:122-125 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSource.cs:131-140 lines=8 summary=3 remarks=0
WRAP App/Theme/ThemeSource.cs:154-158 lines=3 summary=2 remarks=0
MOVE App/Theme/ThemeSource.cs:171-180 lines=8 summary=2 remarks=4
WRAP App/Theme/ThemeSource.cs:195-199 lines=3 summary=1 remarks=0
MIDSENT-ONLY App/Theme/ThemeSource.cs:214-218 lines=3 summary=4 remarks=0
WRAP App/Theme/ThemeSource.cs:226-232 lines=5 summary=5 remarks=0
MOVE App/Theme/ThemeSource.cs:241-248 lines=6 summary=1 remarks=3
WRAP App/Theme/ThemeSource.cs:268-274 lines=5 summary=2 remarks=0
MOVE App/Theme/ThemeSource.cs:285-296 lines=10 summary=3 remarks=3
MOVE App/Theme/ThemeSource.cs:345-354 lines=8 summary=1 remarks=5
MOVE App/Theme/ThemeSource.cs:398-407 lines=8 summary=1 remarks=4
MOVE App/Theme/ThemeSource.cs:419-427 lines=7 summary=2 remarks=3
MOVE App/Theme/ThemeSource.cs:445-454 lines=8 summary=1 remarks=4
WRAP App/Theme/ThemeSource.cs:504-508 lines=3 summary=2 remarks=0
MOVE App/Theme/ThemeSource.cs:542-551 lines=8 summary=1 remarks=5
MOVE App/Theme/ThemeSource.cs:581-591 lines=9 summary=1 remarks=4
MOVE App/Theme/ThemeSource.cs:647-654 lines=6 summary=1 remarks=5
WRAP App/Theme/ThemeSource.cs:665-668 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSource.cs:693-696 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSource.cs:748-751 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSource.cs:762-765 lines=2 summary=2 remarks=0
WRAP App/Theme/ThemeSource.cs:787-790 lines=2 summary=1 remarks=0
MOVE App/Theme/ThemeSourceScanGuardTests.cs:5-14 lines=8 summary=1 remarks=4
MOVE App/Theme/ThemeSourceTests.cs:7-16 lines=8 summary=1 remarks=4
WRAP App/Theme/ThemeSourceTests.cs:19-23 lines=3 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:32-36 lines=3 summary=2 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:48-51 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:71-75 lines=3 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:103-106 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:125-128 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:187-191 lines=3 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:247-251 lines=3 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:278-281 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:291-294 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:307-310 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:335-338 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:368-371 lines=2 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:430-434 lines=3 summary=1 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:451-455 lines=3 summary=2 remarks=0
WRAP App/Theme/ThemeSourceTests.cs:491-496 lines=4 summary=2 remarks=0
MOVE-MERGE App/Theme/ThemeTokenNotFoundException.cs:3-12 lines=8 summary=1 remarks=4
MOVE App/Theme/ThemeTokenParityTests.cs:6-18 lines=11 summary=2 remarks=4
WRAP App/Theme/ThemeTokenParityTests.cs:21-24 lines=2 summary=2 remarks=0
MOVE App/Theme/ThemeTokenParityTests.cs:32-43 lines=10 summary=1 remarks=4
WRAP App/Theme/ThemeTokenParityTests.cs:54-60 lines=5 summary=2 remarks=0
MOVE App/Theme/ThemeTokenParityTests.cs:93-105 lines=11 summary=2 remarks=4
WRAP App/Theme/ThemeTokenParityTests.cs:149-154 lines=4 summary=2 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:23-28 lines=4 summary=2 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:48-51 lines=2 summary=1 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:69-72 lines=2 summary=2 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:75-79 lines=3 summary=2 remarks=0
MOVE App/Theme/TokenBindingFixture.cs:82-95 lines=12 summary=2 remarks=5
MIDSENT-ONLY App/Theme/TokenBindingFixture.cs:149-151 lines=1 summary=2 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:164-167 lines=2 summary=1 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:175-179 lines=3 summary=2 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:182-185 lines=2 summary=2 remarks=0
WRAP App/Theme/TokenBindingFixture.cs:188-191 lines=2 summary=1 remarks=0
MOVE App/Theme/TokenBindingFixture.cs:267-291 lines=23 summary=1 remarks=13
WRAP App/Theme/TokenBindingFixture.cs:333-336 lines=2 summary=1 remarks=0
MOVE App/Theme/TokenNamingTests.cs:6-30 lines=23 summary=1 remarks=17
WRAP App/Theme/TokenNamingTests.cs:38-42 lines=3 summary=2 remarks=0
WRAP App/Theme/TokenNamingTests.cs:66-69 lines=2 summary=2 remarks=0
MIDSENT-ONLY App/Theme/TokenNamingTests.cs:76-78 lines=1 summary=2 remarks=0
WRAP App/Theme/TokenNamingTests.cs:92-95 lines=2 summary=1 remarks=0
WRAP App/Theme/TokenNamingTests.cs:111-114 lines=2 summary=2 remarks=0
WRAP App/Theme/TokenNamingTests.cs:120-123 lines=2 summary=2 remarks=0
WRAP App/Theme/TokenNamingTests.cs:133-138 lines=4 summary=2 remarks=0
MOVE App/Theme/TokenNamingTests.cs:184-200 lines=15 summary=1 remarks=8
MOVE App/Theme/TokenNamingTests.cs:211-221 lines=9 summary=1 remarks=4
MOVE App/Theme/TokenNamingTests.cs:251-259 lines=7 summary=1 remarks=3
WRAP App/Theme/TokenNamingTests.cs:311-315 lines=3 summary=1 remarks=0
WRAP App/Theme/TokenNamingTests.cs:329-333 lines=3 summary=1 remarks=0
MOVE App/Theme/TokenNamingTests.cs:348-359 lines=10 summary=1 remarks=5
WRAP App/Theme/TokenNamingTests.cs:563-567 lines=3 summary=2 remarks=0
WRAP App/Theme/TokenNamingTests.cs:609-613 lines=3 summary=2 remarks=0
MOVE App/Theme/TokenNamingTests.cs:661-669 lines=7 summary=2 remarks=3
MOVE-MERGE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:6-25 lines=18 summary=1 remarks=11
WRAP App/Theme/TokenTypeMatchesTargetPropertyTests.cs:49-53 lines=3 summary=2 remarks=0
WRAP App/Theme/TokenTypeMatchesTargetPropertyTests.cs:62-65 lines=2 summary=1 remarks=0
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:68-74 lines=5 summary=1 remarks=3
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:87-106 lines=18 summary=2 remarks=11
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:118-130 lines=11 summary=1 remarks=7
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:178-212 lines=33 summary=1 remarks=23
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:238-247 lines=8 summary=2 remarks=5
WRAP App/Theme/TokenTypeMatchesTargetPropertyTests.cs:284-288 lines=3 summary=2 remarks=0
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:328-337 lines=8 summary=1 remarks=4
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:369-380 lines=10 summary=1 remarks=4
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:400-410 lines=9 summary=1 remarks=5
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:430-437 lines=6 summary=1 remarks=4
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:447-453 lines=5 summary=1 remarks=4
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:462-468 lines=5 summary=1 remarks=4
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:480-486 lines=5 summary=1 remarks=3
MOVE App/Theme/TokenTypeMatchesTargetPropertyTests.cs:517-533 lines=15 summary=1 remarks=10
WRAP App/Theme/TokenTypeMatchesTargetPropertyTests.cs:566-571 lines=4 summary=2 remarks=0
WRAP App/Theme/TokenTypeMatchesTargetPropertyTests.cs:591-594 lines=2 summary=1 remarks=0
WRAP App/Theme/TrueTypeCmap.cs:5-9 lines=3 summary=2 remarks=0
WRAP App/Theme/TrueTypeCmap.cs:132-135 lines=2 summary=1 remarks=0
WRAP App/Theme/TrueTypeCmap.cs:152-155 lines=2 summary=1 remarks=0
WRAP App/Theme/TrueTypeCmap.cs:270-273 lines=2 summary=1 remarks=0
WRAP App/Theme/TrueTypeCmap.cs:307-310 lines=2 summary=1 remarks=0
WRAP App/Theme/TrueTypeCmapTests.cs:6-9 lines=2 summary=1 remarks=0
WRAP App/Theme/TrueTypeCmapTests.cs:27-30 lines=2 summary=1 remarks=0
WRAP App/Theme/TrueTypeCmapTests.cs:33-37 lines=3 summary=2 remarks=0
MOVE-MERGE App/Theme/TrueTypeCmapTests.cs:256-259 lines=2 summary=1 remarks=1
WRAP App/ViewModels/FailureIsSurfacedTests.cs:7-14 lines=6 summary=3 remarks=0
WRAP App/ViewModels/FailureIsSurfacedTests.cs:49-54 lines=4 summary=2 remarks=0
WRAP App/ViewModels/FailureIsSurfacedTests.cs:127-130 lines=2 summary=1 remarks=0
WRAP App/ViewModels/FailureIsSurfacedTests.cs:177-181 lines=3 summary=2 remarks=0
MOVE App/ViewModels/ResultSentinelIsAbsentTests.cs:7-22 lines=14 summary=1 remarks=7
WRAP App/ViewModels/ResultSentinelIsAbsentTests.cs:63-66 lines=2 summary=1 remarks=0
WRAP App/ViewModels/ResultSentinelIsAbsentTests.cs:92-95 lines=2 summary=2 remarks=0
WRAP App/ViewModels/ResultSentinelIsAbsentTests.cs:108-111 lines=2 summary=2 remarks=0
WRAP App/ViewModels/ResultSentinelIsAbsentTests.cs:124-127 lines=2 summary=1 remarks=0
WRAP App/ViewModels/ResultSentinelIsAbsentTests.cs:140-143 lines=2 summary=1 remarks=0
WRAP App/ViewModels/ResultSentinelIsAbsentTests.cs:156-159 lines=2 summary=1 remarks=0
MOVE App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:6-17 lines=10 summary=1 remarks=4
WRAP App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:40-43 lines=2 summary=1 remarks=0
WRAP App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:99-102 lines=2 summary=1 remarks=0
WRAP App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:116-119 lines=2 summary=2 remarks=0
WRAP App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:133-136 lines=2 summary=1 remarks=0
MOVE App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:179-188 lines=8 summary=1 remarks=4
WRAP App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:231-234 lines=2 summary=1 remarks=0
WRAP App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:244-247 lines=2 summary=1 remarks=0
WRAP AppCore/FloorReorderDropTests.cs:6-12 lines=5 summary=2 remarks=0
WRAP AppCore/FloorReorderDropTests.cs:93-99 lines=5 summary=3 remarks=0
WRAP AppCore/FloorReorderKeysTests.cs:6-9 lines=2 summary=1 remarks=0
WRAP AppCore/FloorReorderKeysTests.cs:70-74 lines=3 summary=2 remarks=0
WRAP AppCore/FloorReorderKeysTests.cs:97-103 lines=5 summary=3 remarks=0
WRAP AppCore/OptimisticGhostSequenceTests.cs:6-13 lines=6 summary=3 remarks=0
WRAP AppCore/OptimisticGhostSequenceTests.cs:39-43 lines=3 summary=2 remarks=0
MIDSENT-ONLY Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs:69-71 lines=1 summary=2 remarks=0
MIDSENT-ONLY Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs:128-130 lines=1 summary=2 remarks=0
MIDSENT-ONLY Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs:155-157 lines=1 summary=2 remarks=0
MIDSENT-ONLY Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs:470-472 lines=1 summary=2 remarks=0
MIDSENT-ONLY Application/Common/Dispatch/DispatcherTests.cs:92-94 lines=1 summary=2 remarks=0
WRAP Application/Common/Handlers/DungeonMutationExtensionsTests.cs:10-14 lines=3 summary=2 remarks=0
MIDSENT-ONLY Application/Common/Handlers/InternalInterfaceSubstitutionTests.cs:6-8 lines=1 summary=2 remarks=0
MOVE Application/Common/Results/ResultOfTTests.cs:32-40 lines=7 summary=1 remarks=4
WRAP Application/Features/Dungeons/Commands/AddPlacedObjectCommandHandlerTests.cs:31-34 lines=2 summary=1 remarks=0
WRAP Application/Features/Dungeons/Commands/CreateDungeonCommandHandlerTests.cs:19-22 lines=2 summary=1 remarks=0
WRAP Application/Features/Dungeons/Commands/CreateDungeonCommandHandlerTests.cs:76-79 lines=2 summary=1 remarks=0
WRAP Application/Features/Dungeons/Commands/ReorderFloorCommandHandlerTests.cs:91-94 lines=2 summary=1 remarks=0
MIDSENT-ONLY Application/Features/Dungeons/Validators/CommandValidatorCoverageTests.cs:21-23 lines=1 summary=2 remarks=0
MIDSENT-ONLY Domain/CollectionWrapperCachingTests.cs:12-18 lines=5 summary=7 remarks=0
WRAP Domain/Entities/Dungeons/DungeonLastModifiedOnFailedMutationTests.cs:165-168 lines=2 summary=1 remarks=0
WRAP Domain/Entities/Floors/ObjectKindGuardTests.cs:7-13 lines=5 summary=2 remarks=0
MIDSENT-ONLY Domain/ValueObjects/CanvasPointTests.cs:6-10 lines=3 summary=4 remarks=0
MIDSENT-ONLY Domain/ValueObjects/CanvasPointTests.cs:61-63 lines=1 summary=2 remarks=0
MIDSENT-ONLY Domain/ValueObjects/CanvasPointTests.cs:120-122 lines=1 summary=2 remarks=0
WRAP Domain/ValueObjects/PathSegmentTests.cs:6-12 lines=5 summary=3 remarks=0
MOVE Infrastructure/Async/ConfigureAwaitDisciplineTests.cs:6-22 lines=15 summary=1 remarks=12
WRAP Infrastructure/Async/ConfigureAwaitDisciplineTests.cs:129-132 lines=2 summary=1 remarks=0
WRAP Infrastructure/Persistence/Configurations/AreaOutlineChangeTrackingTests.cs:34-37 lines=2 summary=1 remarks=0
MOVE Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:11-24 lines=12 summary=3 remarks=5
WRAP Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:79-82 lines=2 summary=2 remarks=0
WRAP Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:125-128 lines=2 summary=1 remarks=0
I1-ONELINE DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:129 sentences=1
MOVE Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:12-64 lines=51 summary=1 remarks=34
WRAP Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:67-74 lines=6 summary=3 remarks=0
WRAP Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:108-112 lines=3 summary=2 remarks=0
WRAP Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:144-148 lines=3 summary=3 remarks=0
WRAP Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:174-177 lines=2 summary=1 remarks=0
WRAP Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:195-198 lines=2 summary=1 remarks=0
I1-ONELINE DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:199 sentences=1
WRAP Infrastructure/Persistence/Configurations/PathSegmentJsonRoundTripTests.cs:7-14 lines=6 summary=3 remarks=0
MIDSENT-ONLY Infrastructure/Persistence/DateTimeNowIsAbsentTests.cs:13-15 lines=1 summary=2 remarks=0
MIDSENT-ONLY Infrastructure/Persistence/DateTimeNowIsAbsentTests.cs:23-25 lines=1 summary=2 remarks=0
WRAP Infrastructure/Persistence/Repositories/DungeonReadRepositoryFloorDetailTests.cs:9-13 lines=3 summary=1 remarks=0
WRAP Infrastructure/Persistence/Repositories/DungeonReadRepositoryFloorDetailTests.cs:104-108 lines=3 summary=2 remarks=0
WRAP Infrastructure/Persistence/Repositories/FloorPersistenceTests.cs:9-13 lines=3 summary=2 remarks=0
I1-ONELINE DungeonMaster.App.UiTests/AppSession.cs:135 sentences=1
I1-RUN DungeonMaster.App.UiTests/AppSession.cs:137-138 lines=2 sentences=2
I1-ONELINE DungeonMaster.App.UiTests/UiaFocus.cs:35 sentences=1
```

## 2. The instruments

All are cited by absolute path, used unchanged, read no git, and run against a root, file or log given as an argument. Three are frozen by earlier sessions; `i1.awk` is the I1 program frozen by 20261105-0106-core-two-row-sweep, copied verbatim beside this file.

### 2.1 Summary form and fingerprints: `summary_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py <mode> ...` (modes `selftest`, `census <root>`, `shape <root> <relative path>...`); its docstring defines every field. SUMBLOCKS counts elements matching `^(\t*)/// <summary>\r\n(?:\1///\t\t\S[^\r\n]*\.\r\n)+\1/// </summary>\r\n`, NOTFORM = SUMMARIES - SUMBLOCKS, MIDSENT counts text lines of SUMBLOCKS elements holding a boundary, XMLBAD counts `///` runs that do not parse as XML, DOCW hashes the doc text with all whitespace and the six tags `<summary> </summary> <remarks> </remarks> <para> </para>` removed (so it is unchanged by R6's moves and by D9's merge, which only reorder those six tags around unchanged text), CODE and CODEX hash the non-`///` lines (CODEX exactly), DOCX hashes every `///` line exactly (CR excluded), and LF, CR, LONECR and BOM are byte counts. `shape` and `census` print one line per file and then a `TOTAL FILES=...` line; a `shape` over one file prints exactly two lines. It is the only source for an out-of-form `<summary>` count (`.sir/lessons.md` line 77).

Measured: `selftest` printed `SELFTEST PASS=29 FAIL=0` as its last line. `census C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests` printed 140 lines, the last `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=497 NOTFORM=345 FILESNOTFORM=55 MIDSENT=23 XMLBAD=0`; 62 of its file lines carry NOTFORM or MIDSENT above 0 (`grep -v '^TOTAL' | grep -vcE 'NOTFORM=0 MIDSENT=0'`), the 62 files of T1-T6.

### 2.2 The two-sentence row's count: `sentence_lines.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py count <root>` implements the definition of the two-sentence backlog row filed by 20261209-1949-summary-sentences-handler-check word for word (CRLF bytes split on CRLF; lines strictly between a line whose text after its leading tabs is exactly `/// <summary>` and the next whose text after its leading tabs is exactly `/// </summary>`; the regex `\.\s+[A-Z0-9<("]`; directories named `bin` and `obj` skipped). It prints one line per hit and then `COUNT <n>`. Given a FILE rather than a directory it walks nothing and prints `COUNT 0` whatever the file holds, so every criterion runs it over a directory. Measured: `selftest` printed `SELFTEST PASS=6 FAIL=0`; `count` printed `COUNT 325` for `src` and for `src/DungeonMaster.Tests` at the base, and `COUNT 0` for both on the predicted copy. Per folder of DungeonMaster.Tests at the base: `App/Theme` 239, `App/Accessibility` 5, `App/AsyncDiscipline` 23, `App/Layout` 1, `App/ViewModels` 6, `App/Views` 3, `AppCore` 8, `Application` 8, `Domain` 8, `Infrastructure` 24 (sum 325); each 0 on the predicted copy. Per task, over a scratch directory holding a byte copy (Python `shutil.copyfile`) of only that task's DungeonMaster.Tests files at their paths relative to `src/DungeonMaster.Tests`: T1 68, T2 52, T3 56, T4 63, T5 38, T6 48 at the base (sum 325), each `COUNT 0` on the predicted copy. The copy is what lets T1-T4, which share `App/Theme`, take the count without reading a peer's file.

### 2.3 Description lines: `desc_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py <mode> ...` (modes `selftest`, `census <root>`, `shape <root> <relative path>...`). Its I1 field is the I1 program of section 2.5 (every element); DESC, DTAB, DEND and DMID judge description lines outside `<summary>`. Measured: `selftest` printed `SELFTEST PASS=30 FAIL=0`. Over the base copy: `census <root>/src` last line `TOTAL FILES=418 ONESPACE=0 I1=58 DESC=2949 DTAB=202 DEND=1233 DMID=455 FILESOUT=133`; `census <root>/src/DungeonMaster.Tests` `TOTAL FILES=139 ONESPACE=0 I1=4 DESC=749 DTAB=104 DEND=364 DMID=139 FILESOUT=27`; `census <root>/src/DungeonMaster.App.UiTests` `TOTAL FILES=9 ONESPACE=0 I1=4 DESC=149 DTAB=4 DEND=4 DMID=1 FILESOUT=3`. Predicted values are in section 6.

### 2.4 Documentation build: `doc_diag.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/doc_diag.py <build log>`. NON1591 counts every C# diagnostic line whose code is not CS1591, from any project, so it sees a broken cref (CS1574) or malformed doc XML (CS1570) in DungeonMaster.Tests and App.UiTests. Section 7.2 measures that it fires in both.

### 2.5 The I1 program: `i1.awk`

`C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-1743-dungeonmaster-tests-summary-shape/contracts/i1.awk` holds, verbatim, the program of section 5 of `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261105-0106-core-two-row-sweep/contracts/C1-measurement.md` (the predicate written out in the App.UiTests I1 backlog row filed by 20261210-2300-app-tests-summary-shape). It prints `FILENAME:NR` for each flagged line; it reads stdin as well as files, so `git show <ref>:<path> | awk -f i1.awk` reads a committed blob (FILENAME is then empty or `-`). Fixture, run by the architect: `printf '///\t\tGood line.\r\n/// Bad line with space.\r\n///    \tMixed.\r\n/// <summary>\r\n///\t\t<see cref="X"/> starts with tag.\r\n' | awk -f i1.awk` printed exactly `-:2` and `-:3`. Second count of `desc_shape.py`'s I1: `find <root>/src -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*' -exec awk -f i1.awk {} + | wc -l` printed 58 over the worktree at `52af12f` (in 13 files) and 50 over the predicted copy (in 8 files: App.Core 3 in 2, App.UnitTests 9 in 4, Infrastructure `Migrations/` 38 in 2), equal to `desc_shape.py census`'s I1 on each tree. With `{} +` the program's NR runs on across files, so only the line count is used. Over each of the five R7 files the program prints 2, 1, 1, 3 and 1 lines at the base (ThemeHygieneTests.cs, CanvasPointGuardMaterializationTests.cs, CanvasPointNonFinitePersistenceTests.cs, AppSession.cs, UiaFocus.cs) and nothing on the predicted copy.

### 2.6 Fitness

- DOCW is blind to a lost or added space, to a re-wrap and to any move of the six structural tags; the exact-target check (DOCX against the expected file) is what proves R4 and R6 (controls c).
- DOCX excludes CR, so a lost CR is seen by CR=LF (and by NOTFORM inside a summary), not DOCX (controls d).
- NOTFORM sees a re-wrapped summary sentence; DOCW does not (controls a).
- XMLBAD sees a dropped `</para>` in a new `<remarks>` (controls e); the documentation build sees it too (section 7.2).
- MIDSENT and `sentence_lines.py` see two summary sentences re-joined on one line (controls f).
- Nothing but DOCX sees the text of a moved `<para>` re-wrapped, an R11 boundary not broken, or a moved line left at three tabs: those lines are outside `<summary>`, where `desc_shape.py`'s DMID and DTAB would see the last two only if a criterion read them per file. The exact-target diff is the operative check for every moved line.
- `desc_shape.py` I1 and `i1.awk` see an I1 line restored (controls g of T3 and T6).

## 3. Targets

The base text lines of each element and the lines they become are listed in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-1743-dungeonmaster-tests-summary-shape/contracts/C1-targets.md`, one section per task (T1-T6) and one subsection per file, generated from the predicted copy by a line diff against the base copy (Python `difflib.SequenceMatcher`, no junk heuristic, on the CRLF-split text; `-` base line, `+` target line; `<TAB>` is one tab byte; every line is CRLF-terminated). Line numbers are 1-based: base lines at `52af12f`, target lines in the predicted file. Lines that do not move are not repeated. Where an implementer reads a rule differently from that listing, the listing is the frozen reading and the difference is an escalation, not a local choice.

Totals: T1 99 hunks, 348 base lines to 212; T2 107 hunks, 304 base lines to 178; T3 112 hunks, 302 base lines to 212; T4 115 hunks, 279 base lines to 211; T5 95 hunks, 230 base lines to 153; T6 64 hunks, 174 base lines to 140; all six 592 hunks, 1637 base lines to 1106.

## 4. Per-file figures

### 4.1 The task commands

Each task's commands and their base and predicted outputs are frozen as LF files beside this one: `shape-<task>-base-52af12f.txt` (`summary_shape.py shape` over the task's files at the base; the same command over the worktree at `52af12f` printed byte-identical output) and `shape-<task>-expected.txt` (the same command over the predicted copy's project root). T6 has a second pair, `shape-T6-ui-*`, for its two App.UiTests files, and the I1 files have `desc_shape.py shape` pairs `desc-T3-*`, `desc-T6-*` and `desc-T6-ui-*`. Every file line and the TOTAL line of each summary pair differ except the TOTAL line of `shape-T6-ui-*` (App.UiTests' summaries are untouched); the control count below is `diff --strip-trailing-cr <base> <expected> | grep -c '^[<>]'`.

The T1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests App/Theme/BindablePropertyDefaultsMatchTokensTests.cs App/Theme/ConfirmButtonStateParityTests.cs App/Theme/DmThemeKeysResolveTests.cs App/Theme/GeometryScaleTests.cs`

The T2 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests App/Theme/IconButtonStyleParityTests.cs App/Theme/IconFontCoverageTests.cs App/Theme/IconFontFixture.cs App/Theme/IconFontFixtureTests.cs App/Theme/ImplicitStyleTests.cs App/Theme/RepoPaths.cs App/Theme/RepoPathsSourceReaderTests.cs App/Theme/RepoPathsTests.cs App/Theme/ThemeDictionaryTests.cs`

The T3 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests App/Theme/ThemeHygieneTests.cs App/Theme/ThemeSource.cs App/Theme/ThemeSourceScanGuardTests.cs App/Theme/ThemeSourceTests.cs App/Theme/ThemeTokenNotFoundException.cs App/Theme/ThemeTokenParityTests.cs`

The T4 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests App/Theme/TokenBindingFixture.cs App/Theme/TokenNamingTests.cs App/Theme/TokenTypeMatchesTargetPropertyTests.cs App/Theme/TrueTypeCmap.cs App/Theme/TrueTypeCmapTests.cs`

The T5 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests App/Accessibility/FloorExpandToggleTests.cs App/Accessibility/SemanticDescriptionTests.cs App/AsyncDiscipline/AsyncDisciplineScanner.cs App/AsyncDiscipline/AsyncVoidIsSignatureForcedTests.cs App/AsyncDiscipline/AsyncVoidUnitsAreGuardedTests.cs App/AsyncDiscipline/DiscardedTasksAreAbsentTests.cs App/AsyncDiscipline/MapCanvasHandlerChangedIsGuardedTests.cs App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs App/Layout/FloorDragHandleDropTargetTests.cs App/Layout/FloorDragHandleTests.cs App/ViewModels/FailureIsSurfacedTests.cs App/ViewModels/ResultSentinelIsAbsentTests.cs App/Views/PlaceVertexOutcomeIsEnsuredTests.cs`

The T6 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests AppCore/FloorReorderDropTests.cs AppCore/FloorReorderKeysTests.cs AppCore/OptimisticGhostSequenceTests.cs Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs Application/Common/Dispatch/DispatcherTests.cs Application/Common/Handlers/DungeonMutationExtensionsTests.cs Application/Common/Handlers/InternalInterfaceSubstitutionTests.cs Application/Common/Results/ResultOfTTests.cs Application/Features/Dungeons/Commands/AddPlacedObjectCommandHandlerTests.cs Application/Features/Dungeons/Commands/CreateDungeonCommandHandlerTests.cs Application/Features/Dungeons/Commands/ReorderFloorCommandHandlerTests.cs Application/Features/Dungeons/Validators/CommandValidatorCoverageTests.cs Domain/CollectionWrapperCachingTests.cs Domain/Entities/Dungeons/DungeonLastModifiedOnFailedMutationTests.cs Domain/Entities/Floors/ObjectKindGuardTests.cs Domain/ValueObjects/CanvasPointTests.cs Domain/ValueObjects/PathSegmentTests.cs Infrastructure/Async/ConfigureAwaitDisciplineTests.cs Infrastructure/Persistence/Configurations/AreaOutlineChangeTrackingTests.cs Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs Infrastructure/Persistence/Configurations/PathSegmentJsonRoundTripTests.cs Infrastructure/Persistence/DateTimeNowIsAbsentTests.cs Infrastructure/Persistence/Repositories/DungeonReadRepositoryFloorDetailTests.cs Infrastructure/Persistence/Repositories/FloorPersistenceTests.cs`

The T6 App.UiTests command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.App.UiTests AppSession.cs UiaFocus.cs`

The T3 I1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests App/Theme/ThemeHygieneTests.cs`

The T6 I1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.Tests Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs`

The T6 App.UiTests I1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py shape C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src/DungeonMaster.App.UiTests AppSession.cs UiaFocus.cs`

### 4.2 Summary figures per task

- T1 (`shape-T1-base-52af12f.txt`, `shape-T1-expected.txt`; the command prints 5 lines): base `TOTAL FILES=4 SUMMARIES=60 SUMBLOCKS=10 NOTFORM=50 FILESNOTFORM=4 MIDSENT=0 XMLBAD=0`; predicted `TOTAL FILES=4 SUMMARIES=60 SUMBLOCKS=60 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. LF in command order: 75, 317, 311, 1224 (deltas -5, -28, -25, -78; net -136). Control count 10.
- T2 (`shape-T2-base-52af12f.txt`, `shape-T2-expected.txt`; the command prints 10 lines): base `TOTAL FILES=9 SUMMARIES=107 SUMBLOCKS=30 NOTFORM=77 FILESNOTFORM=9 MIDSENT=2 XMLBAD=0`; predicted `TOTAL FILES=9 SUMMARIES=107 SUMBLOCKS=107 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. LF in command order: 488, 210, 175, 78, 560, 286, 309, 280, 498 (deltas -28, -10, -4, -3, -32, -12, -5, -3, -29; net -126). Control count 20.
- T3 (`shape-T3-base-52af12f.txt`, `shape-T3-expected.txt`; the command prints 7 lines): base `TOTAL FILES=6 SUMMARIES=104 SUMBLOCKS=38 NOTFORM=66 FILESNOTFORM=6 MIDSENT=1 XMLBAD=0`; predicted `TOTAL FILES=6 SUMMARIES=104 SUMBLOCKS=104 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. LF in command order: 800, 773, 63, 487, 51, 167 (deltas -21, -28, -1, -23, -3, -14; net -90). Control count 14.
- T4 (`shape-T4-base-52af12f.txt`, `shape-T4-expected.txt`; the command prints 6 lines): base `TOTAL FILES=5 SUMMARIES=73 SUMBLOCKS=18 NOTFORM=55 FILESNOTFORM=5 MIDSENT=2 XMLBAD=0`; predicted `TOTAL FILES=5 SUMMARIES=73 SUMBLOCKS=73 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. LF in command order: 428, 653, 622, 363, 504 (deltas -17, -21, -22, -5, -3; net -68). Control count 12.
- T5 (`shape-T5-base-52af12f.txt`, `shape-T5-expected.txt`; the command prints 14 lines): base `TOTAL FILES=13 SUMMARIES=108 SUMBLOCKS=43 NOTFORM=65 FILESNOTFORM=13 MIDSENT=4 XMLBAD=0`; predicted `TOTAL FILES=13 SUMMARIES=108 SUMBLOCKS=108 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. LF in command order: 303, 585, 305, 133, 170, 160, 138, 187, 202, 426, 295, 181, 281 (deltas -7, -15, -11, -1, -2, -2, -5, -1, -2, -7, -7, -8, -9; net -77). Control count 28.
- T6 (`shape-T6-base-52af12f.txt`, `shape-T6-expected.txt`; the command prints 26 lines): base `TOTAL FILES=25 SUMMARIES=133 SUMBLOCKS=101 NOTFORM=32 FILESNOTFORM=18 MIDSENT=14 XMLBAD=0`; predicted `TOTAL FILES=25 SUMMARIES=133 SUMBLOCKS=133 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. LF in command order: 179, 124, 101, 479, 403, 253, 38, 201, 200, 141, 144, 249, 376, 178, 106, 154, 135, 138, 155, 143, 205, 60, 312, 192, 91 (deltas -5, -4, -4, 4, 1, -1, 1, 0, -1, -2, -1, 1, 2, -1, -3, 3, -2, -1, -1, -1, -18, -3, 2, -3, -1; net -38). Control count 52.
- T6 App.UiTests (`shape-T6-ui-base-52af12f.txt`, `shape-T6-ui-expected.txt`; the command prints 3 lines): base `TOTAL FILES=2 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; predicted `TOTAL FILES=2 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. LF in command order: 502, 77 (deltas 2, 2; net 4). Control count 4.

Per file, the predicted line keeps the base CR=LF, LONECR=0, BOM=0, SUMMARIES, XMLBAD=0, CODE, CODEX and DOCW; in T1-T6 SUMBLOCKS rises to SUMMARIES and NOTFORM and MIDSENT fall to 0; DOCX moves on every file; LF falls by the lines joined, net of the lines split and of the `<remarks>` and `</remarks>` lines R6 adds (each asserted file by file by the architect's check over the pairs).

### 4.3 `<para>` and `<remarks>` tags per file (R6)

`grep -o '<para>' <file> | wc -l`, and the same for `</para>`, `<remarks>` and `</remarks>`, over each file under `C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src` at the base and over the predicted copy (control: a file holding the one line `<para>x</para><para>y</para>` prints 2 for `<para>`, where `grep -c` prints 1):

| Task | File (under `src/`) | `<para>` base, tip | `</para>` base, tip | `<remarks>` base, tip | `</remarks>` base, tip |
|---|---|---|---|---|---|
| T1 | `DungeonMaster.Tests/App/Theme/BindablePropertyDefaultsMatchTokensTests.cs` | 3, 3 | 3, 3 | 1, 1 | 1, 1 |
| T1 | `DungeonMaster.Tests/App/Theme/ConfirmButtonStateParityTests.cs` | 8, 8 | 8, 8 | 0, 4 | 0, 4 |
| T1 | `DungeonMaster.Tests/App/Theme/DmThemeKeysResolveTests.cs` | 7, 7 | 7, 7 | 3, 5 | 3, 5 |
| T1 | `DungeonMaster.Tests/App/Theme/GeometryScaleTests.cs` | 21, 21 | 21, 21 | 1, 14 | 1, 14 |
| T2 | `DungeonMaster.Tests/App/Theme/IconButtonStyleParityTests.cs` | 3, 3 | 3, 3 | 0, 1 | 0, 1 |
| T2 | `DungeonMaster.Tests/App/Theme/IconFontCoverageTests.cs` | 4, 4 | 4, 4 | 4, 4 | 4, 4 |
| T2 | `DungeonMaster.Tests/App/Theme/IconFontFixture.cs` | 2, 2 | 2, 2 | 2, 2 | 2, 2 |
| T2 | `DungeonMaster.Tests/App/Theme/IconFontFixtureTests.cs` | 0, 0 | 0, 0 | 1, 1 | 1, 1 |
| T2 | `DungeonMaster.Tests/App/Theme/ImplicitStyleTests.cs` | 4, 4 | 4, 4 | 0, 3 | 0, 3 |
| T2 | `DungeonMaster.Tests/App/Theme/RepoPaths.cs` | 0, 0 | 0, 0 | 2, 2 | 2, 2 |
| T2 | `DungeonMaster.Tests/App/Theme/RepoPathsSourceReaderTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T2 | `DungeonMaster.Tests/App/Theme/RepoPathsTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T2 | `DungeonMaster.Tests/App/Theme/ThemeDictionaryTests.cs` | 7, 7 | 7, 7 | 0, 4 | 0, 4 |
| T3 | `DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs` | 6, 6 | 6, 6 | 0, 5 | 0, 5 |
| T3 | `DungeonMaster.Tests/App/Theme/ThemeSource.cs` | 12, 12 | 12, 12 | 0, 12 | 0, 12 |
| T3 | `DungeonMaster.Tests/App/Theme/ThemeSourceScanGuardTests.cs` | 1, 1 | 1, 1 | 0, 1 | 0, 1 |
| T3 | `DungeonMaster.Tests/App/Theme/ThemeSourceTests.cs` | 1, 1 | 1, 1 | 0, 1 | 0, 1 |
| T3 | `DungeonMaster.Tests/App/Theme/ThemeTokenNotFoundException.cs` | 1, 1 | 1, 1 | 1, 1 | 1, 1 |
| T3 | `DungeonMaster.Tests/App/Theme/ThemeTokenParityTests.cs` | 3, 3 | 3, 3 | 0, 3 | 0, 3 |
| T4 | `DungeonMaster.Tests/App/Theme/TokenBindingFixture.cs` | 5, 5 | 5, 5 | 1, 3 | 1, 3 |
| T4 | `DungeonMaster.Tests/App/Theme/TokenNamingTests.cs` | 9, 9 | 9, 9 | 0, 6 | 0, 6 |
| T4 | `DungeonMaster.Tests/App/Theme/TokenTypeMatchesTargetPropertyTests.cs` | 28, 28 | 28, 28 | 1, 14 | 1, 14 |
| T4 | `DungeonMaster.Tests/App/Theme/TrueTypeCmap.cs` | 3, 3 | 3, 3 | 2, 2 | 2, 2 |
| T4 | `DungeonMaster.Tests/App/Theme/TrueTypeCmapTests.cs` | 6, 6 | 6, 6 | 2, 2 | 2, 2 |
| T5 | `DungeonMaster.Tests/App/Accessibility/FloorExpandToggleTests.cs` | 4, 4 | 4, 4 | 3, 3 | 3, 3 |
| T5 | `DungeonMaster.Tests/App/Accessibility/SemanticDescriptionTests.cs` | 3, 3 | 3, 3 | 14, 14 | 14, 14 |
| T5 | `DungeonMaster.Tests/App/AsyncDiscipline/AsyncDisciplineScanner.cs` | 2, 2 | 2, 2 | 0, 2 | 0, 2 |
| T5 | `DungeonMaster.Tests/App/AsyncDiscipline/AsyncVoidIsSignatureForcedTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T5 | `DungeonMaster.Tests/App/AsyncDiscipline/AsyncVoidUnitsAreGuardedTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T5 | `DungeonMaster.Tests/App/AsyncDiscipline/DiscardedTasksAreAbsentTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T5 | `DungeonMaster.Tests/App/AsyncDiscipline/MapCanvasHandlerChangedIsGuardedTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T5 | `DungeonMaster.Tests/App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T5 | `DungeonMaster.Tests/App/Layout/FloorDragHandleDropTargetTests.cs` | 3, 3 | 3, 3 | 4, 4 | 4, 4 |
| T5 | `DungeonMaster.Tests/App/Layout/FloorDragHandleTests.cs` | 11, 11 | 11, 11 | 6, 6 | 6, 6 |
| T5 | `DungeonMaster.Tests/App/ViewModels/FailureIsSurfacedTests.cs` | 0, 0 | 0, 0 | 2, 2 | 2, 2 |
| T5 | `DungeonMaster.Tests/App/ViewModels/ResultSentinelIsAbsentTests.cs` | 2, 2 | 2, 2 | 1, 2 | 1, 2 |
| T5 | `DungeonMaster.Tests/App/Views/PlaceVertexOutcomeIsEnsuredTests.cs` | 2, 2 | 2, 2 | 1, 3 | 1, 3 |
| T6 | `DungeonMaster.Tests/AppCore/FloorReorderDropTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/AppCore/FloorReorderKeysTests.cs` | 2, 2 | 2, 2 | 1, 1 | 1, 1 |
| T6 | `DungeonMaster.Tests/AppCore/OptimisticGhostSequenceTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Common/Dispatch/DispatcherTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Common/Handlers/DungeonMutationExtensionsTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Common/Handlers/InternalInterfaceSubstitutionTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Common/Results/ResultOfTTests.cs` | 1, 1 | 1, 1 | 0, 1 | 0, 1 |
| T6 | `DungeonMaster.Tests/Application/Features/Dungeons/Commands/AddPlacedObjectCommandHandlerTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Features/Dungeons/Commands/CreateDungeonCommandHandlerTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Features/Dungeons/Commands/ReorderFloorCommandHandlerTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Application/Features/Dungeons/Validators/CommandValidatorCoverageTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Domain/CollectionWrapperCachingTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Domain/Entities/Dungeons/DungeonLastModifiedOnFailedMutationTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Domain/Entities/Floors/ObjectKindGuardTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Domain/ValueObjects/CanvasPointTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Domain/ValueObjects/PathSegmentTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T6 | `DungeonMaster.Tests/Infrastructure/Persistence/Configurations/AreaOutlineChangeTrackingTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs` | 1, 1 | 1, 1 | 0, 1 | 0, 1 |
| T6 | `DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` | 2, 2 | 2, 2 | 0, 1 | 0, 1 |
| T6 | `DungeonMaster.Tests/Infrastructure/Persistence/Configurations/PathSegmentJsonRoundTripTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Infrastructure/Persistence/DateTimeNowIsAbsentTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Infrastructure/Persistence/Repositories/DungeonReadRepositoryFloorDetailTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.Tests/Infrastructure/Persistence/Repositories/FloorPersistenceTests.cs` | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| T6 | `DungeonMaster.App.UiTests/AppSession.cs` | 6, 6 | 6, 6 | 17, 17 | 17, 17 |
| T6 | `DungeonMaster.App.UiTests/UiaFocus.cs` | 2, 2 | 2, 2 | 1, 1 | 1, 1 |

### 4.4 I1 figures (R7)

- T3 I1 command (`desc-T3-base-52af12f.txt`, `desc-T3-expected.txt`): base `TOTAL FILES=1 ONESPACE=0 I1=2 DESC=15 DTAB=0 DEND=0 DMID=0 FILESOUT=0`; predicted, every line: `App/Theme/ThemeHygieneTests.cs ONESPACE=0 I1=0 DESC=39 DTAB=0 DEND=3 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=0 DESC=39 DTAB=0 DEND=3 DMID=0 FILESOUT=1`. Control count 4.
- T6 I1 command (`desc-T6-base-52af12f.txt`, `desc-T6-expected.txt`): base `TOTAL FILES=2 ONESPACE=0 I1=2 DESC=5 DTAB=2 DEND=3 DMID=0 FILESOUT=2`; predicted, every line: `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs ONESPACE=0 I1=0 DESC=5 DTAB=0 DEND=0 DMID=0`; `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs ONESPACE=0 I1=0 DESC=23 DTAB=0 DEND=4 DMID=0`; `TOTAL FILES=2 ONESPACE=0 I1=0 DESC=28 DTAB=0 DEND=4 DMID=0 FILESOUT=1`. Control count 6.
- T6 App.UiTests I1 command (`desc-T6-ui-base-52af12f.txt`, `desc-T6-ui-expected.txt`): base `TOTAL FILES=2 ONESPACE=0 I1=4 DESC=58 DTAB=4 DEND=3 DMID=1 FILESOUT=2`; predicted, every line: `AppSession.cs ONESPACE=0 I1=0 DESC=51 DTAB=0 DEND=0 DMID=0`; `UiaFocus.cs ONESPACE=0 I1=0 DESC=7 DTAB=0 DEND=0 DMID=0`; `TOTAL FILES=2 ONESPACE=0 I1=0 DESC=58 DTAB=0 DEND=0 DMID=0 FILESOUT=0`. Control count 6.

## 5. Controls

Each control is a copy of one finished worktree file, made in the implementer's (or reviewer's) scratch directory under `<copy root>/<id>/<relative path>`, one copy root per control (never the worktree), with exactly one byte replacement whose old bytes occur exactly once in the file, done in Python on bytes (never `sed` or `grep -v`, which strip CR). In the tables `\r`, `\n` and `\t` name the single bytes 0x0D, 0x0A and 0x09, and the new bytes column is the exact byte string the replacement writes. The architect ran every control on its predicted copy (the old bytes occurred once in each); a finished file whose shape line equals the predicted one has byte-identical `///` and code lines, so these are the outputs the finished file must give. Each `shape` command over one file prints exactly two lines, the file line and a TOTAL line; both are given. `sentence_lines.py count <copy root>/<id>` prints one line per hit and then the `COUNT` line; every line is given.

What each shows, measured against the predicted file line: (a) a summary sentence re-wrapped: LF, CR, SUMBLOCKS, NOTFORM and DOCX move, DOCW does not; (b) a changed word: DOCW and DOCX move; (c) two words joined with no space: only DOCX moves; (d) one LF terminator on a summary text line: CR, SUMBLOCKS and NOTFORM move, DOCX does not; (e) the `</para>` line before a new `</remarks>` dropped: XMLBAD reads 1 (and LF, CR, DOCX move); (f) two summary sentences on one line: MIDSENT reads 1 and `sentence_lines.py` counts the line; (g, T3 and T6) one I1 line restored: `desc_shape.py` I1 reads 1, and `summary_shape.py` sees only DOCX (T3) or LF, CR and DOCX (T6).

#### T1: `App/Theme/GeometryScaleTests.cs` (root `src/DungeonMaster.Tests`; each copy at `<copy root>/<id>/App/Theme/GeometryScaleTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> App/Theme/GeometryScaleTests.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `lines above a` | `lines\r\n\t///\t\tabove a` | `App/Theme/GeometryScaleTests.cs LF=1225 CR=1225 LONECR=0 BOM=0 SUMMARIES=36 SUMBLOCKS=35 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=28f35ca5e21820bb CODEX=23f94a12db05e10d DOCW=9f78b06fe17c2ac1 DOCX=9b534649ab518ac7`; `TOTAL FILES=1 SUMMARIES=36 SUMBLOCKS=35 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `many lines above` | `many lineX above` | `App/Theme/GeometryScaleTests.cs LF=1224 CR=1224 LONECR=0 BOM=0 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=28f35ca5e21820bb CODEX=23f94a12db05e10d DOCW=423147c13730f4c6 DOCX=69593d6aefd84583`; `TOTAL FILES=1 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `A padding no role` | `A paddingno role` | `App/Theme/GeometryScaleTests.cs LF=1224 CR=1224 LONECR=0 BOM=0 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=28f35ca5e21820bb CODEX=23f94a12db05e10d DOCW=9f78b06fe17c2ac1 DOCX=fd23284a06f2ff13`; `TOTAL FILES=1 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `\t///\t\tA padding no role token can express survives only WITH such a comment.\r\n` | `\t///\t\tA padding no role token can express survives only WITH such a comment.\n` | `App/Theme/GeometryScaleTests.cs LF=1224 CR=1223 LONECR=0 BOM=0 SUMMARIES=36 SUMBLOCKS=35 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=28f35ca5e21820bb CODEX=23f94a12db05e10d DOCW=9f78b06fe17c2ac1 DOCX=fc6cf777c0f910df`; `TOTAL FILES=1 SUMMARIES=36 SUMBLOCKS=35 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `///\t\tThat is definitional, not a preference.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tThat is definitional, not a preference.\r\n/// </remarks>\r\n` | `App/Theme/GeometryScaleTests.cs LF=1223 CR=1223 LONECR=0 BOM=0 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=28f35ca5e21820bb CODEX=23f94a12db05e10d DOCW=9f78b06fe17c2ac1 DOCX=3cc5dcf09f271d99`; `TOTAL FILES=1 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` | `COUNT 0` |
| f | `How many lines above a padding are searched for the comment that documents it.\r\n\t///\t\tA padding no` | `How many lines above a padding are searched for the comment that documents it. A padding no` | `App/Theme/GeometryScaleTests.cs LF=1223 CR=1223 LONECR=0 BOM=0 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=28f35ca5e21820bb CODEX=23f94a12db05e10d DOCW=9f78b06fe17c2ac1 DOCX=ac4acd901279be02`; `TOTAL FILES=1 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `App/Theme/GeometryScaleTests.cs:34: <T>///<T><T>How many lines above a padding are searched for the comment that documents it. A padding no role token can express survives only WITH such a comment.`; `COUNT 1` |

#### T2: `App/Theme/ThemeDictionaryTests.cs` (root `src/DungeonMaster.Tests`; each copy at `<copy root>/<id>/App/Theme/ThemeDictionaryTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> App/Theme/ThemeDictionaryTests.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `document merging one` | `document\r\n\t///\t\tmerging one` | `App/Theme/ThemeDictionaryTests.cs LF=499 CR=499 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=8716f55c295fbcc1 CODEX=4736cd164a4ed864 DOCW=eecf5bfdcf52baeb DOCX=661e546bc54db7e4`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `An application document` | `An applicatioX document` | `App/Theme/ThemeDictionaryTests.cs LF=498 CR=498 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8716f55c295fbcc1 CODEX=4736cd164a4ed864 DOCW=3b7490231a4839be DOCX=dab9f806550164b3`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `Only the first is` | `Only thefirst is` | `App/Theme/ThemeDictionaryTests.cs LF=498 CR=498 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=8716f55c295fbcc1 CODEX=4736cd164a4ed864 DOCW=eecf5bfdcf52baeb DOCX=b5204b71c6cae128`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `\t///\t\tOnly the first is a merged dictionary.\r\n` | `\t///\t\tOnly the first is a merged dictionary.\n` | `App/Theme/ThemeDictionaryTests.cs LF=498 CR=497 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=8716f55c295fbcc1 CODEX=4736cd164a4ed864 DOCW=eecf5bfdcf52baeb DOCX=c023a592d021e84c`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `///\t\tThe class declares no regular expression of its own; the C# half of the orphan scan borrows the one shared matcher in <see cref="ThemeSource"/>, and <c>XDocument</c> cannot parse C#.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tThe class declares no regular expression of its own; the C# half of the orphan scan borrows the one shared matcher in <see cref="ThemeSource"/>, and <c>XDocument</c> cannot parse C#.\r\n/// </remarks>\r\n` | `App/Theme/ThemeDictionaryTests.cs LF=497 CR=497 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=8716f55c295fbcc1 CODEX=4736cd164a4ed864 DOCW=eecf5bfdcf52baeb DOCX=b5ff9bfc67195b7d`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` | `COUNT 0` |
| f | `An application document merging one MAUI-namespace dictionary and holding a same-named element in a <c>clr-namespace:</c> namespace.\r\n\t///\t\tOnly the first` | `An application document merging one MAUI-namespace dictionary and holding a same-named element in a <c>clr-namespace:</c> namespace. Only the first` | `App/Theme/ThemeDictionaryTests.cs LF=497 CR=497 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=8716f55c295fbcc1 CODEX=4736cd164a4ed864 DOCW=eecf5bfdcf52baeb DOCX=2db282c2d5c31a63`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `App/Theme/ThemeDictionaryTests.cs:23: <T>///<T><T>An application document merging one MAUI-namespace dictionary and holding a same-named element in a <c>clr-namespace:</c> namespace. Only the first is a merged dictionary.`; `COUNT 1` |

#### T3: `App/Theme/ThemeSource.cs` (root `src/DungeonMaster.Tests`; each copy at `<copy root>/<id>/App/Theme/ThemeSource.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> App/Theme/ThemeSource.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `XML comment, including` | `XML\r\n\t///\t\tcomment, including` | `App/Theme/ThemeSource.cs LF=774 CR=774 LONECR=0 BOM=0 SUMMARIES=41 SUMBLOCKS=40 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=2f51dd3b5d4a8684 CODEX=e3d5d4314c56c77d DOCW=a7b66570cf934ba1 DOCX=7058122f0f6ba720`; `TOTAL FILES=1 SUMMARIES=41 SUMBLOCKS=40 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `comment, including one` | `comment, includinX one` | `App/Theme/ThemeSource.cs LF=773 CR=773 LONECR=0 BOM=0 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2f51dd3b5d4a8684 CODEX=e3d5d4314c56c77d DOCW=17576075ffe863c8 DOCX=e6cc3743e0657572`; `TOTAL FILES=1 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `The theme dictionaries carry` | `The themedictionaries carry` | `App/Theme/ThemeSource.cs LF=773 CR=773 LONECR=0 BOM=0 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2f51dd3b5d4a8684 CODEX=e3d5d4314c56c77d DOCW=a7b66570cf934ba1 DOCX=89772308899ef89d`; `TOTAL FILES=1 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `\t///\t\tThe theme dictionaries carry long prose comments that name properties and elements; a scan that does not strip them reads the prose as markup.\r\n` | `\t///\t\tThe theme dictionaries carry long prose comments that name properties and elements; a scan that does not strip them reads the prose as markup.\n` | `App/Theme/ThemeSource.cs LF=773 CR=772 LONECR=0 BOM=0 SUMMARIES=41 SUMBLOCKS=40 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=2f51dd3b5d4a8684 CODEX=e3d5d4314c56c77d DOCW=a7b66570cf934ba1 DOCX=f70f1dd45282603a`; `TOTAL FILES=1 SUMMARIES=41 SUMBLOCKS=40 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `///\t\tThe three token readers cannot express "found nothing" in their return type, so they throw the typed <see cref="ThemeTokenNotFoundException"/>, which names its own cause.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tThe three token readers cannot express "found nothing" in their return type, so they throw the typed <see cref="ThemeTokenNotFoundException"/>, which names its own cause.\r\n/// </remarks>\r\n` | `App/Theme/ThemeSource.cs LF=772 CR=772 LONECR=0 BOM=0 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=2f51dd3b5d4a8684 CODEX=e3d5d4314c56c77d DOCW=a7b66570cf934ba1 DOCX=0f8252635aa477ce`; `TOTAL FILES=1 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` | `COUNT 0` |
| f | `Matches an XML comment, including one spanning lines.\r\n\t///\t\tThe theme dictionaries` | `Matches an XML comment, including one spanning lines. The theme dictionaries` | `App/Theme/ThemeSource.cs LF=772 CR=772 LONECR=0 BOM=0 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=2f51dd3b5d4a8684 CODEX=e3d5d4314c56c77d DOCW=a7b66570cf934ba1 DOCX=0921fec2b1a9b760`; `TOTAL FILES=1 SUMMARIES=41 SUMBLOCKS=41 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `App/Theme/ThemeSource.cs:91: <T>///<T><T>Matches an XML comment, including one spanning lines. The theme dictionaries carry long prose comments that name properties and elements; a scan that does not strip them reads the prose as markup.`; `COUNT 1` |

Control g (T3): copy of `src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs` at `<copy root>/g/App/Theme/ThemeHygieneTests.cs`.

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/g App/Theme/ThemeHygieneTests.cs` printed | `desc_shape.py shape <copy root>/g App/Theme/ThemeHygieneTests.cs` printed | `sentence_lines.py count <copy root>/g` printed |
|---|---|---|---|---|---|
| g | `\t///\t\tControls\\DmDivider\\DmDivider.xaml.cs` | `\t///\t\t  Controls\\DmDivider\\DmDivider.xaml.cs` | `App/Theme/ThemeHygieneTests.cs LF=800 CR=800 LONECR=0 BOM=0 SUMMARIES=29 SUMBLOCKS=29 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=fcb8b4630cb42b9e CODEX=8ca0f82d4c702f06 DOCW=12a9081b42b5c3d6 DOCX=f198922839f7e36e`; `TOTAL FILES=1 SUMMARIES=29 SUMBLOCKS=29 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `App/Theme/ThemeHygieneTests.cs ONESPACE=0 I1=1 DESC=39 DTAB=1 DEND=3 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=1 DESC=39 DTAB=1 DEND=3 DMID=0 FILESOUT=1` | `COUNT 0` |

#### T4: `App/Theme/TokenNamingTests.cs` (root `src/DungeonMaster.Tests`; each copy at `<copy root>/<id>/App/Theme/TokenNamingTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> App/Theme/TokenNamingTests.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `families a structural` | `families\r\n\t///\t\ta structural` | `App/Theme/TokenNamingTests.cs LF=654 CR=654 LONECR=0 BOM=0 SUMMARIES=20 SUMBLOCKS=19 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=e61cb23ac61afa8a CODEX=1c06af4fc7416adf DOCW=93b7caa09daf5c8e DOCX=c365b960b3df6f31`; `TOTAL FILES=1 SUMMARIES=20 SUMBLOCKS=19 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `The surface families` | `The surfacX families` | `App/Theme/TokenNamingTests.cs LF=653 CR=653 LONECR=0 BOM=0 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e61cb23ac61afa8a CODEX=1c06af4fc7416adf DOCW=5365607bb3a37813 DOCX=6cf4255fdcb709d5`; `TOTAL FILES=1 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `"TextSelection" is read as` | `"TextSelection" isread as` | `App/Theme/TokenNamingTests.cs LF=653 CR=653 LONECR=0 BOM=0 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e61cb23ac61afa8a CODEX=1c06af4fc7416adf DOCW=93b7caa09daf5c8e DOCX=3813d68cbd6b3468`; `TOTAL FILES=1 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `\t///\t\tLongest match wins, so "TextSelection" is read as one family rather than as the head "Text" twice.\r\n` | `\t///\t\tLongest match wins, so "TextSelection" is read as one family rather than as the head "Text" twice.\n` | `App/Theme/TokenNamingTests.cs LF=653 CR=652 LONECR=0 BOM=0 SUMMARIES=20 SUMBLOCKS=19 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=e61cb23ac61afa8a CODEX=1c06af4fc7416adf DOCW=93b7caa09daf5c8e DOCX=79bb25c085ed519d`; `TOTAL FILES=1 SUMMARIES=20 SUMBLOCKS=19 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `///\t\tA new family, role or qualifier must be added here deliberately, and adding it is the moment to ask which family the token belongs to.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tA new family, role or qualifier must be added here deliberately, and adding it is the moment to ask which family the token belongs to.\r\n/// </remarks>\r\n` | `App/Theme/TokenNamingTests.cs LF=652 CR=652 LONECR=0 BOM=0 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=e61cb23ac61afa8a CODEX=1c06af4fc7416adf DOCW=93b7caa09daf5c8e DOCX=7d94ed7cdb67dcfb`; `TOTAL FILES=1 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` | `COUNT 0` |
| f | `The surface families a structural token may qualify.\r\n\t///\t\tLongest match wins,` | `The surface families a structural token may qualify. Longest match wins,` | `App/Theme/TokenNamingTests.cs LF=652 CR=652 LONECR=0 BOM=0 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=e61cb23ac61afa8a CODEX=1c06af4fc7416adf DOCW=93b7caa09daf5c8e DOCX=28d0002fe5fdc9af`; `TOTAL FILES=1 SUMMARIES=20 SUMBLOCKS=20 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `App/Theme/TokenNamingTests.cs:63: <T>///<T><T>The surface families a structural token may qualify. Longest match wins, so "TextSelection" is read as one family rather than as the head "Text" twice.`; `COUNT 1` |

#### T5: `App/AsyncDiscipline/AsyncDisciplineScanner.cs` (root `src/DungeonMaster.Tests`; each copy at `<copy root>/<id>/App/AsyncDiscipline/AsyncDisciplineScanner.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> App/AsyncDiscipline/AsyncDisciplineScanner.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `and the extent` | `and\r\n\t///\t\tthe extent` | `App/AsyncDiscipline/AsyncDisciplineScanner.cs LF=306 CR=306 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=61bd9216d3ca8576 CODEX=e8073c42dd8de3a8 DOCW=8936243fb88a5b87 DOCX=e4d4e2c68e1e50e5`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `Locates every async` | `Locates everX async` | `App/AsyncDiscipline/AsyncDisciplineScanner.cs LF=305 CR=305 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=61bd9216d3ca8576 CODEX=e8073c42dd8de3a8 DOCW=9884f2186abc64f0 DOCX=6d9d100a917bf2d1`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `A unit starts at` | `A unitstarts at` | `App/AsyncDiscipline/AsyncDisciplineScanner.cs LF=305 CR=305 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=61bd9216d3ca8576 CODEX=e8073c42dd8de3a8 DOCW=8936243fb88a5b87 DOCX=ea1c99d4898199e5`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `\t///\t\tA unit starts at its declaration line and ends at the first following line whose leading-tab count is less than or equal to the declaration line count and whose trimmed form is <c>}</c> or <c>};</c>.\r\n` | `\t///\t\tA unit starts at its declaration line and ends at the first following line whose leading-tab count is less than or equal to the declaration line count and whose trimmed form is <c>}</c> or <c>};</c>.\n` | `App/AsyncDiscipline/AsyncDisciplineScanner.cs LF=305 CR=304 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=61bd9216d3ca8576 CODEX=e8073c42dd8de3a8 DOCW=8936243fb88a5b87 DOCX=087f00d369f03261`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=14 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `///\t\tWhat they report is therefore a statement about what the source text says, and never a statement about what happens at run time.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tWhat they report is therefore a statement about what the source text says, and never a statement about what happens at run time.\r\n/// </remarks>\r\n` | `App/AsyncDiscipline/AsyncDisciplineScanner.cs LF=304 CR=304 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=61bd9216d3ca8576 CODEX=e8073c42dd8de3a8 DOCW=8936243fb88a5b87 DOCX=532dedc92ce40d76`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` | `COUNT 0` |
| f | `Locates every async void unit and the extent of its body.\r\n\t///\t\tA unit starts` | `Locates every async void unit and the extent of its body. A unit starts` | `App/AsyncDiscipline/AsyncDisciplineScanner.cs LF=304 CR=304 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=61bd9216d3ca8576 CODEX=e8073c42dd8de3a8 DOCW=8936243fb88a5b87 DOCX=918fc97634327508`; `TOTAL FILES=1 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `App/AsyncDiscipline/AsyncDisciplineScanner.cs:184: <T>///<T><T>Locates every async void unit and the extent of its body. A unit starts at its declaration line and ends at the first following line whose leading-tab count is less than or equal to the declaration line count and whose trimmed form is <c>}</c> or <c>};</c>.`; `COUNT 1` |

#### T6: `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs` (root `src/DungeonMaster.Tests`; each copy at `<copy root>/<id>/Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `<c>CanvasPoint</c> finiteness guard` | `<c>CanvasPoint</c>\r\n///\t\tfiniteness guard` | `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs LF=144 CR=144 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=64626ef8be112e5b CODEX=baeab1a9cd4c0f52 DOCW=79fcb345e7e31bdb DOCX=14008b5fe8a55b89`; `TOTAL FILES=1 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `<c>CanvasPoint</c> finiteness guard` | `<c>CanvasPoint</c> finitenesX guard` | `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs LF=143 CR=143 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=64626ef8be112e5b CODEX=baeab1a9cd4c0f52 DOCW=aa5673a1bcc4a635 DOCX=e5e717c928e8bedd`; `TOTAL FILES=1 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `A row can hold` | `A rowcan hold` | `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs LF=143 CR=143 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=64626ef8be112e5b CODEX=baeab1a9cd4c0f52 DOCW=79fcb345e7e31bdb DOCX=2639ce53c0839767`; `TOTAL FILES=1 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `///\t\tA row can hold one if it predates the guard, or if anything writes the column outside the domain, so the question is what happens on the way back in.\r\n` | `///\t\tA row can hold one if it predates the guard, or if anything writes the column outside the domain, so the question is what happens on the way back in.\n` | `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs LF=143 CR=142 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=64626ef8be112e5b CODEX=baeab1a9cd4c0f52 DOCW=79fcb345e7e31bdb DOCX=aef5e737bb26840e`; `TOTAL FILES=1 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `///\t\tBoth infinities, by contrast, round-trip intact, which is exactly what makes them the reachable case.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tBoth infinities, by contrast, round-trip intact, which is exactly what makes them the reachable case.\r\n/// </remarks>\r\n` | `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs LF=142 CR=142 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=64626ef8be112e5b CODEX=baeab1a9cd4c0f52 DOCW=79fcb345e7e31bdb DOCX=0d468c05b49a55be`; `TOTAL FILES=1 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` | `COUNT 0` |
| f | `Pins what the <c>CanvasPoint</c> finiteness guard (MASTER-081 / CORE-016) does to a row that already holds a non-finite coordinate, which the guard cannot prevent: it closes the type, not the database.\r\n///\t\tA row can` | `Pins what the <c>CanvasPoint</c> finiteness guard (MASTER-081 / CORE-016) does to a row that already holds a non-finite coordinate, which the guard cannot prevent: it closes the type, not the database. A row can` | `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs LF=142 CR=142 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=64626ef8be112e5b CODEX=baeab1a9cd4c0f52 DOCW=79fcb345e7e31bdb DOCX=36975d9d2b5da69a`; `TOTAL FILES=1 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:12: ///<T><T>Pins what the <c>CanvasPoint</c> finiteness guard (MASTER-081 / CORE-016) does to a row that already holds a non-finite coordinate, which the guard cannot prevent: it closes the type, not the database. A row can hold one if it predates the guard, or if anything writes the column outside the domain, so the question is what happens on the way back in.`; `COUNT 1` |

Control g (T6): copy of `src/DungeonMaster.App.UiTests/UiaFocus.cs` at `<copy root>/g/UiaFocus.cs`.

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/g UiaFocus.cs` printed | `desc_shape.py shape <copy root>/g UiaFocus.cs` printed | `sentence_lines.py count <copy root>/g` printed |
|---|---|---|---|---|---|
| g | `\t/// <param name="pageSource">\r\n\t///\t\tA UIA page source document, as the driver returns it.\r\n\t/// </param>\r\n` | `\t/// <param name="pageSource">A UIA page source document, as the driver returns it.</param>\r\n` | `UiaFocus.cs LF=75 CR=75 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6d33989c685d87f5 CODEX=124b554c9fd0b8d3 DOCW=0d47f6f6cf0e888c DOCX=70331f5c249c84c0`; `TOTAL FILES=1 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `UiaFocus.cs ONESPACE=0 I1=1 DESC=7 DTAB=1 DEND=1 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=1 DESC=7 DTAB=1 DEND=1 DMID=0 FILESOUT=1` | `COUNT 0` |


## 6. The session tip over `src` (T7)

`census-base-52af12f-src.txt` beside this file is `summary_shape.py census C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape/src` at `52af12f` (419 lines: 418 file lines and the TOTAL line; the same over the base copy, `diff` exit 0); `census-expected-src.txt` is the same command over the predicted copy of `src` (every `*.cs` file, `bin` and `obj` skipped, with section 3's targets applied and every other file byte-identical to `52af12f`). Both LF. TOTAL lines: base `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1805 NOTFORM=349 FILESNOTFORM=57 MIDSENT=23 XMLBAD=0`; expected `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2150 NOTFORM=4 FILESNOTFORM=2 MIDSENT=0 XMLBAD=0`. `diff census-base-52af12f-src.txt census-expected-src.txt | grep -c '^[<>]'` printed 130 (64 file lines and the TOTAL line, each side). The fields that move are LF, CR and DOCX on the 64 files, and SUMBLOCKS, NOTFORM and MIDSENT on the 62 DungeonMaster.Tests files among them; CODE, CODEX and DOCW move on no file. The tip `src` NOTFORM of 4 is the 4 `Migrations/` summaries of the backlog row filed by 20261210-0108-summary-shape-batch ("Settle the 4 `<summary>` elements in `src/DungeonMaster.Infrastructure/Migrations` ..."), which this session does not touch.

No-code-line and no-word check over the whole tree, without git: `grep -v '^TOTAL ' <census> | cut -d' ' -f1,4,5,11,12,13` keeps each file's path, LONECR, BOM, CODE, CODEX and DOCW. Applied to `census-base-52af12f-src.txt` and to `census-expected-src.txt`, the two 418-line outputs are identical (`diff` printed nothing, exit 0). Control: the same with `-f1,14` (path and DOCX) gives `diff ... | grep -c '^[<>]'` = 128, the 64 edited files on each side.

Per-project figures, base then predicted (the Gate 3 figures of discussion D6):

- DungeonMaster.Tests: `summary_shape.py census <root>/src/DungeonMaster.Tests` (140 lines printed) `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=497 NOTFORM=345 FILESNOTFORM=55 MIDSENT=23 XMLBAD=0`; `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=842 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. `sentence_lines.py count` over the same root: 326 lines ending `COUNT 325`; exactly one line, `COUNT 0`. Over `src`: the same two outputs (all 325 lines are DungeonMaster.Tests'). So the summary backlog row filed by 20261210-0108-summary-shape-batch for DungeonMaster.Tests and the two-sentence row filed by 20261209-1949-summary-sentences-handler-check both read 0 at the tip.
- App.UiTests: `desc_shape.py census <root>/src/DungeonMaster.App.UiTests` (10 lines printed) `TOTAL FILES=9 ONESPACE=0 I1=4 DESC=149 DTAB=4 DEND=4 DMID=1 FILESOUT=3`; `TOTAL FILES=9 ONESPACE=0 I1=0 DESC=149 DTAB=0 DEND=1 DMID=0 FILESOUT=1` (the one DEND line is the colon line D10 of 20261210-2300-app-tests-summary-shape kept). Its `summary_shape.py census` (10 lines printed) reads `TOTAL FILES=9 SUMMARIES=101 SUMBLOCKS=101 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` on both. So the App.UiTests I1 row filed by 20261210-2300-app-tests-summary-shape reads 0 at the tip.
- `src` I1: `desc_shape.py census <root>/src` (419 lines printed) `TOTAL FILES=418 ONESPACE=0 I1=58 DESC=2949 DTAB=202 DEND=1233 DMID=455 FILESOUT=133`; `TOTAL FILES=418 ONESPACE=0 I1=50 DESC=3276 DTAB=196 DEND=1238 DMID=454 FILESOUT=133`; `i1.awk` second count 58 and 50 (section 2.5). The 50 are exactly the App.Core 3, App.UnitTests 9 and `Migrations/` 38 of the I1 row "outside App.UiTests" filed by 20261210-2300-app-tests-summary-shape, which discussion D6 trims to them.
- The description-line row filed by 20261210-2300-app-tests-summary-shape ("Bring the `///` description lines outside `<summary>` ...") quotes `src` figures 2949, 455, 202 and 1233 and DungeonMaster.Tests 749 and 139; this session moves the DungeonMaster.Tests and `src` ones, because R6 puts former summary text outside `<summary>` (DESC rises by 327 in DungeonMaster.Tests) and R7 settles App.UiTests' last DMID and DTAB lines: `desc_shape.py census <root>/src/DungeonMaster.Tests` (140 lines printed) reads `TOTAL FILES=139 ONESPACE=0 I1=4 DESC=749 DTAB=104 DEND=364 DMID=139 FILESOUT=27` at the base and `TOTAL FILES=139 ONESPACE=0 I1=0 DESC=1076 DTAB=102 DEND=372 DMID=139 FILESOUT=29` on the predicted copy. Discussion D6 changes no other row; whether Gate 3 restates that row's figures is the orchestrator's to raise.

## 7. Builds

### 7.1 Solution and App.UiTests builds, and the suites

On the predicted copy (scratch, `bin` and `obj` not copied), `dotnet build <copy>/src/DungeonMaster.sln --no-incremental` exited 0 and printed `Build succeeded.`, `    0 Warning(s)` and `    0 Error(s)` (10 `->` lines); `dotnet build <copy>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental` exited 0 and printed the same three lines. App.UiTests is not in `DungeonMaster.sln`. Its tests are not run: they drive the packaged app through Appium, and no task changes a code line (CODEX).

`dotnet test <copy>/src/DungeonMaster.sln --no-build` on the predicted copy (its `docs` copied beside `src` and an empty `.git` directory at the copy root) exited 0 and printed `Passed!  - Failed:     0, Passed:   238, Skipped:     0, Total:   238` for DungeonMaster.App.UnitTests, `Passed!  - Failed:     0, Passed:  1065, Skipped:     0, Total:  1065` for DungeonMaster.Tests and `Passed!  - Failed:     0, Passed:   152, Skipped:     0, Total:   152` for DungeonMaster.App.Tests: the totals of the orchestrator's probe at `52af12f`.

### 7.2 Documentation builds

- `dotnet build <root>/src/DungeonMaster.Tests/DungeonMaster.Tests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: on the base copy and on the predicted copy it exited 0, and `doc_diag.py` printed `CS1591 DungeonMaster.Domain.csproj src 74`, `CS1591 DungeonMaster.Tests.csproj src 968` and `TOTAL LINES=1042 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines; the predicted build printed `521 Warning(s)` and `0 Error(s)`. The orchestrator's probe at `52af12f` printed the same last line.
- `dotnet build <root>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: on the predicted copy exit 0, `24 Warning(s)`, `0 Error(s)`, and `doc_diag.py` printed `CS1591 DungeonMaster.App.UiTests.csproj src 48` and `TOTAL LINES=48 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines (the orchestrator's probe at `52af12f` printed the same last line).

Must-fire control, run by the architect on a scratch copy of the predicted tree (`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig`, `.gitattributes` and `src`; `bin`, `obj` and `TestResults` excluded) with four byte replacements made in Python, the old bytes of each occurring once in its file:

| File | Old bytes | New bytes |
|---|---|---|
| `src/DungeonMaster.Tests/App/Theme/GeometryScaleTests.cs` | `See <see cref="TheGeometryXamlScanReachesAtLeastOneApplicationSource"/>.` | `See <see cref="NoSuchMember"/>.` |
| `src/DungeonMaster.Tests/App/Theme/ThemeSource.cs` | the old bytes of control e of the T3 table in section 5 | the new bytes of that row |
| `src/DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` | `<see cref="DirectParameterBind_OfANaN_IsRefusedByTheProvider"/>; only` | `<see cref="NoSuchMember"/>; only` |
| `src/DungeonMaster.App.UiTests/AppSession.cs` | `parent is not <see cref="SessionDatabaseRoot"/>.` | `parent is not <see cref="NoSuchMember"/>.` |

The first is a cref in a rewritten summary, the second drops a `</para>` from a new `<remarks>`, the third is a cref in moved `<para>` text, the fourth a cref in R7's rebuilt `<exception>` text. The DungeonMaster.Tests documentation build of that copy exited 0, printed `525 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed, among its lines, `CS1570 DungeonMaster.Tests.csproj src 4`, `CS1574 DungeonMaster.Tests.csproj src 4` and `TOTAL LINES=1050 NON1591=8 APPSRC1591=0 APPCS1570=0`. The App.UiTests documentation build of it exited 0, printed `25 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed `CS1574 DungeonMaster.App.UiTests.csproj src 2` and `TOTAL LINES=50 NON1591=2 APPSRC1591=0 APPCS1570=0`, among its lines. So NON1591 fires in both edited projects, on a rewritten summary, on a new `<remarks>`, on moved `<para>` text and on a rebuilt App.UiTests description.

### 7.3 Build concurrency

The toolchain cannot build concurrently in one worktree: every project writes its own `obj/` and `bin/` under `src`, outside every task's `owns`, and the documentation build and the solution build compile the same `obj/Debug/...` outputs (`.sir/lessons.md` line 74 at `52af12f`). So no implementer task builds at all (T1-T6 run Python and `Edit` only); every build is T7's, one at a time, in the order its criteria give, the solution build first and with `--no-incremental`.

## 8. The orchestrator's git evidence

No task runs git (`.sir/lessons.md` line 49 at `52af12f`). Predicted from the base copy against the predicted copy, lines split on LF (CR kept): `git diff --minimal --numstat 52af12f <tip> -- src` in the worktree should print exactly the 64 lines of `numstat-expected.txt` beside this file (added, tab, deleted, tab, path, in byte order of path; totals 1106 added and 1637 deleted), and no added or deleted line that is not a `///` line (a `difflib.SequenceMatcher` diff of the same lines counted 0). For every file the counts are the minimal ones: an exact longest-common-subsequence computation (dynamic programming over the lines between the common prefix and suffix) gave the same added and deleted figures as `difflib` for all 64. The orchestrator may confirm the prediction before the freeze with `git diff --no-index --minimal --numstat` over the architect's base and predicted copies.

At the tip, `MSYS_NO_PATHCONV=1 git -C C:/dm-wt/20261214-1743-dungeonmaster-tests-summary-shape show HEAD:<path> | awk -f C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-1743-dungeonmaster-tests-summary-shape/contracts/i1.awk` should print nothing for each of the five R7 paths (2, 1, 1, 3 and 1 lines at `52af12f`), with section 2.5's fixture run beside it (prints `-:2` and `-:3`).

## 9. Gate 2 decisions

Discussion D3 leaves to this phase every element that cannot reach section 9 form without changing words. Each decision below names its sites by `file:line` at `52af12f` (from `grep -n` over the worktree file, one file at a time; paths under `src/DungeonMaster.Tests` unless named), and its options, the drafted one first. Option figures marked "measured" were run by the architect's predictor with that option on a separate scratch copy of `src/DungeonMaster.Tests`; the others are derived and say so.

- D8, `<para>` blocks inside `<summary>` (R6; 87 elements in 29 files, the `MOVE` and `MOVE-MERGE` lines of section 1.1 that hold `<para>`; per file: `App/AsyncDiscipline/AsyncDisciplineScanner.cs` 2, `App/AsyncDiscipline/AsyncVoidIsSignatureForcedTests.cs` 1, `App/AsyncDiscipline/AsyncVoidUnitsAreGuardedTests.cs` 1, `App/AsyncDiscipline/DiscardedTasksAreAbsentTests.cs` 1, `App/AsyncDiscipline/MapCanvasHandlerChangedIsGuardedTests.cs` 1, `App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs` 1, `App/Theme/ConfirmButtonStateParityTests.cs` 4, `App/Theme/DmThemeKeysResolveTests.cs` 2, `App/Theme/GeometryScaleTests.cs` 13, `App/Theme/IconButtonStyleParityTests.cs` 1, `App/Theme/ImplicitStyleTests.cs` 3, `App/Theme/RepoPathsSourceReaderTests.cs` 1, `App/Theme/RepoPathsTests.cs` 1, `App/Theme/ThemeDictionaryTests.cs` 4, `App/Theme/ThemeHygieneTests.cs` 4, `App/Theme/ThemeSource.cs` 12, `App/Theme/ThemeSourceScanGuardTests.cs` 1, `App/Theme/ThemeSourceTests.cs` 1, `App/Theme/ThemeTokenNotFoundException.cs` 1, `App/Theme/ThemeTokenParityTests.cs` 3, `App/Theme/TokenBindingFixture.cs` 2, `App/Theme/TokenNamingTests.cs` 6, `App/Theme/TokenTypeMatchesTargetPropertyTests.cs` 14, `App/ViewModels/ResultSentinelIsAbsentTests.cs` 1, `App/Views/PlaceVertexOutcomeIsEnsuredTests.cs` 2, `Application/Common/Results/ResultOfTTests.cs` 1, `Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` 1, `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs` 1, `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` 1). 86 of them hold lead text and then only `<para>` blocks to their closer (no text after a `</para>`, none without lead text: the architect's structure scan over the 87); the 87th, `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:12-64`, holds a `<list>` and text before its blocks (D12). Option 1 (drafted): the 20261210-2300-app-tests-summary-shape Gate 2 D8, applied as R6: the lead text stays in the summary, the blocks move into a `<remarks>` directly after `</summary>`, one sentence per two-tab line; DungeonMaster.Tests tip NOTFORM=0 and two-sentence count 0; DOCW unchanged on every file (measured). Option 2: leave the 87 as they are; DungeonMaster.Tests keeps NOTFORM 87 and their wrapped lead lines (derived, not run), the summary row filed by 20261210-0108-summary-shape-batch stays open trimmed to them, route: Gate 3 carries that row. Option 3: drop the `<para>` and `</para>` lines and fold their sentences into the summary: reaches the form with DOCW unchanged, but turns separate notes into summary text, which changes what a tooltip shows first (judgment; not measured).
- D9, the 3 summaries whose blocks or colon sentence would move into a `<remarks>` that already directly follows `</summary>`: `App/Theme/ThemeTokenNotFoundException.cs:3-12` (its `<remarks>` at line 13 holds two text lines, no `<para>`), `App/Theme/TokenTypeMatchesTargetPropertyTests.cs:6-25` (its `<remarks>` at line 26 holds three `<para>` blocks) and `App/Theme/TrueTypeCmapTests.cs:256-259` (its `<remarks>` at line 260 holds the four `<para>` blocks that the colon sentence introduces, D10). Option 1 (drafted): the moved lines go first in the existing `<remarks>`, directly after its opener, its own lines keeping their bytes; one `<remarks>` per member, text order unchanged (DOCW unchanged, measured). Option 2: a second `<remarks>` element directly after `</summary>`, before the existing one: the same census figures (measured: DungeonMaster.Tests `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=842 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`, two-sentence count 0), but two `<remarks>` on one member, which documentation tools are not known to merge (judgment; not measured). Option 3: leave the 3 elements; DungeonMaster.Tests keeps NOTFORM 3 (derived), route: Gate 3 carries a row for them.
- D10, a sentence ending in a colon where a summary must end on a period (R9): `App/Theme/TrueTypeCmapTests.cs:257-258` (`... Four segments, each present for a reason a shifted array would break:`, the summary's last sentence), `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:16` (before a `<list>`, D12) and `App/Theme/ThemeHygieneTests.cs:103` (before the table, D11); and inside moved `<para>` text, `App/Theme/ConfirmButtonStateParityTests.cs:23-24` and `App/Theme/TokenTypeMatchesTargetPropertyTests.cs:187`. Option 1 (drafted): keep every colon (discussion D3; the 20261210-2300-app-tests-summary-shape D10); the summary keeps the sentences before the colon sentence, and the colon sentence moves with what it introduces into the `<remarks>` (into the existing one for `TrueTypeCmapTests.cs`, D9), where its line ends on `:`. Option 2: change each colon to a period so every line ends on one: a punctuation change discussion D3 forbids (DOCW would move), so it needs D3 amended. Option 3: leave the `TrueTypeCmapTests.cs` summary as it is; DungeonMaster.Tests then reads `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=841 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` and the two-sentence count 1 (measured), route: Gate 3 carries a row for it.
- D11, `App/Theme/ThemeHygieneTests.cs:95-114` (the summary of `PendingMigration`): three wrapped sentences, a blank `///` line (102), a colon sentence (103), a blank line (104), two table lines indented two tabs and two spaces (105-106, two of the eight I1 lines), a blank line (107) and three wrapped sentences. Option 1 (drafted): the summary keeps the first three sentences; line 102 is dropped (it would otherwise open the `<remarks>`); everything from line 103 moves into a new `<remarks>`: the colon sentence on its own line, the blank lines 104 and 107 at their base bytes, the two table lines kept one per line with their prefix made exactly two tabs (the I1 fix, R7; the spaces inside each line kept), and the last three sentences one per line; DungeonMaster.Tests NOTFORM 0 and I1 0 (measured). Option 2: leave the element as it is: DungeonMaster.Tests then reads `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=841 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0`, the two-sentence count 4 and I1 2 (measured), which leaves 2 of the 8 I1 lines discussion D2 put in scope; route: Gate 3 carries a row for the element and keeps the two lines in the trimmed I1 row. Option 3: wrap the table in `<code>` so it renders as a table: adds inline tags (DOCW moves), so it needs discussion D3 amended.
- D12, `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:12-64` (the class summary): one sentence (13-15), the colon sentence (16), a `<list type="bullet">` of two items (17-39) whose `<description>` text sits at five tabs, two sentences (40-41), and two `<para>` blocks whose text sits at three tabs (42-63). Option 1 (drafted): the summary keeps the first sentence; from line 16 on everything moves into a new `<remarks>` under R6, tag-only lines at their base bytes and every text run, the `<description>` text included, rebuilt one sentence per two-tab line (rule 408; as R7 of 20261210-2300-app-tests-summary-shape rebuilt App.UiTests' `<description>` text at two tabs while its tag lines kept their bytes). Option 2: the same move, but the `<description>` text keeps its five-tab depth: only DOCX differs from option 1 (derived; not run), and `desc_shape.py` would count those lines DTAB. Option 3: leave the element: DungeonMaster.Tests then reads `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=841 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` and the two-sentence count 9 (measured); route: Gate 3 carries a row for it.
- D13, sentence boundaries R3's regex does not see (R11), all in `<para>` text that D8 moves: a period closing a bold span, `Infrastructure/Async/ConfigureAwaitDisciplineTests.cs:16` (`<b>This test is the only enforcement of the rule that will exist.</b> CA2007 is not ...`), `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:44` (`... <c>IUnitOfWork.CommitAsync</c>.</b> The original form ...`) and `:55` (`<b>NO LONGER REACHABLE.</b> One part ...`); and a period before a sentence that opens on a lowercase path, `App/Theme/GeometryScaleTests.cs:33` (`<c>Padding="</c>. contracts/theme-source.md §3.5 measured ...`) and `App/Theme/ThemeDictionaryTests.cs:493` (`caught it. contracts/theme-source.md section 3.5 measured ...`). Option 1 (drafted): break there too, so each line holds one sentence (rule 411); the five sites are the only ones (a scan of the joined runs of all 367 elements for `[.?!](</[a-z]+>)+\s+[A-Z0-9<("]`, `\.\s+[a-z]`, `[?!]\s+[A-Z0-9<("]` and `[.?!]["')\]]+\s+[A-Z0-9<("]`, read by hand, found these five and no other). Option 2: R3 only, leaving each pair of sentences on one line: no summary instrument sees the difference (they are in `<remarks>`; the same DungeonMaster.Tests census, measured), and the lines hold two sentences each.
- D14, a period-ended fragment that R3 places on a line of its own (R8; as D9 of 20261210-2300-app-tests-summary-shape): `App/Accessibility/FloorExpandToggleTests.cs:214` and `App/Layout/FloorDragHandleTests.cs:336` (`Anti-vacuity.`), `App/Theme/TokenBindingFixture.cs:93` and `App/Theme/TokenTypeMatchesTargetPropertyTests.cs:521` (`MASTER-109.`), `AppCore/OptimisticGhostSequenceTests.cs:7` (`MASTER-166.`), `App/Theme/TokenTypeMatchesTargetPropertyTests.cs:239` (`ALARM ONE for MASTER-100.`), `App/Theme/TokenTypeMatchesTargetPropertyTests.cs:450-451` and `:465-466` (`<c>contracts/anti-vacuity.md</c> section 2.`), `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:80` and `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:145` (`Positive control.`), `App/Theme/TokenNamingTests.cs:9` (`THE RULE, IN ONE SENTENCE.`), `App/Theme/ThemeSource.cs:216` and `:230` (`Ordinal-ascending by path.`), `App/Theme/GeometryScaleTests.cs:1201` (`Null in, null out.`), `AppCore/FloorReorderDropTests.cs:94` (`The success row.`), `AppCore/FloorReorderKeysTests.cs:98` (`The first success row.`), `App/Theme/TokenNamingTests.cs:122` (`Exactly one today.`), and D13's `<b>NO LONGER REACHABLE.</b>`. Option 1 (drafted): each on its own line, as R3 gives. Option 2: keep each on the line of the sentence beside it: the summary lines then hold a boundary, so MIDSENT and the two-sentence count rise by one per summary site (derived), and the rows' checks fail.
- D15, moved text whose base prefix is not two tabs: the three-tab `<para>` text of `Infrastructure/Async/ConfigureAwaitDisciplineTests.cs:10-13` and `:16-20`, `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:18-22` and `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:43-52` and `:55-62`, and D12's five-tab `<description>` text (20-28, 33-36). Option 1 (drafted): every rebuilt text line takes exactly two tabs (rule 408; the form of the 20261210-2300-app-tests-summary-shape D8 moves); `desc_shape.py shape` over the three predicted files prints DTAB=0 on each (measured; section 4.4 freezes the two `Configurations/` files). Option 2: rebuilt lines keep their run's base prefix: only DOCX and DTAB differ (derived; not run), and the `<remarks>` text of three files would sit at three or five tabs where rule 408 says two.

## 10. Not in scope, each with its route

- The 4 `Migrations/` summaries (tip `src` NOTFORM 4): the backlog row filed by 20261210-0108-summary-shape-batch ("Settle the 4 `<summary>` elements in `src/DungeonMaster.Infrastructure/Migrations` ...") holds them, unchanged by this session.
- The other 50 I1 lines (App.Core 3, App.UnitTests 9, `Migrations/` 38): discussion D4; Gate 3 trims the I1 row "outside App.UiTests" filed by 20261210-2300-app-tests-summary-shape to them (discussion D6).
- Description lines outside `<summary>` (the existing `<remarks>` text this session merges into or leaves, such as the wrapped `<para>` text of `App/Theme/TrueTypeCmapTests.cs`'s existing `<remarks>` at 260-278, and every other `<param>`, `<returns>` and `<remarks>`): the description-line row filed by 20261210-2300-app-tests-summary-shape holds them and stays open (discussion D4); its figures move (section 6).
- Running App.UiTests' Appium suite: it is compiled and documentation-built, and no code line changes.
