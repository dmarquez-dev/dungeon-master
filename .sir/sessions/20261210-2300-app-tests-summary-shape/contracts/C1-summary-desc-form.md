# C1: Section 9 form for the App.Tests summaries and the App.UiTests description lines, and the instruments

Session 20261210-2300-app-tests-summary-shape. Frozen at Gate 2. Every figure below was measured by the architect against a byte copy of the worktree `C:/dm-wt/20261210-2300-app-tests-summary-shape` at `02972d6` (named "base"), or on the architect's scratch copy of the tree with section 3's targets applied (named "predicted"), with the command beside it. The architect read no git: the base copy is a byte copy of the worktree's `src` (517 files, bin, obj and TestResults skipped) and six root files (`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig`, `.gitattributes`); a sha256 comparison of every `src` file against the worktree printed `FILES 517 517 ONLYA 0 ONLYB 0 DIFFER 0`, and `summary_shape.py census` over the worktree's `src` equals the same command over the base copy's (`diff` exit 0). The predicted copy differs from the base copy in 38 files (`FILES 517 517 ONLYA 0 ONLYB 0 DIFFER 38`), exactly the `owns` of T1, T2 and T3. Session-relative name: `C1` is this file, in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/`, beside `desc_shape.py` and the ten LF files named in sections 4 and 6. Every rule and instrument here is a rule whose end state is `applied`; none is an operation another task calls.

Gate 2 decided D8 option 1 and D11 option 1, and signed D9, D10 and D12 at option 1 as Assumptions (section 9), the options this contract was written to, so sections 3 to 8 and the LF files stand as measured.

## 1. The rules

Source: dotnet-format section 9, "## 9. XML Documentation Comments": heading at line 403 of this session's `disciplines/test.md`, rules at its lines 408 ("Tag descriptions go on a **new line**, indented with **two tabs** from the `///` marker"), 409 ("All descriptions are complete sentences ending with a period") and 411 ("**Line breaks occur only at sentence boundaries.** Never break a sentence across multiple `///` lines. Each new `///` continuation line begins a new sentence."); the same text at lines 408, 413, 414 and 416 of `disciplines/backend.md` (`grep -n` over each file). Rules R1-R4 and W1 are those of `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-1842-unit-ui-test-summary-shape/contracts/C1-summary-form-unit-ui.md` section 1 (frozen by that session), applied to this session's population.

- R1. Summary form (App.Tests). Three kinds of line in a `<summary>` element, all CRLF-terminated, with no trailing whitespace: the opener `<indent>/// <summary>`, one or more text lines `<indent>///<TAB><TAB><sentence>`, and the closer `<indent>/// </summary>`. `<indent>` is tabs only (none or one here), the same on every line of the element, and is the element's indentation at the base. At the base every one of the 141 rewritten elements has exactly that opener and closer (asserted by the architect's predictor for each element), so only text lines change, except under R6.
- R2. One sentence per text line; the line ends with its sentence's last character (a period, or R9's colon). No line-length limit applies.
- R3. A sentence boundary is a period followed by whitespace and then an uppercase letter, a digit, `<`, `(` or `"` (the regex `\.\s+[A-Z0-9<("]`, that of `summary_shape.py`'s MIDSENT, of `sentence_lines.py` and of `.sir/backlog.md` line 41). The text lines of one element or segment (R7) are joined with one space and broken after every boundary. Checked over every rewritten text: no period is followed by whitespace and a lowercase letter, so no abbreviation (`e.g.`) sits in it; the only other punctuation-then-capital sequences are colons inside two `<c>` spans (`Hosting/MauiHostFixtureTests.cs` base lines 22-24, `<c>XamlParseException: StaticResource not found for key DmStrokeHairline</c>`, and `UiaFocus.cs` base line 14, `<c>unsupported operation: Currently key input source type is not supported</c>`), neither a boundary; and every line that ends on a short token was read (the 19 `///` lines of the two projects' predicted copies ending in a single letter, a digit or an abbreviation, by `grep -ciE '(\b(e\.g|i\.e|etc|vs|no|approx|cf|al|mr|dr|st|fig|sec|ch|v)|\b[A-Za-z]|[0-9])\.$'` over the CR-stripped `///` lines, control `See e.g.`, `One X.`, `At 3.`, `Fine.` printing 3): each ends a sentence. No `///` line in either project ends in a hyphen that splits a word (`grep -cE '///.*[^ ]-[[:space:]]*$'` over both projects' base files printed 0; control `///<TAB><TAB>behaviour-` and `///<TAB><TAB>both -` printed 1).
- R4. Words, punctuation and inline tags are unchanged. The text after `///` and its prefix whitespace on each base text line is kept byte for byte (trailing spaces and tabs dropped; no base text line has any); consecutive lines of one sentence are joined with exactly one space (0x20).
- R5. The App.Tests population: every `<summary>` element that `summary_shape.py census` counts NOTFORM (133 in 30 files), plus every element already in the section 9 shape that holds a text line with a sentence boundary (8 elements, one such line each: MIDSENT=8; 5 of them in the two files with NOTFORM=0, `Views/KeyChordTests.cs` (1) and `Views/ZoomLevelGuardTests.cs` (4)): 141 elements in 32 files. Together they hold all 56 lines of `.sir/backlog.md` line 41's count for App.Tests (`sentence_lines.py count` printed `COUNT 56`). No element needs a word changed (DOCW is unchanged on every file of the predicted copy, section 6).
- R6. The one `<summary>` holding `<para>` blocks, `Graphics/FloorMapDrawableExecutionTests.cs` base lines 6-26 (two `<para>` blocks after a one-sentence summary text): Gate 2 decision D8, option 1. The text before the first `<para>` stays in the `<summary>`, which closes after it; the two `<para>` blocks move, with their `<para>` and `</para>` lines, into a new `<remarks>` placed directly after `</summary>` (the line after the base closer is `public class FloorMapDrawableExecutionTests`, so the class has no `<remarks>` at the base: `grep -c '/// <remarks>'` printed 0); the moved lines take the form `///<TAB><TAB><para>`, one sentence per `///<TAB><TAB>` line, `///<TAB><TAB></para>`, and the element is closed by `/// </remarks>`. That is R6 of the 20261210-1842-unit-ui-test-summary-shape contract (Gate 2 decision D7 there), and the form every `<para>` line of App.Tests already takes: `grep -c "///<TAB><TAB><para>"` (a real tab, `TAB=$(printf '\t')`) over the concatenated `*.cs` files of App.Tests printed 52 at the base, and `grep -c '/// <para>'` printed 0 (control: `///<TAB><TAB><para>`, `/// <para>` and `///<TAB><para>` lines give 1 for the two-tab pattern).
- R7. The App.UiTests population (`.sir/backlog.md` line 44, discussion D4): the 129 lines `^[[:space:]]*/// [^<[:space:]]` counts, all outside `<summary>`, are reflowed with the text they belong to. A description line is a `///` line whose body (the text after `///`, spaces and tabs stripped from both ends) is not empty and is not one tag (`^<[^<>]*>$`, the I1 program's skip rule); a segment is a maximal run of consecutive description lines outside `<summary>`. A segment holding at least one of the 129 lines is in scope and is rebuilt whole under R2-R4: its text lines are joined, broken at every boundary, and each sentence takes `<indent>///<TAB><TAB>`. There are 36 such segments in 26 elements in the 6 files (`<remarks>` text and `<para>`, `<description>`, `<exception>` and `<returns>` text; section 1.1); they hold the 129 lines and 11 further description lines that the I1 program also flags (lines that start with an inline tag, such as `UiaFocus.cs` line 15 `/// <c>GET</c> and <c>POST</c> on ...`, which continue a sentence of a counted line). Tag-only lines (`/// <remarks>`, `/// <para>`, `/// </para>`, `/// <list type="bullet">`, `/// <item>`, `/// <description>`, `/// <exception cref="...">` and their closers) are not description lines and keep their base bytes (Gate 2 decision D11, option 1). Every other segment of the 6 files is untouched: 15 are already in form (two tabs, one sentence per line, each ending in a period) and 3, holding no line of the 129, are left for D12's route (`AppSession.cs` line 142, `/// <returns>Whether all four named files are absent on return.</returns>`; `AppSession.cs` lines 144-145, the `<exception>` text that begins `/// <paramref name="databasePath"/> is null`; `UiaFocus.cs` line 41, `/// <param name="pageSource">A UIA page source document, as the driver returns it.</param>`).
- R8. A period-ended lead-in that is not a full sentence sits on its own line when R3 finds a boundary after it (Gate 2 decision D9, option 1): `MASTER-160.` (`Graphics/FloorMapDrawableDisposalTests.cs` base line 248), `THAT A FLOOR DRAG-AND-DROP REORDER SUCCEEDS.`, `THE MOUSE CURSOR SHAPE.` and `UNITS.` (`FloorSidebarAutomationTests.cs` base lines 26, 38 and 51).
- R9. The one sentence that ends on a colon before a list, `FloorSidebarAutomationTests.cs` base lines 20-21 ("... and two things sit outside it:", followed by `/// </para>` and `/// <list type="bullet">`), keeps its colon, words unchanged (discussion D3): it becomes the line `///<TAB><TAB>Contract C2 section 3 freezes this harness's scope, and two things sit outside it:` (Gate 2 decision D10, option 1). It is the one line of the predicted App.UiTests that `desc_shape.py` counts DEND outside the three segments R7 leaves.
- R10. Nothing else changes: no element already in form other than R5's 8, no other doc element, no non-`///` line, no other file. CRLF terminators throughout; no file gains or loses a BOM (BOM=0 on every line of section 4); LONECR=0 before and after.
- W1. Writing the files (`.sir/lessons.md` lines 20 and 68 at `02972d6`): `Edit` only, never `Write` on an existing file and never `sed -i`; `Edit` strips trailing whitespace from `new_string`, so never end a `new_string` on whitespace and key each edit on text. No target line ends on whitespace. No base doc line of either project holds a backslash-u escape (`grep -c '///.*\\u'` over the concatenated files printed 0) and no file of the 38 holds a lone CR (LONECR=0 on every line of section 4). Non-ASCII text is kept as it stands: the target lines hold U+2014 EM DASH (UTF-8 `E2 80 94`, 25 occurrences across 10 files) and, in `Graphics/FloorMapDrawableExecutionTests.cs`, one U+00A7 SECTION SIGN (`C2 A7`) in `<c>contracts/new-projects.md</c> §3.3` (a Python census of characters above U+007F in the `///` lines of the 38 predicted files).

### 1.1 Why each element is out of form

The predictor (architect scratch `tools/predict.py`, run over the base copy) prints one `CLASS` line per rewritten App.Tests element and per in-scope App.UiTests segment, 177 in all; `awk '{print $1}' | sort | uniq -c` over them printed:

```text
      8 MIDSENT-ONLY
      1 PARA
     36 UI-SEG
     46 WRAP-MANY
     86 WRAP-ONE
```

- WRAP-ONE (86, App.Tests): one sentence wrapped across two or more `///<TAB><TAB>` lines.
- WRAP-MANY (46, App.Tests): several sentences, at least one of them crossing a line break; 44 of them also hold a boundary inside a line.
- PARA (1, App.Tests): the R6 element; its summary sentence and its `<para>` sentences are also wrapped.
- MIDSENT-ONLY (8, App.Tests): already in the section 9 shape, one text line holding two sentences.
- UI-SEG (36, App.UiTests): an R7 segment. 31 hold the one-space prefix, a wrapped sentence and a boundary inside a line; 5 hold the one-space prefix and a wrapped sentence only. `hits44=` sums to 129 and `i1=` to 140 over the 36.

A second reading of the base text, line by line, gave the same classes: every one of the 133 NOTFORM elements has a text line that does not end in a period, none has a text-line prefix other than exactly two tabs or any trailing whitespace, and none holds `<list`, `<item`, `<code>` or `<br` (`grep -cE '<list|<item|<code>|<br|<para>'` over the architect's dump of the 133 printed 2, the R6 element's two `<para>` lines; control `<list type="bullet">` printed 1).

The 177 lines, `kind relpath:first-last ...` (base line numbers; App.Tests paths are relative to `src/DungeonMaster.App.Tests`, App.UiTests paths to `src/DungeonMaster.App.UiTests`; `lines=` text lines, `sentences=` sentences after the rebuild, `midline=` boundaries inside a base line):

```text
WRAP-ONE Behaviors/CanvasLongPressDetectorTests.cs:5-8 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/CanvasLongPressDetectorTests.cs:20-23 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/CanvasLongPressDetectorTests.cs:68-71 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/CanvasLongPressDetectorTests.cs:102-105 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/FakeLongPressTimer.cs:5-8 lines=2 sentences=2 midline=1
WRAP-ONE Behaviors/FakeLongPressTimer.cs:18-21 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/FakeLongPressTimer.cs:43-47 lines=3 sentences=2 midline=1
WRAP-ONE Behaviors/HoverOrLongPressBehaviorTests.cs:7-10 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/HoverOrLongPressBehaviorTests.cs:26-29 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/HoverOrLongPressBehaviorTests.cs:53-57 lines=3 sentences=2 midline=0
WRAP-ONE Behaviors/HoverOrLongPressBehaviorTests.cs:76-79 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/HoverOrLongPressBehaviorTests.cs:100-103 lines=2 sentences=2 midline=1
MIDSENT-ONLY Behaviors/HoverOrLongPressBehaviorTests.cs:132-134 lines=1 sentences=2 midline=1
WRAP-ONE Behaviors/HoverOrLongPressBehaviorTests.cs:149-152 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/HoverOrLongPressBehaviorTests.cs:180-183 lines=2 sentences=2 midline=1
WRAP-MANY Behaviors/HoverOrLongPressBehaviorTests.cs:204-208 lines=3 sentences=2 midline=1
WRAP-ONE Behaviors/HoverOrLongPressBehaviorTests.cs:257-260 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/LongPressTimerTests.cs:7-10 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/LongPressTimerTests.cs:27-30 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/LongPressTimerTests.cs:47-50 lines=2 sentences=2 midline=1
WRAP-ONE Behaviors/LongPressTimerTests.cs:67-70 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/LongPressTimerTests.cs:87-90 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/LongPressTimerTests.cs:101-104 lines=2 sentences=2 midline=1
WRAP-ONE Behaviors/LongPressTimerTests.cs:126-129 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/LongPressTimerTests.cs:141-144 lines=2 sentences=1 midline=0
WRAP-ONE Behaviors/LongPressTimerTests.cs:160-163 lines=2 sentences=1 midline=0
WRAP-MANY Behaviors/LongPressTimerTests.cs:184-187 lines=2 sentences=2 midline=1
WRAP-MANY Behaviors/LongPressTimerTests.cs:190-193 lines=2 sentences=2 midline=1
WRAP-MANY Behaviors/LongPressTimerTests.cs:203-206 lines=2 sentences=2 midline=1
WRAP-MANY Converters/NotNullConverterTests.cs:7-11 lines=3 sentences=2 midline=1
WRAP-MANY Converters/NotNullConverterTests.cs:16-20 lines=3 sentences=2 midline=1
WRAP-ONE Converters/NotNullConverterTests.cs:63-66 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FakeAssetSource.cs:7-10 lines=2 sentences=1 midline=0
WRAP-MANY Graphics/FakeAssetSource.cs:25-28 lines=2 sentences=2 midline=1
WRAP-MANY Graphics/FakeAssetSource.cs:31-34 lines=2 sentences=2 midline=1
MIDSENT-ONLY Graphics/FakeAssetSource.cs:37-39 lines=1 sentences=2 midline=1
WRAP-MANY Graphics/FakeAssetSource.cs:51-54 lines=2 sentences=2 midline=1
WRAP-MANY Graphics/FakeAssetSource.cs:69-72 lines=2 sentences=2 midline=1
WRAP-ONE Graphics/FakeAssetSource.cs:100-103 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableAreaAlphaTests.cs:33-36 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableAreaAlphaTests.cs:47-50 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableAreaAlphaTests.cs:61-64 lines=2 sentences=1 midline=0
WRAP-MANY Graphics/FloorMapDrawableAreaAlphaTests.cs:75-80 lines=4 sentences=2 midline=1
WRAP-ONE Graphics/FloorMapDrawableAreaAlphaTests.cs:91-94 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:9-12 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:57-60 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:78-81 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:121-124 lines=2 sentences=1 midline=0
WRAP-MANY Graphics/FloorMapDrawableDisposalTests.cs:133-137 lines=3 sentences=2 midline=1
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:156-159 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:176-179 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:197-200 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:216-219 lines=2 sentences=1 midline=0
WRAP-MANY Graphics/FloorMapDrawableDisposalTests.cs:247-252 lines=4 sentences=3 midline=2
WRAP-MANY Graphics/FloorMapDrawableDisposalTests.cs:270-273 lines=2 sentences=2 midline=1
WRAP-MANY Graphics/FloorMapDrawableDisposalTests.cs:286-290 lines=3 sentences=2 midline=1
WRAP-ONE Graphics/FloorMapDrawableDisposalTests.cs:302-305 lines=2 sentences=1 midline=0
PARA Graphics/FloorMapDrawableExecutionTests.cs:6-26 lines=2 sentences=1 paras=2
WRAP-MANY Graphics/FloorMapDrawableExecutionTests.cs:29-33 lines=3 sentences=2 midline=1
WRAP-ONE Graphics/FloorMapDrawableGeometryTests.cs:22-27 lines=4 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableGeometryTests.cs:61-64 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableGeometryTests.cs:83-86 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableGeometryTests.cs:118-121 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableStateTests.cs:44-47 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableStateTests.cs:55-58 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableStateTests.cs:106-109 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableStateTests.cs:144-147 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/FloorMapDrawableStateTests.cs:180-183 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/MapTestScene.cs:54-57 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/MapTestScene.cs:112-115 lines=2 sentences=1 midline=0
WRAP-ONE Graphics/RecordingCanvas.cs:6-9 lines=2 sentences=1 midline=0
MIDSENT-ONLY Graphics/RecordingCanvas.cs:21-23 lines=1 sentences=2 midline=1
WRAP-MANY Graphics/RecordingCanvas.cs:26-30 lines=3 sentences=2 midline=1
WRAP-ONE Graphics/RecordingImage.cs:17-20 lines=2 sentences=1 midline=0
WRAP-MANY Graphics/RecordingImage.cs:23-26 lines=2 sentences=2 midline=1
WRAP-MANY Graphics/RecordingImage.cs:29-32 lines=2 sentences=2 midline=1
WRAP-ONE Graphics/ShippedPackKindsTests.cs:7-11 lines=3 sentences=1 midline=0
WRAP-ONE Graphics/ShippedPackKindsTests.cs:31-35 lines=3 sentences=1 midline=0
WRAP-ONE Graphics/ShippedPackKindsTests.cs:60-63 lines=2 sentences=1 midline=0
WRAP-ONE Hosting/HandledExceptionsRecorderTests.cs:3-6 lines=2 sentences=1 midline=0
WRAP-MANY Hosting/HandledExceptionsRecorderTests.cs:24-27 lines=2 sentences=2 midline=1
WRAP-MANY Hosting/HandledExceptionsRecorderTests.cs:30-37 lines=6 sentences=2 midline=1
WRAP-MANY Hosting/MauiHostCollection.cs:3-6 lines=2 sentences=2 midline=1
WRAP-MANY Hosting/MauiHostFixture.cs:9-13 lines=3 sentences=2 midline=0
WRAP-MANY Hosting/MauiHostFixture.cs:54-57 lines=2 sentences=2 midline=1
WRAP-MANY Hosting/MauiHostFixture.cs:67-72 lines=4 sentences=2 midline=1
WRAP-ONE Hosting/MauiHostFixture.cs:119-122 lines=2 sentences=1 midline=0
WRAP-MANY Hosting/MauiHostFixtureTests.cs:8-14 lines=5 sentences=2 midline=1
WRAP-MANY Hosting/MauiHostFixtureTests.cs:18-25 lines=6 sentences=2 midline=1
WRAP-ONE Hosting/MauiHostFixtureTests.cs:36-39 lines=2 sentences=1 midline=0
WRAP-MANY Hosting/MauiHostFixtureTests.cs:50-54 lines=3 sentences=2 midline=1
WRAP-MANY Hosting/MauiHostFixtureTests.cs:65-69 lines=3 sentences=2 midline=1
WRAP-ONE Interop/CapturedSubscriptionTests.cs:5-8 lines=2 sentences=1 midline=0
WRAP-MANY Interop/CapturedSubscriptionTests.cs:20-24 lines=3 sentences=2 midline=1
WRAP-MANY Interop/CapturedSubscriptionTests.cs:68-71 lines=2 sentences=2 midline=1
WRAP-ONE Interop/CapturedSubscriptionTests.cs:89-93 lines=3 sentences=1 midline=0
WRAP-ONE Interop/CapturedSubscriptionTests.cs:118-121 lines=2 sentences=1 midline=0
WRAP-MANY Views/DrawSessionResultGuardTests.cs:6-10 lines=3 sentences=2 midline=1
WRAP-MANY Views/DrawSessionResultGuardTests.cs:19-24 lines=4 sentences=2 midline=1
WRAP-ONE Views/DrawSessionResultGuardTests.cs:35-38 lines=2 sentences=1 midline=0
WRAP-ONE Views/DrawSessionResultGuardTests.cs:49-52 lines=2 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageFloorListTests.cs:11-15 lines=3 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageFloorListTests.cs:41-45 lines=3 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageFloorListTests.cs:85-88 lines=2 sentences=1 midline=0
WRAP-MANY Views/DungeonDetailPageFloorListTests.cs:114-117 lines=2 sentences=2 midline=1
WRAP-ONE Views/DungeonDetailPageFloorListTests.cs:183-186 lines=2 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageFloorListTests.cs:207-210 lines=2 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageFloorListTests.cs:233-236 lines=2 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageFloorListTests.cs:259-262 lines=2 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageTeardownTests.cs:7-10 lines=2 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageTeardownTests.cs:27-30 lines=2 sentences=1 midline=0
WRAP-ONE Views/DungeonDetailPageTeardownTests.cs:56-59 lines=2 sentences=1 midline=0
WRAP-MANY Views/DungeonDetailPageTeardownTests.cs:77-81 lines=3 sentences=2 midline=1
WRAP-ONE Views/FloorDragIndicatorPageTests.cs:11-15 lines=3 sentences=1 midline=0
WRAP-ONE Views/FloorDragIndicatorPageTests.cs:45-48 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorDragIndicatorPageTests.cs:65-68 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorDragIndicatorPageTests.cs:93-96 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorDragIndicatorPageTests.cs:126-129 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorDragIndicatorPageTests.cs:152-155 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorDragIndicatorPageTests.cs:176-179 lines=2 sentences=1 midline=0
WRAP-MANY Views/FloorReorderCommandArgsTests.cs:19-27 lines=7 sentences=2 midline=1
WRAP-ONE Views/FloorReorderCommandArgsTests.cs:54-58 lines=3 sentences=1 midline=0
WRAP-ONE Views/FloorReorderDropRoundTripTests.cs:9-15 lines=5 sentences=1 midline=0
WRAP-MANY Views/FloorReorderDropRoundTripTests.cs:46-50 lines=3 sentences=2 midline=1
WRAP-ONE Views/FloorReorderDropRoundTripTests.cs:74-77 lines=2 sentences=1 midline=0
WRAP-MANY Views/FloorReorderDropRoundTripTests.cs:98-104 lines=5 sentences=2 midline=1
WRAP-ONE Views/FloorSidebarItemKeyboardFocusTests.cs:6-11 lines=4 sentences=1 midline=0
WRAP-ONE Views/FloorSidebarItemKeyboardFocusTests.cs:19-22 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorSidebarItemKeyboardFocusTests.cs:41-44 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorSidebarItemNameToolTipTests.cs:8-11 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorSidebarItemSelectionTests.cs:11-16 lines=4 sentences=1 midline=0
WRAP-ONE Views/FloorSidebarItemSelectionTests.cs:44-47 lines=2 sentences=1 midline=0
WRAP-ONE Views/FloorSidebarItemSelectionTests.cs:65-68 lines=2 sentences=1 midline=0
MIDSENT-ONLY Views/KeyChordTests.cs:6-8 lines=1 sentences=2 midline=1
WRAP-MANY Views/StartSessionButtonTests.cs:9-14 lines=4 sentences=2 midline=1
WRAP-ONE Views/StartSessionButtonTests.cs:130-133 lines=2 sentences=1 midline=0
WRAP-ONE Views/StartSessionButtonTests.cs:153-157 lines=3 sentences=1 midline=0
MIDSENT-ONLY Views/ZoomLevelGuardTests.cs:5-7 lines=1 sentences=2 midline=1
MIDSENT-ONLY Views/ZoomLevelGuardTests.cs:15-17 lines=1 sentences=2 midline=1
MIDSENT-ONLY Views/ZoomLevelGuardTests.cs:26-28 lines=1 sentences=2 midline=1
MIDSENT-ONLY Views/ZoomLevelGuardTests.cs:37-39 lines=1 sentences=2 midline=1
UI-SEG AppSession.cs:19-21 lines=3 hits44=3 i1=3 sentences=2 midline=1
UI-SEG AppSession.cs:28-29 lines=2 hits44=2 i1=2 sentences=2 midline=1
UI-SEG AppSession.cs:43-47 lines=5 hits44=5 i1=5 sentences=3 midline=2
UI-SEG AppSession.cs:105-107 lines=3 hits44=3 i1=3 sentences=2 midline=1
UI-SEG AppSession.cs:110-111 lines=2 hits44=1 i1=2 sentences=1 midline=0
UI-SEG AppSession.cs:132-135 lines=4 hits44=3 i1=4 sentences=3 midline=2
UI-SEG AppSession.cs:138-139 lines=2 hits44=1 i1=2 sentences=1 midline=0
UI-SEG AppSession.cs:239-242 lines=4 hits44=3 i1=4 sentences=2 midline=1
UI-SEG AppSession.cs:244-246 lines=3 hits44=2 i1=3 sentences=2 midline=1
UI-SEG AppSession.cs:306-308 lines=3 hits44=3 i1=3 sentences=2 midline=1
UI-SEG AppSession.cs:345-348 lines=4 hits44=4 i1=4 sentences=2 midline=1
UI-SEG AppSession.cs:360-363 lines=4 hits44=4 i1=4 sentences=2 midline=1
UI-SEG AppSession.cs:372-374 lines=3 hits44=3 i1=3 sentences=2 midline=1
UI-SEG AppSession.cs:410-413 lines=4 hits44=3 i1=4 sentences=2 midline=1
UI-SEG AppSession.cs:430-431 lines=2 hits44=2 i1=2 sentences=1 midline=0
UI-SEG AppSessionDatabaseTests.cs:13-16 lines=4 hits44=4 i1=4 sentences=2 midline=1
UI-SEG DungeonListPageInteractionTests.cs:12-13 lines=2 hits44=2 i1=2 sentences=2 midline=1
UI-SEG DungeonListPageInteractionTests.cs:16-21 lines=6 hits44=6 i1=6 sentences=3 midline=2
UI-SEG FloorSidebarAutomationTests.cs:16-17 lines=2 hits44=2 i1=2 sentences=2 midline=1
UI-SEG FloorSidebarAutomationTests.cs:20-21 lines=2 hits44=2 i1=2 sentences=2 midline=1
UI-SEG FloorSidebarAutomationTests.cs:26-33 lines=8 hits44=8 i1=8 sentences=4 midline=3
UI-SEG FloorSidebarAutomationTests.cs:38-40 lines=3 hits44=2 i1=3 sentences=3 midline=2
UI-SEG FloorSidebarAutomationTests.cs:45-48 lines=4 hits44=4 i1=4 sentences=2 midline=1
UI-SEG FloorSidebarAutomationTests.cs:51-59 lines=9 hits44=9 i1=9 sentences=5 midline=3
UI-SEG FloorSidebarAutomationTests.cs:187-194 lines=8 hits44=8 i1=8 sentences=5 midline=4
UI-SEG FloorSidebarAutomationTests.cs:202-204 lines=3 hits44=3 i1=3 sentences=2 midline=1
UI-SEG FloorSidebarAutomationTests.cs:338-342 lines=5 hits44=5 i1=5 sentences=3 midline=2
UI-SEG FloorSidebarAutomationTests.cs:378-383 lines=6 hits44=6 i1=6 sentences=3 midline=1
UI-SEG FloorSidebarAutomationTests.cs:413-416 lines=4 hits44=4 i1=4 sentences=2 midline=1
UI-SEG FloorSidebarAutomationTests.cs:451-453 lines=3 hits44=3 i1=3 sentences=1 midline=0
UI-SEG UiTestEnvironment.cs:10-12 lines=3 hits44=3 i1=3 sentences=2 midline=1
UI-SEG UiTestEnvironment.cs:59-61 lines=3 hits44=3 i1=3 sentences=2 midline=1
UI-SEG UiTestEnvironment.cs:97-100 lines=4 hits44=4 i1=4 sentences=2 midline=1
UI-SEG UiaFocus.cs:11-16 lines=6 hits44=3 i1=6 sentences=2 midline=1
UI-SEG UiaFocus.cs:19-23 lines=5 hits44=4 i1=5 sentences=3 midline=2
UI-SEG UiaFocus.cs:43-44 lines=2 hits44=2 i1=2 sentences=1 midline=0
```

## 2. The instruments

All are cited by absolute path, used unchanged, read no git, and run against a root or log given as an argument. Three are frozen by earlier sessions; `desc_shape.py` is this session's and is frozen with this file.

### 2.1 Summary form and fingerprints: `summary_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py <mode> ...` (modes `selftest`, `census <root>`, `shape <root> <relative path>...`); its docstring defines every field. SUMBLOCKS counts elements matching `^(\t*)/// <summary>\r\n(?:\1///\t\t\S[^\r\n]*\.\r\n)+\1/// </summary>\r\n`, NOTFORM = SUMMARIES - SUMBLOCKS, MIDSENT counts text lines of SUMBLOCKS elements holding a boundary, XMLBAD counts `///` runs that do not parse as XML, DOCW hashes the doc text with all whitespace and the six tags `<summary> </summary> <remarks> </remarks> <para> </para>` removed, CODE and CODEX hash the non-`///` lines (CODEX exactly), DOCX hashes every `///` line exactly (CR excluded), and LF, CR, LONECR and BOM are byte counts. `shape` and `census` print one line per file and then a `TOTAL FILES=...` line; a `shape` over one file prints exactly two lines. It is the only source for an out-of-form `<summary>` count (`.sir/lessons.md` line 77). Its DOCX covers every `///` line of a file, so it also fingerprints App.UiTests' description lines exactly.

Measured: `selftest` printed `SELFTEST PASS=29 FAIL=0` as its last line.

### 2.2 Line 41's count: `sentence_lines.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py count <root>` implements `.sir/backlog.md` line 41's definition word for word (CRLF bytes split on CRLF; lines strictly between a line whose text after its leading tabs is exactly `/// <summary>` and the next whose text after its leading tabs is exactly `/// </summary>`; the regex `\.\s+[A-Z0-9<("]`; directories named `bin` and `obj` skipped), and its fixtures are the row's two controls (`///<TAB><TAB>One. Two.` 1, `///<TAB><TAB>Small (e.g. the sidebar) ones.` 0). It prints one line per hit and then `COUNT <n>`. Measured: `selftest` printed `SELFTEST PASS=6 FAIL=0`; `count` printed `COUNT 56` for `src/DungeonMaster.App.Tests` (discussion.md's 56) and `COUNT 381` for `src` at the base, `COUNT 0` and `COUNT 325` on the predicted copy. Per folder of App.Tests at the base: Behaviors 11, Converters 2, Graphics 19 (T1, 32), Hosting 9, Interop 2, Views 13 (T2, 24), ViewModels 0; every folder 0 on the predicted copy.

### 2.3 Description lines outside `<summary>`: `desc_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py <mode> ...` (modes `selftest`, `census <root>`, `shape <root> <relative path>...`, the same shape of output as `summary_shape.py`). Its docstring defines each field; in short:

- ONESPACE: lines matching `^[ \t]*/// [^<\s]`, `.sir/backlog.md` line 44's predicate (every element).
- I1: the I1 program of section 5 of `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261105-0106-core-two-row-sweep/contracts/C1-measurement.md` (every element).
- DESC: description lines (R7) outside `<summary>`; DTAB: DESC lines whose prefix is not exactly two tabs; DEND: DESC lines whose body does not end in `.`; DMID: DESC lines holding a boundary.

Measured: `selftest` printed 30 `PASS` lines and `SELFTEST PASS=30 FAIL=0`. Its fixtures carry the row's three controls (a tab then `/// Text.` counts 1, a tab then `/// <summary>` counts 0, a tab then `///`, two tabs and `Text.` counts 0), the I1 program's own fixture (counts 2), and for each field a case that must count and a near-miss that must not (a one-space line starting with a tag: ONESPACE 0 and I1 1; three tabs: I1 0 and DTAB 1; `e.g. the`: DMID 0; a tag-only line and summary text: DESC 0; a single-line `<returns>`: DTAB 1 and DEND 1, split into three lines: DEND 0).

Second counts, each by a command that shares no code with it, over the base copy of App.UiTests: ONESPACE=129 equals `cat <root>/*.cs | grep -E '^[[:space:]]*/// [^<[:space:]]' | wc -l` (129, and per file 42, 4, 0, 0, 0, 8, 56, 10, 9 by `grep -cE` in name order, the figures of discussion.md and line 44); I1=144 equals the I1 awk program run once per file (`awk -f i1.awk <file>`, 144 lines: AppSession.cs 51, AppSessionDatabaseTests.cs 4, DungeonListPageInteractionTests.cs 8, FloorSidebarAutomationTests.cs 57, UiTestEnvironment.cs 10, UiaFocus.cs 14; the program's fixture printed lines 2 and 3 only); over the base copy of `src`, I1=198 equals the awk program's 198 lines in 17 files.

Fitness:

- DOCW (`summary_shape.py`) is blind to a lost or added space and to a re-wrap; the exact-target check (DOCX against the expected file) is what proves R4 (controls c of T1, T2 and T3).
- DOCX excludes CR, so a lost CR is seen by CR=LF (and by NOTFORM inside a summary), not DOCX (controls d).
- NOTFORM and DMID do not see a tag-only line moved to two tabs, the reading D11 rejects; only DOCX does (T3 control g).
- MIDSENT and `sentence_lines.py` see two sentences re-joined on one summary line (T1 control f, T2 control e); DMID sees it outside a summary (T3 control f, D9's rejected option 2).

### 2.4 Documentation build: `doc_diag.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/doc_diag.py <build log>`. NON1591 counts every C# diagnostic line whose code is not CS1591, from any project, so it sees a broken cref (CS1574) or malformed doc XML (CS1570) in App.Tests and App.UiTests. Section 7.2 measures that it fires in both.

### 2.5 D4's comparison: the I1 program over App.UiTests

Discussion D4 asks whether the I1 figure for App.UiTests equals the 129 lines. It does not: 144 at the base (section 2.3), 15 more than the 129, and every one of the 129 is among the 144 (`comm -23` of the two sorted `file:line` lists printed nothing). The 15, all lines that start with `<` and so escape line 44's predicate: 11 sit inside R7's in-scope segments and are rewritten with them (`AppSession.cs` 110, 134, 139, 241, 245, 412; `FloorSidebarAutomationTests.cs` 39; `UiaFocus.cs` 13, 14, 15, 20); 4 sit in the three segments R7 leaves (`AppSession.cs` 142, 144, 145; `UiaFocus.cs` 41). So the predicted App.UiTests carries I1=4, and those 4 lines are routed by Gate 2 decision D12: option 1, Gate 3 carries a row (section 10); option 2 widens the population to them.

## 3. Targets

The base text lines of each element and the lines they become, generated from the architect's predicted copy by a line diff against the base copy (Python `difflib.SequenceMatcher`, no junk heuristic, on the CRLF-split text; `-` base line, `+` target line; `<TAB>` is one tab byte; every line is CRLF-terminated). Line numbers are 1-based: base lines at `02972d6`, target lines in the predicted file. Lines that do not move are not repeated; in the R6 hunks the `</summary>` and `<remarks>` lines appear as `+` lines where they are inserted and the base `</summary>` line becomes `</remarks>`. Totals: T1 82 hunks, 184 base lines to 116; T2 62 hunks, 163 base lines to 86; T3 36 hunks, 140 base lines to 82. Where an implementer reads a rule differently from this listing, the listing is the frozen reading and the difference is an escalation, not a local choice.

### 3.1 T1: App.Tests Behaviors, Converters and Graphics

#### `DungeonMaster.App.Tests/Behaviors/CanvasLongPressDetectorTests.cs`

Base lines 6-7 become target lines 6:

```text
- ///<TAB><TAB>Drives the canvas press lifecycle through an injected <c>FakeLongPressTimer</c>, so the
- ///<TAB><TAB>long-press decision is observable without a wall clock and without an application host.
+ ///<TAB><TAB>Drives the canvas press lifecycle through an injected <c>FakeLongPressTimer</c>, so the long-press decision is observable without a wall clock and without an application host.
```

Base lines 21-22 become target lines 20:

```text
- <TAB>///<TAB><TAB>A press held past the delay raises <c>LongPressed</c> exactly once, on the thread that
- <TAB>///<TAB><TAB>made the delay elapse.
+ <TAB>///<TAB><TAB>A press held past the delay raises <c>LongPressed</c> exactly once, on the thread that made the delay elapse.
```

Base lines 69-70 become target lines 67:

```text
- <TAB>///<TAB><TAB>The released-press guard is the pressed flag, not merely the stopped timer: a tick that
- <TAB>///<TAB><TAB>reaches the detector after a release still raises nothing.
+ <TAB>///<TAB><TAB>The released-press guard is the pressed flag, not merely the stopped timer: a tick that reaches the detector after a release still raises nothing.
```

Base lines 103-104 become target lines 100:

```text
- <TAB>///<TAB><TAB>Disposing the detector stops and disposes the timer it owns, and a tick afterwards raises
- <TAB>///<TAB><TAB>nothing.
+ <TAB>///<TAB><TAB>Disposing the detector stops and disposes the timer it owns, and a tick afterwards raises nothing.
```

4 hunks, 8 base lines to 4.

#### `DungeonMaster.App.Tests/Behaviors/FakeLongPressTimer.cs`

Base lines 6-7 become target lines 6-7:

```text
- ///<TAB><TAB>A hand-driven <see cref="ILongPressTimer"/>. Nothing here sleeps or waits: a test calls
- ///<TAB><TAB><see cref="Tick"/> to make the delay elapse, on the calling thread.
+ ///<TAB><TAB>A hand-driven <see cref="ILongPressTimer"/>.
+ ///<TAB><TAB>Nothing here sleeps or waits: a test calls <see cref="Tick"/> to make the delay elapse, on the calling thread.
```

Base lines 19-20 become target lines 19:

```text
- <TAB>///<TAB><TAB>Gets a value indicating whether a delay is pending - that is, whether a
- <TAB>///<TAB><TAB><see cref="Tick"/> would raise <see cref="Elapsed"/>.
+ <TAB>///<TAB><TAB>Gets a value indicating whether a delay is pending - that is, whether a <see cref="Tick"/> would raise <see cref="Elapsed"/>.
```

Base lines 44-46 become target lines 43-44:

```text
- <TAB>///<TAB><TAB>Raises <see cref="ILongPressTimer.Elapsed"/> on the calling thread if the timer is
- <TAB>///<TAB><TAB>running, and clears <see cref="IsRunning"/>. A no-op if it is not running - which is how
- <TAB>///<TAB><TAB>a test asserts that a cancelled press produced nothing.
+ <TAB>///<TAB><TAB>Raises <see cref="ILongPressTimer.Elapsed"/> on the calling thread if the timer is running, and clears <see cref="IsRunning"/>.
+ <TAB>///<TAB><TAB>A no-op if it is not running - which is how a test asserts that a cancelled press produced nothing.
```

3 hunks, 7 base lines to 5.

#### `DungeonMaster.App.Tests/Behaviors/HoverOrLongPressBehaviorTests.cs`

Base lines 8-9 become target lines 8:

```text
- ///<TAB><TAB>Pins the teardown UIKIT-003 / MASTER-006 records: every gesture recogniser the behavior adds
- ///<TAB><TAB>is taken back out of the view when the behavior detaches.
+ ///<TAB><TAB>Pins the teardown UIKIT-003 / MASTER-006 records: every gesture recogniser the behavior adds is taken back out of the view when the behavior detaches.
```

Base lines 27-28 become target lines 26:

```text
- <TAB>///<TAB><TAB>Attaching adds exactly the pointer and the pan recogniser, and detaching removes both -
- <TAB>///<TAB><TAB>leaving nothing of the behavior behind in the view's collection to keep it alive.
+ <TAB>///<TAB><TAB>Attaching adds exactly the pointer and the pan recogniser, and detaching removes both - leaving nothing of the behavior behind in the view's collection to keep it alive.
```

Base lines 55-56 become target lines 53:

```text
- <TAB>///<TAB><TAB>UIKIT-003 names this consequence directly: a re-attach adds a second pan recogniser on top
- <TAB>///<TAB><TAB>of the first, and both would arm the long-press timer for one gesture.
+ <TAB>///<TAB><TAB>UIKIT-003 names this consequence directly: a re-attach adds a second pan recogniser on top of the first, and both would arm the long-press timer for one gesture.
```

Base lines 77-78 become target lines 74:

```text
- <TAB>///<TAB><TAB>Detaching disposes the timer the attach created, so a behavior that outlives its view does
- <TAB>///<TAB><TAB>not keep a dispatcher timer armed behind it.
+ <TAB>///<TAB><TAB>Detaching disposes the timer the attach created, so a behavior that outlives its view does not keep a dispatcher timer armed behind it.
```

Base lines 101-102 become target lines 97-98:

```text
- ///<TAB><TAB>Drives the real pan lifecycle through the attached recogniser and pins what the long-press
- ///<TAB><TAB>timer does at each step. This is MASTER-062's behavior half.
+ ///<TAB><TAB>Drives the real pan lifecycle through the attached recogniser and pins what the long-press timer does at each step.
+ ///<TAB><TAB>This is MASTER-062's behavior half.
```

Base lines 133 become target lines 129-130:

```text
- <TAB>///<TAB><TAB>A press beginning arms the delay. Without this the long press could never fire at all.
+ <TAB>///<TAB><TAB>A press beginning arms the delay.
+ <TAB>///<TAB><TAB>Without this the long press could never fire at all.
```

Base lines 150-151 become target lines 147:

```text
- <TAB>///<TAB><TAB>A press held past the delay raises <c>LongPressed</c> exactly once, on the thread that
- <TAB>///<TAB><TAB>started the delay - no marshalling hop, and no repeat.
+ <TAB>///<TAB><TAB>A press held past the delay raises <c>LongPressed</c> exactly once, on the thread that started the delay - no marshalling hop, and no repeat.
```

Base lines 181-182 become target lines 177-178:

```text
- <TAB>///<TAB><TAB>A press released before the delay elapses raises nothing. This is the user-visible bug the
- <TAB>///<TAB><TAB>guard exists to prevent: a long-press menu for a tap the user already finished.
+ <TAB>///<TAB><TAB>A press released before the delay elapses raises nothing.
+ <TAB>///<TAB><TAB>This is the user-visible bug the guard exists to prevent: a long-press menu for a tap the user already finished.
```

Base lines 205-207 become target lines 201-202:

```text
- <TAB>///<TAB><TAB>The released-press guard holds even for a tick the stop could not cancel - the case a
- <TAB>///<TAB><TAB>cancellation race would produce. The delay is re-armed after the release to stand in for a
- <TAB>///<TAB><TAB>tick already in flight; the behavior must still raise nothing, because the press is over.
+ <TAB>///<TAB><TAB>The released-press guard holds even for a tick the stop could not cancel - the case a cancellation race would produce.
+ <TAB>///<TAB><TAB>The delay is re-armed after the release to stand in for a tick already in flight; the behavior must still raise nothing, because the press is over.
```

Base lines 258-259 become target lines 253:

```text
- <TAB>///<TAB><TAB>Attaches a behavior over <paramref name="timer"/> to a fresh <c>BoxView</c> and hands back
- <TAB>///<TAB><TAB>the view, the attached pan recogniser as its gesture controller, and the behavior.
+ <TAB>///<TAB><TAB>Attaches a behavior over <paramref name="timer"/> to a fresh <c>BoxView</c> and hands back the view, the attached pan recogniser as its gesture controller, and the behavior.
```

10 hunks, 20 base lines to 14.

#### `DungeonMaster.App.Tests/Behaviors/LongPressTimerTests.cs`

Base lines 8-9 become target lines 8:

```text
- ///<TAB><TAB>Pins every guarantee and every error case the <c>ILongPressTimer</c> contract states, through
- ///<TAB><TAB>the test double its consumers share.
+ ///<TAB><TAB>Pins every guarantee and every error case the <c>ILongPressTimer</c> contract states, through the test double its consumers share.
```

Base lines 28-29 become target lines 27:

```text
- <TAB>///<TAB><TAB>One-shot: a single <c>Start</c> yields at most one <c>Elapsed</c>, however many times the
- <TAB>///<TAB><TAB>delay is driven afterwards.
+ <TAB>///<TAB><TAB>One-shot: a single <c>Start</c> yields at most one <c>Elapsed</c>, however many times the delay is driven afterwards.
```

Base lines 48-49 become target lines 46-47:

```text
- <TAB>///<TAB><TAB>A press released before the delay elapses must not fire. This is the whole point of the
- <TAB>///<TAB><TAB>abstraction for its consumers.
+ <TAB>///<TAB><TAB>A press released before the delay elapses must not fire.
+ <TAB>///<TAB><TAB>This is the whole point of the abstraction for its consumers.
```

Base lines 68-69 become target lines 66:

```text
- <TAB>///<TAB><TAB>A <c>Start</c> while running replaces the pending delay rather than queueing beside it,
- <TAB>///<TAB><TAB>so two starts still yield exactly one <c>Elapsed</c> - only the last start can elapse.
+ <TAB>///<TAB><TAB>A <c>Start</c> while running replaces the pending delay rather than queueing beside it, so two starts still yield exactly one <c>Elapsed</c> - only the last start can elapse.
```

Base lines 88-89 become target lines 85:

```text
- <TAB>///<TAB><TAB>Starting a disposed timer is a consumer bug - a behavior or detector arming a press after
- <TAB>///<TAB><TAB>its own teardown - and surfaces rather than silently doing nothing.
+ <TAB>///<TAB><TAB>Starting a disposed timer is a consumer bug - a behavior or detector arming a press after its own teardown - and surfaces rather than silently doing nothing.
```

Base lines 102-103 become target lines 98-99:

```text
- <TAB>///<TAB><TAB>Stopping a disposed timer is not a bug: a teardown path that stops before it disposes, or
- <TAB>///<TAB><TAB>twice, is ordinary. It is a no-op and does not throw.
+ <TAB>///<TAB><TAB>Stopping a disposed timer is not a bug: a teardown path that stops before it disposes, or twice, is ordinary.
+ <TAB>///<TAB><TAB>It is a no-op and does not throw.
```

Base lines 127-128 become target lines 123:

```text
- <TAB>///<TAB><TAB>A negative delay is rejected at the call, naming the parameter, rather than becoming a
- <TAB>///<TAB><TAB>delay that never elapses.
+ <TAB>///<TAB><TAB>A negative delay is rejected at the call, naming the parameter, rather than becoming a delay that never elapses.
```

Base lines 142-143 become target lines 137:

```text
- <TAB>///<TAB><TAB>A subscriber that throws must not be swallowed: the timer is not an error boundary, and a
- <TAB>///<TAB><TAB>handler failing silently would hide a broken long-press gesture entirely.
+ <TAB>///<TAB><TAB>A subscriber that throws must not be swallowed: the timer is not an error boundary, and a handler failing silently would hide a broken long-press gesture entirely.
```

Base lines 161-162 become target lines 155:

```text
- ///<TAB><TAB>Pins the one guarantee of <see cref="DispatcherLongPressTimer"/> that only a real dispatcher
- ///<TAB><TAB>can show: the tick arrives on the thread that started the delay.
+ ///<TAB><TAB>Pins the one guarantee of <see cref="DispatcherLongPressTimer"/> that only a real dispatcher can show: the tick arrives on the thread that started the delay.
```

Base lines 185-186 become target lines 178-179:

```text
- <TAB>///<TAB><TAB>How long the fact waits for the tick before failing. Wall-clock only as a failure bound:
- <TAB>///<TAB><TAB>the fact completes as soon as the handler runs, and never sleeps for a fixed duration.
+ <TAB>///<TAB><TAB>How long the fact waits for the tick before failing.
+ <TAB>///<TAB><TAB>Wall-clock only as a failure bound: the fact completes as soon as the handler runs, and never sleeps for a fixed duration.
```

Base lines 191-192 become target lines 184-185:

```text
- <TAB>///<TAB><TAB>A null dispatcher is rejected at construction, naming the parameter. No host is needed to
- <TAB>///<TAB><TAB>reach this: the guard runs before anything MAUI-typed is touched.
+ <TAB>///<TAB><TAB>A null dispatcher is rejected at construction, naming the parameter.
+ <TAB>///<TAB><TAB>No host is needed to reach this: the guard runs before anything MAUI-typed is touched.
```

Base lines 204-205 become target lines 197-198:

```text
- <TAB>///<TAB><TAB>The tick is delivered on the thread that called <c>Start</c>. Both thread ids are captured
- <TAB>///<TAB><TAB>at the moments that matter - one at the start call, one inside the handler - and compared.
+ <TAB>///<TAB><TAB>The tick is delivered on the thread that called <c>Start</c>.
+ <TAB>///<TAB><TAB>Both thread ids are captured at the moments that matter - one at the start call, one inside the handler - and compared.
```

12 hunks, 24 base lines to 17.

#### `DungeonMaster.App.Tests/Converters/NotNullConverterTests.cs`

Base lines 8-10 become target lines 8-9:

```text
- ///<TAB><TAB>Executes <see cref="NotNullConverter"/> directly. The converter is a plain class with no
- ///<TAB><TAB>MAUI application host behind it, so it can be constructed and called here (MASTER-007,
- ///<TAB><TAB>MASTER-034).
+ ///<TAB><TAB>Executes <see cref="NotNullConverter"/> directly.
+ ///<TAB><TAB>The converter is a plain class with no MAUI application host behind it, so it can be constructed and called here (MASTER-007, MASTER-034).
```

Base lines 17-19 become target lines 16-17:

```text
- <TAB>///<TAB><TAB>The sentinel the binding engine supplies for a path that did not resolve is a non-null
- <TAB>///<TAB><TAB>object, so a bare null check reports it as present. It must convert to
- <TAB>///<TAB><TAB><see langword="false"/>.
+ <TAB>///<TAB><TAB>The sentinel the binding engine supplies for a path that did not resolve is a non-null object, so a bare null check reports it as present.
+ <TAB>///<TAB><TAB>It must convert to <see langword="false"/>.
```

Base lines 64-65 become target lines 62:

```text
- <TAB>///<TAB><TAB>Back-conversion is inert rather than throwing, so a <c>TwoWay</c> binding attached by
- <TAB>///<TAB><TAB>mistake is a no-op instead of a UI-thread exception.
+ <TAB>///<TAB><TAB>Back-conversion is inert rather than throwing, so a <c>TwoWay</c> binding attached by mistake is a no-op instead of a UI-thread exception.
```

3 hunks, 8 base lines to 5.

#### `DungeonMaster.App.Tests/Graphics/FakeAssetSource.cs`

Base lines 8-9 become target lines 8:

```text
- ///<TAB><TAB>Stands in for the app package that <c>FloorMapDrawable</c> loads object images from: it opens
- ///<TAB><TAB>the streams and decodes them, and it can be told to fail either half for one named kind.
+ ///<TAB><TAB>Stands in for the app package that <c>FloorMapDrawable</c> loads object images from: it opens the streams and decodes them, and it can be told to fail either half for one named kind.
```

Base lines 26-27 become target lines 25-26:

```text
- <TAB>///<TAB><TAB>The kind whose stream cannot be opened at all, or null for none. Stands for an asset
- <TAB>///<TAB><TAB>missing from the pack.
+ <TAB>///<TAB><TAB>The kind whose stream cannot be opened at all, or null for none.
+ <TAB>///<TAB><TAB>Stands for an asset missing from the pack.
```

Base lines 32-33 become target lines 31-32:

```text
- <TAB>///<TAB><TAB>The kind whose stream decodes successfully and then throws when it is closed, or null for
- <TAB>///<TAB><TAB>none. This is MASTER-160's trigger, and the only one.
+ <TAB>///<TAB><TAB>The kind whose stream decodes successfully and then throws when it is closed, or null for none.
+ <TAB>///<TAB><TAB>This is MASTER-160's trigger, and the only one.
```

Base lines 38 become target lines 37-38:

```text
- <TAB>///<TAB><TAB>Opens the stream for one asset path. Wired to the drawable's <c>streamSource</c> seam.
+ <TAB>///<TAB><TAB>Opens the stream for one asset path.
+ <TAB>///<TAB><TAB>Wired to the drawable's <c>streamSource</c> seam.
```

Base lines 52-53 become target lines 52-53:

```text
- <TAB>///<TAB><TAB>Decodes an open stream into a recording image. Wired to the drawable's
- <TAB>///<TAB><TAB><c>imageFactory</c> seam.
+ <TAB>///<TAB><TAB>Decodes an open stream into a recording image.
+ <TAB>///<TAB><TAB>Wired to the drawable's <c>imageFactory</c> seam.
```

Base lines 70-71 become target lines 70-71:

```text
- <TAB>///<TAB><TAB>The asset path this source uses for a kind. Its shape does not matter to anything under
- <TAB>///<TAB><TAB>test; only that kind and path map onto each other one to one.
+ <TAB>///<TAB><TAB>The asset path this source uses for a kind.
+ <TAB>///<TAB><TAB>Its shape does not matter to anything under test; only that kind and path map onto each other one to one.
```

Base lines 101-102 become target lines 101:

```text
- ///<TAB><TAB>Points <see cref="ObjectAssetCatalogue"/> at a chosen set of kinds for the duration of one
- ///<TAB><TAB>fact, and puts back whatever was there before.
+ ///<TAB><TAB>Points <see cref="ObjectAssetCatalogue"/> at a chosen set of kinds for the duration of one fact, and puts back whatever was there before.
```

7 hunks, 13 base lines to 12.

#### `DungeonMaster.App.Tests/Graphics/FloorMapDrawableAreaAlphaTests.cs`

Base lines 34-35 become target lines 34:

```text
- <TAB>///<TAB><TAB>With neither an area hovered nor one focused, no area is singled out and every area
- <TAB>///<TAB><TAB>renders at full opacity — the view-mode rule when <c>HoveredAreaId</c> is null.
+ <TAB>///<TAB><TAB>With neither an area hovered nor one focused, no area is singled out and every area renders at full opacity — the view-mode rule when <c>HoveredAreaId</c> is null.
```

Base lines 48-49 become target lines 47:

```text
- <TAB>///<TAB><TAB>With an area hovered and none focused, the hovered area renders at full opacity and the
- <TAB>///<TAB><TAB>rest render dimmed — the view-mode rule when <c>HoveredAreaId</c> is set.
+ <TAB>///<TAB><TAB>With an area hovered and none focused, the hovered area renders at full opacity and the rest render dimmed — the view-mode rule when <c>HoveredAreaId</c> is set.
```

Base lines 62-63 become target lines 60:

```text
- <TAB>///<TAB><TAB>With an area focused and none hovered, the focused area renders at full opacity and the
- <TAB>///<TAB><TAB>rest render dimmed — the edit-mode rule when <c>HoveredAreaId</c> is null.
+ <TAB>///<TAB><TAB>With an area focused and none hovered, the focused area renders at full opacity and the rest render dimmed — the edit-mode rule when <c>HoveredAreaId</c> is null.
```

Base lines 76-79 become target lines 73-74:

```text
- <TAB>///<TAB><TAB>With one area hovered and a DIFFERENT one focused, the hovered area wins: it renders at
- <TAB>///<TAB><TAB>full opacity and the focused area renders dimmed — the edit-mode rule when
- <TAB>///<TAB><TAB><c>HoveredAreaId</c> is set. This is the case the two old loops disagreed about most
- <TAB>///<TAB><TAB>visibly, and the one a naive collapse gets wrong.
+ <TAB>///<TAB><TAB>With one area hovered and a DIFFERENT one focused, the hovered area wins: it renders at full opacity and the focused area renders dimmed — the edit-mode rule when <c>HoveredAreaId</c> is set.
+ <TAB>///<TAB><TAB>This is the case the two old loops disagreed about most visibly, and the one a naive collapse gets wrong.
```

Base lines 92-93 become target lines 87:

```text
- <TAB>///<TAB><TAB>A ghost area — an outline drawn but not yet persisted — always renders at full opacity,
- <TAB>///<TAB><TAB>whatever is hovered or focused, and is drawn after the floor's own areas.
+ <TAB>///<TAB><TAB>A ghost area — an outline drawn but not yet persisted — always renders at full opacity, whatever is hovered or focused, and is drawn after the floor's own areas.
```

5 hunks, 12 base lines to 6.

#### `DungeonMaster.App.Tests/Graphics/FloorMapDrawableDisposalTests.cs`

Base lines 10-11 become target lines 10:

```text
- ///<TAB><TAB>Pins the lifetime of the object images <see cref="FloorMapDrawable"/> decodes and owns:
- ///<TAB><TAB>who releases them, when, and what happens to a handle whose load fails half way.
+ ///<TAB><TAB>Pins the lifetime of the object images <see cref="FloorMapDrawable"/> decodes and owns: who releases them, when, and what happens to a handle whose load fails half way.
```

Base lines 58-59 become target lines 57:

```text
- <TAB>///<TAB><TAB>A floor carrying one placed object of a kind the fake pack declares, so the draw path
- <TAB>///<TAB><TAB>reaches the image cache rather than only the grid.
+ <TAB>///<TAB><TAB>A floor carrying one placed object of a kind the fake pack declares, so the draw path reaches the image cache rather than only the grid.
```

Base lines 79-80 become target lines 77:

```text
- <TAB>///<TAB><TAB>A null palette source is rejected by name, so a caller that forgot one is told which
- <TAB>///<TAB><TAB>argument it forgot.
+ <TAB>///<TAB><TAB>A null palette source is rejected by name, so a caller that forgot one is told which argument it forgot.
```

Base lines 122-123 become target lines 119:

```text
- <TAB>///<TAB><TAB>A drawable that has not been disposed says so, which is the signal the owning page's
- <TAB>///<TAB><TAB>teardown fact reads.
+ <TAB>///<TAB><TAB>A drawable that has not been disposed says so, which is the signal the owning page's teardown fact reads.
```

Base lines 134-136 become target lines 130-131:

```text
- <TAB>///<TAB><TAB>Disposing the drawable releases EVERY image it decoded, including the kinds no frame ever
- <TAB>///<TAB><TAB>drew, and reports itself disposed. Preload fills one entry per kind the pack declares,
- <TAB>///<TAB><TAB>not one per kind drawn, so the never-drawn ones are the bulk of what leaked.
+ <TAB>///<TAB><TAB>Disposing the drawable releases EVERY image it decoded, including the kinds no frame ever drew, and reports itself disposed.
+ <TAB>///<TAB><TAB>Preload fills one entry per kind the pack declares, not one per kind drawn, so the never-drawn ones are the bulk of what leaked.
```

Base lines 157-158 become target lines 152:

```text
- <TAB>///<TAB><TAB>A second Dispose releases nothing further and does not throw, so a page torn down twice
- <TAB>///<TAB><TAB>cannot double-release a native handle.
+ <TAB>///<TAB><TAB>A second Dispose releases nothing further and does not throw, so a page torn down twice cannot double-release a native handle.
```

Base lines 177-178 become target lines 171:

```text
- <TAB>///<TAB><TAB>One image failing to release does not strand the others, and the failure does not reach
- <TAB>///<TAB><TAB>the caller: teardown has nowhere to report it and one dead handle must not cost the rest.
+ <TAB>///<TAB><TAB>One image failing to release does not strand the others, and the failure does not reach the caller: teardown has nowhere to report it and one dead handle must not cost the rest.
```

Base lines 198-199 become target lines 191:

```text
- <TAB>///<TAB><TAB>Clearing the cache on a pack change releases each cached image but leaves the drawable
- <TAB>///<TAB><TAB>alive, because the next pack's images are about to be loaded into it.
+ <TAB>///<TAB><TAB>Clearing the cache on a pack change releases each cached image but leaves the drawable alive, because the next pack's images are about to be loaded into it.
```

Base lines 217-218 become target lines 209:

```text
- <TAB>///<TAB><TAB>A preload after a cache clear loads every kind again, which is what a pack change is: the
- <TAB>///<TAB><TAB>clear released the old images and left an empty cache to refill.
+ <TAB>///<TAB><TAB>A preload after a cache clear loads every kind again, which is what a pack change is: the clear released the old images and left an empty cache to refill.
```

Base lines 248-251 become target lines 239-241:

```text
- <TAB>///<TAB><TAB>MASTER-160. When a stream throws as it is closed, after it has already handed back a
- <TAB>///<TAB><TAB>decoded image, that image is released before the entry becomes null — so no live handle
- <TAB>///<TAB><TAB>is ever overwritten. The later Dispose finds nothing to release for that kind, which is
- <TAB>///<TAB><TAB>how a fact can tell "released and dropped" from "still held".
+ <TAB>///<TAB><TAB>MASTER-160.
+ <TAB>///<TAB><TAB>When a stream throws as it is closed, after it has already handed back a decoded image, that image is released before the entry becomes null — so no live handle is ever overwritten.
+ <TAB>///<TAB><TAB>The later Dispose finds nothing to release for that kind, which is how a fact can tell "released and dropped" from "still held".
```

Base lines 271-272 become target lines 261-262:

```text
- <TAB>///<TAB><TAB>A kind whose asset cannot be opened at all costs only that kind: every other kind the
- <TAB>///<TAB><TAB>pack declares still loads. The shipped pack declares 29 kinds, so 28 load.
+ <TAB>///<TAB><TAB>A kind whose asset cannot be opened at all costs only that kind: every other kind the pack declares still loads.
+ <TAB>///<TAB><TAB>The shipped pack declares 29 kinds, so 28 load.
```

Base lines 287-289 become target lines 277-278:

```text
- <TAB>///<TAB><TAB>A preload after teardown loads nothing and does not throw. The framework can drive a
- <TAB>///<TAB><TAB>drawable after the page that owned it is gone, and an ObjectDisposedException there would
- <TAB>///<TAB><TAB>turn a leak into a crash.
+ <TAB>///<TAB><TAB>A preload after teardown loads nothing and does not throw.
+ <TAB>///<TAB><TAB>The framework can drive a drawable after the page that owned it is gone, and an ObjectDisposedException there would turn a leak into a crash.
```

Base lines 303-304 become target lines 292:

```text
- <TAB>///<TAB><TAB>A frame drawn after teardown paints the missing-object placeholder rather than throwing
- <TAB>///<TAB><TAB>or reaching for a released handle, for the same reason.
+ <TAB>///<TAB><TAB>A frame drawn after teardown paints the missing-object placeholder rather than throwing or reaching for a released handle, for the same reason.
```

13 hunks, 30 base lines to 18.

#### `DungeonMaster.App.Tests/Graphics/FloorMapDrawableExecutionTests.cs`

Base lines 7-8 become target lines 7-9:

```text
- ///<TAB><TAB>Proves that a type declared in the <c>DungeonMaster.App</c> assembly can be CONSTRUCTED and
- ///<TAB><TAB>EXECUTED by a test, rather than asserted about as source text.
+ ///<TAB><TAB>Proves that a type declared in the <c>DungeonMaster.App</c> assembly can be CONSTRUCTED and EXECUTED by a test, rather than asserted about as source text.
+ /// </summary>
+ /// <remarks>
```

Base lines 11-16 become target lines 12-13:

```text
- ///<TAB><TAB>Everything under <c>src/DungeonMaster.Tests/App/</c> reads App source off disk with a regular
- ///<TAB><TAB>expression, because <c>DungeonMaster.Tests</c> targets <c>net10.0</c> and cannot reference a
- ///<TAB><TAB>MAUI project. <see cref="FloorMapDrawable"/> is a real subject for that proof and not a
- ///<TAB><TAB>contrivance: it implements <see cref="IDrawable"/> and its signature names
- ///<TAB><TAB><see cref="PointF"/>, so this file cannot compile unless MAUI types are genuinely resolvable
- ///<TAB><TAB>here.
+ ///<TAB><TAB>Everything under <c>src/DungeonMaster.Tests/App/</c> reads App source off disk with a regular expression, because <c>DungeonMaster.Tests</c> targets <c>net10.0</c> and cannot reference a MAUI project.
+ ///<TAB><TAB><see cref="FloorMapDrawable"/> is a real subject for that proof and not a contrivance: it implements <see cref="IDrawable"/> and its signature names <see cref="PointF"/>, so this file cannot compile unless MAUI types are genuinely resolvable here.
```

Base lines 19-24 become target lines 16-18:

```text
- ///<TAB><TAB><c>ScreenToCanvas</c> is chosen because it is the MAUI-typed half of the drawable that needs
- ///<TAB><TAB>no application host. Per <c>contracts/new-projects.md</c> §3.3 these tests run OUTSIDE a MAUI
- ///<TAB><TAB>host — <c>MauiProgram.CreateMauiApp()</c> is never called, there is no
- ///<TAB><TAB><c>Application.Current</c> and no handler registry — so anything deriving from
- ///<TAB><TAB><c>ContentView</c>, <c>ContentPage</c> or <c>Shell</c> is out of reach. Whether that half can
- ///<TAB><TAB>be reached at all is Session 6's question and is not answered here.
+ ///<TAB><TAB><c>ScreenToCanvas</c> is chosen because it is the MAUI-typed half of the drawable that needs no application host.
+ ///<TAB><TAB>Per <c>contracts/new-projects.md</c> §3.3 these tests run OUTSIDE a MAUI host — <c>MauiProgram.CreateMauiApp()</c> is never called, there is no <c>Application.Current</c> and no handler registry — so anything deriving from <c>ContentView</c>, <c>ContentPage</c> or <c>Shell</c> is out of reach.
+ ///<TAB><TAB>Whether that half can be reached at all is Session 6's question and is not answered here.
```

Base lines 26 become target lines 20:

```text
- /// </summary>
+ /// </remarks>
```

Base lines 30-32 become target lines 24-25:

```text
- <TAB>///<TAB><TAB>Inverts the pan-and-zoom transform: a screen point is shifted by the pan offset and then
- <TAB>///<TAB><TAB>divided by the zoom level. With a pan of (10, 20) and a zoom of 2, the screen point
- <TAB>///<TAB><TAB>(50, 80) is the canvas point (20, 30).
+ <TAB>///<TAB><TAB>Inverts the pan-and-zoom transform: a screen point is shifted by the pan offset and then divided by the zoom level.
+ <TAB>///<TAB><TAB>With a pan of (10, 20) and a zoom of 2, the screen point (50, 80) is the canvas point (20, 30).
```

5 hunks, 18 base lines to 11.

#### `DungeonMaster.App.Tests/Graphics/FloorMapDrawableGeometryTests.cs`

Base lines 23-26 become target lines 23:

```text
- <TAB>///<TAB><TAB>An area carrying a pending move offset is painted at exactly the pixels
- <TAB>///<TAB><TAB><see cref="TileCoordinateHelper.ToPixel"/> reports for each of its tile points shifted
- <TAB>///<TAB><TAB>by that offset — start point first, because the outline is closed and begins at the last
- <TAB>///<TAB><TAB>segment's end.
+ <TAB>///<TAB><TAB>An area carrying a pending move offset is painted at exactly the pixels <see cref="TileCoordinateHelper.ToPixel"/> reports for each of its tile points shifted by that offset — start point first, because the outline is closed and begins at the last segment's end.
```

Base lines 62-63 become target lines 59:

```text
- <TAB>///<TAB><TAB>The live drag delta is added on top of the pending offset, so an area being dragged after
- <TAB>///<TAB><TAB>an earlier committed move is painted at the sum of the two.
+ <TAB>///<TAB><TAB>The live drag delta is added on top of the pending offset, so an area being dragged after an earlier committed move is painted at the sum of the two.
```

Base lines 84-85 become target lines 80:

```text
- <TAB>///<TAB><TAB>A cubic Bezier segment's two control points are offset as well as its end point, so a
- <TAB>///<TAB><TAB>curved outline keeps its shape when the area is moved rather than distorting.
+ <TAB>///<TAB><TAB>A cubic Bezier segment's two control points are offset as well as its end point, so a curved outline keeps its shape when the area is moved rather than distorting.
```

Base lines 119-120 become target lines 114:

```text
- <TAB>///<TAB><TAB>An area with no offset at all is painted exactly where its own tile points are, so the
- <TAB>///<TAB><TAB>offset arithmetic cannot shift an unmoved area.
+ <TAB>///<TAB><TAB>An area with no offset at all is painted exactly where its own tile points are, so the offset arithmetic cannot shift an unmoved area.
```

4 hunks, 10 base lines to 4.

#### `DungeonMaster.App.Tests/Graphics/FloorMapDrawableStateTests.cs`

Base lines 45-46 become target lines 45:

```text
- <TAB>///<TAB><TAB>Recording a pending move offset asks for a redraw, because the area it names now paints
- <TAB>///<TAB><TAB>somewhere else.
+ <TAB>///<TAB><TAB>Recording a pending move offset asks for a redraw, because the area it names now paints somewhere else.
```

Base lines 56-57 become target lines 55:

```text
- <TAB>///<TAB><TAB>Dropping the pending move offsets asks for a redraw, because every area they named
- <TAB>///<TAB><TAB>snaps back to the position the floor reports.
+ <TAB>///<TAB><TAB>Dropping the pending move offsets asks for a redraw, because every area they named snaps back to the position the floor reports.
```

Base lines 107-108 become target lines 105:

```text
- <TAB>///<TAB><TAB>The vertices handed to <c>SetInProgressVertices</c> are the ones the next frame paints,
- <TAB>///<TAB><TAB>and a later call replaces them rather than appending to them.
+ <TAB>///<TAB><TAB>The vertices handed to <c>SetInProgressVertices</c> are the ones the next frame paints, and a later call replaces them rather than appending to them.
```

Base lines 145-146 become target lines 142:

```text
- <TAB>///<TAB><TAB>Clearing the ghost areas leaves nothing for the next frame to paint, so an optimistic
- <TAB>///<TAB><TAB>outline does not survive the reload that replaced it with a real area.
+ <TAB>///<TAB><TAB>Clearing the ghost areas leaves nothing for the next frame to paint, so an optimistic outline does not survive the reload that replaced it with a real area.
```

Base lines 181-182 become target lines 177:

```text
- <TAB>///<TAB><TAB>A drawable constructed without a palette source is rejected rather than failing on the
- <TAB>///<TAB><TAB>first frame, so the fault is reported where the mistake was made.
+ <TAB>///<TAB><TAB>A drawable constructed without a palette source is rejected rather than failing on the first frame, so the fault is reported where the mistake was made.
```

5 hunks, 10 base lines to 5.

#### `DungeonMaster.App.Tests/Graphics/MapTestScene.cs`

Base lines 55-56 become target lines 55:

```text
- <TAB>///<TAB><TAB>A square outline of four line segments whose top-left corner is at
- <TAB>///<TAB><TAB>(<paramref name="col"/>, <paramref name="row"/>).
+ <TAB>///<TAB><TAB>A square outline of four line segments whose top-left corner is at (<paramref name="col"/>, <paramref name="row"/>).
```

Base lines 113-114 become target lines 112:

```text
- <TAB>///<TAB><TAB>A floor big enough to stand in for a real one in an allocation measurement: twenty
- <TAB>///<TAB><TAB>areas of twelve segments each, two of them curved, plus six placed objects.
+ <TAB>///<TAB><TAB>A floor big enough to stand in for a real one in an allocation measurement: twenty areas of twelve segments each, two of them curved, plus six placed objects.
```

2 hunks, 4 base lines to 2.

#### `DungeonMaster.App.Tests/Graphics/RecordingCanvas.cs`

Base lines 7-8 become target lines 7:

```text
- ///<TAB><TAB>A no-op <see cref="ICanvas"/> that records only what the map facts assert about, and that
- ///<TAB><TAB>can be told to record nothing at all.
+ ///<TAB><TAB>A no-op <see cref="ICanvas"/> that records only what the map facts assert about, and that can be told to record nothing at all.
```

Base lines 22 become target lines 21-22:

```text
- <TAB>///<TAB><TAB>Whether to record. False makes every member a true no-op, for allocation measurement.
+ <TAB>///<TAB><TAB>Whether to record.
+ <TAB>///<TAB><TAB>False makes every member a true no-op, for allocation measurement.
```

Base lines 27-29 become target lines 27-28:

```text
- <TAB>///<TAB><TAB>The stroke colour in force at each <see cref="DrawPath"/> call, in call order. The map
- <TAB>///<TAB><TAB>draws one path per area and one per ghost outline, so this is the per-area alpha the
- <TAB>///<TAB><TAB>frame actually painted.
+ <TAB>///<TAB><TAB>The stroke colour in force at each <see cref="DrawPath"/> call, in call order.
+ <TAB>///<TAB><TAB>The map draws one path per area and one per ghost outline, so this is the per-area alpha the frame actually painted.
```

3 hunks, 6 base lines to 5.

#### `DungeonMaster.App.Tests/Graphics/RecordingImage.cs`

Base lines 18-19 become target lines 18:

```text
- <TAB>///<TAB><TAB>The label this image was created under, so a fact can say WHICH image was disposed
- <TAB>///<TAB><TAB>rather than only how many were.
+ <TAB>///<TAB><TAB>The label this image was created under, so a fact can say WHICH image was disposed rather than only how many were.
```

Base lines 24-25 become target lines 23-24:

```text
- <TAB>///<TAB><TAB>How many times <see cref="Dispose"/> has been called. A fact asserts 1 for a released
- <TAB>///<TAB><TAB>handle and 0 for a stranded one; more than 1 would be a double release.
+ <TAB>///<TAB><TAB>How many times <see cref="Dispose"/> has been called.
+ <TAB>///<TAB><TAB>A fact asserts 1 for a released handle and 0 for a stranded one; more than 1 would be a double release.
```

Base lines 30-31 become target lines 29-30:

```text
- <TAB>///<TAB><TAB>Whether <see cref="Dispose"/> should throw. Set on one image to prove that a failing
- <TAB>///<TAB><TAB>native release does not strand the remaining handles.
+ <TAB>///<TAB><TAB>Whether <see cref="Dispose"/> should throw.
+ <TAB>///<TAB><TAB>Set on one image to prove that a failing native release does not strand the remaining handles.
```

3 hunks, 6 base lines to 5.

#### `DungeonMaster.App.Tests/Graphics/ShippedPackKindsTests.cs`

Base lines 8-10 become target lines 8:

```text
- ///<TAB><TAB>Holds <see cref="ObjectCatalogueScope.ShippedPackKinds"/> to the pack manifest the app ships,
- ///<TAB><TAB>so that a kind added to or removed from either side reddens a fact instead of leaving the
- ///<TAB><TAB>disposal facts exercising a catalogue the running app no longer loads.
+ ///<TAB><TAB>Holds <see cref="ObjectCatalogueScope.ShippedPackKinds"/> to the pack manifest the app ships, so that a kind added to or removed from either side reddens a fact instead of leaving the disposal facts exercising a catalogue the running app no longer loads.
```

Base lines 32-34 become target lines 30:

```text
- <TAB>///<TAB><TAB>The kinds the shipped pack's <c>pack.json</c> lists under <c>objects[].kind</c> are
- <TAB>///<TAB><TAB>exactly the kinds of <see cref="ObjectCatalogueScope.ShippedPackKinds"/>, compared as
- <TAB>///<TAB><TAB>multisets: order is ignored, a repeat on either side counts.
+ <TAB>///<TAB><TAB>The kinds the shipped pack's <c>pack.json</c> lists under <c>objects[].kind</c> are exactly the kinds of <see cref="ObjectCatalogueScope.ShippedPackKinds"/>, compared as multisets: order is ignored, a repeat on either side counts.
```

Base lines 61-62 become target lines 57:

```text
- <TAB>///<TAB><TAB>The members of <paramref name="left"/> left over after removing one occurrence for each
- <TAB>///<TAB><TAB>member of <paramref name="right"/>, in <paramref name="left"/>'s order.
+ <TAB>///<TAB><TAB>The members of <paramref name="left"/> left over after removing one occurrence for each member of <paramref name="right"/>, in <paramref name="left"/>'s order.
```

3 hunks, 8 base lines to 3.

82 hunks, 184 base lines to 116.

### 3.2 T2: App.Tests Hosting, Interop and Views

#### `DungeonMaster.App.Tests/Hosting/HandledExceptionsRecorderTests.cs`

Base lines 4-5 become target lines 4:

```text
- ///<TAB><TAB>Proves that <see cref="MauiHostFixture.HandledExceptions"/> records an exception raised on
- ///<TAB><TAB>the WinUI dispatcher, and that the host keeps serving work after it.
+ ///<TAB><TAB>Proves that <see cref="MauiHostFixture.HandledExceptions"/> records an exception raised on the WinUI dispatcher, and that the host keeps serving work after it.
```

Base lines 25-26 become target lines 24-25:

```text
- <TAB>///<TAB><TAB>How long the fact waits for its exception to be recorded before failing. Wall-clock only
- <TAB>///<TAB><TAB>as a failure bound: the wait ends as soon as the recorder grows.
+ <TAB>///<TAB><TAB>How long the fact waits for its exception to be recorded before failing.
+ <TAB>///<TAB><TAB>Wall-clock only as a failure bound: the wait ends as soon as the recorder grows.
```

Base lines 31-36 become target lines 30-31:

```text
- <TAB>///<TAB><TAB>An exception thrown from a <c>Microsoft.UI.Xaml.DispatcherTimer</c> <c>Tick</c> handler is
- <TAB>///<TAB><TAB>recorded in <see cref="MauiHostFixture.HandledExceptions"/> exactly once, as the exception
- <TAB>///<TAB><TAB>that was thrown, and the host still runs work dispatched through
- <TAB>///<TAB><TAB><see cref="MauiHostFixture.Invoke{T}(Func{T})"/> afterwards. Deleting the fixture's
- <TAB>///<TAB><TAB><c>Enqueue</c> turns this fact red; deleting its <c>args.Handled = true</c> crashes the
- <TAB>///<TAB><TAB>test host.
+ <TAB>///<TAB><TAB>An exception thrown from a <c>Microsoft.UI.Xaml.DispatcherTimer</c> <c>Tick</c> handler is recorded in <see cref="MauiHostFixture.HandledExceptions"/> exactly once, as the exception that was thrown, and the host still runs work dispatched through <see cref="MauiHostFixture.Invoke{T}(Func{T})"/> afterwards.
+ <TAB>///<TAB><TAB>Deleting the fixture's <c>Enqueue</c> turns this fact red; deleting its <c>args.Handled = true</c> crashes the test host.
```

3 hunks, 10 base lines to 5.

#### `DungeonMaster.App.Tests/Hosting/MauiHostCollection.cs`

Base lines 4-5 become target lines 4-5:

```text
- ///<TAB><TAB>The one xunit collection every host-requiring test class joins. Membership is what
- ///<TAB><TAB>serialises those classes against the single dispatcher.
+ ///<TAB><TAB>The one xunit collection every host-requiring test class joins.
+ ///<TAB><TAB>Membership is what serialises those classes against the single dispatcher.
```

1 hunks, 2 base lines to 2.

#### `DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs`

Base lines 10-11 become target lines 10:

```text
- ///<TAB><TAB>Starts the real application entry point - <c>DungeonMaster.App.WinUI.App</c> - on a
- ///<TAB><TAB>background STA thread once per test process, and marshals work onto its WinUI dispatcher.
+ ///<TAB><TAB>Starts the real application entry point - <c>DungeonMaster.App.WinUI.App</c> - on a background STA thread once per test process, and marshals work onto its WinUI dispatcher.
```

Base lines 55-56 become target lines 54-55:

```text
- <TAB>///<TAB><TAB>Zero until the one permitted host has been constructed. <c>Microsoft.UI.Xaml.Application.Start</c>
- <TAB>///<TAB><TAB>may be called once per process, so this is never reset - not even by <see cref="Dispose"/>.
+ <TAB>///<TAB><TAB>Zero until the one permitted host has been constructed.
+ <TAB>///<TAB><TAB><c>Microsoft.UI.Xaml.Application.Start</c> may be called once per process, so this is never reset - not even by <see cref="Dispose"/>.
```

Base lines 68-71 become target lines 67-68:

```text
- <TAB>///<TAB><TAB>Starts the host and blocks until <c>Microsoft.Maui.Controls.Application.Current</c> is
- <TAB>///<TAB><TAB>available or <see cref="StartupTimeout"/> elapses. A startup that does not complete is
- <TAB>///<TAB><TAB>reported from <see cref="Invoke(Action)"/> and <see cref="Resolve{TService}"/> rather
- <TAB>///<TAB><TAB>than from here, so the failure reaches the test that needed the host.
+ <TAB>///<TAB><TAB>Starts the host and blocks until <c>Microsoft.Maui.Controls.Application.Current</c> is available or <see cref="StartupTimeout"/> elapses.
+ <TAB>///<TAB><TAB>A startup that does not complete is reported from <see cref="Invoke(Action)"/> and <see cref="Resolve{TService}"/> rather than from here, so the failure reaches the test that needed the host.
```

Base lines 120-121 become target lines 117:

```text
- <TAB>///<TAB><TAB>Every exception this fixture marked <c>Handled</c> on the WinUI dispatcher, in the order
- <TAB>///<TAB><TAB>they were raised, startup included.
+ <TAB>///<TAB><TAB>Every exception this fixture marked <c>Handled</c> on the WinUI dispatcher, in the order they were raised, startup included.
```

4 hunks, 10 base lines to 6.

#### `DungeonMaster.App.Tests/Hosting/MauiHostFixtureTests.cs`

Base lines 9-13 become target lines 9-10:

```text
- ///<TAB><TAB>Proves the application host is genuinely up, by behaviour rather than by inspection. Every
- ///<TAB><TAB>assertion here is something that fails without a started WinUI application: anything
- ///<TAB><TAB>deriving from <c>Microsoft.Maui.Controls.Element</c> cannot be constructed without one, and
- ///<TAB><TAB>a XAML <c>StaticResource</c> lookup needs the application's merged resource dictionaries
- ///<TAB><TAB>(spike-host-report.md, sections 2b, 2c and 3).
+ ///<TAB><TAB>Proves the application host is genuinely up, by behaviour rather than by inspection.
+ ///<TAB><TAB>Every assertion here is something that fails without a started WinUI application: anything deriving from <c>Microsoft.Maui.Controls.Element</c> cannot be constructed without one, and a XAML <c>StaticResource</c> lookup needs the application's merged resource dictionaries (spike-host-report.md, sections 2b, 2c and 3).
```

Base lines 19-24 become target lines 16-17:

```text
- <TAB>///<TAB><TAB><see cref="DmCard"/> is a <c>ContentView</c> whose XAML resolves <c>StaticResource</c>
- <TAB>///<TAB><TAB>keys from the application's resources, so constructing one exercises both the
- <TAB>///<TAB><TAB><c>Element</c> type initializer and the loaded resource dictionaries. Without the host
- <TAB>///<TAB><TAB>this throws <c>TypeInitializationException</c>; with the host but without the
- <TAB>///<TAB><TAB>application's resources it throws <c>XamlParseException: StaticResource not found for
- <TAB>///<TAB><TAB>key DmStrokeHairline</c>.
+ <TAB>///<TAB><TAB><see cref="DmCard"/> is a <c>ContentView</c> whose XAML resolves <c>StaticResource</c> keys from the application's resources, so constructing one exercises both the <c>Element</c> type initializer and the loaded resource dictionaries.
+ <TAB>///<TAB><TAB>Without the host this throws <c>TypeInitializationException</c>; with the host but without the application's resources it throws <c>XamlParseException: StaticResource not found for key DmStrokeHairline</c>.
```

Base lines 37-38 become target lines 30:

```text
- <TAB>///<TAB><TAB>A bare <c>ContentPage</c> is the simplest <c>Element</c> subclass in the tree the pages
- <TAB>///<TAB><TAB>are built from; it constructs only under a started application.
+ <TAB>///<TAB><TAB>A bare <c>ContentPage</c> is the simplest <c>Element</c> subclass in the tree the pages are built from; it constructs only under a started application.
```

Base lines 51-53 become target lines 43-44:

```text
- <TAB>///<TAB><TAB>The host is the real application entry point, so its DI container is the real one and
- <TAB>///<TAB><TAB><see cref="DungeonDetailPage"/> - a registered transient - resolves from it. The
- <TAB>///<TAB><TAB>resolution happens inside <c>Invoke</c> because the resolved page is an <c>Element</c>.
+ <TAB>///<TAB><TAB>The host is the real application entry point, so its DI container is the real one and <see cref="DungeonDetailPage"/> - a registered transient - resolves from it.
+ <TAB>///<TAB><TAB>The resolution happens inside <c>Invoke</c> because the resolved page is an <c>Element</c>.
```

Base lines 66-68 become target lines 57-58:

```text
- <TAB>///<TAB><TAB>Any exception the fixture recorded as marked handled on the WinUI dispatcher carries a
- <TAB>///<TAB><TAB>type and a message. Whatever the recorder holds is written to the test output, with its
- <TAB>///<TAB><TAB>type and its message, so a startup regression is diagnosable instead of silent.
+ <TAB>///<TAB><TAB>Any exception the fixture recorded as marked handled on the WinUI dispatcher carries a type and a message.
+ <TAB>///<TAB><TAB>Whatever the recorder holds is written to the test output, with its type and its message, so a startup regression is diagnosable instead of silent.
```

5 hunks, 19 base lines to 9.

#### `DungeonMaster.App.Tests/Interop/CapturedSubscriptionTests.cs`

Base lines 6-7 become target lines 6:

```text
- ///<TAB><TAB>Pins the unsubscribe UI-018 / MASTER-055 records: the detach runs against the object the
- ///<TAB><TAB>attach subscribed to, not against whatever a fresh resolution yields at teardown time.
+ ///<TAB><TAB>Pins the unsubscribe UI-018 / MASTER-055 records: the detach runs against the object the attach subscribed to, not against whatever a fresh resolution yields at teardown time.
```

Base lines 21-23 become target lines 20-21:

```text
- <TAB>///<TAB><TAB>The defect's exact shape: by teardown the resolver yields null, and an unsubscribe that
- <TAB>///<TAB><TAB>re-resolved would do nothing while the still-live target kept the handler. Detaching from
- <TAB>///<TAB><TAB>the captured reference removes it.
+ <TAB>///<TAB><TAB>The defect's exact shape: by teardown the resolver yields null, and an unsubscribe that re-resolved would do nothing while the still-live target kept the handler.
+ <TAB>///<TAB><TAB>Detaching from the captured reference removes it.
```

Base lines 69-70 become target lines 67-68:

```text
- <TAB>///<TAB><TAB>Attaching twice subscribes once. The page runs a detach/attach pair every time the canvas
- <TAB>///<TAB><TAB>handler changes, and a second subscribe would deliver every scroll notch twice.
+ <TAB>///<TAB><TAB>Attaching twice subscribes once.
+ <TAB>///<TAB><TAB>The page runs a detach/attach pair every time the canvas handler changes, and a second subscribe would deliver every scroll notch twice.
```

Base lines 90-92 become target lines 88:

```text
- <TAB>///<TAB><TAB>After a detach the seam is reusable: the next attach resolves again and subscribes to
- <TAB>///<TAB><TAB>whatever the resolver now yields, which is how the page rehooks a recreated canvas
- <TAB>///<TAB><TAB>handler.
+ <TAB>///<TAB><TAB>After a detach the seam is reusable: the next attach resolves again and subscribes to whatever the resolver now yields, which is how the page rehooks a recreated canvas handler.
```

Base lines 119-120 become target lines 115:

```text
- <TAB>///<TAB><TAB>Attaching while the resolver yields nothing subscribes to nothing and leaves the seam
- <TAB>///<TAB><TAB>unattached, so the following detach has nothing to unsubscribe from.
+ <TAB>///<TAB><TAB>Attaching while the resolver yields nothing subscribes to nothing and leaves the seam unattached, so the following detach has nothing to unsubscribe from.
```

5 hunks, 12 base lines to 7.

#### `DungeonMaster.App.Tests/Views/DrawSessionResultGuardTests.cs`

Base lines 7-9 become target lines 7-8:

```text
- ///<TAB><TAB>Executes <see cref="DrawSessionResultGuard"/> directly. The guard derives from nothing and
- ///<TAB><TAB>touches no MAUI type, so it runs without an application host, as
- ///<TAB><TAB><see cref="Converters.NotNullConverterTests"/> already does (MASTER-179).
+ ///<TAB><TAB>Executes <see cref="DrawSessionResultGuard"/> directly.
+ ///<TAB><TAB>The guard derives from nothing and touches no MAUI type, so it runs without an application host, as <see cref="Converters.NotNullConverterTests"/> already does (MASTER-179).
```

Base lines 20-23 become target lines 19-20:

```text
- <TAB>///<TAB><TAB><see cref="DrawSessionResult.None"/> is a declared member that
- <TAB>///<TAB><TAB><see cref="MapDrawingSession.PlaceVertex"/> never returns. Its dedicated arm must reject
- <TAB>///<TAB><TAB>it with its own wording, so deleting that arm and letting the catch-all absorb the value
- <TAB>///<TAB><TAB>reddens this test.
+ <TAB>///<TAB><TAB><see cref="DrawSessionResult.None"/> is a declared member that <see cref="MapDrawingSession.PlaceVertex"/> never returns.
+ <TAB>///<TAB><TAB>Its dedicated arm must reject it with its own wording, so deleting that arm and letting the catch-all absorb the value reddens this test.
```

Base lines 36-37 become target lines 33:

```text
- <TAB>///<TAB><TAB>A value outside the declared members is rejected with the catch-all's own wording,
- <TAB>///<TAB><TAB>distinct from the <see cref="DrawSessionResult.None"/> message.
+ <TAB>///<TAB><TAB>A value outside the declared members is rejected with the catch-all's own wording, distinct from the <see cref="DrawSessionResult.None"/> message.
```

Base lines 50-51 become target lines 46:

```text
- <TAB>///<TAB><TAB>Positive control: every value <see cref="MapDrawingSession.PlaceVertex"/> does return
- <TAB>///<TAB><TAB>passes through unchanged and throws nothing.
+ <TAB>///<TAB><TAB>Positive control: every value <see cref="MapDrawingSession.PlaceVertex"/> does return passes through unchanged and throws nothing.
```

4 hunks, 11 base lines to 6.

#### `DungeonMaster.App.Tests/Views/DungeonDetailPageFloorListTests.cs`

Base lines 12-14 become target lines 12:

```text
- ///<TAB><TAB>Pins the templated floor list of <c>DungeonDetailPage</c> (MASTER-108 / UI-016) and the
- ///<TAB><TAB>bindings that make <c>DungeonDetailViewModel.Editor</c> the one owner of which floor is
- ///<TAB><TAB>expanded and which area is selected (MASTER-098 / UIKIT-011).
+ ///<TAB><TAB>Pins the templated floor list of <c>DungeonDetailPage</c> (MASTER-108 / UI-016) and the bindings that make <c>DungeonDetailViewModel.Editor</c> the one owner of which floor is expanded and which area is selected (MASTER-098 / UIKIT-011).
```

Base lines 42-44 become target lines 40:

```text
- <TAB>///<TAB><TAB>After <c>Populate</c> of a three-floor detail, the container holds exactly three children,
- <TAB>///<TAB><TAB>each a <see cref="FloorSidebarItem"/> whose <c>Floor</c> is the very instance
- <TAB>///<TAB><TAB><c>FloorList.Items</c> holds at the same index.
+ <TAB>///<TAB><TAB>After <c>Populate</c> of a three-floor detail, the container holds exactly three children, each a <see cref="FloorSidebarItem"/> whose <c>Floor</c> is the very instance <c>FloorList.Items</c> holds at the same index.
```

Base lines 86-87 become target lines 82:

```text
- <TAB>///<TAB><TAB>Replacing the floor at index 1 touches only that row: rows 0 and 2 are the same
- <TAB>///<TAB><TAB>instances as before, and row 1 is a row bound to the replacement.
+ <TAB>///<TAB><TAB>Replacing the floor at index 1 touches only that row: rows 0 and 2 are the same instances as before, and row 1 is a row bound to the replacement.
```

Base lines 115-116 become target lines 110-111:

```text
- <TAB>///<TAB><TAB>A second <c>Populate</c>, the shape every full reload has, replaces every row with a new
- <TAB>///<TAB><TAB>instance. <c>ReorderFocusedFloorAsync</c> restores keyboard focus for exactly this reason.
+ <TAB>///<TAB><TAB>A second <c>Populate</c>, the shape every full reload has, replaces every row with a new instance.
+ <TAB>///<TAB><TAB><c>ReorderFocusedFloorAsync</c> restores keyboard focus for exactly this reason.
```

Base lines 184-185 become target lines 179:

```text
- <TAB>///<TAB><TAB>With the second floor selected, replacing it leaves the second row, now bound to the
- <TAB>///<TAB><TAB>replacement, expanded.
+ <TAB>///<TAB><TAB>With the second floor selected, replacing it leaves the second row, now bound to the replacement, expanded.
```

Base lines 208-209 become target lines 202:

```text
- <TAB>///<TAB><TAB>With the two-area floor selected, focusing its first area on the editor state selects
- <TAB>///<TAB><TAB>that area's row and leaves the second unselected.
+ <TAB>///<TAB><TAB>With the two-area floor selected, focusing its first area on the editor state selects that area's row and leaves the second unselected.
```

Base lines 234-235 become target lines 227:

```text
- <TAB>///<TAB><TAB>The chevron of a collapsed row selects that row's floor on the editor and expands the
- <TAB>///<TAB><TAB>row: the template's <c>SelectRequested</c> wiring reaches the page.
+ <TAB>///<TAB><TAB>The chevron of a collapsed row selects that row's floor on the editor and expands the row: the template's <c>SelectRequested</c> wiring reaches the page.
```

Base lines 260-261 become target lines 252:

```text
- <TAB>///<TAB><TAB>The chevron of the row that is already selected clears the editor's selected floor and
- <TAB>///<TAB><TAB>collapses the row: the toggle-off branch.
+ <TAB>///<TAB><TAB>The chevron of the row that is already selected clears the editor's selected floor and collapses the row: the toggle-off branch.
```

8 hunks, 18 base lines to 9.

#### `DungeonMaster.App.Tests/Views/DungeonDetailPageTeardownTests.cs`

Base lines 8-9 become target lines 8:

```text
- ///<TAB><TAB>Pins the page half of UIKIT-001 / MASTER-013: the page releases the map drawable's native
- ///<TAB><TAB>image handles when its handler is torn down.
+ ///<TAB><TAB>Pins the page half of UIKIT-001 / MASTER-013: the page releases the map drawable's native image handles when its handler is torn down.
```

Base lines 28-29 become target lines 27:

```text
- <TAB>///<TAB><TAB>Disconnecting the page's handler disposes the drawable the page created, releasing every
- <TAB>///<TAB><TAB>decoded object image it still holds.
+ <TAB>///<TAB><TAB>Disconnecting the page's handler disposes the drawable the page created, releasing every decoded object image it still holds.
```

Base lines 57-58 become target lines 55:

```text
- <TAB>///<TAB><TAB>The teardown is a real handler disconnect, and nothing before it disposes the drawable:
- <TAB>///<TAB><TAB>connecting a handler leaves the page fully usable.
+ <TAB>///<TAB><TAB>The teardown is a real handler disconnect, and nothing before it disposes the drawable: connecting a handler leaves the page fully usable.
```

Base lines 78-80 become target lines 75-76:

```text
- <TAB>///<TAB><TAB>The smallest handler <c>Element.Handler</c> will accept. It renders nothing: its only job
- <TAB>///<TAB><TAB>is to be a non-null handler that can then be taken away, which is the teardown the page
- <TAB>///<TAB><TAB>reacts to.
+ <TAB>///<TAB><TAB>The smallest handler <c>Element.Handler</c> will accept.
+ <TAB>///<TAB><TAB>It renders nothing: its only job is to be a non-null handler that can then be taken away, which is the teardown the page reacts to.
```

4 hunks, 9 base lines to 5.

#### `DungeonMaster.App.Tests/Views/FloorDragIndicatorPageTests.cs`

Base lines 12-14 become target lines 12:

```text
- ///<TAB><TAB>Pins what a floor drag does to the rows of <c>DungeonDetailPage</c>'s floor list: the
- ///<TAB><TAB>dragged row is dimmed and never hidden, no drag handler adds, removes or reorders a row,
- ///<TAB><TAB>and every terminal path hides the insertion line and puts every row back at full opacity.
+ ///<TAB><TAB>Pins what a floor drag does to the rows of <c>DungeonDetailPage</c>'s floor list: the dragged row is dimmed and never hidden, no drag handler adds, removes or reorders a row, and every terminal path hides the insertion line and puts every row back at full opacity.
```

Base lines 46-47 become target lines 44:

```text
- <TAB>///<TAB><TAB>Starting a drag on the second row dims that row to 0.4 and leaves the first and third
- <TAB>///<TAB><TAB>rows at full opacity.
+ <TAB>///<TAB><TAB>Starting a drag on the second row dims that row to 0.4 and leaves the first and third rows at full opacity.
```

Base lines 66-67 become target lines 63:

```text
- <TAB>///<TAB><TAB>Dragging the second row over the third leaves the list's children the same instances
- <TAB>///<TAB><TAB>in the same order as before the drag.
+ <TAB>///<TAB><TAB>Dragging the second row over the third leaves the list's children the same instances in the same order as before the drag.
```

Base lines 94-95 become target lines 90:

```text
- <TAB>///<TAB><TAB>A self-drop that the platform never follows with <c>DropCompleted</c> still leaves every
- <TAB>///<TAB><TAB>row at full opacity and the list's children unchanged.
+ <TAB>///<TAB><TAB>A self-drop that the platform never follows with <c>DropCompleted</c> still leaves every row at full opacity and the list's children unchanged.
```

Base lines 127-128 become target lines 122:

```text
- <TAB>///<TAB><TAB>A list drop that carries no position hides the line and puts every row back at full
- <TAB>///<TAB><TAB>opacity on its early return.
+ <TAB>///<TAB><TAB>A list drop that carries no position hides the line and puts every row back at full opacity on its early return.
```

Base lines 153-154 become target lines 147:

```text
- <TAB>///<TAB><TAB>A drag start after a lost drag hides the line it left, resets the row it left dimmed,
- <TAB>///<TAB><TAB>and then dims only the row now being dragged.
+ <TAB>///<TAB><TAB>A drag start after a lost drag hides the line it left, resets the row it left dimmed, and then dims only the row now being dragged.
```

Base lines 177-178 become target lines 170:

```text
- <TAB>///<TAB><TAB>A card drop that the reorder decision declines still hides the line and puts every row
- <TAB>///<TAB><TAB>back at full opacity.
+ <TAB>///<TAB><TAB>A card drop that the reorder decision declines still hides the line and puts every row back at full opacity.
```

7 hunks, 15 base lines to 7.

#### `DungeonMaster.App.Tests/Views/FloorReorderCommandArgsTests.cs`

Base lines 20-26 become target lines 20-21:

```text
- ///<TAB><TAB>Closes the last hop of the floor-reorder path: what <c>ReorderFloorCommand</c> actually
- ///<TAB><TAB>receives. The decision is covered in <c>DungeonMaster.Tests</c> and the control's
- ///<TAB><TAB><c>ReorderRequested</c> is covered in <c>FloorReorderDropRoundTripTests</c>; between the two
- ///<TAB><TAB>sat the line that builds <c>ReorderFloorArgs</c> from the raised tuple
- ///<TAB><TAB>(<c>DungeonDetailPage.xaml.cs</c>, the <c>item.ReorderRequested</c> handler, post-edit
- ///<TAB><TAB><c>:860-861</c>, and the placeholder drop closure at post-edit <c>:2283-2284</c>), where an
- ///<TAB><TAB>index-for-number slip was caught by nothing.
+ ///<TAB><TAB>Closes the last hop of the floor-reorder path: what <c>ReorderFloorCommand</c> actually receives.
+ ///<TAB><TAB>The decision is covered in <c>DungeonMaster.Tests</c> and the control's <c>ReorderRequested</c> is covered in <c>FloorReorderDropRoundTripTests</c>; between the two sat the line that builds <c>ReorderFloorArgs</c> from the raised tuple (<c>DungeonDetailPage.xaml.cs</c>, the <c>item.ReorderRequested</c> handler, post-edit <c>:860-861</c>, and the placeholder drop closure at post-edit <c>:2283-2284</c>), where an index-for-number slip was caught by nothing.
```

Base lines 55-57 become target lines 50:

```text
- <TAB>///<TAB><TAB>A drop of floor 3 onto floor 7 reaches <c>ReorderFloorCommand</c> carrying the DRAGGED
- <TAB>///<TAB><TAB>floor's id and the TARGET FLOOR'S 1-BASED NUMBER, together with the dungeon id the
- <TAB>///<TAB><TAB>editing context owns.
+ <TAB>///<TAB><TAB>A drop of floor 3 onto floor 7 reaches <c>ReorderFloorCommand</c> carrying the DRAGGED floor's id and the TARGET FLOOR'S 1-BASED NUMBER, together with the dungeon id the editing context owns.
```

2 hunks, 10 base lines to 3.

#### `DungeonMaster.App.Tests/Views/FloorReorderDropRoundTripTests.cs`

Base lines 10-14 become target lines 10:

```text
- ///<TAB><TAB>Drives the application half of the floor-reorder drop path over REAL controls and REAL MAUI
- ///<TAB><TAB>drag-and-drop event arguments: the payload <c>FloorSidebarItem.OnDragStarting</c> writes is
- ///<TAB><TAB>the payload <c>FloorSidebarItem.OnDrop</c> reads back, and a drop on a different floor
- ///<TAB><TAB>raises <c>ReorderRequested</c> carrying the dragged floor's id and the TARGET FLOOR'S
- ///<TAB><TAB>1-BASED NUMBER.
+ ///<TAB><TAB>Drives the application half of the floor-reorder drop path over REAL controls and REAL MAUI drag-and-drop event arguments: the payload <c>FloorSidebarItem.OnDragStarting</c> writes is the payload <c>FloorSidebarItem.OnDrop</c> reads back, and a drop on a different floor raises <c>ReorderRequested</c> carrying the dragged floor's id and the TARGET FLOOR'S 1-BASED NUMBER.
```

Base lines 47-49 become target lines 43-44:

```text
- <TAB>///<TAB><TAB>The success row of contract C1 section 1. The target below is floor NUMBER 7 while the
- <TAB>///<TAB><TAB>dragged floor is number 3, so a path that carried an index rather than a number would
- <TAB>///<TAB><TAB>carry something other than 7 and redden this assertion.
+ <TAB>///<TAB><TAB>The success row of contract C1 section 1.
+ <TAB>///<TAB><TAB>The target below is floor NUMBER 7 while the dragged floor is number 3, so a path that carried an index rather than a number would carry something other than 7 and redden this assertion.
```

Base lines 75-76 become target lines 70:

```text
- <TAB>///<TAB><TAB>Dropping a floor on itself is one of contract C1 section 1's four silent returns: no
- <TAB>///<TAB><TAB>reorder is requested and no error is raised.
+ <TAB>///<TAB><TAB>Dropping a floor on itself is one of contract C1 section 1's four silent returns: no reorder is requested and no error is raised.
```

Base lines 99-103 become target lines 93-94:

```text
- <TAB>///<TAB><TAB>An EMPTY data package requests no reorder. This is the shape MAUI hands the application
- <TAB>///<TAB><TAB>when its Windows gesture manager cannot recover the source package: <c>HandleDrop</c>
- <TAB>///<TAB><TAB>reads <c>null</c> and <c>DropEventArgs</c>' internal constructor substitutes
- <TAB>///<TAB><TAB><c>new DataPackageView(new DataPackage())</c>, so the platform losing the payload and the
- <TAB>///<TAB><TAB>user dropping something irrelevant arrive at this handler looking identical.
+ <TAB>///<TAB><TAB>An EMPTY data package requests no reorder.
+ <TAB>///<TAB><TAB>This is the shape MAUI hands the application when its Windows gesture manager cannot recover the source package: <c>HandleDrop</c> reads <c>null</c> and <c>DropEventArgs</c>' internal constructor substitutes <c>new DataPackageView(new DataPackage())</c>, so the platform losing the payload and the user dropping something irrelevant arrive at this handler looking identical.
```

4 hunks, 15 base lines to 6.

#### `DungeonMaster.App.Tests/Views/FloorSidebarItemKeyboardFocusTests.cs`

Base lines 7-10 become target lines 7:

```text
- ///<TAB><TAB>Pins <see cref="FloorSidebarItem.ContainsKeyboardFocus"/>, the gate
- ///<TAB><TAB><c>DungeonDetailPage</c> reads for its Ctrl+Up / Ctrl+Down reorder route: it reports
- ///<TAB><TAB>focus held by a descendant nested below the item's direct children, and reports none
- ///<TAB><TAB>when no descendant is focused.
+ ///<TAB><TAB>Pins <see cref="FloorSidebarItem.ContainsKeyboardFocus"/>, the gate <c>DungeonDetailPage</c> reads for its Ctrl+Up / Ctrl+Down reorder route: it reports focus held by a descendant nested below the item's direct children, and reports none when no descendant is focused.
```

Base lines 20-21 become target lines 17:

```text
- <TAB>///<TAB><TAB>The chevron, two or more visual levels below the item, turns
- <TAB>///<TAB><TAB><see cref="FloorSidebarItem.ContainsKeyboardFocus"/> from false to true when it takes focus.
+ <TAB>///<TAB><TAB>The chevron, two or more visual levels below the item, turns <see cref="FloorSidebarItem.ContainsKeyboardFocus"/> from false to true when it takes focus.
```

Base lines 42-43 become target lines 38:

```text
- <TAB>///<TAB><TAB>A freshly constructed item with no focused descendant reports
- <TAB>///<TAB><TAB><see cref="FloorSidebarItem.ContainsKeyboardFocus"/> false.
+ <TAB>///<TAB><TAB>A freshly constructed item with no focused descendant reports <see cref="FloorSidebarItem.ContainsKeyboardFocus"/> false.
```

3 hunks, 8 base lines to 3.

#### `DungeonMaster.App.Tests/Views/FloorSidebarItemNameToolTipTests.cs`

Base lines 9-10 become target lines 9:

```text
- ///<TAB><TAB>Pins that the floor name in <see cref="FloorSidebarItem"/> carries a tooltip holding exactly
- ///<TAB><TAB>the text the label shows, so a name the label tail-truncates can still be read in full.
+ ///<TAB><TAB>Pins that the floor name in <see cref="FloorSidebarItem"/> carries a tooltip holding exactly the text the label shows, so a name the label tail-truncates can still be read in full.
```

1 hunks, 2 base lines to 1.

#### `DungeonMaster.App.Tests/Views/FloorSidebarItemSelectionTests.cs`

Base lines 12-15 become target lines 12:

```text
- ///<TAB><TAB>Pins that <see cref="FloorSidebarItem"/> asks to be selected and never decides its own
- ///<TAB><TAB>expanded state (MASTER-098 / UIKIT-011): the card tap and the chevron each raise
- ///<TAB><TAB><c>SelectRequested</c> once and write nothing to <c>IsExpanded</c>, so a binding on
- ///<TAB><TAB><c>IsExpanded</c> stays the only thing that drives it.
+ ///<TAB><TAB>Pins that <see cref="FloorSidebarItem"/> asks to be selected and never decides its own expanded state (MASTER-098 / UIKIT-011): the card tap and the chevron each raise <c>SelectRequested</c> once and write nothing to <c>IsExpanded</c>, so a binding on <c>IsExpanded</c> stays the only thing that drives it.
```

Base lines 45-46 become target lines 42:

```text
- <TAB>///<TAB><TAB>A card tap with the suppress flag clear raises <c>SelectRequested</c> exactly once and
- <TAB>///<TAB><TAB>leaves <c>IsExpanded</c> false.
+ <TAB>///<TAB><TAB>A card tap with the suppress flag clear raises <c>SelectRequested</c> exactly once and leaves <c>IsExpanded</c> false.
```

Base lines 66-67 become target lines 62:

```text
- <TAB>///<TAB><TAB>A one-way binding on <c>IsExpanded</c> still follows its source after the chevron has
- <TAB>///<TAB><TAB>been clicked: the click does not displace the binding with a local value.
+ <TAB>///<TAB><TAB>A one-way binding on <c>IsExpanded</c> still follows its source after the chevron has been clicked: the click does not displace the binding with a local value.
```

3 hunks, 8 base lines to 3.

#### `DungeonMaster.App.Tests/Views/KeyChordTests.cs`

Base lines 7 become target lines 7-8:

```text
- ///<TAB><TAB>Executes <see cref="KeyChord"/> directly. The predicate derives from nothing and touches no MAUI type, so it runs without an application host, as <see cref="DrawSessionResultGuardTests"/> already does.
+ ///<TAB><TAB>Executes <see cref="KeyChord"/> directly.
+ ///<TAB><TAB>The predicate derives from nothing and touches no MAUI type, so it runs without an application host, as <see cref="DrawSessionResultGuardTests"/> already does.
```

1 hunks, 1 base lines to 2.

#### `DungeonMaster.App.Tests/Views/StartSessionButtonTests.cs`

Base lines 10-13 become target lines 10-11:

```text
- ///<TAB><TAB>Pins A3: the unwired <c>StartSessionButton</c> on <c>DungeonDetailPage</c> and on each
- ///<TAB><TAB><c>DungeonListPage</c> card is disabled and dimmed for every floor count, not only for a
- ///<TAB><TAB>dungeon with no floors. Sessions do not exist yet, so a button enabled by a first floor was an
- ///<TAB><TAB>affordance with nothing behind it.
+ ///<TAB><TAB>Pins A3: the unwired <c>StartSessionButton</c> on <c>DungeonDetailPage</c> and on each <c>DungeonListPage</c> card is disabled and dimmed for every floor count, not only for a dungeon with no floors.
+ ///<TAB><TAB>Sessions do not exist yet, so a button enabled by a first floor was an affordance with nothing behind it.
```

Base lines 131-132 become target lines 129:

```text
- <TAB>///<TAB><TAB>Resolves a real <c>DungeonDetailPage</c>, gives its view model a dungeon with
- <TAB>///<TAB><TAB><paramref name="floorCount"/> floors, and returns the page's start-session button.
+ <TAB>///<TAB><TAB>Resolves a real <c>DungeonDetailPage</c>, gives its view model a dungeon with <paramref name="floorCount"/> floors, and returns the page's start-session button.
```

Base lines 154-156 become target lines 151:

```text
- <TAB>///<TAB><TAB>Resolves a real <c>DungeonListPage</c>, creates one item of its dungeon list's template
- <TAB>///<TAB><TAB>bound to a dungeon with <paramref name="floorCount"/> floors, and returns that item's
- <TAB>///<TAB><TAB>start-session button.
+ <TAB>///<TAB><TAB>Resolves a real <c>DungeonListPage</c>, creates one item of its dungeon list's template bound to a dungeon with <paramref name="floorCount"/> floors, and returns that item's start-session button.
```

3 hunks, 9 base lines to 4.

#### `DungeonMaster.App.Tests/Views/ZoomLevelGuardTests.cs`

Base lines 6 become target lines 6-7:

```text
- ///<TAB><TAB>Executes <see cref="ZoomLevelGuard"/> directly. The guard derives from nothing and touches no MAUI type, so it runs without an application host, as <see cref="KeyChordTests"/> already does.
+ ///<TAB><TAB>Executes <see cref="ZoomLevelGuard"/> directly.
+ ///<TAB><TAB>The guard derives from nothing and touches no MAUI type, so it runs without an application host, as <see cref="KeyChordTests"/> already does.
```

Base lines 16 become target lines 17-18:

```text
- <TAB>///<TAB><TAB>A NaN request leaves the level unchanged. Unguarded, NaN fails the snap comparison and passes through the clamp as NaN.
+ <TAB>///<TAB><TAB>A NaN request leaves the level unchanged.
+ <TAB>///<TAB><TAB>Unguarded, NaN fails the snap comparison and passes through the clamp as NaN.
```

Base lines 27 become target lines 29-30:

```text
- <TAB>///<TAB><TAB>A positive-infinity request leaves the level unchanged. Unguarded, it clamps to the maximum.
+ <TAB>///<TAB><TAB>A positive-infinity request leaves the level unchanged.
+ <TAB>///<TAB><TAB>Unguarded, it clamps to the maximum.
```

Base lines 38 become target lines 41-42:

```text
- <TAB>///<TAB><TAB>A negative-infinity request leaves the level unchanged. Unguarded, it clamps to the minimum.
+ <TAB>///<TAB><TAB>A negative-infinity request leaves the level unchanged.
+ <TAB>///<TAB><TAB>Unguarded, it clamps to the minimum.
```

4 hunks, 4 base lines to 8.

62 hunks, 163 base lines to 86.

### 3.3 T3: App.UiTests

#### `DungeonMaster.App.UiTests/AppSession.cs`

Base lines 19-21 become target lines 19-20:

```text
- /// Each test opens and disposes its own session, so no test can be handed a window another test
- /// left in a state it did not create. That is more expensive than sharing one session and it is
- /// what makes the tests order-independent.
+ ///<TAB><TAB>Each test opens and disposes its own session, so no test can be handed a window another test left in a state it did not create.
+ ///<TAB><TAB>That is more expensive than sharing one session and it is what makes the tests order-independent.
```

Base lines 28-29 become target lines 27-28:

```text
- /// Driver lifetime here is an ordinary <see cref="IDisposable"/> owned by the test method. This
- /// project uses xunit, so there is no framework-scoped setup class holding a static driver.
+ ///<TAB><TAB>Driver lifetime here is an ordinary <see cref="IDisposable"/> owned by the test method.
+ ///<TAB><TAB>This project uses xunit, so there is no framework-scoped setup class holding a static driver.
```

Base lines 43-47 become target lines 42-44:

```text
- <TAB>/// This mirrors <c>DatabasePathSelection.SwitchName</c> in <c>DungeonMaster.App</c>, the
- <TAB>/// declaration the app parses. This project has no reference to the app's assembly, so the value
- <TAB>/// is restated here once. <c>AppSessionSwitchParityTests</c> in <c>DungeonMaster.App.UnitTests</c>
- <TAB>/// reads this declaration from source and fails when the two differ, so a rename of the app's
- <TAB>/// switch cannot silently send Appium runs back to the real database.
+ <TAB>///<TAB><TAB>This mirrors <c>DatabasePathSelection.SwitchName</c> in <c>DungeonMaster.App</c>, the declaration the app parses.
+ <TAB>///<TAB><TAB>This project has no reference to the app's assembly, so the value is restated here once.
+ <TAB>///<TAB><TAB><c>AppSessionSwitchParityTests</c> in <c>DungeonMaster.App.UnitTests</c> reads this declaration from source and fails when the two differ, so a rename of the app's switch cannot silently send Appium runs back to the real database.
```

Base lines 105-107 become target lines 102-103:

```text
- <TAB>/// The two refused shapes are the ones the Windows argument-splitting rules would change inside
- <TAB>/// a quoted value: a <c>"</c> ends the quote, and a backslash before the closing quote escapes
- <TAB>/// it. A Windows path cannot contain <c>"</c>, and a path to a file never ends in a backslash.
+ <TAB>///<TAB><TAB>The two refused shapes are the ones the Windows argument-splitting rules would change inside a quoted value: a <c>"</c> ends the quote, and a backslash before the closing quote escapes it.
+ <TAB>///<TAB><TAB>A Windows path cannot contain <c>"</c>, and a path to a file never ends in a backslash.
```

Base lines 110-111 become target lines 106:

```text
- <TAB>/// <paramref name="databasePath"/> is null, empty or whitespace, contains <c>"</c>, or ends with a
- <TAB>/// backslash.
+ <TAB>///<TAB><TAB><paramref name="databasePath"/> is null, empty or whitespace, contains <c>"</c>, or ends with a backslash.
```

Base lines 132-135 become target lines 127-129:

```text
- <TAB>/// Only a path whose directory's parent is <see cref="SessionDatabaseRoot"/> is accepted, so this
- <TAB>/// cannot be pointed at the real database. Exactly four files are deleted: the database and its
- <TAB>/// <c>-journal</c>, <c>-wal</c> and <c>-shm</c> files. No other file is touched, and the
- <TAB>/// directory is removed only when nothing else is in it.
+ <TAB>///<TAB><TAB>Only a path whose directory's parent is <see cref="SessionDatabaseRoot"/> is accepted, so this cannot be pointed at the real database.
+ <TAB>///<TAB><TAB>Exactly four files are deleted: the database and its <c>-journal</c>, <c>-wal</c> and <c>-shm</c> files.
+ <TAB>///<TAB><TAB>No other file is touched, and the directory is removed only when nothing else is in it.
```

Base lines 138-139 become target lines 132:

```text
- <TAB>/// A file the app still holds open is retried through <see cref="WaitUntil"/>, bounded by
- <TAB>/// <see cref="ConditionTimeout"/>.
+ <TAB>///<TAB><TAB>A file the app still holds open is retried through <see cref="WaitUntil"/>, bounded by <see cref="ConditionTimeout"/>.
```

Base lines 239-242 become target lines 232-233:

```text
- <TAB>/// The capability spelling is the one the installed <c>appium-windows-driver@6.1.1</c>
- <TAB>/// documents in its own README: <c>platformName</c> <c>windows</c>, <c>appium:automationName</c>
- <TAB>/// <c>windows</c>, and <c>appium:app</c> set to the full path of a classic app. No AUMID form is
- <TAB>/// used, because the app has no package identity.
+ <TAB>///<TAB><TAB>The capability spelling is the one the installed <c>appium-windows-driver@6.1.1</c> documents in its own README: <c>platformName</c> <c>windows</c>, <c>appium:automationName</c> <c>windows</c>, and <c>appium:app</c> set to the full path of a classic app.
+ <TAB>///<TAB><TAB>No AUMID form is used, because the app has no package identity.
```

Base lines 244-246 become target lines 235-236:

```text
- <TAB>/// The app is launched against a database of this session's own, through
- <TAB>/// <c>appium:appArguments</c>, which the same README documents as a single string. The real
- <TAB>/// local database is never opened.
+ <TAB>///<TAB><TAB>The app is launched against a database of this session's own, through <c>appium:appArguments</c>, which the same README documents as a single string.
+ <TAB>///<TAB><TAB>The real local database is never opened.
```

Base lines 306-308 become target lines 296-297:

```text
- <TAB>/// The implicit wait is dropped to zero for the duration and restored afterwards. Without that,
- <TAB>/// asking whether something is ABSENT would block for the full timeout before answering, and
- <TAB>/// the answer would be the same.
+ <TAB>///<TAB><TAB>The implicit wait is dropped to zero for the duration and restored afterwards.
+ <TAB>///<TAB><TAB>Without that, asking whether something is ABSENT would block for the full timeout before answering, and the answer would be the same.
```

Base lines 345-348 become target lines 334-335:

```text
- <TAB>/// The page's floor list is a templated BindableLayout over FloorList.Items, which builds one
- <TAB>/// FloorSidebarItem per floor from its row template, so every id contract C2 section 1
- <TAB>/// tables appears ONCE PER FLOOR in the UIA tree. Nothing in this project may assume a
- <TAB>/// unique match; a card's own controls are reached positionally within the card's index.
+ <TAB>///<TAB><TAB>The page's floor list is a templated BindableLayout over FloorList.Items, which builds one FloorSidebarItem per floor from its row template, so every id contract C2 section 1 tables appears ONCE PER FLOOR in the UIA tree.
+ <TAB>///<TAB><TAB>Nothing in this project may assume a unique match; a card's own controls are reached positionally within the card's index.
```

Base lines 360-363 become target lines 347-348:

```text
- <TAB>/// Used for the sidebar's scroll viewport, which declares no AutomationId. It is NOT given
- <TAB>/// one: contract C2 section 1 freezes the id table and this project adds none, so the
- <TAB>/// viewport is reached as the floor card's parent and its ClassName is asserted at the point
- <TAB>/// of use rather than trusted.
+ <TAB>///<TAB><TAB>Used for the sidebar's scroll viewport, which declares no AutomationId.
+ <TAB>///<TAB><TAB>It is NOT given one: contract C2 section 1 freezes the id table and this project adds none, so the viewport is reached as the floor card's parent and its ClassName is asserted at the point of use rather than trusted.
```

Base lines 372-374 become target lines 357-358:

```text
- <TAB>/// The retry is not a wait for the UI to settle. A source read was MEASURED failing once
- <TAB>/// mid-transition on 2026-09-14 while every read either side of it succeeded, so a single
- <TAB>/// failed read must not be reported as a failed assertion.
+ <TAB>///<TAB><TAB>The retry is not a wait for the UI to settle.
+ <TAB>///<TAB><TAB>A source read was MEASURED failing once mid-transition on 2026-09-14 while every read either side of it succeeded, so a single failed read must not be reported as a failed assertion.
```

Base lines 410-413 become target lines 394-395:

```text
- <TAB>/// The key goes to an ELEMENT rather than through a W3C action chain because this
- <TAB>/// server/driver pair rejects a key input source outright — measured 2026-09-14, see
- <TAB>/// <see cref="UiaFocus"/>. The window element is the recipient because the key is meant for
- <TAB>/// whatever holds focus, not for a particular control.
+ <TAB>///<TAB><TAB>The key goes to an ELEMENT rather than through a W3C action chain because this server/driver pair rejects a key input source outright — measured 2026-09-14, see <see cref="UiaFocus"/>.
+ <TAB>///<TAB><TAB>The window element is the recipient because the key is meant for whatever holds focus, not for a particular control.
```

Base lines 430-431 become target lines 412:

```text
- <TAB>/// This is what the no-sleeping rule asks for: the test waits on the condition it cares
- <TAB>/// about with a bounded timeout, instead of guessing a duration the UI will have settled in.
+ <TAB>///<TAB><TAB>This is what the no-sleeping rule asks for: the test waits on the condition it cares about with a bounded timeout, instead of guessing a duration the UI will have settled in.
```

15 hunks, 48 base lines to 29.

#### `DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs`

Base lines 13-16 become target lines 13-14:

```text
- /// No test here opens an Appium session or constructs a driver, so these run with no server and no
- /// built app. Each test creates the directories it needs under the system temp directory and
- /// removes them itself, including <see cref="AppSession.SessionDatabaseRoot"/> when the test was
- /// the one that created it.
+ ///<TAB><TAB>No test here opens an Appium session or constructs a driver, so these run with no server and no built app.
+ ///<TAB><TAB>Each test creates the directories it needs under the system temp directory and removes them itself, including <see cref="AppSession.SessionDatabaseRoot"/> when the test was the one that created it.
```

1 hunks, 4 base lines to 2.

#### `DungeonMaster.App.UiTests/DungeonListPageInteractionTests.cs`

Base lines 12-13 become target lines 12-13:

```text
- /// Every id these tests address is already declared in the app's XAML. This project adds none and
- /// edits no <c>.xaml</c> file.
+ ///<TAB><TAB>Every id these tests address is already declared in the app's XAML.
+ ///<TAB><TAB>This project adds none and edits no <c>.xaml</c> file.
```

Base lines 16-21 become target lines 16-18:

```text
- /// The three facts form one experiment. <see cref="ASessionOpensAndTheDungeonListPageIsReachable"/>
- /// and <see cref="TheCreateDungeonPopupIsAbsentBeforeTheButtonIsClicked"/> are the controls: they
- /// establish that the apparatus reaches the app and that the popup is genuinely not there to begin
- /// with. Only then does <see cref="ClickingCreateDungeonOpensTheCreateDungeonPopup"/> mean anything
- /// — without the controls, a passing click test cannot be told apart from one asserting on a UI it
- /// never reached.
+ ///<TAB><TAB>The three facts form one experiment.
+ ///<TAB><TAB><see cref="ASessionOpensAndTheDungeonListPageIsReachable"/> and <see cref="TheCreateDungeonPopupIsAbsentBeforeTheButtonIsClicked"/> are the controls: they establish that the apparatus reaches the app and that the popup is genuinely not there to begin with.
+ ///<TAB><TAB>Only then does <see cref="ClickingCreateDungeonOpensTheCreateDungeonPopup"/> mean anything — without the controls, a passing click test cannot be told apart from one asserting on a UI it never reached.
```

2 hunks, 8 base lines to 5.

#### `DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs`

Base lines 16-17 become target lines 16-17:

```text
- /// Every id addressed here is already declared in the app's XAML. This project adds none and
- /// edits no <c>.xaml</c> file.
+ ///<TAB><TAB>Every id addressed here is already declared in the app's XAML.
+ ///<TAB><TAB>This project adds none and edits no <c>.xaml</c> file.
```

Base lines 20-21 become target lines 20-21:

```text
- /// WHAT IS DELIBERATELY NOT HERE, and it is the point of the class. Contract C2 section 3 freezes
- /// this harness's scope, and two things sit outside it:
+ ///<TAB><TAB>WHAT IS DELIBERATELY NOT HERE, and it is the point of the class.
+ ///<TAB><TAB>Contract C2 section 3 freezes this harness's scope, and two things sit outside it:
```

Base lines 26-33 become target lines 26-29:

```text
- /// THAT A FLOOR DRAG-AND-DROP REORDER SUCCEEDS. Synthetic <c>mouse_event</c> input was measured on
- /// 2026-09-11 not to initiate WinUI drag-and-drop at all — the source card stayed at full opacity,
- /// so <c>OnDragStarting</c> never fired. W3C pointer actions were attempted on 2026-09-14 and
- /// cannot reach it either: this server/driver pair refuses a <c>mouse</c> pointer input source
- /// with <c>Currently only pen and touch pointer input source types are supported</c>, so the
- /// instrument has no mouse to press. A test asserting the reorder could therefore only redden for
- /// apparatus reasons and would say nothing about the feature, so the reorder's verification is a
- /// human observation under T1 and no assertion here depends on it.
+ ///<TAB><TAB>THAT A FLOOR DRAG-AND-DROP REORDER SUCCEEDS.
+ ///<TAB><TAB>Synthetic <c>mouse_event</c> input was measured on 2026-09-11 not to initiate WinUI drag-and-drop at all — the source card stayed at full opacity, so <c>OnDragStarting</c> never fired.
+ ///<TAB><TAB>W3C pointer actions were attempted on 2026-09-14 and cannot reach it either: this server/driver pair refuses a <c>mouse</c> pointer input source with <c>Currently only pen and touch pointer input source types are supported</c>, so the instrument has no mouse to press.
+ ///<TAB><TAB>A test asserting the reorder could therefore only redden for apparatus reasons and would say nothing about the feature, so the reorder's verification is a human observation under T1 and no assertion here depends on it.
```

Base lines 38-40 become target lines 34-36:

```text
- /// THE MOUSE CURSOR SHAPE. <c>HandCursorBehavior</c> sets WinUI's non-public
- /// <c>ProtectedCursor</c>, which no other process can read, and screenshots do not capture the
- /// Windows cursor. <c>AreaRow</c>'s POSITION is assertable here; its cursor is not, by anything.
+ ///<TAB><TAB>THE MOUSE CURSOR SHAPE.
+ ///<TAB><TAB><c>HandCursorBehavior</c> sets WinUI's non-public <c>ProtectedCursor</c>, which no other process can read, and screenshots do not capture the Windows cursor.
+ ///<TAB><TAB><c>AreaRow</c>'s POSITION is assertable here; its cursor is not, by anything.
```

Base lines 45-48 become target lines 41-42:

```text
- /// EVERY FACT BELOW HAS A NAMED CONTROL, for the reason this project's README already states: a UI
- /// experiment in which everything fails cannot tell a detected defect apart from a broken
- /// apparatus. The controls are the tests whose names begin <c>Control</c>, and each fact's
- /// documentation names the one that stays green when that fact reddens for a real reason.
+ ///<TAB><TAB>EVERY FACT BELOW HAS A NAMED CONTROL, for the reason this project's README already states: a UI experiment in which everything fails cannot tell a detected defect apart from a broken apparatus.
+ ///<TAB><TAB>The controls are the tests whose names begin <c>Control</c>, and each fact's documentation names the one that stays green when that fact reddens for a real reason.
```

Base lines 51-59 become target lines 45-49:

```text
- /// UNITS. The driver reports rectangles in PHYSICAL PIXELS, not in the device-independent units
- /// (DIU) the XAML and the thresholds below are written in: a 44-DIU button measured 55 pixels on
- /// 2026-09-14 on a display at a 1.25 scale. So each measurement that meets a threshold is
- /// converted to DIU, by <see cref="DisplayScale.ToDiu"/>, at the scale GetDpiForWindow reports
- /// for the app's own window, and the threshold and the measurement are then compared in DIU.
- /// Each fact that converts writes the scale it read and both units of every such measurement,
- /// and <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/> is the control for the
- /// conversion. A comparison of one pixel measurement with another, or with zero, holds in either
- /// unit and stays in pixels.
+ ///<TAB><TAB>UNITS.
+ ///<TAB><TAB>The driver reports rectangles in PHYSICAL PIXELS, not in the device-independent units (DIU) the XAML and the thresholds below are written in: a 44-DIU button measured 55 pixels on 2026-09-14 on a display at a 1.25 scale.
+ ///<TAB><TAB>So each measurement that meets a threshold is converted to DIU, by <see cref="DisplayScale.ToDiu"/>, at the scale GetDpiForWindow reports for the app's own window, and the threshold and the measurement are then compared in DIU.
+ ///<TAB><TAB>Each fact that converts writes the scale it read and both units of every such measurement, and <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/> is the control for the conversion.
+ ///<TAB><TAB>A comparison of one pixel measurement with another, or with zero, holds in either unit and stays in pixels.
```

Base lines 187-194 become target lines 177-181:

```text
- <TAB>/// 14 is T3's recorded handoff figure and it is DELIBERATELY not the measurement. T3 measured
- <TAB>/// the WinUI overlay scrollbar band at 14 DIU wide and the actual clearance after its fix at
- <TAB>/// 23 DIU. The durable fact is "the handle clears the gutter", not the clearance's exact
- <TAB>/// size, so asserting 23 would redden on a layout change that used up the slack without
- <TAB>/// reintroducing MASTER-163. The clearance is converted to DIU before the comparison, so a
- <TAB>/// display scale change moves it only through whole-pixel rounding of the two edges it is
- <TAB>/// measured between. Recorded verbatim in this session's observations/T3-sidebar.md, section
- <TAB>/// "Handoff to T5".
+ <TAB>///<TAB><TAB>14 is T3's recorded handoff figure and it is DELIBERATELY not the measurement.
+ <TAB>///<TAB><TAB>T3 measured the WinUI overlay scrollbar band at 14 DIU wide and the actual clearance after its fix at 23 DIU.
+ <TAB>///<TAB><TAB>The durable fact is "the handle clears the gutter", not the clearance's exact size, so asserting 23 would redden on a layout change that used up the slack without reintroducing MASTER-163.
+ <TAB>///<TAB><TAB>The clearance is converted to DIU before the comparison, so a display scale change moves it only through whole-pixel rounding of the two edges it is measured between.
+ <TAB>///<TAB><TAB>Recorded verbatim in this session's observations/T3-sidebar.md, section "Handoff to T5".
```

Base lines 202-204 become target lines 189-190:

```text
- <TAB>/// Generous on purpose: the walk's assertion is that the toggle APPEARS in the tab ring, not
- <TAB>/// that it appears at a fixed index, which would break on any sidebar layout change. The
- <TAB>/// toggle was reached at press 4 on 2026-09-14.
+ <TAB>///<TAB><TAB>Generous on purpose: the walk's assertion is that the toggle APPEARS in the tab ring, not that it appears at a fixed index, which would break on any sidebar layout change.
+ <TAB>///<TAB><TAB>The toggle was reached at press 4 on 2026-09-14.
```

Base lines 338-342 become target lines 324-326:

```text
- <TAB>/// The walk starts at a freshly launched app, navigates to the detail page, and then presses
- <TAB>/// Tab, reporting the focused AutomationId after each press. It asserts only that the toggle
- <TAB>/// APPEARS — a fixed index would encode the current sidebar layout rather than the property
- <TAB>/// that matters, which is that a keyboard user can reach the chevron at all. That is the
- <TAB>/// point of T2 having made it a Button: a Label is not in the tab ring.
+ <TAB>///<TAB><TAB>The walk starts at a freshly launched app, navigates to the detail page, and then presses Tab, reporting the focused AutomationId after each press.
+ <TAB>///<TAB><TAB>It asserts only that the toggle APPEARS — a fixed index would encode the current sidebar layout rather than the property that matters, which is that a keyboard user can reach the chevron at all.
+ <TAB>///<TAB><TAB>That is the point of T2 having made it a Button: a Label is not in the tab ring.
```

Base lines 378-383 become target lines 362-364:

```text
- <TAB>/// The implicit Button style gives every Button a 44x44 minimum, and that minimum, not the
- <TAB>/// padding, is what sized this toggle. The user chose to remove the space around the chevron
- <TAB>/// by overriding the style's minimum width with 0 on this button only, accepting a hit width
- <TAB>/// below the touch minimum; the card-body tap remains the larger target for the same action.
- <TAB>/// The width is therefore held from ABOVE, so that losing the override reddens here, and the
- <TAB>/// height keeps its 23 floor, which the style's untouched 44 minimum height supplies.
+ <TAB>///<TAB><TAB>The implicit Button style gives every Button a 44x44 minimum, and that minimum, not the padding, is what sized this toggle.
+ <TAB>///<TAB><TAB>The user chose to remove the space around the chevron by overriding the style's minimum width with 0 on this button only, accepting a hit width below the touch minimum; the card-body tap remains the larger target for the same action.
+ <TAB>///<TAB><TAB>The width is therefore held from ABOVE, so that losing the override reddens here, and the height keeps its 23 floor, which the style's untouched 44 minimum height supplies.
```

Base lines 413-416 become target lines 394-395:

```text
- <TAB>/// Before T3's fix the handle occupied X 284-291 of a 300-DIU viewport while the overlay band
- <TAB>/// began at 286, so the scrollbar covered five of the handle's seven units and the press was
- <TAB>/// hard to land. The reservation is a right Padding on FloorListContainer, and this is the
- <TAB>/// assertion that notices if it is ever removed.
+ <TAB>///<TAB><TAB>Before T3's fix the handle occupied X 284-291 of a 300-DIU viewport while the overlay band began at 286, so the scrollbar covered five of the handle's seven units and the press was hard to land.
+ <TAB>///<TAB><TAB>The reservation is a right Padding on FloorListContainer, and this is the assertion that notices if it is ever removed.
```

Base lines 451-453 become target lines 430:

```text
- <TAB>/// This is the state change that makes the chevron a control rather than an ornament, and it
- <TAB>/// is read entirely through Click and element presence — the two things contract C2 section 3
- <TAB>/// records as proven for this instrument.
+ <TAB>///<TAB><TAB>This is the state change that makes the chevron a control rather than an ornament, and it is read entirely through Click and element presence — the two things contract C2 section 3 records as proven for this instrument.
```

12 hunks, 57 base lines to 34.

#### `DungeonMaster.App.UiTests/UiTestEnvironment.cs`

Base lines 10-12 become target lines 10-11:

```text
- /// The app is unpackaged (<c>WindowsPackageType</c> is <c>None</c>), so it has no package
- /// identity and no AUMID. It is addressed by absolute executable path, which is the form the
- /// installed <c>windows@6.1.1</c> driver documents for a classic app.
+ ///<TAB><TAB>The app is unpackaged (<c>WindowsPackageType</c> is <c>None</c>), so it has no package identity and no AUMID.
+ ///<TAB><TAB>It is addressed by absolute executable path, which is the form the installed <c>windows@6.1.1</c> driver documents for a classic app.
```

Base lines 59-61 become target lines 58-59:

```text
- <TAB>/// The executable is not where the repository layout puts it. The message names the path that
- <TAB>/// was looked for and the command that produces it, because a missing build is by far the most
- <TAB>/// likely reason a run of this project fails.
+ <TAB>///<TAB><TAB>The executable is not where the repository layout puts it.
+ <TAB>///<TAB><TAB>The message names the path that was looked for and the command that produces it, because a missing build is by far the most likely reason a run of this project fails.
```

Base lines 97-100 become target lines 95-96:

```text
- <TAB>/// Both conditions are required for the reason <c>RepoPaths</c> in DungeonMaster.Tests records:
- <TAB>/// a nested repository with a <c>.git</c> entry and no app beneath it would otherwise stop the
- <TAB>/// walk at the wrong ancestor. <c>.git</c> is accepted as a directory or as a FILE, because the
- <TAB>/// linked-worktree layout writes a file.
+ <TAB>///<TAB><TAB>Both conditions are required for the reason <c>RepoPaths</c> in DungeonMaster.Tests records: a nested repository with a <c>.git</c> entry and no app beneath it would otherwise stop the walk at the wrong ancestor.
+ <TAB>///<TAB><TAB><c>.git</c> is accepted as a directory or as a FILE, because the linked-worktree layout writes a file.
```

3 hunks, 10 base lines to 6.

#### `DungeonMaster.App.UiTests/UiaFocus.cs`

Base lines 11-16 become target lines 11-12:

```text
- /// This exists because neither W3C key actions nor the active-element endpoint survive the
- /// Appium 3.7.0 to WinAppDriver 1.2.200902003 proxy, MEASURED on 2026-09-14 against this pair:
- /// <c>POST /session/{id}/actions</c> with a <c>key</c> input source answers
- /// <c>unsupported operation: Currently key input source type is not supported</c>, and both
- /// <c>GET</c> and <c>POST</c> on <c>/session/{id}/element/active</c> answer 405 and 404. Sending
- /// the key to an element and then reading focus out of the page source is what does work.
+ ///<TAB><TAB>This exists because neither W3C key actions nor the active-element endpoint survive the Appium 3.7.0 to WinAppDriver 1.2.200902003 proxy, MEASURED on 2026-09-14 against this pair: <c>POST /session/{id}/actions</c> with a <c>key</c> input source answers <c>unsupported operation: Currently key input source type is not supported</c>, and both <c>GET</c> and <c>POST</c> on <c>/session/{id}/element/active</c> answer 405 and 404.
+ ///<TAB><TAB>Sending the key to an element and then reading focus out of the page source is what does work.
```

Base lines 19-23 become target lines 15-17:

```text
- /// THE LAST MATCH IS THE FOCUSED ONE, and that is not a detail. The host chain reports
- /// <c>HasKeyboardFocus="True"</c> on the <c>InputSiteWindowClass</c> pane AS WELL AS on the real
- /// control inside it, so a reader that takes the FIRST match reports a featureless pane forever
- /// and a tab-order walk built on it looks broken when it is fine. That was observed before this
- /// reader was written the other way round.
+ ///<TAB><TAB>THE LAST MATCH IS THE FOCUSED ONE, and that is not a detail.
+ ///<TAB><TAB>The host chain reports <c>HasKeyboardFocus="True"</c> on the <c>InputSiteWindowClass</c> pane AS WELL AS on the real control inside it, so a reader that takes the FIRST match reports a featureless pane forever and a tab-order walk built on it looks broken when it is fine.
+ ///<TAB><TAB>That was observed before this reader was written the other way round.
```

Base lines 43-44 become target lines 37:

```text
- <TAB>/// The focused node's <c>AutomationId</c>; <see cref="UnnamedFocus"/> with its class name when
- <TAB>/// the focused node declares no id; <see cref="NoFocus"/> when nothing claims focus.
+ <TAB>///<TAB><TAB>The focused node's <c>AutomationId</c>; <see cref="UnnamedFocus"/> with its class name when the focused node declares no id; <see cref="NoFocus"/> when nothing claims focus.
```

3 hunks, 13 base lines to 6.

36 hunks, 140 base lines to 82.

## 4. Per-file figures

Each task's commands and their base and predicted outputs are frozen as LF files beside this one: `shape-<task>-base-02972d6.txt` (`summary_shape.py shape` over the task's files at the base) and `shape-<task>-expected.txt` (the same command over the predicted copy's project root), and for T3 also `desc-T3-base-02972d6.txt` and `desc-T3-expected.txt` (`desc_shape.py shape`). `diff --strip-trailing-cr <base> <expected> | grep -c '^[<>]'` printed 32 for T1, 36 for T2 and 12 for T3, and 14 for the T3 `desc_shape.py` pair: every file line and the TOTAL line differ (T3's `summary_shape.py` TOTAL lines do not: its summaries are untouched, so its 12 are the 6 file lines on each side, by LF, CR and DOCX).

The T1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-2300-app-tests-summary-shape/src/DungeonMaster.App.Tests Behaviors/CanvasLongPressDetectorTests.cs Behaviors/FakeLongPressTimer.cs Behaviors/HoverOrLongPressBehaviorTests.cs Behaviors/LongPressTimerTests.cs Converters/NotNullConverterTests.cs Graphics/FakeAssetSource.cs Graphics/FloorMapDrawableAreaAlphaTests.cs Graphics/FloorMapDrawableDisposalTests.cs Graphics/FloorMapDrawableExecutionTests.cs Graphics/FloorMapDrawableGeometryTests.cs Graphics/FloorMapDrawableStateTests.cs Graphics/MapTestScene.cs Graphics/RecordingCanvas.cs Graphics/RecordingImage.cs Graphics/ShippedPackKindsTests.cs`

The T2 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-2300-app-tests-summary-shape/src/DungeonMaster.App.Tests Hosting/HandledExceptionsRecorderTests.cs Hosting/MauiHostCollection.cs Hosting/MauiHostFixture.cs Hosting/MauiHostFixtureTests.cs Interop/CapturedSubscriptionTests.cs Views/DrawSessionResultGuardTests.cs Views/DungeonDetailPageFloorListTests.cs Views/DungeonDetailPageTeardownTests.cs Views/FloorDragIndicatorPageTests.cs Views/FloorReorderCommandArgsTests.cs Views/FloorReorderDropRoundTripTests.cs Views/FloorSidebarItemKeyboardFocusTests.cs Views/FloorSidebarItemNameToolTipTests.cs Views/FloorSidebarItemSelectionTests.cs Views/KeyChordTests.cs Views/StartSessionButtonTests.cs Views/ZoomLevelGuardTests.cs`

The T3 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-2300-app-tests-summary-shape/src/DungeonMaster.App.UiTests AppSession.cs AppSessionDatabaseTests.cs DungeonListPageInteractionTests.cs FloorSidebarAutomationTests.cs UiTestEnvironment.cs UiaFocus.cs`

The T3 description command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py shape C:/dm-wt/20261210-2300-app-tests-summary-shape/src/DungeonMaster.App.UiTests AppSession.cs AppSessionDatabaseTests.cs DungeonListPageInteractionTests.cs FloorSidebarAutomationTests.cs UiTestEnvironment.cs UiaFocus.cs`

T1 base (`shape-T1-base-02972d6.txt`):

```text
Behaviors/CanvasLongPressDetectorTests.cs LF=151 CR=151 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=3 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=a345ddb6c5e9bd15 CODEX=7920f2a29705fd44 DOCW=bc08c9d246146e95 DOCX=2dd70503d4d35929
Behaviors/FakeLongPressTimer.cs LF=68 CR=68 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=1 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=3304613724006912 CODEX=14bd88da6fff6d82 DOCW=d1a06902baf88244 DOCX=77223db72f6d2356
Behaviors/HoverOrLongPressBehaviorTests.cs LF=275 CR=275 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=3 NOTFORM=9 MIDSENT=1 XMLBAD=0 CODE=aa4c873f4a48b905 CODEX=2fad37d4b50a7337 DOCW=85065b277f0517a2 DOCX=58dc49f6482049eb
Behaviors/LongPressTimerTests.cs LF=244 CR=244 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=0 NOTFORM=12 MIDSENT=0 XMLBAD=0 CODE=2f75b9137f07ec42 CODEX=a1fe9c1f783e5edd DOCW=4a5b46ef24824140 DOCX=d4dab552904902a5
Converters/NotNullConverterTests.cs LF=78 CR=78 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=2 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=cc546d6a0f224ccd CODEX=cbabac113b64cf8b DOCW=8f610990f436a293 DOCX=e678d22235431b32
Graphics/FakeAssetSource.cs LF=173 CR=173 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=5 NOTFORM=6 MIDSENT=1 XMLBAD=0 CODE=ad54be4fdbb1af67 CODEX=5899b3022bb3108e DOCW=c1fa15f17930af51 DOCX=571f7da9647eb95f
Graphics/FloorMapDrawableAreaAlphaTests.cs LF=110 CR=110 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=1 NOTFORM=5 MIDSENT=0 XMLBAD=0 CODE=3d04c1a2f5282ffb CODEX=56d717185ab7405b DOCW=74810d7cd98c92af DOCX=ba8f21504ac6144f
Graphics/FloorMapDrawableDisposalTests.cs LF=319 CR=319 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=3 NOTFORM=13 MIDSENT=0 XMLBAD=0 CODE=43cd6dc7fe0a1e36 CODEX=e6c3808cd7ad529d DOCW=2cbe349dc369cedf DOCX=809a70d310e719c8
Graphics/FloorMapDrawableExecutionTests.cs LF=48 CR=48 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=0 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=ba7a43b9434ba12d DOCX=a52bc81f2af33f15
Graphics/FloorMapDrawableGeometryTests.cs LF=136 CR=136 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=1 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=1ce92d25644446ef CODEX=e6419646650b0ce2 DOCW=35910456af48a47b DOCX=3d72f2fd129602ee
Graphics/FloorMapDrawableStateTests.cs LF=188 CR=188 LONECR=0 BOM=0 SUMMARIES=13 SUMBLOCKS=8 NOTFORM=5 MIDSENT=0 XMLBAD=0 CODE=9545a875b27d3d1b CODEX=c1dbefcc96a1aeb8 DOCW=f64d7dc1c2cf85d1 DOCX=86c8ce757c86e4b4
Graphics/MapTestScene.cs LF=162 CR=162 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=8 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=ae7b5634c0d659be CODEX=0fc0909911cd2e45 DOCW=a447ed26f0b54aab DOCX=984c85c81d2f0f79
Graphics/RecordingCanvas.cs LF=205 CR=205 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=3 NOTFORM=2 MIDSENT=1 XMLBAD=0 CODE=dbd80a111b9572b0 CODEX=b353fdceb89e1a77 DOCW=e56eec815df4517d DOCX=9e82c84262db422a
Graphics/RecordingImage.cs LF=75 CR=75 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=1 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=1b6a681cdea85769 CODEX=1dfdbcec3bd57d7b DOCW=44e3d00b92e85924 DOCX=6d9861827af93a05
Graphics/ShippedPackKindsTests.cs LF=82 CR=82 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=0 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=69eb9d33cdadd985 CODEX=3ce979f5d583911c DOCW=df4f5ab06ffef28d DOCX=4779bd503ed8ff49
TOTAL FILES=15 SUMMARIES=115 SUMBLOCKS=39 NOTFORM=76 FILESNOTFORM=15 MIDSENT=3 XMLBAD=0
```

T1 predicted (`shape-T1-expected.txt`):

```text
Behaviors/CanvasLongPressDetectorTests.cs LF=147 CR=147 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a345ddb6c5e9bd15 CODEX=7920f2a29705fd44 DOCW=bc08c9d246146e95 DOCX=93442d7e7e02835a
Behaviors/FakeLongPressTimer.cs LF=66 CR=66 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=3304613724006912 CODEX=14bd88da6fff6d82 DOCW=d1a06902baf88244 DOCX=a1d73a527e0b180e
Behaviors/HoverOrLongPressBehaviorTests.cs LF=269 CR=269 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=aa4c873f4a48b905 CODEX=2fad37d4b50a7337 DOCW=85065b277f0517a2 DOCX=7b22e5fb5040145e
Behaviors/LongPressTimerTests.cs LF=237 CR=237 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2f75b9137f07ec42 CODEX=a1fe9c1f783e5edd DOCW=4a5b46ef24824140 DOCX=bdd588619268e47a
Converters/NotNullConverterTests.cs LF=75 CR=75 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=cc546d6a0f224ccd CODEX=cbabac113b64cf8b DOCW=8f610990f436a293 DOCX=58c5da036065f852
Graphics/FakeAssetSource.cs LF=172 CR=172 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=11 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ad54be4fdbb1af67 CODEX=5899b3022bb3108e DOCW=c1fa15f17930af51 DOCX=635997733588e0bb
Graphics/FloorMapDrawableAreaAlphaTests.cs LF=104 CR=104 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=3d04c1a2f5282ffb CODEX=56d717185ab7405b DOCW=74810d7cd98c92af DOCX=653adff4ec58c3f8
Graphics/FloorMapDrawableDisposalTests.cs LF=307 CR=307 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=43cd6dc7fe0a1e36 CODEX=e6c3808cd7ad529d DOCW=2cbe349dc369cedf DOCX=ad89da3fb40889f3
Graphics/FloorMapDrawableExecutionTests.cs LF=41 CR=41 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=ba7a43b9434ba12d DOCX=66b38f63f145d172
Graphics/FloorMapDrawableGeometryTests.cs LF=130 CR=130 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1ce92d25644446ef CODEX=e6419646650b0ce2 DOCW=35910456af48a47b DOCX=0529792ef22e4f8a
Graphics/FloorMapDrawableStateTests.cs LF=183 CR=183 LONECR=0 BOM=0 SUMMARIES=13 SUMBLOCKS=13 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=9545a875b27d3d1b CODEX=c1dbefcc96a1aeb8 DOCW=f64d7dc1c2cf85d1 DOCX=d7bf0f6e78333153
Graphics/MapTestScene.cs LF=160 CR=160 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ae7b5634c0d659be CODEX=0fc0909911cd2e45 DOCW=a447ed26f0b54aab DOCX=82bf97aa04e9f643
Graphics/RecordingCanvas.cs LF=204 CR=204 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dbd80a111b9572b0 CODEX=b353fdceb89e1a77 DOCW=e56eec815df4517d DOCX=3d29af716055b653
Graphics/RecordingImage.cs LF=74 CR=74 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1b6a681cdea85769 CODEX=1dfdbcec3bd57d7b DOCW=44e3d00b92e85924 DOCX=74a6aeeefc277266
Graphics/ShippedPackKindsTests.cs LF=77 CR=77 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=69eb9d33cdadd985 CODEX=3ce979f5d583911c DOCW=df4f5ab06ffef28d DOCX=2cc0edd0af3be0d6
TOTAL FILES=15 SUMMARIES=115 SUMBLOCKS=115 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T2 base (`shape-T2-base-02972d6.txt`):

```text
Hosting/HandledExceptionsRecorderTests.cs LF=93 CR=93 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=0 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=accdde63b7063705 CODEX=bc021c71c111cde0 DOCW=5cd00e0d1ab950b5 DOCX=d1e9734db8b46356
Hosting/MauiHostCollection.cs LF=14 CR=14 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=dc75da676cbd2347 CODEX=f0653202bf4523a2 DOCW=0f58d3c9411090df DOCX=0a85005b2f3a953a
Hosting/MauiHostFixture.cs LF=303 CR=303 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=3 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=bc8e0d8718d92664 CODEX=a061916b1f694b8c DOCW=84bfc2b4275e81ab DOCX=124c868622544d1e
Hosting/MauiHostFixtureTests.cs LF=113 CR=113 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=0 NOTFORM=5 MIDSENT=0 XMLBAD=0 CODE=00086eb24becde12 CODEX=273a9cdff1d2401b DOCW=8d9f016e61c5d61a DOCX=bab016bfd66d1494
Interop/CapturedSubscriptionTests.cs LF=152 CR=152 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=2 NOTFORM=5 MIDSENT=0 XMLBAD=0 CODE=705c0161aa77c5b6 CODEX=d6d6bb681101b12e DOCW=33b3fa4eeea83c4b DOCX=c3714d1ba8ba80bc
Views/DrawSessionResultGuardTests.cs LF=64 CR=64 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=0 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=063c7bceea50a77c CODEX=36b29ca9397eac40 DOCW=e4aee7034cffb3c9 DOCX=a8e7287782daaa53
Views/DungeonDetailPageFloorListTests.cs LF=381 CR=381 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=4 NOTFORM=8 MIDSENT=0 XMLBAD=0 CODE=c8337e641b6aaac4 CODEX=62d284b32ff70d31 DOCW=86091e9b3e926623 DOCX=d8e417e1f6316f63
Views/DungeonDetailPageTeardownTests.cs LF=118 CR=118 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=0 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=74004c296bc85343 CODEX=c4c42b917e048841 DOCW=3ab0a825f6af252d DOCX=fccddcfae783be69
Views/FloorDragIndicatorPageTests.cs LF=279 CR=279 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=0 NOTFORM=7 MIDSENT=0 XMLBAD=0 CODE=d04e9c8796dd5164 CODEX=162c7d13c310d7fd DOCW=881f0418a0e96ad1 DOCX=55c9848d7479c2e4
Views/FloorReorderCommandArgsTests.cs LF=119 CR=119 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=0 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=7bb0bf5953347fdb CODEX=5bd3c8171119f1d2 DOCW=049eb4819109c14c DOCX=4d657cf24041288b
Views/FloorReorderDropRoundTripTests.cs LF=120 CR=120 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=0 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=df2c521336a76724 CODEX=990f8e3e54c18e19 DOCW=bf43695e7d384b18 DOCX=b1832eca65c6bff2
Views/FloorSidebarItemKeyboardFocusTests.cs LF=74 CR=74 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=0 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=48aa1ed4898f4297 CODEX=b55c163e097f8dce DOCW=4eaccb96a9e168bc DOCX=da1883e5d1791eb6
Views/FloorSidebarItemNameToolTipTests.cs LF=89 CR=89 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=a0a7ef9efd187e03 CODEX=22ec3d75e028dcbf DOCW=86acf3188916eefb DOCX=687ea7a6116b9c83
Views/FloorSidebarItemSelectionTests.cs LF=125 CR=125 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=1 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=c13f9a7b84d6a45f CODEX=7bb044f9057a052c DOCW=210167b2466d2da4 DOCX=07846093aacafa54
Views/KeyChordTests.cs LF=104 CR=104 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=8 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=0c960076e4187bcf CODEX=6f7b068fb2e80ec1 DOCW=2c2c7105cedfc7d7 DOCX=dcda25176cb44e03
Views/StartSessionButtonTests.cs LF=203 CR=203 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=6 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=78abafd7bb6cd596 CODEX=1642cc7fc9338816 DOCW=85dce79d1365c570 DOCX=d3db0e07126a8dfc
Views/ZoomLevelGuardTests.cs LF=113 CR=113 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=4 XMLBAD=0 CODE=b402fd3af75583b8 CODEX=fb7330a38e90676d DOCW=f067d334fcb5b870 DOCX=b7476c9d9810256c
TOTAL FILES=17 SUMMARIES=95 SUMBLOCKS=38 NOTFORM=57 FILESNOTFORM=15 MIDSENT=5 XMLBAD=0
```

T2 predicted (`shape-T2-expected.txt`):

```text
Hosting/HandledExceptionsRecorderTests.cs LF=88 CR=88 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=accdde63b7063705 CODEX=bc021c71c111cde0 DOCW=5cd00e0d1ab950b5 DOCX=482846e5e672d1c6
Hosting/MauiHostCollection.cs LF=14 CR=14 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dc75da676cbd2347 CODEX=f0653202bf4523a2 DOCW=0f58d3c9411090df DOCX=27d16152101f70d0
Hosting/MauiHostFixture.cs LF=299 CR=299 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=bc8e0d8718d92664 CODEX=a061916b1f694b8c DOCW=84bfc2b4275e81ab DOCX=7233635a850260d3
Hosting/MauiHostFixtureTests.cs LF=103 CR=103 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=00086eb24becde12 CODEX=273a9cdff1d2401b DOCW=8d9f016e61c5d61a DOCX=591d77e234b99415
Interop/CapturedSubscriptionTests.cs LF=147 CR=147 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=705c0161aa77c5b6 CODEX=d6d6bb681101b12e DOCW=33b3fa4eeea83c4b DOCX=77e13191cfe68860
Views/DrawSessionResultGuardTests.cs LF=59 CR=59 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=063c7bceea50a77c CODEX=36b29ca9397eac40 DOCW=e4aee7034cffb3c9 DOCX=9c63463d9f4d803d
Views/DungeonDetailPageFloorListTests.cs LF=372 CR=372 LONECR=0 BOM=0 SUMMARIES=12 SUMBLOCKS=12 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c8337e641b6aaac4 CODEX=62d284b32ff70d31 DOCW=86091e9b3e926623 DOCX=b65816214519f535
Views/DungeonDetailPageTeardownTests.cs LF=114 CR=114 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=74004c296bc85343 CODEX=c4c42b917e048841 DOCW=3ab0a825f6af252d DOCX=7540eeeee070ee3c
Views/FloorDragIndicatorPageTests.cs LF=271 CR=271 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=d04e9c8796dd5164 CODEX=162c7d13c310d7fd DOCW=881f0418a0e96ad1 DOCX=7e2c83cf07320b49
Views/FloorReorderCommandArgsTests.cs LF=112 CR=112 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=7bb0bf5953347fdb CODEX=5bd3c8171119f1d2 DOCW=049eb4819109c14c DOCX=1591e6f3fa7b8a33
Views/FloorReorderDropRoundTripTests.cs LF=111 CR=111 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=df2c521336a76724 CODEX=990f8e3e54c18e19 DOCW=bf43695e7d384b18 DOCX=9b33ec144722815d
Views/FloorSidebarItemKeyboardFocusTests.cs LF=69 CR=69 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=48aa1ed4898f4297 CODEX=b55c163e097f8dce DOCW=4eaccb96a9e168bc DOCX=c8fb1883a43dc126
Views/FloorSidebarItemNameToolTipTests.cs LF=88 CR=88 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a0a7ef9efd187e03 CODEX=22ec3d75e028dcbf DOCW=86acf3188916eefb DOCX=775b0a73c51454a9
Views/FloorSidebarItemSelectionTests.cs LF=120 CR=120 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c13f9a7b84d6a45f CODEX=7bb044f9057a052c DOCW=210167b2466d2da4 DOCX=236e79fc6f773c41
Views/KeyChordTests.cs LF=105 CR=105 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=8 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=0c960076e4187bcf CODEX=6f7b068fb2e80ec1 DOCW=2c2c7105cedfc7d7 DOCX=c2393ca2eeaef63d
Views/StartSessionButtonTests.cs LF=198 CR=198 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=78abafd7bb6cd596 CODEX=1642cc7fc9338816 DOCW=85dce79d1365c570 DOCX=fe40ff6c7a1d34b0
Views/ZoomLevelGuardTests.cs LF=117 CR=117 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=b402fd3af75583b8 CODEX=fb7330a38e90676d DOCW=f067d334fcb5b870 DOCX=94310ad8b5874269
TOTAL FILES=17 SUMMARIES=95 SUMBLOCKS=95 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T3 base (`shape-T3-base-02972d6.txt`):

```text
AppSession.cs LF=519 CR=519 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=e7a1cb906a38f62d
AppSessionDatabaseTests.cs LF=286 CR=286 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=aebd914e5ef6ce21 CODEX=2f9a3e785ac1c1aa DOCW=55ff34783cae80fe DOCX=9b3959e6d565c7e0
DungeonListPageInteractionTests.cs LF=108 CR=108 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a91dcaaea6f15b5b CODEX=14d3c8b7a5e465a0 DOCW=e1b4be0ab0ea2e68 DOCX=c0882fc4490e1dd7
FloorSidebarAutomationTests.cs LF=603 CR=603 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=dc283f43946f67e2
UiTestEnvironment.cs LF=124 CR=124 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff3f06973ad09dfa CODEX=3f255ae05a6d9401 DOCW=d2c9e5c65e89e047 DOCX=ef49cdebc0c46ced
UiaFocus.cs LF=82 CR=82 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6d33989c685d87f5 CODEX=124b554c9fd0b8d3 DOCW=0d47f6f6cf0e888c DOCX=032c786e1c104aee
TOTAL FILES=6 SUMMARIES=91 SUMBLOCKS=91 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T3 predicted (`shape-T3-expected.txt`):

```text
AppSession.cs LF=500 CR=500 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=6e6c5d572eb2ee53
AppSessionDatabaseTests.cs LF=284 CR=284 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=aebd914e5ef6ce21 CODEX=2f9a3e785ac1c1aa DOCW=55ff34783cae80fe DOCX=adead8a2528d3b8b
DungeonListPageInteractionTests.cs LF=105 CR=105 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a91dcaaea6f15b5b CODEX=14d3c8b7a5e465a0 DOCW=e1b4be0ab0ea2e68 DOCX=c35a15147ee148e0
FloorSidebarAutomationTests.cs LF=580 CR=580 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=0e78f6241a146136
UiTestEnvironment.cs LF=120 CR=120 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff3f06973ad09dfa CODEX=3f255ae05a6d9401 DOCW=d2c9e5c65e89e047 DOCX=b7d23cb6f4597a03
UiaFocus.cs LF=75 CR=75 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6d33989c685d87f5 CODEX=124b554c9fd0b8d3 DOCW=0d47f6f6cf0e888c DOCX=70331f5c249c84c0
TOTAL FILES=6 SUMMARIES=91 SUMBLOCKS=91 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T3 description lines, base (`desc-T3-base-02972d6.txt`):

```text
AppSession.cs ONESPACE=42 I1=51 DESC=70 DTAB=51 DEND=35 DMID=15
AppSessionDatabaseTests.cs ONESPACE=4 I1=4 DESC=4 DTAB=4 DEND=3 DMID=1
DungeonListPageInteractionTests.cs ONESPACE=8 I1=8 DESC=8 DTAB=8 DEND=6 DMID=3
FloorSidebarAutomationTests.cs ONESPACE=56 I1=57 DESC=78 DTAB=57 DEND=44 DMID=20
UiTestEnvironment.cs ONESPACE=10 I1=10 DESC=11 DTAB=10 DEND=7 DMID=3
UiaFocus.cs ONESPACE=9 I1=14 DESC=14 DTAB=14 DEND=11 DMID=3
TOTAL FILES=6 ONESPACE=129 I1=144 DESC=185 DTAB=144 DEND=106 DMID=45 FILESOUT=6
```

T3 description lines, predicted (`desc-T3-expected.txt`):

```text
AppSession.cs ONESPACE=0 I1=3 DESC=51 DTAB=3 DEND=2 DMID=1
AppSessionDatabaseTests.cs ONESPACE=0 I1=0 DESC=2 DTAB=0 DEND=0 DMID=0
DungeonListPageInteractionTests.cs ONESPACE=0 I1=0 DESC=5 DTAB=0 DEND=0 DMID=0
FloorSidebarAutomationTests.cs ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0
UiTestEnvironment.cs ONESPACE=0 I1=0 DESC=7 DTAB=0 DEND=0 DMID=0
UiaFocus.cs ONESPACE=0 I1=1 DESC=7 DTAB=1 DEND=1 DMID=0
TOTAL FILES=6 ONESPACE=0 I1=4 DESC=127 DTAB=4 DEND=4 DMID=1 FILESOUT=3
```

Per file, the predicted `summary_shape.py` line keeps the base CR=LF, LONECR=0, BOM=0, SUMMARIES, XMLBAD=0, CODE, CODEX and DOCW; in T1 and T2 SUMBLOCKS rises to SUMMARIES, NOTFORM and MIDSENT fall to 0; DOCX moves on every file; LF falls by the lines joined, net of the lines split (R5's 8 MIDSENT-ONLY elements and multi-sentence lines add lines) and of R6's added `</summary>` and `<remarks>` lines. LF in command order: T1 147, 66, 269, 237, 75, 172, 104, 307, 41, 130, 183, 160, 204, 74, 77 (deltas -4, -2, -6, -7, -3, -1, -6, -12, -7, -6, -5, -2, -1, -1, -5, net -68); T2 88, 14, 299, 103, 147, 59, 372, 114, 271, 112, 111, 69, 88, 120, 105, 198, 117 (deltas -5, 0, -4, -10, -5, -5, -9, -4, -8, -7, -9, -5, -1, -5, 1, -5, 4, net -77); T3 500, 284, 105, 580, 120, 75 (deltas -19, -2, -3, -23, -4, -7, net -58).

R6 check: in `Graphics/FloorMapDrawableExecutionTests.cs`, `grep -c '/// <remarks>'` printed 0 at the base and 1 on the predicted copy, and `grep -c '<para>'` printed 2 on both (no `<para>` added or lost). D11 check: `grep -cE '^[[:space:]]*/// </?para>'` over each T3 file in command order printed 12, 2, 4, 8, 0, 4 at the base and the same on the predicted copy (control: the four lines `/// <para>`, `<TAB>/// </para>`, `///<TAB><TAB><para>`, `/// <paragraph>` printed 2).

## 5. Controls

Each control is a copy of one finished worktree file, made in the implementer's (or reviewer's) scratch directory under `<copy root>/<id>/<relative path>`, one copy root per control (never the worktree), with exactly one byte replacement whose old bytes occur exactly once in the file, done in Python on bytes (never `sed` or `grep -v`, which strip CR). In the tables `\r`, `\n` and `\t` name the single bytes 0x0D, 0x0A and 0x09, and the new bytes column is the exact byte string the replacement writes. The architect ran every control on its predicted copy (the old bytes occurred once in each); a finished file whose shape line equals the predicted one has byte-identical `///` and code lines, so these are the outputs the finished file must give. Each `shape` command over one file prints exactly two lines, the file line and a TOTAL line; both are given. `sentence_lines.py count <copy root>/<id>` prints one line per hit and then the `COUNT` line; every line is given.

What each shows. (a) a joined sentence re-wrapped: NOTFORM (T1, T2) or DEND (T3) sees it, DOCW does not; (b) a changed word: DOCW sees it; (c) two words joined with no space: only DOCX sees it; (d) one LF terminator: CR=LF sees it (and NOTFORM in a summary), DOCX (CR excluded) does not; T1 (e) the `</para>` line of the new `<remarks>` dropped: XMLBAD sees it; T1 (f) and T2 (e) two summary sentences on one line, the reading that leaves a two-sentence line in place: MIDSENT and `sentence_lines.py` see it; T3 (e) one text line left with the one-space prefix: ONESPACE, I1 and DTAB see it; T3 (f) a lead-in joined to its sentence, D9's rejected option 2: DMID sees it; T3 (g) a tag-only `<para>` line moved to two tabs, D11's rejected option 2: only DOCX sees it.

#### T1: `Graphics/FloorMapDrawableExecutionTests.cs` (root `src/DungeonMaster.App.Tests`; each copy at `<copy root>/<id>/Graphics/FloorMapDrawableExecutionTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> Graphics/FloorMapDrawableExecutionTests.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `can be CONSTRUCTED and EXECUTED by a test` | `can be CONSTRUCTED and\r\n///\t\tEXECUTED by a test` | `Graphics/FloorMapDrawableExecutionTests.cs LF=42 CR=42 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=ba7a43b9434ba12d DOCX=4c6b958f040e1999`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `rather than asserted about as source text.` | `rather than asserted about as source code.` | `Graphics/FloorMapDrawableExecutionTests.cs LF=41 CR=41 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=21e8f82448479f18 DOCX=1b0bb699334fc592`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `the pan offset and then divided` | `the pan offset and thendivided` | `Graphics/FloorMapDrawableExecutionTests.cs LF=41 CR=41 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=ba7a43b9434ba12d DOCX=6991a8d532c08633`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `\t///\t\tWith a pan of (10, 20) and a zoom of 2, the screen point (50, 80) is the canvas point (20, 30).\r\n` | `\t///\t\tWith a pan of (10, 20) and a zoom of 2, the screen point (50, 80) is the canvas point (20, 30).\n` | `Graphics/FloorMapDrawableExecutionTests.cs LF=41 CR=40 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=ba7a43b9434ba12d DOCX=66b38f63f145d172`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `///\t\tWhether that half can be reached at all is Session 6's question and is not answered here.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tWhether that half can be reached at all is Session 6's question and is not answered here.\r\n/// </remarks>\r\n` | `Graphics/FloorMapDrawableExecutionTests.cs LF=40 CR=40 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=ba7a43b9434ba12d DOCX=d1e0f1d404a82f22`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` | `COUNT 0` |
| f | `divided by the zoom level.\r\n\t///\t\tWith a pan` | `divided by the zoom level. With a pan` | `Graphics/FloorMapDrawableExecutionTests.cs LF=40 CR=40 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=ab61952e487f55f2 CODEX=65a795f9de7360de DOCW=ba7a43b9434ba12d DOCX=b57667b66fc1ea09`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `Graphics/FloorMapDrawableExecutionTests.cs:24: <T>///<T><T>Inverts the pan-and-zoom transform: a screen point is shifted by the pan offset and then divided by the zoom level. With a pan of (10, 20) and a zoom of 2, the screen point (50, 80) is the canvas point (20, 30).`; `COUNT 1` |

#### T2: `Views/ZoomLevelGuardTests.cs` (root `src/DungeonMaster.App.Tests`; each copy at `<copy root>/<id>/Views/ZoomLevelGuardTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> Views/ZoomLevelGuardTests.cs` printed (file line, then TOTAL line) | `sentence_lines.py count <copy root>/<id>` printed (every line) |
|---|---|---|---|---|
| a | `so it runs without an application host, as <see cref="KeyChordTests"/>` | `so it runs without\r\n///\t\tan application host, as <see cref="KeyChordTests"/>` | `Views/ZoomLevelGuardTests.cs LF=118 CR=118 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=9 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=b402fd3af75583b8 CODEX=fb7330a38e90676d DOCW=f067d334fcb5b870 DOCX=795f830be2a01106`; `TOTAL FILES=1 SUMMARIES=10 SUMBLOCKS=9 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| b | `A NaN request leaves the level unchanged.` | `A NaN request keeps the level unchanged.` | `Views/ZoomLevelGuardTests.cs LF=117 CR=117 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=b402fd3af75583b8 CODEX=fb7330a38e90676d DOCW=3515ef767963947e DOCX=2e7bea0e918a9161`; `TOTAL FILES=1 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| c | `passes through the clamp as NaN.` | `passes through theclamp as NaN.` | `Views/ZoomLevelGuardTests.cs LF=117 CR=117 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=b402fd3af75583b8 CODEX=fb7330a38e90676d DOCW=f067d334fcb5b870 DOCX=fc8ce7745a80f9b8`; `TOTAL FILES=1 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| d | `\t///\t\tUnguarded, it clamps to the maximum.\r\n` | `\t///\t\tUnguarded, it clamps to the maximum.\n` | `Views/ZoomLevelGuardTests.cs LF=117 CR=116 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=9 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=b402fd3af75583b8 CODEX=fb7330a38e90676d DOCW=f067d334fcb5b870 DOCX=94310ad8b5874269`; `TOTAL FILES=1 SUMMARIES=10 SUMBLOCKS=9 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` | `COUNT 0` |
| e | `A NaN request leaves the level unchanged.\r\n\t///\t\tUnguarded, NaN fails` | `A NaN request leaves the level unchanged. Unguarded, NaN fails` | `Views/ZoomLevelGuardTests.cs LF=116 CR=116 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=b402fd3af75583b8 CODEX=fb7330a38e90676d DOCW=f067d334fcb5b870 DOCX=567b600bf35b5a78`; `TOTAL FILES=1 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 FILESNOTFORM=0 MIDSENT=1 XMLBAD=0` | `Views/ZoomLevelGuardTests.cs:17: <T>///<T><T>A NaN request leaves the level unchanged. Unguarded, NaN fails the snap comparison and passes through the clamp as NaN.`; `COUNT 1` |

#### T3: `FloorSidebarAutomationTests.cs` (root `src/DungeonMaster.App.UiTests`; each copy at `<copy root>/<id>/FloorSidebarAutomationTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> FloorSidebarAutomationTests.cs` printed (file line, then TOTAL line) | `desc_shape.py shape <copy root>/<id> FloorSidebarAutomationTests.cs` printed (every line) |
|---|---|---|---|---|
| a | `\t///\t\tThe toggle was reached at press 4 on 2026-09-14.\r\n` | `\t///\t\tThe toggle was reached at press 4\r\n\t///\t\ton 2026-09-14.\r\n` | `FloorSidebarAutomationTests.cs LF=581 CR=581 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=fb3cacfc4720f6ae`; `TOTAL FILES=1 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `FloorSidebarAutomationTests.cs ONESPACE=0 I1=0 DESC=56 DTAB=0 DEND=2 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=0 DESC=56 DTAB=0 DEND=2 DMID=0 FILESOUT=1` |
| b | `THE MOUSE CURSOR SHAPE.` | `THE MOUSE POINTER SHAPE.` | `FloorSidebarAutomationTests.cs LF=580 CR=580 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=7b900920403a8ad3 DOCX=94dbb5dc1f549e4e`; `TOTAL FILES=1 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `FloorSidebarAutomationTests.cs ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0 FILESOUT=1` |
| c | `holds in either unit and stays in pixels.` | `holds in either unit and staysin pixels.` | `FloorSidebarAutomationTests.cs LF=580 CR=580 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=ec87b685c7679d81`; `TOTAL FILES=1 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `FloorSidebarAutomationTests.cs ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0 FILESOUT=1` |
| d | `\t///\t\tThe toggle was reached at press 4 on 2026-09-14.\r\n` | `\t///\t\tThe toggle was reached at press 4 on 2026-09-14.\n` | `FloorSidebarAutomationTests.cs LF=580 CR=579 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=0e78f6241a146136`; `TOTAL FILES=1 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `FloorSidebarAutomationTests.cs ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0 FILESOUT=1` |
| e | `///\t\tUNITS.\r\n` | `/// UNITS.\r\n` | `FloorSidebarAutomationTests.cs LF=580 CR=580 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=cc44236f7b25459c`; `TOTAL FILES=1 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `FloorSidebarAutomationTests.cs ONESPACE=1 I1=1 DESC=55 DTAB=1 DEND=1 DMID=0`; `TOTAL FILES=1 ONESPACE=1 I1=1 DESC=55 DTAB=1 DEND=1 DMID=0 FILESOUT=1` |
| f | `///\t\tUNITS.\r\n///\t\tThe driver reports` | `///\t\tUNITS. The driver reports` | `FloorSidebarAutomationTests.cs LF=579 CR=579 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=56648e568aa55d61`; `TOTAL FILES=1 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `FloorSidebarAutomationTests.cs ONESPACE=0 I1=0 DESC=54 DTAB=0 DEND=1 DMID=1`; `TOTAL FILES=1 ONESPACE=0 I1=0 DESC=54 DTAB=0 DEND=1 DMID=1 FILESOUT=1` |
| g | `/// <remarks>\r\n/// <para>\r\n///\t\tEvery id addressed here` | `/// <remarks>\r\n///\t\t<para>\r\n///\t\tEvery id addressed here` | `FloorSidebarAutomationTests.cs LF=580 CR=580 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=fae884bbab2f5e45`; `TOTAL FILES=1 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` | `FloorSidebarAutomationTests.cs ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0`; `TOTAL FILES=1 ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=1 DMID=0 FILESOUT=1` |

## 6. The session tip over `src` (T4)

`census-base-02972d6-src.txt` beside this file is `summary_shape.py census C:/dm-wt/20261210-2300-app-tests-summary-shape/src` at `02972d6` (419 lines: 418 file lines and the TOTAL line; the same over the base copy, `diff` exit 0); `census-expected-src.txt` is the same command over the predicted copy of `src` (every `*.cs` file, bin and obj skipped, with section 3's targets applied and every other file byte-identical to `02972d6`). Both LF. TOTAL lines: base `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1672 NOTFORM=482 FILESNOTFORM=87 MIDSENT=31 XMLBAD=0`; expected `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1805 NOTFORM=349 FILESNOTFORM=57 MIDSENT=23 XMLBAD=0`. `diff census-base-02972d6-src.txt census-expected-src.txt | grep -c '^[<>]'` printed 78 (38 file lines and the TOTAL line, each side). The fields that move are LF, CR and DOCX on the 38 files, and SUMBLOCKS, NOTFORM and MIDSENT on the 32 App.Tests files among them; CODE, CODEX and DOCW move on no file.

Per-project TOTAL lines, base then predicted:

- App.Tests (`summary_shape.py census <root>/src/DungeonMaster.App.Tests`, 38 lines printed): `TOTAL FILES=37 SUMMARIES=239 SUMBLOCKS=106 NOTFORM=133 FILESNOTFORM=30 MIDSENT=8 XMLBAD=0`; `TOTAL FILES=37 SUMMARIES=239 SUMBLOCKS=239 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`. `sentence_lines.py count` over the same root: `COUNT 56`; `COUNT 0`.
- App.UiTests (`desc_shape.py census <root>/src/DungeonMaster.App.UiTests`, 10 lines printed): `TOTAL FILES=9 ONESPACE=129 I1=144 DESC=207 DTAB=144 DEND=106 DMID=45 FILESOUT=6`; `TOTAL FILES=9 ONESPACE=0 I1=4 DESC=149 DTAB=4 DEND=4 DMID=1 FILESOUT=3` (the 4 I1, DTAB and DEND lines and the 1 DMID line are R7's three left segments, D12; the fourth DEND line is R9's colon). Its `summary_shape.py census` (10 lines printed) reads `TOTAL FILES=9 SUMMARIES=101 SUMBLOCKS=101 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` on both.
- Unchanged, base equal to predicted (the Gate 3 figures of discussion D6): DungeonMaster.Tests (`summary_shape.py census`, 140 lines printed) `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=497 NOTFORM=345 FILESNOTFORM=55 MIDSENT=23 XMLBAD=0`, and `sentence_lines.py count` over it `COUNT 325`. Over `src`, `sentence_lines.py count` prints `COUNT 381` at the base and `COUNT 325` on the predicted copy, all of it DungeonMaster.Tests. The tip `src` NOTFORM of 349 is 345 + the 4 `Migrations/` summaries of the backlog row filed by 20261210-0108-summary-shape-batch ("Settle the 4 `<summary>` elements in `src/DungeonMaster.Infrastructure/Migrations` ...").

No-code-line and no-word check over the whole tree, without git: `grep -v '^TOTAL ' <census> | cut -d' ' -f1,4,5,11,12,13` keeps each file's path, LONECR, BOM, CODE, CODEX and DOCW. Applied to `census-base-02972d6-src.txt` and to `census-expected-src.txt`, the two 418-line outputs are identical (`diff` printed nothing, exit 0). Control: the same with `-f1,14` (path and DOCX) gives `diff ... | grep -c '^[<>]'` = 76, the 38 edited files on each side.

Base provenance, without git: `census-base-02972d6-src.txt` equals the frozen `census-expected-src.txt` of the 20261210-1842-unit-ui-test-summary-shape session (`diff -q --strip-trailing-cr` exit 0), whose T3 verified that tree's builds and suites at its tip; in particular the path, CODE and CODEX columns of all 418 files equal those of its `census-base-fe3c111-src.txt` (`diff` exit 0), so no non-`///` line of any `src` `*.cs` file changed between `fe3c111` and `02972d6`.

## 7. Builds

### 7.1 Solution and App.UiTests builds, and the suites

On the predicted copy (scratch, bin and obj not copied), `dotnet build <copy>/src/DungeonMaster.sln --no-incremental` exited 0 and printed `Build succeeded.`, `    0 Warning(s)` and `    0 Error(s)` (10 `->` lines); `dotnet build <copy>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental` exited 0 and printed the same three lines. App.UiTests is not in `DungeonMaster.sln` (precedent C1 section 7.1). Its tests are not run: they drive the packaged app through Appium, and no task changes a code line (CODEX).

`dotnet test <copy>/src/DungeonMaster.sln --no-build` on the predicted copy, with an empty `.git` directory at the copy root, printed `Passed!  - Failed:     0, Passed:   238, Skipped:     0, Total:   238` for DungeonMaster.App.UnitTests; DungeonMaster.Tests `Failed: 1, Passed: 1064, Total: 1065`, the one failure `AuditBoldParityTests.NoAmendedBlockInTheAuditRecordHasAParagraphWithAnUnpairedBoldMarker` with `DirectoryNotFoundException` for `<copy>\docs\audit` (the copy holds no `docs`: a property of the copy); DungeonMaster.App.Tests `Failed: 147, Total: 147`, every failure `DllNotFoundException: Unable to load DLL 'Microsoft.WindowsAppRuntime.Bootstrap.dll' ... The filename or extension is too long` (the MAX_PATH trap of the scratch path, `.sir/lessons.md` line 29). So the App.Tests total of 147 discovered there is not a measurement of the suite. The totals T4 asserts, DungeonMaster.Tests 1065, App.UnitTests 238 and App.Tests 152, are those the 20261210-1842-unit-ui-test-summary-shape session's T3 measured in its worktree at its tip (its `reviews/T3.md` lines 15-17), whose `src` census equals this base (section 6); the orchestrator confirms them against its own probe at `02972d6` before the freeze, and a different probe total replaces the figure in T4's criteria.

### 7.2 Documentation builds

- `dotnet build <root>/src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: on the base copy and on the predicted copy it exited 0, printed `65 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed `CS1591 DungeonMaster.App.csproj obj 56`, `CS1591 DungeonMaster.Domain.csproj src 74` and `TOTAL LINES=130 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines.
- `dotnet build <root>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: on both copies exit 0, `24 Warning(s)`, `0 Error(s)`, and `doc_diag.py` printed `CS1591 DungeonMaster.App.UiTests.csproj src 48` and `TOTAL LINES=48 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines.

Must-fire control, run by the architect on a scratch copy of the predicted tree (`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig`, `.gitattributes` and `src`, bin, obj and TestResults excluded) with three byte replacements made in Python, the old bytes of each occurring once in its file:

| File | Old bytes | New bytes |
|---|---|---|
| `src/DungeonMaster.App.Tests/Behaviors/FakeLongPressTimer.cs` | `A hand-driven <see cref="ILongPressTimer"/>.` | `A hand-driven <see cref="NoSuchMember"/>.` |
| `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableExecutionTests.cs` | `///\t\tWhether that half can be reached at all is Session 6's question and is not answered here.\r\n///\t\t</para>\r\n/// </remarks>\r\n` | `///\t\tWhether that half can be reached at all is Session 6's question and is not answered here.\r\n/// </remarks>\r\n` |
| `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` | `by <see cref="DisplayScale.ToDiu"/>, at the scale` | `by <see cref="NoSuchMember"/>, at the scale` |

The App.Tests documentation build of that copy exited 0, printed `68 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed, among its lines, `CS1570 DungeonMaster.App.Tests.csproj src 4`, `CS1574 DungeonMaster.App.Tests.csproj src 2` and `TOTAL LINES=136 NON1591=6 APPSRC1591=0 APPCS1570=0`. The App.UiTests documentation build of it exited 0, printed `25 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed `CS1574 DungeonMaster.App.UiTests.csproj src 2` and `TOTAL LINES=50 NON1591=2 APPSRC1591=0 APPCS1570=0`, among its lines. So NON1591 fires in both edited projects, on a rewritten summary, on the new `<remarks>` and on a rewritten App.UiTests `<para>`.

## 8. The orchestrator's git evidence

No task runs git (`.sir/lessons.md` line 49 at `02972d6`). Predicted from the base copy against the predicted copy, lines split on LF (CR kept): `git diff --minimal --numstat 02972d6 <tip> -- src` in the worktree should print one line per file (added, tab, deleted, tab, path), 38 lines in byte order of path, totals 284 added and 487 deleted, and no added or deleted line that is not a `///` line (a `difflib.SequenceMatcher` diff of the same lines counted 0). For every file the counts are the minimal ones: an exact longest-common-subsequence computation (dynamic programming) over the same lines gave the same added and deleted figures as `difflib` for all 38. The orchestrator may confirm the prediction before the freeze with `git diff --no-index --minimal --numstat` over the architect's base and predicted copies.

```text
4	8	src/DungeonMaster.App.Tests/Behaviors/CanvasLongPressDetectorTests.cs
5	7	src/DungeonMaster.App.Tests/Behaviors/FakeLongPressTimer.cs
14	20	src/DungeonMaster.App.Tests/Behaviors/HoverOrLongPressBehaviorTests.cs
17	24	src/DungeonMaster.App.Tests/Behaviors/LongPressTimerTests.cs
5	8	src/DungeonMaster.App.Tests/Converters/NotNullConverterTests.cs
12	13	src/DungeonMaster.App.Tests/Graphics/FakeAssetSource.cs
6	12	src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAreaAlphaTests.cs
18	30	src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableDisposalTests.cs
11	18	src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableExecutionTests.cs
4	10	src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableGeometryTests.cs
5	10	src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableStateTests.cs
2	4	src/DungeonMaster.App.Tests/Graphics/MapTestScene.cs
5	6	src/DungeonMaster.App.Tests/Graphics/RecordingCanvas.cs
5	6	src/DungeonMaster.App.Tests/Graphics/RecordingImage.cs
3	8	src/DungeonMaster.App.Tests/Graphics/ShippedPackKindsTests.cs
5	10	src/DungeonMaster.App.Tests/Hosting/HandledExceptionsRecorderTests.cs
2	2	src/DungeonMaster.App.Tests/Hosting/MauiHostCollection.cs
6	10	src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs
9	19	src/DungeonMaster.App.Tests/Hosting/MauiHostFixtureTests.cs
7	12	src/DungeonMaster.App.Tests/Interop/CapturedSubscriptionTests.cs
6	11	src/DungeonMaster.App.Tests/Views/DrawSessionResultGuardTests.cs
9	18	src/DungeonMaster.App.Tests/Views/DungeonDetailPageFloorListTests.cs
5	9	src/DungeonMaster.App.Tests/Views/DungeonDetailPageTeardownTests.cs
7	15	src/DungeonMaster.App.Tests/Views/FloorDragIndicatorPageTests.cs
3	10	src/DungeonMaster.App.Tests/Views/FloorReorderCommandArgsTests.cs
6	15	src/DungeonMaster.App.Tests/Views/FloorReorderDropRoundTripTests.cs
3	8	src/DungeonMaster.App.Tests/Views/FloorSidebarItemKeyboardFocusTests.cs
1	2	src/DungeonMaster.App.Tests/Views/FloorSidebarItemNameToolTipTests.cs
3	8	src/DungeonMaster.App.Tests/Views/FloorSidebarItemSelectionTests.cs
2	1	src/DungeonMaster.App.Tests/Views/KeyChordTests.cs
4	9	src/DungeonMaster.App.Tests/Views/StartSessionButtonTests.cs
8	4	src/DungeonMaster.App.Tests/Views/ZoomLevelGuardTests.cs
29	48	src/DungeonMaster.App.UiTests/AppSession.cs
2	4	src/DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs
5	8	src/DungeonMaster.App.UiTests/DungeonListPageInteractionTests.cs
34	57	src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs
6	10	src/DungeonMaster.App.UiTests/UiTestEnvironment.cs
6	13	src/DungeonMaster.App.UiTests/UiaFocus.cs
```

At the tip, `.sir/backlog.md` line 44's own command, `git grep -hE '^[[:space:]]*/// [^<[:space:]]' <tip> -- 'src/DungeonMaster.App.UiTests/*.cs' | wc -l`, should print 0 (129 at `02972d6`; 0 on the predicted copy by `desc_shape.py` ONESPACE and by `cat <root>/*.cs | grep -E ... | wc -l`), with the row's three controls run beside it.

## 9. Gate 2 decisions

Settled at Gate 2: D8 and D11 were asked and decided option 1; D9 (by the boundary regex the rows' checks share), D10 (by discussion D3) and D12 (by discussion D4) were signed at option 1 as rows of spec.md's Assumptions table. The options below are kept as drafted for the record.

- D8, the `<summary>` holding two `<para>` blocks (R6; `Graphics/FloorMapDrawableExecutionTests.cs:6-26` at `02972d6`). Discussion D3 left its handling to this phase. Option 1 (drafted): move both `<para>` blocks into a new `<remarks>` directly after `</summary>`, one sentence per line, as D7 of the 20261210-1842-unit-ui-test-summary-shape Gate 2 decided for 3 App.UnitTests elements; App.Tests tip NOTFORM=0 and line-41 count 0; words unchanged (DOCW, which ignores the six structural tags, is unchanged on the file). Option 2: leave the element as it is; App.Tests tip census `TOTAL FILES=37 SUMMARIES=239 SUMBLOCKS=238 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` and line-41 count 3 (its base lines 13, 20 and 23 hold a boundary; derived from the base counts, not run on a copy), which fails line 41's and line 43's App.Tests checks; Gate 3 would carry a row naming it. Option 3: drop the `<para>` and `</para>` lines and fold their six sentences into the `<summary>`: reaches the form but turns a separate note into summary text, which changes what a tooltip shows first (judgment; not measured).
- D9, a period-ended lead-in before a sentence (R8: `MASTER-160.`, `THAT A FLOOR DRAG-AND-DROP REORDER SUCCEEDS.`, `THE MOUSE CURSOR SHAPE.`, `UNITS.`). Option 1 (drafted): each on its own line, which is what R3's boundary gives and what lines 41 and 44 and the section 9 rule ask. Option 2: keep each lead-in on the line of the sentence after it; that line then holds a boundary, so App.Tests' line-41 count at the tip is 1 (the `MASTER-160.` line) and App.UiTests' DMID is 3 more than option 1's (T3 control f shows one), so the rows' checks fail.
- D10, the sentence ending in a colon before a list (R9; `FloorSidebarAutomationTests.cs:20-21`). Option 1 (drafted): keep the colon, words unchanged per discussion D3; the line ends on `:` and `desc_shape.py` counts it DEND (1 at the tip, frozen in `desc-T3-expected.txt`). Option 2: change the colon to a period so the line meets section 9's "ending with a period"; a punctuation change discussion D3 forbids (DOCW would move), so it needs D3 amended.
- D11, the tag-only lines of App.UiTests' rewritten elements (R7). Option 1 (drafted): keep them at their base bytes, `/// <para>`, `/// </para>` and the other tags at one space; every `<para>` tag line of App.UiTests takes that form at the base (`grep -c '/// <para>'` over its concatenated files printed 18, `grep -c "///<TAB><TAB><"` printed 5, none of them a `<para>`), the tag lines are not descriptions (the I1 program skips them), and only description lines change. Option 2: move each tag line inside a rewritten element to two tabs, the App.Tests and App.UnitTests `<para>` form (`///<TAB><TAB><para>` 52 and 29 lines there); the 6 files hold 15 `/// <para>` lines (`grep -c '/// <para>'` per file in command order 6, 1, 2, 4, 0, 2; not measured how many sit inside a rewritten element, so up to 15 lines and their `</para>` closers would change), and the project would then mix both forms unless all 18 pairs moved (T3 control g shows only DOCX sees the difference).
- D12, the I1 remainder (section 2.5: 4 lines in 3 elements that hold none of line 44's 129). Option 1 (drafted): per discussion D4, the population stays line 44's predicate and the 4 lines are left; Gate 3 carries a row for them (no backlog row holds the I1 population, `grep -n 'I1'` over `.sir/backlog.md` matched only line 44's own text). Option 2: widen to the I1 population of App.UiTests, splitting the two single-line elements into opener, text and closer lines and reflowing the `<exception>` text; measured on a separate scratch copy, App.UiTests' `desc_shape.py census` then reads `TOTAL FILES=9 ONESPACE=0 I1=0 DESC=149 DTAB=0 DEND=1 DMID=0 FILESOUT=1` (only R9's colon left) and `AppSession.cs` LF=502, `UiaFocus.cs` LF=77 (500 and 75 under option 1), closing I1 for App.UiTests at the cost of a scope change D4 reserved.

## 10. Not in scope, each with its route

- DungeonMaster.Tests (345 out-of-form summaries in 55 files; 325 two-sentence summary lines): Gate 3 rewrites `.sir/backlog.md` line 41 to DungeonMaster.Tests 325 and line 43 to DungeonMaster.Tests 345 in 55 files, and removes line 44 (discussion D2 and D6).
- The 4 App.UiTests I1 lines in 3 elements (`AppSession.cs` 142 and 144-145, `UiaFocus.cs` 41) left by D12 option 1: Gate 3 carries a row.
- The I1 population elsewhere in `src` (198 lines in 17 files at the base by the I1 program; 58 lines in 13 files on the predicted copy, 4 of them the App.UiTests lines above): no backlog row holds it (`.sir/lessons.md` line 39 records the program and filed none); Gate 3 carries a row.
- Description lines outside `<summary>` that wrap a sentence or hold two (`desc_shape.py census` over `src` on the predicted copy: `TOTAL FILES=418 ONESPACE=0 I1=58 DESC=2949 DTAB=202 DEND=1233 DMID=455 FILESOUT=133`, an upper bound, since DEND also counts single-line elements and lines ending in other punctuation; App.Tests' share `TOTAL FILES=37 ONESPACE=0 I1=0 DESC=305 DTAB=60 DEND=191 DMID=56 FILESOUT=29`, where DTAB counts three-tab `<para>` text in `Hosting/`): no backlog row holds them; Gate 3 carries a row.
- Running App.UiTests' Appium suite: it is compiled and documentation-built, and no code line changes.
