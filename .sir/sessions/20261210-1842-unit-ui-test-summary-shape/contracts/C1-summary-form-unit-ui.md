# C1: Section 9 form for every `<summary>` in App.UnitTests and App.UiTests, and the instruments

Session 20261210-1842-unit-ui-test-summary-shape. Frozen at Gate 2. Every figure below was measured by the architect against the worktree `C:/dm-wt/20261210-1842-unit-ui-test-summary-shape` at `fe3c111` (named "base"), or on the architect's scratch copy of the tree with section 3's targets applied (named "predicted"), with the command beside it. The architect read no git: the base copy is a byte copy of the worktree's `src` and five root files (517 files under `src`, bin, obj and TestResults skipped; a sha256 comparison of every one against the worktree printed `FILES 517 517 DIFFER 0`), and its `summary_shape.py census` over `src` equals the worktree's (`diff` exit 0). Session-relative name: `C1` is this file, in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-1842-unit-ui-test-summary-shape/contracts/`, beside the six LF files named in sections 4 and 6. Every rule and instrument here is a rule whose end state is `applied`; none is an operation another task calls.

Gate 2 decided D7 option 1 and D8 option 1 (section 9), the options this contract was written to, so sections 3 to 8 and the LF files stand as measured.

## 1. The rules

Source: dotnet-format section 9, "## 9. XML Documentation Comments": heading at line 408 of this session's `disciplines/test.md`, rules at its lines 413 ("Tag descriptions go on a **new line**, indented with **two tabs** from the `///` marker") and 416 ("Line breaks occur only at sentence boundaries. Never break a sentence across multiple `///` lines. Each new `///` continuation line begins a new sentence."); the same text at lines 413, 418 and 421 of `disciplines/backend.md`. The rules below are those of `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/C1-summary-form.md` section 1 (R1-R8, frozen by that session), applied to this session's 103 elements.

- R1. Three kinds of line in a `<summary>` element, all CRLF-terminated, with no trailing whitespace: the opener `<indent>/// <summary>`, one or more text lines `<indent>///<TAB><TAB><sentence>`, and the closer `<indent>/// </summary>`. `<indent>` is tabs only (none or one here), the same on every line of the element, and is the element's indentation at the base. At the base every one of the 103 openers is exactly `<indent>/// <summary>` and every closer exactly `<indent>/// </summary>` (asserted by the architect's predictor for each element), so only text lines change.
- R2. One sentence per text line; the line ends with its sentence's period. No line-length limit applies.
- R3. A sentence boundary is a period followed by whitespace and then an uppercase letter, a digit, `<`, `(` or `"` (the regex `\.\s+[A-Z0-9<("]`). For every one of the 100 elements without `<para>`, joining the text lines with one space and breaking at each boundary gives exactly the same lines as breaking only after a text line that ends in `.` (the predictor asserted the two readings equal for each), so no period inside a sentence (`bounds.Top`, `1.25`, `16.8`, `2.5`, `DungeonMaster.App.App`, `Application.Current`) and no line-final period is ambiguous.
- R4. Words, punctuation and inline tags are unchanged. The text after `///` and its prefix whitespace on each base text line is kept byte for byte; consecutive lines of one sentence are joined with exactly one space (0x20); the only exception is R6's one hyphen.
- R5. Prefix: every text line takes `<indent>///<TAB><TAB>`. In App.UiTests every one of the 41 elements carries `<indent>/// ` (one space) at the base and takes the two tabs (Gate 1 D3: indentation may move).
- R6. A `<para>` inside a `<summary>` (3 elements, all in App.UnitTests: `Theme/MauiConversionMatrixTests.cs` base lines 167-183, `Theme/MauiPropertyTypeTests.cs` base lines 287-297 and 353-366) cannot be in the form, since its `<para>` and `</para>` lines end in no period. Gate 2 decision D7, option 1 (section 9): the text before `<para>` stays in the `<summary>`; the `<para>` block moves, with its `<para>` and `</para>` lines, into a new `<remarks>` element placed directly after `</summary>` (none of the three members has a `<remarks>` at the base; the line after each closer is `<TAB>[Fact]`, `<TAB>[Fact]` and `<TAB>private static IEnumerable<Type> XamlObjectModelTypes()`); the moved lines take the form `<indent>///<TAB><TAB><para>`, one sentence per `<indent>///<TAB><TAB>` line, `<indent>///<TAB><TAB></para>`, and the element is closed by `<indent>/// </remarks>`. That is exactly R7 of the 20261209-1756-app-summary-docs contract, and the form the `<para>` lines of App.UnitTests already take: `grep -rh "///<TAB><TAB><para>" --include=*.cs <project root> | wc -l` (a real tab in the pattern) printed 29 at the base, in 11 files (`grep -rl ... | wc -l`), 3 of them the R6 elements' own, and 29 on the predicted copy.
- R7. One line ends in a hyphen that splits a compound word: `Theme/MauiPropertyTypeTests.cs` base line 293 ends `any behaviour-` and line 294 begins `preserving edit`, inside the second `<para>` (the only `///` line ending in `-` in either project: `grep -rnE '///.*-\s*$' --include=*.cs` over the two project roots printed that one line; controls `///<TAB><TAB>behaviour-` printed 1 and `///<TAB><TAB>behaviour` 0). Gate 2 decision D8, option 1: the two join with no space, `behaviour-preserving`.
- R8. Nothing else changes: no other doc element (`<remarks>`, `<param>`, `<returns>`, ...), no element already in form, no non-`///` line, no other file. CRLF terminators throughout; no file gains or loses a BOM (BOM=0 on every line of section 4); LONECR=0 before and after.
- W1. Writing the files (`.sir/lessons.md` line 20 at `fe3c111`): `Edit` only, never `Write` on an existing file and never `sed -i`; `Edit` strips trailing whitespace from `new_string`, so never end a `new_string` on whitespace and key each edit on text. No target line ends on whitespace. Non-ASCII text is kept as it stands: target lines hold U+2014 EM DASH (UTF-8 `E2 80 94`) and, in `Theme/MauiPropertyTypeTests.cs`, U+2026 HORIZONTAL ELLIPSIS (`E2 80 A6`) inside `<c>{StaticResource Dm…}</c>`.

### 1.1 Why each element is out of form

The predictor (architect scratch `tools/predict.py`, run over the base copy of each project with the files of sections 4's commands) prints one `CLASS` line per out-of-form element, 62 for App.UnitTests and 41 for App.UiTests, 103 in all; `grep '^CLASS' | awk '{print $2}' | sort | uniq -c` over its two outputs printed:

```text
      3 PARA
     17 SPACE+WRAP-MANY
     10 SPACE+WRAP-ONE
     14 SPACE-ONLY
     23 WRAP-MANY
     36 WRAP-ONE
```

- WRAP-ONE (36, App.UnitTests): one sentence wrapped across two or more `///<TAB><TAB>` lines.
- WRAP-MANY (23, App.UnitTests): several sentences, at least one of them crossing a line break (for example `Fixtures/AppFixture.cs` 47-52, where `Non-null for the fixture's whole` / `lifetime.` is one sentence on two lines).
- PARA (3, App.UnitTests): a `<para>` block inside the summary (R6); in all three the summary's own sentence and the `<para>` sentences are also wrapped.
- SPACE-ONLY (14, App.UiTests): one sentence on one line, out of form only because the prefix is `/// ` (one space) instead of two tabs.
- SPACE+WRAP-ONE (10) and SPACE+WRAP-MANY (17, App.UiTests): the one-space prefix and a sentence crossing a line break (one sentence, or several).

No element is out of form for any other reason: the predictor asserted, for each, that the opener and closer are exact, every text line has no trailing whitespace, and every sentence ends with a period; none holds `<list>`, `<item>`, `<br` or `<code>` (`grep -cE` over the architect's dump of the 103 elements printed 0; control `<list type="bullet">` printed 1). No element needs a word changed: DOCW is unchanged on every file of the predicted copy (section 6).

The 103 lines, `kind relpath:opener-closer lines=<text lines before any para> sentences=<sentences in them>` (base line numbers):

```text
WRAP-ONE AppSessionSwitchParityTests.cs:33-36 lines=2 sentences=1
WRAP-ONE AppSessionSwitchParityTests.cs:72-76 lines=3 sentences=1
WRAP-ONE Assets/ObjectAssets/ObjectKindInfoTests.cs:8-12 lines=3 sentences=1
WRAP-ONE Assets/ObjectAssets/ObjectKindInfoTests.cs:36-39 lines=2 sentences=1
WRAP-ONE Controls/BookmarkTabShapeNotchTests.cs:8-12 lines=3 sentences=1
WRAP-ONE Controls/BookmarkTabShapeNotchTests.cs:41-44 lines=2 sentences=1
WRAP-ONE Controls/BookmarkTabShapeNotchTests.cs:47-50 lines=2 sentences=1
WRAP-MANY Controls/BookmarkTabShapeNotchTests.cs:53-58 lines=4 sentences=2
WRAP-MANY Controls/BookmarkTabShapeNotchTests.cs:67-77 lines=9 sentences=4
WRAP-ONE Controls/BookmarkTabShapeNotchTests.cs:103-107 lines=3 sentences=1
WRAP-ONE DatabasePathSelectionTests.cs:5-9 lines=3 sentences=1
WRAP-ONE DatabasePathSelectionTests.cs:33-36 lines=2 sentences=1
WRAP-MANY Fixtures/AppFixture.cs:8-12 lines=3 sentences=2
WRAP-ONE Fixtures/AppFixture.cs:32-35 lines=2 sentences=1
WRAP-MANY Fixtures/AppFixture.cs:47-52 lines=4 sentences=3
WRAP-ONE Fixtures/AppFixtureTests.cs:7-10 lines=2 sentences=1
WRAP-MANY Fixtures/AppFixtureTests.cs:20-24 lines=3 sentences=2
WRAP-ONE Fixtures/AppFixtureTests.cs:88-91 lines=2 sentences=1
WRAP-ONE Fixtures/AppTestCollection.cs:16-19 lines=2 sentences=1
WRAP-ONE Fixtures/AppTestCollection.cs:23-26 lines=2 sentences=1
WRAP-ONE Fixtures/FakeDispatcher.cs:24-27 lines=2 sentences=1
WRAP-MANY Fixtures/FakeDispatcher.cs:96-100 lines=3 sentences=2
WRAP-MANY Theme/BindablePropertyDefaultTests.cs:12-18 lines=5 sentences=2
WRAP-MANY Theme/BindablePropertyDefaultTests.cs:63-68 lines=4 sentences=2
WRAP-MANY Theme/BindablePropertyDefaultTests.cs:75-80 lines=4 sentences=2
WRAP-MANY Theme/BindablePropertyDefaultTests.cs:98-104 lines=5 sentences=2
WRAP-ONE Theme/BindablePropertyDefaultTests.cs:140-143 lines=2 sentences=1
WRAP-ONE Theme/BindablePropertyDefaultTests.cs:202-205 lines=2 sentences=1
WRAP-ONE Theme/BindablePropertyDefaultTests.cs:263-266 lines=2 sentences=1
WRAP-ONE Theme/BindablePropertyDefaultTests.cs:299-302 lines=2 sentences=1
WRAP-ONE Theme/BindablePropertyDefaultTests.cs:320-323 lines=2 sentences=1
WRAP-MANY Theme/BindablePropertyDefaultTests.cs:337-341 lines=3 sentences=2
WRAP-ONE Theme/DmThemeResolutionTests.cs:12-15 lines=2 sentences=1
WRAP-MANY Theme/DmThemeResolutionTests.cs:58-62 lines=3 sentences=2
WRAP-MANY Theme/DmThemeResolutionTests.cs:73-77 lines=3 sentences=2
WRAP-ONE Theme/DmThemeResolutionTests.cs:88-91 lines=2 sentences=1
WRAP-ONE Theme/DmThemeResolutionTests.cs:182-185 lines=2 sentences=1
WRAP-ONE Theme/DmThemeResolutionTests.cs:221-224 lines=2 sentences=1
WRAP-MANY Theme/DmThemeResolutionTests.cs:280-285 lines=4 sentences=2
WRAP-ONE Theme/DmThemeResolutionTests.cs:299-303 lines=3 sentences=1
WRAP-ONE Theme/MauiConversionMatrixTests.cs:12-18 lines=5 sentences=1
WRAP-MANY Theme/MauiConversionMatrixTests.cs:40-44 lines=3 sentences=2
WRAP-MANY Theme/MauiConversionMatrixTests.cs:56-61 lines=4 sentences=2
WRAP-MANY Theme/MauiConversionMatrixTests.cs:72-76 lines=3 sentences=2
PARA Theme/MauiConversionMatrixTests.cs:167-183 lines=2 sentences=1
WRAP-ONE Theme/MauiConversionMatrixTests.cs:255-258 lines=2 sentences=1
WRAP-MANY Theme/MauiConversionMatrixTests.cs:351-357 lines=5 sentences=2
WRAP-MANY Theme/MauiConversionMatrixTests.cs:388-395 lines=6 sentences=3
WRAP-ONE Theme/MauiPropertyTypeTests.cs:11-16 lines=4 sentences=1
WRAP-MANY Theme/MauiPropertyTypeTests.cs:45-50 lines=4 sentences=2
WRAP-MANY Theme/MauiPropertyTypeTests.cs:62-66 lines=3 sentences=2
WRAP-ONE Theme/MauiPropertyTypeTests.cs:114-118 lines=3 sentences=1
WRAP-MANY Theme/MauiPropertyTypeTests.cs:129-133 lines=3 sentences=2
WRAP-ONE Theme/MauiPropertyTypeTests.cs:212-215 lines=2 sentences=1
PARA Theme/MauiPropertyTypeTests.cs:287-297 lines=2 sentences=1
WRAP-ONE Theme/MauiPropertyTypeTests.cs:332-335 lines=2 sentences=1
PARA Theme/MauiPropertyTypeTests.cs:353-366 lines=2 sentences=1
WRAP-ONE Theme/MauiPropertyTypeTests.cs:388-391 lines=2 sentences=1
WRAP-MANY Theme/MauiPropertyTypeTests.cs:414-420 lines=5 sentences=2
WRAP-ONE ViewModels/FloorScopedRefreshTests.cs:16-21 lines=4 sentences=1
WRAP-ONE ViewModels/FloorScopedRefreshTests.cs:232-236 lines=3 sentences=1
WRAP-ONE ViewModels/FloorScopedRefreshTests.cs:346-350 lines=3 sentences=1
SPACE-ONLY AppSession.cs:14-16 lines=1 sentences=1
SPACE-ONLY AppSession.cs:39-41 lines=1 sentences=1
SPACE+WRAP-ONE AppSession.cs:51-54 lines=2 sentences=1
SPACE-ONLY AppSession.cs:78-80 lines=1 sentences=1
SPACE+WRAP-MANY AppSession.cs:95-99 lines=3 sentences=2
SPACE+WRAP-ONE AppSession.cs:103-106 lines=2 sentences=1
SPACE-ONLY AppSession.cs:130-132 lines=1 sentences=1
SPACE-ONLY AppSession.cs:238-240 lines=1 sentences=1
SPACE+WRAP-MANY AppSession.cs:298-303 lines=4 sentences=2
SPACE-ONLY AppSession.cs:307-309 lines=1 sentences=1
SPACE-ONLY AppSession.cs:341-343 lines=1 sentences=1
SPACE+WRAP-ONE AppSession.cs:346-349 lines=2 sentences=1
SPACE+WRAP-ONE AppSession.cs:374-377 lines=2 sentences=1
SPACE-ONLY AppSession.cs:413-415 lines=1 sentences=1
SPACE+WRAP-ONE AppSession.cs:433-436 lines=2 sentences=1
SPACE+WRAP-ONE AppSession.cs:494-497 lines=2 sentences=1
SPACE+WRAP-ONE AppSessionDatabaseTests.cs:8-11 lines=2 sentences=1
SPACE+WRAP-MANY AppSessionDatabaseTests.cs:27-32 lines=4 sentences=2
SPACE+WRAP-MANY AppSessionDatabaseTests.cs:251-255 lines=3 sentences=2
SPACE-ONLY DungeonListPageInteractionTests.cs:7-9 lines=1 sentences=1
SPACE-ONLY FloorSidebarAutomationTests.cs:11-13 lines=1 sentences=1
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:154-159 lines=4 sentences=2
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:167-177 lines=9 sentences=4
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:180-198 lines=17 sentences=6
SPACE+WRAP-ONE FloorSidebarAutomationTests.cs:201-204 lines=2 sentences=1
SPACE-ONLY FloorSidebarAutomationTests.cs:217-219 lines=1 sentences=1
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:233-238 lines=4 sentences=2
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:251-261 lines=9 sentences=3
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:273-280 lines=6 sentences=3
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:298-307 lines=8 sentences=4
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:327-335 lines=7 sentences=3
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:353-358 lines=4 sentences=2
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:373-377 lines=3 sentences=2
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:413-419 lines=5 sentences=3
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:450-456 lines=5 sentences=3
SPACE+WRAP-MANY FloorSidebarAutomationTests.cs:491-495 lines=3 sentences=2
SPACE+WRAP-ONE UiTestEnvironment.cs:6-9 lines=2 sentences=1
SPACE-ONLY UiTestEnvironment.cs:56-58 lines=1 sentences=1
SPACE+WRAP-ONE UiTestEnvironment.cs:94-97 lines=2 sentences=1
SPACE-ONLY UiaFocus.cs:6-8 lines=1 sentences=1
SPACE-ONLY UiaFocus.cs:38-40 lines=1 sentences=1
```

## 2. The instruments

All three are frozen by earlier sessions, cited by absolute path, used unchanged, read no git, and run against a root or log given as an argument.

### 2.1 Form and fingerprints: `summary_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py <mode> ...` (modes `selftest`, `census <root>`, `shape <root> <relative path>...`); its docstring defines every field. SUMBLOCKS counts elements matching the section 9 regex `^(\t*)/// <summary>\r\n(?:\1///\t\t\S[^\r\n]*\.\r\n)+\1/// </summary>\r\n`, NOTFORM = SUMMARIES - SUMBLOCKS, MIDSENT counts text lines of SUMBLOCKS elements holding a boundary, XMLBAD counts `///` runs that do not parse as XML, DOCW hashes the doc text with all whitespace and the six tags `<summary> </summary> <remarks> </remarks> <para> </para>` removed (so it is unchanged by R6's move), CODE and CODEX hash the non-`///` lines (CODEX exactly), DOCX hashes every `///` line exactly (CR excluded), and LF, CR, LONECR and BOM are byte counts. `shape` and `census` print one line per file and then a `TOTAL FILES=...` line; a `shape` over one file prints exactly two lines.

Measured: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py selftest` printed `SELFTEST PASS=29 FAIL=0` as its last line.

Fitness:

- DOCW is blind to a lost or added space (control c of T1 and T2) and to R7's hyphen reading (control e of T1); the exact-target check (DOCX against the expected file) is what proves R4 and R7.
- DOCX excludes CR, so a lost CR is seen by CR=LF and NOTFORM, not DOCX (control d of T1 and T2).
- XMLBAD sees a `<para>` left without its closer in the new `<remarks>` (control f of T1).

### 2.2 `sentence_lines.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py` (`selftest` printed `SELFTEST PASS=6 FAIL=0`). Not a criterion instrument this session: its `count` printed `COUNT 0` for both project roots at the base and on the predicted copy, and `COUNT 381` over `src` at both (backlog row "Put each sentence of the 381 two-sentence `<summary>` text lines ..." filed by 20261209-1949-summary-sentences-handler-check is unaffected).

### 2.3 Documentation build: `doc_diag.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/doc_diag.py <build log>`. NON1591 counts every C# diagnostic line whose code is not CS1591, from any project, so it sees a broken cref (CS1574) or malformed doc XML (CS1570) in App.UnitTests and App.UiTests. Section 7.2 measures that it fires in both.

## 3. Targets

The base text lines of each element and the lines they become, generated from the architect's predicted copy by a line diff against the base copy (Python `difflib.SequenceMatcher`, no junk heuristic, on the CRLF-split text; `-` base line, `+` target line; `<TAB>` is one tab byte; every line is CRLF-terminated). Line numbers are 1-based: base lines at `fe3c111`, target lines in the predicted file. Opener and closer lines that do not move are not repeated; in the three R6 hunks the `</summary>` and `<remarks>` lines appear as `+` lines where they were inserted and the base `</summary>` line becomes `</remarks>`. Totals: T1 68 hunks, 194 base lines to 87; T2 41 hunks, 132 base lines to 71. Where an implementer reads a rule differently from this listing, the listing is the frozen reading and the difference is an escalation, not a local choice.

### 3.1 T1: App.UnitTests

#### `DungeonMaster.App.UnitTests/AppSessionSwitchParityTests.cs`

Base lines 34-35 become target lines 34:

```text
- <TAB>///<TAB><TAB>Asserts that the string literal assigned to the harness's <c>DatabasePathSwitch</c>
- <TAB>///<TAB><TAB>const equals <see cref="DatabasePathSelection.SwitchName"/>, compared ordinally.
+ <TAB>///<TAB><TAB>Asserts that the string literal assigned to the harness's <c>DatabasePathSwitch</c> const equals <see cref="DatabasePathSelection.SwitchName"/>, compared ordinally.
```

Base lines 73-75 become target lines 72:

```text
- <TAB>///<TAB><TAB>Returns the repository root: the first ancestor of <see cref="AppContext.BaseDirectory"/>
- <TAB>///<TAB><TAB>holding both a <c>.git</c> entry, a directory in a clone or a file in a linked worktree,
- <TAB>///<TAB><TAB>and a <c>src/DungeonMaster.App</c> directory.
+ <TAB>///<TAB><TAB>Returns the repository root: the first ancestor of <see cref="AppContext.BaseDirectory"/> holding both a <c>.git</c> entry, a directory in a clone or a file in a linked worktree, and a <c>src/DungeonMaster.App</c> directory.
```

#### `DungeonMaster.App.UnitTests/Assets/ObjectAssets/ObjectKindInfoTests.cs`

Base lines 9-11 become target lines 9:

```text
- ///<TAB><TAB>Guards <see cref="ObjectKindInfo"/>: every method rejects <see cref="ObjectKind.None"/> and
- ///<TAB><TAB>values outside the declared members, and every real kind keeps the output it had before
- ///<TAB><TAB>that guard existed.
+ ///<TAB><TAB>Guards <see cref="ObjectKindInfo"/>: every method rejects <see cref="ObjectKind.None"/> and values outside the declared members, and every real kind keeps the output it had before that guard existed.
```

Base lines 37-38 become target lines 35:

```text
- <TAB>///<TAB><TAB>The pinned output of every method for every defined kind except
- <TAB>///<TAB><TAB><see cref="ObjectKind.None"/>, as the code at fd429e3 produced it.
+ <TAB>///<TAB><TAB>The pinned output of every method for every defined kind except <see cref="ObjectKind.None"/>, as the code at fd429e3 produced it.
```

#### `DungeonMaster.App.UnitTests/Controls/BookmarkTabShapeNotchTests.cs`

Base lines 9-11 become target lines 9:

```text
- ///<TAB><TAB>Guards the notch clamp in <see cref="BookmarkTabShape.PathForBounds"/>: the notch may rise
- ///<TAB><TAB>at most to half the ribbon's height, so the apex never reaches the top edge and the path
- ///<TAB><TAB>never degenerates.
+ ///<TAB><TAB>Guards the notch clamp in <see cref="BookmarkTabShape.PathForBounds"/>: the notch may rise at most to half the ribbon's height, so the apex never reaches the top edge and the path never degenerates.
```

Base lines 42-43 become target lines 40:

```text
- <TAB>///<TAB><TAB>The default <see cref="BookmarkTabShape.NotchDepth"/>, duplicated here so a change to
- <TAB>///<TAB><TAB>the production default makes these facts fail rather than silently re-scaling them.
+ <TAB>///<TAB><TAB>The default <see cref="BookmarkTabShape.NotchDepth"/>, duplicated here so a change to the production default makes these facts fail rather than silently re-scaling them.
```

Base lines 48-49 become target lines 45:

```text
- <TAB>///<TAB><TAB>The index of the notch apex in the path <see cref="BookmarkTabShape.PathForBounds"/>
- <TAB>///<TAB><TAB>builds.
+ <TAB>///<TAB><TAB>The index of the notch apex in the path <see cref="BookmarkTabShape.PathForBounds"/> builds.
```

Base lines 54-57 become target lines 50-51:

```text
- <TAB>///<TAB><TAB>Asserts that the production default is still the value these facts were written
- <TAB>///<TAB><TAB>against.
- <TAB>///<TAB><TAB>Every height below is chosen relative to it, so a changed default would move
- <TAB>///<TAB><TAB>each case into a different branch of the clamp without failing anything.
+ <TAB>///<TAB><TAB>Asserts that the production default is still the value these facts were written against.
+ <TAB>///<TAB><TAB>Every height below is chosen relative to it, so a changed default would move each case into a different branch of the clamp without failing anything.
```

Base lines 68-76 become target lines 62-65:

```text
- <TAB>///<TAB><TAB>At every height below twice the default notch depth of 10 the half-height clamp binds,
- <TAB>///<TAB><TAB>and the apex must stay strictly below the top edge.
- <TAB>///<TAB><TAB>Height 10 is the case MASTER-148 is
- <TAB>///<TAB><TAB>about, and the only one of these three the old clamp reached: there it yielded a notch
- <TAB>///<TAB><TAB>of exactly 10, equal to the height, and the apex landed exactly on <c>bounds.Top</c>.
- <TAB>///<TAB><TAB>At 15 and 19 the old clamp yielded 10 as well, leaving the apex at 5 and at 9, both
- <TAB>///<TAB><TAB>strictly below the top edge, so neither of those cases discriminates against it.
- <TAB>///<TAB><TAB>Only
- <TAB>///<TAB><TAB>height 10 does.
+ <TAB>///<TAB><TAB>At every height below twice the default notch depth of 10 the half-height clamp binds, and the apex must stay strictly below the top edge.
+ <TAB>///<TAB><TAB>Height 10 is the case MASTER-148 is about, and the only one of these three the old clamp reached: there it yielded a notch of exactly 10, equal to the height, and the apex landed exactly on <c>bounds.Top</c>.
+ <TAB>///<TAB><TAB>At 15 and 19 the old clamp yielded 10 as well, leaving the apex at 5 and at 9, both strictly below the top edge, so neither of those cases discriminates against it.
+ <TAB>///<TAB><TAB>Only height 10 does.
```

Base lines 104-106 become target lines 93:

```text
- <TAB>///<TAB><TAB>At a height of 20, 40 or 60 with the default notch depth of 10 the clamp is not the
- <TAB>///<TAB><TAB>binding term, so the notch is exactly the notch depth and the change made for
- <TAB>///<TAB><TAB>MASTER-148 is invisible to the geometry a ribbon of that height already rendered.
+ <TAB>///<TAB><TAB>At a height of 20, 40 or 60 with the default notch depth of 10 the clamp is not the binding term, so the notch is exactly the notch depth and the change made for MASTER-148 is invisible to the geometry a ribbon of that height already rendered.
```

#### `DungeonMaster.App.UnitTests/DatabasePathSelectionTests.cs`

Base lines 6-8 become target lines 6:

```text
- ///<TAB><TAB>Pins each selection rule of <see cref="DatabasePathSelection.Select"/>: the override, the
- ///<TAB><TAB><c>--database-path</c> launch switch, the default, and every malformed switch that must fail
- ///<TAB><TAB>startup rather than fall back to the real database.
+ ///<TAB><TAB>Pins each selection rule of <see cref="DatabasePathSelection.Select"/>: the override, the <c>--database-path</c> launch switch, the default, and every malformed switch that must fail startup rather than fall back to the real database.
```

Base lines 34-35 become target lines 32:

```text
- <TAB>///<TAB><TAB>The prefix forms of the switch, each a single argument that starts with the switch name
- <TAB>///<TAB><TAB>without equalling it.
+ <TAB>///<TAB><TAB>The prefix forms of the switch, each a single argument that starts with the switch name without equalling it.
```

#### `DungeonMaster.App.UnitTests/Fixtures/AppFixture.cs`

Base lines 9-10 become target lines 9:

```text
- ///<TAB><TAB>Ambient MAUI state a XAML-declared control needs in order to construct, with no MAUI host
- ///<TAB><TAB>and no WinUI.
+ ///<TAB><TAB>Ambient MAUI state a XAML-declared control needs in order to construct, with no MAUI host and no WinUI.
```

Base lines 33-34 become target lines 32:

```text
- <TAB>///<TAB><TAB>Initializes the fixture: registers the dispatcher provider, then constructs the
- <TAB>///<TAB><TAB>application.
+ <TAB>///<TAB><TAB>Initializes the fixture: registers the dispatcher provider, then constructs the application.
```

Base lines 49-50 become target lines 47:

```text
- <TAB>///<TAB><TAB>Non-null for the fixture's whole
- <TAB>///<TAB><TAB>lifetime.
+ <TAB>///<TAB><TAB>Non-null for the fixture's whole lifetime.
```

#### `DungeonMaster.App.UnitTests/Fixtures/AppFixtureTests.cs`

Base lines 8-9 become target lines 8:

```text
- ///<TAB><TAB>Establishes each guarantee <see cref="AppFixture"/> makes, so that a consumer's failure can
- ///<TAB><TAB>be read as a failure of the consumer rather than of the fixture underneath it.
+ ///<TAB><TAB>Establishes each guarantee <see cref="AppFixture"/> makes, so that a consumer's failure can be read as a failure of the consumer rather than of the fixture underneath it.
```

Base lines 22-23 become target lines 21:

```text
- <TAB>///<TAB><TAB>Deliberately not a plausible token name, so that
- <TAB>///<TAB><TAB>adding a real token can never accidentally define it.
+ <TAB>///<TAB><TAB>Deliberately not a plausible token name, so that adding a real token can never accidentally define it.
```

Base lines 89-90 become target lines 87:

```text
- <TAB>///<TAB><TAB>A XAML-declared control constructs through the fixture, inflates its content, and its
- <TAB>///<TAB><TAB>bindable properties work.
+ <TAB>///<TAB><TAB>A XAML-declared control constructs through the fixture, inflates its content, and its bindable properties work.
```

#### `DungeonMaster.App.UnitTests/Fixtures/AppTestCollection.cs`

Base lines 17-18 become target lines 17:

```text
- <TAB>///<TAB><TAB>The collection name, used by both <c>[CollectionDefinition]</c> and every
- <TAB>///<TAB><TAB><c>[Collection]</c> attribute in this assembly.
+ <TAB>///<TAB><TAB>The collection name, used by both <c>[CollectionDefinition]</c> and every <c>[Collection]</c> attribute in this assembly.
```

Base lines 24-25 become target lines 23:

```text
- ///<TAB><TAB>Declares <see cref="AppFixture"/> as the collection fixture for
- ///<TAB><TAB><see cref="AppTestCollection.Name"/>.
+ ///<TAB><TAB>Declares <see cref="AppFixture"/> as the collection fixture for <see cref="AppTestCollection.Name"/>.
```

#### `DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs`

Base lines 25-26 become target lines 25:

```text
- <TAB>///<TAB><TAB>Always <see langword="false"/>: every thread is the dispatcher's thread here, so
- <TAB>///<TAB><TAB>nothing ever needs marshalling.
+ <TAB>///<TAB><TAB>Always <see langword="false"/>: every thread is the dispatcher's thread here, so nothing ever needs marshalling.
```

Base lines 97-98 become target lines 96:

```text
- <TAB>///<TAB><TAB>Raises <see cref="Tick"/>, so the event has a caller and the compiler does not report it
- <TAB>///<TAB><TAB>as never raised.
+ <TAB>///<TAB><TAB>Raises <see cref="Tick"/>, so the event has a caller and the compiler does not report it as never raised.
```

#### `DungeonMaster.App.UnitTests/Theme/BindablePropertyDefaultTests.cs`

Base lines 14-17 become target lines 14:

```text
- ///<TAB><TAB>XAML
- ///<TAB><TAB>cannot supply a <c>{StaticResource}</c> as a bindable property's default value, so the size
- ///<TAB><TAB>or family name is duplicated in code-behind; these facts fail if either side of the pair
- ///<TAB><TAB>moves without the other.
+ ///<TAB><TAB>XAML cannot supply a <c>{StaticResource}</c> as a bindable property's default value, so the size or family name is duplicated in code-behind; these facts fail if either side of the pair moves without the other.
```

Base lines 65-67 become target lines 62:

```text
- <TAB>///<TAB><TAB>The declaring type is a <see cref="Type"/>
- <TAB>///<TAB><TAB>rather than a source path: the fact reads the compiled declaration, so there is nothing
- <TAB>///<TAB><TAB>for a file name to point at.
+ <TAB>///<TAB><TAB>The declaring type is a <see cref="Type"/> rather than a source path: the fact reads the compiled declaration, so there is nothing for a file name to point at.
```

Base lines 77-79 become target lines 72:

```text
- <TAB>///<TAB><TAB>A family default drifts exactly the way a
- <TAB>///<TAB><TAB>size default does — the string is a second copy of a token's value with nothing tying
- <TAB>///<TAB><TAB>the two together — so it wants the same guard rather than a new mechanism.
+ <TAB>///<TAB><TAB>A family default drifts exactly the way a size default does — the string is a second copy of a token's value with nothing tying the two together — so it wants the same guard rather than a new mechanism.
```

Base lines 100-103 become target lines 93:

```text
- <TAB>///<TAB><TAB>A <c>[Theory]</c> whose <c>MemberData</c> returned nothing
- <TAB>///<TAB><TAB>runs zero cases and reports green, and a case whose <c>BindableProperty</c> field no
- <TAB>///<TAB><TAB>longer resolves would be a single red case rather than a shrunken guard — so the reached
- <TAB>///<TAB><TAB>count is DERIVED here by resolving every case, and compared against the case count.
+ <TAB>///<TAB><TAB>A <c>[Theory]</c> whose <c>MemberData</c> returned nothing runs zero cases and reports green, and a case whose <c>BindableProperty</c> field no longer resolves would be a single red case rather than a shrunken guard — so the reached count is DERIVED here by resolving every case, and compared against the case count.
```

Base lines 141-142 become target lines 131:

```text
- <TAB>///<TAB><TAB>Asserts that the numeric default the real <c>BindableProperty</c> carries equals the
- <TAB>///<TAB><TAB>value of the typography token it mirrors, as the live merged dictionaries hold it.
+ <TAB>///<TAB><TAB>Asserts that the numeric default the real <c>BindableProperty</c> carries equals the value of the typography token it mirrors, as the live merged dictionaries hold it.
```

Base lines 203-204 become target lines 192:

```text
- <TAB>///<TAB><TAB>Asserts that the font-family string the real <c>BindableProperty</c> carries equals the
- <TAB>///<TAB><TAB>value of the typography token it mirrors, as the live merged dictionaries hold it.
+ <TAB>///<TAB><TAB>Asserts that the font-family string the real <c>BindableProperty</c> carries equals the value of the typography token it mirrors, as the live merged dictionaries hold it.
```

Base lines 264-265 become target lines 252:

```text
- <TAB>///<TAB><TAB>Asserts that <c>DefaultValue</c> reports what was registered rather than a value that
- <TAB>///<TAB><TAB>merely happens to agree.
+ <TAB>///<TAB><TAB>Asserts that <c>DefaultValue</c> reports what was registered rather than a value that merely happens to agree.
```

Base lines 300-301 become target lines 287:

```text
- <TAB>///<TAB><TAB>Returns the <c>BindableProperty</c> a type declares for a property name, failing with a
- <TAB>///<TAB><TAB>message that names the field it looked for when the declaration is not there.
+ <TAB>///<TAB><TAB>Returns the <c>BindableProperty</c> a type declares for a property name, failing with a message that names the field it looked for when the declaration is not there.
```

Base lines 321-322 become target lines 307:

```text
- <TAB>///<TAB><TAB>Returns the static field that identifies a bindable property, or <see langword="null"/>
- <TAB>///<TAB><TAB>when the type declares none.
+ <TAB>///<TAB><TAB>Returns the static field that identifies a bindable property, or <see langword="null"/> when the type declares none.
```

Base lines 338-339 become target lines 323:

```text
- <TAB>///<TAB><TAB>Returns how many of a case set's named properties actually resolve to a
- <TAB>///<TAB><TAB><c>BindableProperty</c> field.
+ <TAB>///<TAB><TAB>Returns how many of a case set's named properties actually resolve to a <c>BindableProperty</c> field.
```

#### `DungeonMaster.App.UnitTests/Theme/DmThemeResolutionTests.cs`

Base lines 13-14 become target lines 13:

```text
- ///<TAB><TAB>Exercises <c>DmTheme</c> against the LIVE merged <c>Application.Current.Resources</c> the
- ///<TAB><TAB>running application reads, rather than against the text of the source that reads them.
+ ///<TAB><TAB>Exercises <c>DmTheme</c> against the LIVE merged <c>Application.Current.Resources</c> the running application reads, rather than against the text of the source that reads them.
```

Base lines 60-61 become target lines 59:

```text
- <TAB>///<TAB><TAB>Reading zero accessors passes
- <TAB>///<TAB><TAB>every enumeration in this class while resolving nothing at all.
+ <TAB>///<TAB><TAB>Reading zero accessors passes every enumeration in this class while resolving nothing at all.
```

Base lines 75-76 become target lines 73:

```text
- <TAB>///<TAB><TAB>Every comparison below is against a key the fixture
- <TAB>///<TAB><TAB>found there, so a fixture that merged nothing would make them all vacuous.
+ <TAB>///<TAB><TAB>Every comparison below is against a key the fixture found there, so a fixture that merged nothing would make them all vacuous.
```

Base lines 89-90 become target lines 86:

```text
- <TAB>///<TAB><TAB>Asserts that every public <c>DmTheme</c> accessor resolves, and that what it returns is
- <TAB>///<TAB><TAB>a value the live merged dictionaries actually hold under a <c>Dm</c> key.
+ <TAB>///<TAB><TAB>Asserts that every public <c>DmTheme</c> accessor resolves, and that what it returns is a value the live merged dictionaries actually hold under a <c>Dm</c> key.
```

Base lines 183-184 become target lines 179:

```text
- <TAB>///<TAB><TAB>Asserts that the two accessors whose generic arguments differ only by numeric width
- <TAB>///<TAB><TAB>resolve to their declared types and not to each other's.
+ <TAB>///<TAB><TAB>Asserts that the two accessors whose generic arguments differ only by numeric width resolve to their declared types and not to each other's.
```

Base lines 222-223 become target lines 217:

```text
- <TAB>///<TAB><TAB>The negative control: an accessor whose key is not declared anywhere throws, naming the
- <TAB>///<TAB><TAB>key.
+ <TAB>///<TAB><TAB>The negative control: an accessor whose key is not declared anywhere throws, naming the key.
```

Base lines 282-284 become target lines 276:

```text
- <TAB>///<TAB><TAB>Each one is a call site of the
- <TAB>///<TAB><TAB>private <c>Resolve&lt;T&gt;</c> with a fixed key and a fixed <c>T</c>, so reading them
- <TAB>///<TAB><TAB>all is how this assembly reaches the resolver.
+ <TAB>///<TAB><TAB>Each one is a call site of the private <c>Resolve&lt;T&gt;</c> with a fixed key and a fixed <c>T</c>, so reading them all is how this assembly reaches the resolver.
```

Base lines 300-302 become target lines 292:

```text
- <TAB>///<TAB><TAB>Every <c>Dm</c>-prefixed key the live merged <c>Application.Current.Resources</c> holds,
- <TAB>///<TAB><TAB>flattened across the merged dictionaries with the first declaration winning, which is
- <TAB>///<TAB><TAB>the one the resolver would find.
+ <TAB>///<TAB><TAB>Every <c>Dm</c>-prefixed key the live merged <c>Application.Current.Resources</c> holds, flattened across the merged dictionaries with the first declaration winning, which is the one the resolver would find.
```

#### `DungeonMaster.App.UnitTests/Theme/MauiConversionMatrixTests.cs`

Base lines 13-17 become target lines 13:

```text
- ///<TAB><TAB>Re-measures the conversion matrix that
- ///<TAB><TAB><c>DungeonMaster.Tests.App.Theme.TokenTypeMatchesTargetPropertyTests.WideningConversions</c>
- ///<TAB><TAB>carries as a hand-transcribed table, by doing what the original measurement did: calling
- ///<TAB><TAB><c>SetValue</c> with a boxed value of the source type on a real MAUI property and reading
- ///<TAB><TAB>the property back.
+ ///<TAB><TAB>Re-measures the conversion matrix that <c>DungeonMaster.Tests.App.Theme.TokenTypeMatchesTargetPropertyTests.WideningConversions</c> carries as a hand-transcribed table, by doing what the original measurement did: calling <c>SetValue</c> with a boxed value of the source type on a real MAUI property and reading the property back.
```

Base lines 42-43 become target lines 38:

```text
- <TAB>///<TAB><TAB>Restated from
- <TAB>///<TAB><TAB><c>TokenTypeMatchesTargetPropertyTests.WideningConversions</c>.
+ <TAB>///<TAB><TAB>Restated from <c>TokenTypeMatchesTargetPropertyTests.WideningConversions</c>.
```

Base lines 57-60 become target lines 52-53:

```text
- <TAB>///<TAB><TAB>The conversions the table's own doc comment records as DROPPED — the deliberate
- <TAB>///<TAB><TAB>absences from <c>WideningConversions</c>.
- <TAB>///<TAB><TAB>An absence nothing re-measures is a claim,
- <TAB>///<TAB><TAB>not a measurement.
+ <TAB>///<TAB><TAB>The conversions the table's own doc comment records as DROPPED — the deliberate absences from <c>WideningConversions</c>.
+ <TAB>///<TAB><TAB>An absence nothing re-measures is a claim, not a measurement.
```

Base lines 74-75 become target lines 67:

```text
- <TAB>///<TAB><TAB>Not a named colour, so that reading
- <TAB>///<TAB><TAB>back some other brush cannot pass by coincidence.
+ <TAB>///<TAB><TAB>Not a named colour, so that reading back some other brush cannot pass by coincidence.
```

Base lines 168-169 become target lines 160-162:

```text
- <TAB>///<TAB><TAB>Every conversion the table deliberately omits is still dropped, leaving the property
- <TAB>///<TAB><TAB>exactly as it was.
+ <TAB>///<TAB><TAB>Every conversion the table deliberately omits is still dropped, leaving the property exactly as it was.
+ <TAB>/// </summary>
+ <TAB>/// <remarks>
```

Base lines 171-181 become target lines 164-167:

```text
- <TAB>///<TAB><TAB>THE COMPARISON IS AGAINST THE VALUE READ BEFORE THE SET, NOT AGAINST
- <TAB>///<TAB><TAB><c>BindableProperty.DefaultValue</c>, AND THAT IS A MEASUREMENT RATHER THAN A
- <TAB>///<TAB><TAB>PREFERENCE.
- <TAB>///<TAB><TAB>Under <c>AppFixture</c> the application's merged theme dictionaries are
- <TAB>///<TAB><TAB>live, so the implicit <c>Button</c> style in <c>Implicit.xaml</c> has already set
- <TAB>///<TAB><TAB><c>CornerRadius</c> to <c>DmRadiusLoose</c> (4) on a freshly constructed
- <TAB>///<TAB><TAB><c>Button</c>; the MAUI default of <c>-1</c> is never observed here.
- <TAB>///<TAB><TAB>Asserting the
- <TAB>///<TAB><TAB>default would fail over correct behaviour.
- <TAB>///<TAB><TAB>"Unchanged" is also the stronger claim: it
- <TAB>///<TAB><TAB>is what "the value is dropped" actually means.
+ <TAB>///<TAB><TAB>THE COMPARISON IS AGAINST THE VALUE READ BEFORE THE SET, NOT AGAINST <c>BindableProperty.DefaultValue</c>, AND THAT IS A MEASUREMENT RATHER THAN A PREFERENCE.
+ <TAB>///<TAB><TAB>Under <c>AppFixture</c> the application's merged theme dictionaries are live, so the implicit <c>Button</c> style in <c>Implicit.xaml</c> has already set <c>CornerRadius</c> to <c>DmRadiusLoose</c> (4) on a freshly constructed <c>Button</c>; the MAUI default of <c>-1</c> is never observed here.
+ <TAB>///<TAB><TAB>Asserting the default would fail over correct behaviour.
+ <TAB>///<TAB><TAB>"Unchanged" is also the stronger claim: it is what "the value is dropped" actually means.
```

Base lines 183 become target lines 169:

```text
- <TAB>/// </summary>
+ <TAB>/// </remarks>
```

Base lines 256-257 become target lines 242:

```text
- <TAB>///<TAB><TAB>The matrix this class re-measures is the size the transcribed table states, so a pair
- <TAB>///<TAB><TAB>quietly dropped from either half fails here rather than shrinking the probe.
+ <TAB>///<TAB><TAB>The matrix this class re-measures is the size the transcribed table states, so a pair quietly dropped from either half fails here rather than shrinking the probe.
```

Base lines 352-356 become target lines 337-338:

```text
- <TAB>///<TAB><TAB><c>Frame</c> is obsolete, so its bindable property is reached by reflection rather than
- <TAB>///<TAB><TAB>by a symbol reference that would fail the build under TreatWarningsAsErrors.
- <TAB>///<TAB><TAB>It stays
- <TAB>///<TAB><TAB>in the matrix because <c>Frame.CornerRadius</c> is <c>System.Single</c> and is the rest
- <TAB>///<TAB><TAB>of the trap class the transcribed table records.
+ <TAB>///<TAB><TAB><c>Frame</c> is obsolete, so its bindable property is reached by reflection rather than by a symbol reference that would fail the build under TreatWarningsAsErrors.
+ <TAB>///<TAB><TAB>It stays in the matrix because <c>Frame.CornerRadius</c> is <c>System.Single</c> and is the rest of the trap class the transcribed table records.
```

Base lines 389-394 become target lines 371-373:

```text
- <TAB>///<TAB><TAB>Returns a fresh MAUI instance carrying the property that stands for the named target
- <TAB>///<TAB><TAB>type.
- <TAB>///<TAB><TAB>Every instance comes through <see cref="AppFixture.Construct{T}"/>, so a
- <TAB>///<TAB><TAB>construction failure is reported as the resource or element it could not resolve.
- <TAB>///<TAB><TAB>A
- <TAB>///<TAB><TAB>fresh instance per probe is what lets the dropped half compare against the default.
+ <TAB>///<TAB><TAB>Returns a fresh MAUI instance carrying the property that stands for the named target type.
+ <TAB>///<TAB><TAB>Every instance comes through <see cref="AppFixture.Construct{T}"/>, so a construction failure is reported as the resource or element it could not resolve.
+ <TAB>///<TAB><TAB>A fresh instance per probe is what lets the dropped half compare against the default.
```

#### `DungeonMaster.App.UnitTests/Theme/MauiPropertyTypeTests.cs`

Base lines 12-15 become target lines 12:

```text
- ///<TAB><TAB>Re-establishes, by reflection over the resolved <c>Microsoft.Maui.Controls</c> assembly,
- ///<TAB><TAB>the property-type tables that
- ///<TAB><TAB><c>DungeonMaster.Tests.App.Theme.TokenTypeMatchesTargetPropertyTests</c> carries as
- ///<TAB><TAB>hand-transcribed literals.
+ ///<TAB><TAB>Re-establishes, by reflection over the resolved <c>Microsoft.Maui.Controls</c> assembly, the property-type tables that <c>DungeonMaster.Tests.App.Theme.TokenTypeMatchesTargetPropertyTests</c> carries as hand-transcribed literals.
```

Base lines 46-49 become target lines 43-44:

```text
- <TAB>///<TAB><TAB>Properties whose declared type depends on the element that owns them — the trap class
- <TAB>///<TAB><TAB>the whole guard exists for.
- <TAB>///<TAB><TAB>Restated from
- <TAB>///<TAB><TAB><c>TokenTypeMatchesTargetPropertyTests.PropertyTypesByElement</c>.
+ <TAB>///<TAB><TAB>Properties whose declared type depends on the element that owns them — the trap class the whole guard exists for.
+ <TAB>///<TAB><TAB>Restated from <c>TokenTypeMatchesTargetPropertyTests.PropertyTypesByElement</c>.
```

Base lines 64-65 become target lines 59:

```text
- <TAB>///<TAB><TAB>Restated from
- <TAB>///<TAB><TAB><c>TokenTypeMatchesTargetPropertyTests.PropertyTypesByName</c>.
+ <TAB>///<TAB><TAB>Restated from <c>TokenTypeMatchesTargetPropertyTests.PropertyTypesByName</c>.
```

Base lines 115-117 become target lines 109:

```text
- <TAB>///<TAB><TAB>The six corner-radius-bearing pairs the table calls the trap class, named here so that
- <TAB>///<TAB><TAB>dropping one from <see cref="PropertyTypesByElement"/> fails rather than shrinking the
- <TAB>///<TAB><TAB>guard in silence.
+ <TAB>///<TAB><TAB>The six corner-radius-bearing pairs the table calls the trap class, named here so that dropping one from <see cref="PropertyTypesByElement"/> fails rather than shrinking the guard in silence.
```

Base lines 130-131 become target lines 122:

```text
- <TAB>///<TAB><TAB>The <c>Microsoft.Maui.Controls</c> assembly as actually resolved at run time, which is
- <TAB>///<TAB><TAB>the thing being read.
+ <TAB>///<TAB><TAB>The <c>Microsoft.Maui.Controls</c> assembly as actually resolved at run time, which is the thing being read.
```

Base lines 213-214 become target lines 204:

```text
- <TAB>///<TAB><TAB>Every element-independent entry states the type the resolved assembly declares, on
- <TAB>///<TAB><TAB>every type that declares it — which is the table's actual claim.
+ <TAB>///<TAB><TAB>Every element-independent entry states the type the resolved assembly declares, on every type that declares it — which is the table's actual claim.
```

Base lines 288-289 become target lines 278-280:

```text
- <TAB>///<TAB><TAB>Every <c>BindableProperty</c> the application declares reports a name, a return type
- <TAB>///<TAB><TAB>and a declaring type.
+ <TAB>///<TAB><TAB>Every <c>BindableProperty</c> the application declares reports a name, a return type and a declaring type.
+ <TAB>/// </summary>
+ <TAB>/// <remarks>
```

Base lines 292-295 become target lines 283:

```text
- <TAB>///<TAB><TAB>It reads the
- <TAB>///<TAB><TAB>real declarations rather than their spelling, so it holds under any behaviour-
- <TAB>///<TAB><TAB>preserving edit to the source text — which is precisely what a regular expression over
- <TAB>///<TAB><TAB>that source text cannot claim.
+ <TAB>///<TAB><TAB>It reads the real declarations rather than their spelling, so it holds under any behaviour-preserving edit to the source text — which is precisely what a regular expression over that source text cannot claim.
```

Base lines 297 become target lines 285:

```text
- <TAB>/// </summary>
+ <TAB>/// </remarks>
```

Base lines 333-334 become target lines 321:

```text
- <TAB>///<TAB><TAB>Returns every <c>BindableProperty</c> the application assembly declares as a public or
- <TAB>///<TAB><TAB>non-public static field, with the field's qualified name for reporting.
+ <TAB>///<TAB><TAB>Returns every <c>BindableProperty</c> the application assembly declares as a public or non-public static field, with the field's qualified name for reporting.
```

Base lines 354-355 become target lines 341-343:

```text
- <TAB>///<TAB><TAB>The types a themed XAML binding can actually target: the MAUI object model proper and
- <TAB>///<TAB><TAB>its shapes.
+ <TAB>///<TAB><TAB>The types a themed XAML binding can actually target: the MAUI object model proper and its shapes.
+ <TAB>/// </summary>
+ <TAB>/// <remarks>
```

Base lines 358-364 become target lines 346-347:

```text
- <TAB>///<TAB><TAB>Sweeping every exported type instead reports
- <TAB>///<TAB><TAB><c>Microsoft.Maui.Controls.Internals.GIFHeader.BackgroundColor</c>, an
- <TAB>///<TAB><TAB><c>System.Int32</c> field of a GIF decoder, as a counterexample to
- <TAB>///<TAB><TAB>"<c>BackgroundColor</c> is a <c>Color</c>".
- <TAB>///<TAB><TAB>Nothing in <c>Internals</c> is an element a
- <TAB>///<TAB><TAB><c>{StaticResource Dm…}</c> can bind onto, so it is not part of the claim the table
- <TAB>///<TAB><TAB>makes.
+ <TAB>///<TAB><TAB>Sweeping every exported type instead reports <c>Microsoft.Maui.Controls.Internals.GIFHeader.BackgroundColor</c>, an <c>System.Int32</c> field of a GIF decoder, as a counterexample to "<c>BackgroundColor</c> is a <c>Color</c>".
+ <TAB>///<TAB><TAB>Nothing in <c>Internals</c> is an element a <c>{StaticResource Dm…}</c> can bind onto, so it is not part of the claim the table makes.
```

Base lines 366 become target lines 349:

```text
- <TAB>/// </summary>
+ <TAB>/// </remarks>
```

Base lines 389-390 become target lines 372:

```text
- <TAB>///<TAB><TAB>Returns the declared type of a property on a specific owner, preferring the CLR
- <TAB>///<TAB><TAB>property and falling back to the attached <c>BindableProperty</c>'s return type.
+ <TAB>///<TAB><TAB>Returns the declared type of a property on a specific owner, preferring the CLR property and falling back to the attached <c>BindableProperty</c>'s return type.
```

Base lines 416-419 become target lines 398:

```text
- <TAB>///<TAB><TAB>A dotted
- <TAB>///<TAB><TAB>name is an attached property and is resolved against its named owner only; a bare name
- <TAB>///<TAB><TAB>is swept across every exported type that declares it, which is what makes the "same
- <TAB>///<TAB><TAB>type whatever element carries it" claim checkable rather than assumed.
+ <TAB>///<TAB><TAB>A dotted name is an attached property and is resolved against its named owner only; a bare name is swept across every exported type that declares it, which is what makes the "same type whatever element carries it" claim checkable rather than assumed.
```

#### `DungeonMaster.App.UnitTests/ViewModels/FloorScopedRefreshTests.cs`

Base lines 17-20 become target lines 17:

```text
- ///<TAB><TAB>Pins what a successful mutation leaves behind on the dungeon detail page (MASTER-094): the
- ///<TAB><TAB>nine floor-scoped commands refresh their own floor in place, the four membership- and
- ///<TAB><TAB>header-shaped commands keep the full reload, a failed command refreshes nothing, and the
- ///<TAB><TAB>composition root owns the one <c>MapEditorState</c> of the page's lifetime (MASTER-098).
+ ///<TAB><TAB>Pins what a successful mutation leaves behind on the dungeon detail page (MASTER-094): the nine floor-scoped commands refresh their own floor in place, the four membership- and header-shaped commands keep the full reload, a failed command refreshes nothing, and the composition root owns the one <c>MapEditorState</c> of the page's lifetime (MASTER-098).
```

Base lines 233-235 become target lines 230:

```text
- <TAB>///<TAB><TAB>Reaches the refresh with <c>Dungeon</c> null by loading three floors and then assigning
- <TAB>///<TAB><TAB><see langword="null"/> through the projection's public setter, so the floor list still
- <TAB>///<TAB><TAB>holds the floor being refreshed and only the missing projection can trigger the fallback.
+ <TAB>///<TAB><TAB>Reaches the refresh with <c>Dungeon</c> null by loading three floors and then assigning <see langword="null"/> through the projection's public setter, so the floor list still holds the floor being refreshed and only the missing projection can trigger the fallback.
```

Base lines 347-349 become target lines 342:

```text
- <TAB>///<TAB><TAB>A <see cref="DungeonDetailViewModel"/> over a substituted dispatcher that serves a
- <TAB>///<TAB><TAB>three-floor detail, accepts every command, and answers the floor-scoped read with
- <TAB>///<TAB><TAB><see cref="RefreshedFloor"/>: the middle floor with a changed name.
+ <TAB>///<TAB><TAB>A <see cref="DungeonDetailViewModel"/> over a substituted dispatcher that serves a three-floor detail, accepts every command, and answers the floor-scoped read with <see cref="RefreshedFloor"/>: the middle floor with a changed name.
```


### 3.2 T2: App.UiTests

#### `DungeonMaster.App.UiTests/AppSession.cs`

Base lines 15 become target lines 15:

```text
- /// One Appium session against one freshly launched <c>DungeonMaster.App.exe</c>.
+ ///<TAB><TAB>One Appium session against one freshly launched <c>DungeonMaster.App.exe</c>.
```

Base lines 40 become target lines 40:

```text
- <TAB>/// The launch switch whose following argument is the database file the app opens.
+ <TAB>///<TAB><TAB>The launch switch whose following argument is the database file the app opens.
```

Base lines 52-53 become target lines 52:

```text
- <TAB>/// The directory every session's database directory is created under: a folder named for this
- <TAB>/// project inside the system temp directory.
+ <TAB>///<TAB><TAB>The directory every session's database directory is created under: a folder named for this project inside the system temp directory.
```

Base lines 79 become target lines 78:

```text
- <TAB>/// The database file this session's app was launched against, through <see cref="DatabasePathSwitch"/>.
+ <TAB>///<TAB><TAB>The database file this session's app was launched against, through <see cref="DatabasePathSwitch"/>.
```

Base lines 96-98 become target lines 95-96:

```text
- <TAB>/// A new database path for one session: <c>dungeon-master.db</c> in a directory of its own under
- <TAB>/// <see cref="SessionDatabaseRoot"/>.
- <TAB>/// Creates nothing on disk.
+ <TAB>///<TAB><TAB>A new database path for one session: <c>dungeon-master.db</c> in a directory of its own under <see cref="SessionDatabaseRoot"/>.
+ <TAB>///<TAB><TAB>Creates nothing on disk.
```

Base lines 104-105 become target lines 102:

```text
- <TAB>/// The app's launch arguments that select <paramref name="databasePath"/>: the switch, one space,
- <TAB>/// then the path in double quotes.
+ <TAB>///<TAB><TAB>The app's launch arguments that select <paramref name="databasePath"/>: the switch, one space, then the path in double quotes.
```

Base lines 131 become target lines 128:

```text
- <TAB>/// Deletes a session database and its SQLite side files, then its directory if that is left empty.
+ <TAB>///<TAB><TAB>Deletes a session database and its SQLite side files, then its directory if that is left empty.
```

Base lines 239 become target lines 236:

```text
- <TAB>/// Launches the app under Appium and returns the open session.
+ <TAB>///<TAB><TAB>Launches the app under Appium and returns the open session.
```

Base lines 299-302 become target lines 296-297:

```text
- <TAB>/// Finds the element carrying <paramref name="automationId"/>, waiting on its appearance up to
- <TAB>/// <see cref="ElementTimeout"/>.
- <TAB>/// The wait is the driver's implicit wait — a condition wait on
- <TAB>/// the server, not a fixed delay.
+ <TAB>///<TAB><TAB>Finds the element carrying <paramref name="automationId"/>, waiting on its appearance up to <see cref="ElementTimeout"/>.
+ <TAB>///<TAB><TAB>The wait is the driver's implicit wait — a condition wait on the server, not a fixed delay.
```

Base lines 308 become target lines 303:

```text
- <TAB>/// How many elements currently carry <paramref name="automationId"/>, with no waiting at all.
+ <TAB>///<TAB><TAB>How many elements currently carry <paramref name="automationId"/>, with no waiting at all.
```

Base lines 342 become target lines 337:

```text
- <TAB>/// How long a condition wait keeps re-reading before it gives up.
+ <TAB>///<TAB><TAB>How long a condition wait keeps re-reading before it gives up.
```

Base lines 347-348 become target lines 342:

```text
- <TAB>/// Every element carrying <paramref name="automationId"/>, in tree order, waiting for the
- <TAB>/// first one to appear.
+ <TAB>///<TAB><TAB>Every element carrying <paramref name="automationId"/>, in tree order, waiting for the first one to appear.
```

Base lines 375-376 become target lines 369:

```text
- <TAB>/// The current UIA page source, re-read on a transient server failure until
- <TAB>/// <see cref="ConditionTimeout"/> elapses.
+ <TAB>///<TAB><TAB>The current UIA page source, re-read on a transient server failure until <see cref="ConditionTimeout"/> elapses.
```

Base lines 414 become target lines 407:

```text
- <TAB>/// Presses Tab once, by sending the key to the application window element.
+ <TAB>///<TAB><TAB>Presses Tab once, by sending the key to the application window element.
```

Base lines 434-435 become target lines 427:

```text
- <TAB>/// Re-evaluates <paramref name="condition"/> until it holds or
- <TAB>/// <see cref="ConditionTimeout"/> elapses; returns whether it came to hold.
+ <TAB>///<TAB><TAB>Re-evaluates <paramref name="condition"/> until it holds or <see cref="ConditionTimeout"/> elapses; returns whether it came to hold.
```

Base lines 495-496 become target lines 487:

```text
- <TAB>/// Ends the session, which closes the application window it launched, then deletes the
- <TAB>/// session's database.
+ <TAB>///<TAB><TAB>Ends the session, which closes the application window it launched, then deletes the session's database.
```

#### `DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs`

Base lines 9-10 become target lines 9:

```text
- /// The facts about a session's own database that need no Appium server: how its path is chosen,
- /// how it is passed to the app, and what is deleted when the session ends.
+ ///<TAB><TAB>The facts about a session's own database that need no Appium server: how its path is chosen, how it is passed to the app, and what is deleted when the session ends.
```

Base lines 28-31 become target lines 27-28:

```text
- <TAB>/// Values <see cref="AppSession.DatabaseArguments"/> cannot put inside double quotes unchanged:
- <TAB>/// a blank value, one containing a double quote, and one ending in a backslash.
- <TAB>/// Built here rather
- <TAB>/// than written as literals so the separator is the platform's own.
+ <TAB>///<TAB><TAB>Values <see cref="AppSession.DatabaseArguments"/> cannot put inside double quotes unchanged: a blank value, one containing a double quote, and one ending in a backslash.
+ <TAB>///<TAB><TAB>Built here rather than written as literals so the separator is the platform's own.
```

Base lines 252-254 become target lines 249-250:

```text
- <TAB>/// One session directory a test owns.
- <TAB>/// Removes it on dispose, and the session database root too
- <TAB>/// when this instance found it missing and leaves it empty.
+ <TAB>///<TAB><TAB>One session directory a test owns.
+ <TAB>///<TAB><TAB>Removes it on dispose, and the session database root too when this instance found it missing and leaves it empty.
```

#### `DungeonMaster.App.UiTests/DungeonListPageInteractionTests.cs`

Base lines 8 become target lines 8:

```text
- /// Drives the dungeon list page, which is the app's start route, through a real Appium session.
+ ///<TAB><TAB>Drives the dungeon list page, which is the app's start route, through a real Appium session.
```

#### `DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs`

Base lines 12 become target lines 12:

```text
- /// Drives the floor sidebar on <c>DungeonDetailPage</c> through a real Appium session.
+ ///<TAB><TAB>Drives the floor sidebar on <c>DungeonDetailPage</c> through a real Appium session.
```

Base lines 155-158 become target lines 155-156:

```text
- <TAB>/// The sidebar's scroll viewport: the parent of the first floor card.
- <TAB>/// It declares no
- <TAB>/// AutomationId and is not given one — contract C2 section 1's table is frozen and this
- <TAB>/// project adds nothing to it — so it is reached structurally and identified by ClassName.
+ <TAB>///<TAB><TAB>The sidebar's scroll viewport: the parent of the first floor card.
+ <TAB>///<TAB><TAB>It declares no AutomationId and is not given one — contract C2 section 1's table is frozen and this project adds nothing to it — so it is reached structurally and identified by ClassName.
```

Base lines 168-176 become target lines 166-169:

```text
- <TAB>/// The smallest edge, in device-independent units, Microsoft's touch minimum sets.
- <TAB>/// It still
- <TAB>/// holds the expand toggle's HEIGHT, which the implicit Button style's 44 minimum height
- <TAB>/// keeps, and both edges of the notebook control.
- <TAB>/// The toggle's WIDTH is no longer held to it:
- <TAB>/// the toggle overrides the style's 44 minimum width with 0 at the user's choice, to remove
- <TAB>/// the space around the chevron.
- <TAB>/// Compared with a measurement converted to DIU; see the class
- <TAB>/// remarks on units.
+ <TAB>///<TAB><TAB>The smallest edge, in device-independent units, Microsoft's touch minimum sets.
+ <TAB>///<TAB><TAB>It still holds the expand toggle's HEIGHT, which the implicit Button style's 44 minimum height keeps, and both edges of the notebook control.
+ <TAB>///<TAB><TAB>The toggle's WIDTH is no longer held to it: the toggle overrides the style's 44 minimum width with 0 at the user's choice, to remove the space around the chevron.
+ <TAB>///<TAB><TAB>Compared with a measurement converted to DIU; see the class remarks on units.
```

Base lines 181-197 become target lines 174-179:

```text
- <TAB>/// The widest, in device-independent units (DIU), the expand toggle may measure now that its
- <TAB>/// minimum width is overridden.
- <TAB>/// It is 32 because that is the 40 pixels the bound allowed when
- <TAB>/// it was compared with pixels, at this display's measured 1.25 scale, so on that display the
- <TAB>/// move to DIU neither loosened nor tightened it.
- <TAB>/// Before the override the implicit Button
- <TAB>/// style's 44-DIU minimum width sized the toggle, and it measured 55 pixels at 1.25 scale on
- <TAB>/// 2026-09-14, which is 44 DIU; that exceeds this bound at any scale, so losing the override
- <TAB>/// reddens the fact.
- <TAB>/// After it, the toggle measured 21x55 pixels at 1.25 scale on 2026-12-01,
- <TAB>/// 16.8 DIU wide, well inside the bound.
- <TAB>/// The predicted composition is the 14-DIU chevron glyph
- <TAB>/// plus 2 + 2 DIU of padding, at most 18 DIU even if the glyph's advance were the full em;
- <TAB>/// that is 45 pixels at a 2.5 scale, which the old 40-pixel bound refused.
- <TAB>/// A measured width
- <TAB>/// cannot separate the glyph from the padding or native Button chrome, so that composition
- <TAB>/// stays predicted.
+ <TAB>///<TAB><TAB>The widest, in device-independent units (DIU), the expand toggle may measure now that its minimum width is overridden.
+ <TAB>///<TAB><TAB>It is 32 because that is the 40 pixels the bound allowed when it was compared with pixels, at this display's measured 1.25 scale, so on that display the move to DIU neither loosened nor tightened it.
+ <TAB>///<TAB><TAB>Before the override the implicit Button style's 44-DIU minimum width sized the toggle, and it measured 55 pixels at 1.25 scale on 2026-09-14, which is 44 DIU; that exceeds this bound at any scale, so losing the override reddens the fact.
+ <TAB>///<TAB><TAB>After it, the toggle measured 21x55 pixels at 1.25 scale on 2026-12-01, 16.8 DIU wide, well inside the bound.
+ <TAB>///<TAB><TAB>The predicted composition is the 14-DIU chevron glyph plus 2 + 2 DIU of padding, at most 18 DIU even if the glyph's advance were the full em; that is 45 pixels at a 2.5 scale, which the old 40-pixel bound refused.
+ <TAB>///<TAB><TAB>A measured width cannot separate the glyph from the padding or native Button chrome, so that composition stays predicted.
```

Base lines 202-203 become target lines 184:

```text
- <TAB>/// How far the drag handle's right edge must sit left of the scroll viewport's right edge,
- <TAB>/// in device-independent units.
+ <TAB>///<TAB><TAB>How far the drag handle's right edge must sit left of the scroll viewport's right edge, in device-independent units.
```

Base lines 218 become target lines 199:

```text
- <TAB>/// How many Tab presses the walk allows before it gives up looking for the expand toggle.
+ <TAB>///<TAB><TAB>How many Tab presses the walk allows before it gives up looking for the expand toggle.
```

Base lines 234-237 become target lines 215-216:

```text
- <TAB>/// THE APPARATUS CONTROL for every other fact in this class.
- <TAB>/// If this reddens, nothing else in this
- <TAB>/// class means anything: the session did not reach a detail page carrying floors, so every
- <TAB>/// other failure here is a broken apparatus rather than a detected defect.
+ <TAB>///<TAB><TAB>THE APPARATUS CONTROL for every other fact in this class.
+ <TAB>///<TAB><TAB>If this reddens, nothing else in this class means anything: the session did not reach a detail page carrying floors, so every other failure here is a broken apparatus rather than a detected defect.
```

Base lines 252-260 become target lines 231-233:

```text
- <TAB>/// CONTROL for the pixel-to-DIU conversion in
- <TAB>/// <see cref="ControlFloorNotebookButtonMeasuresAtLeast23By23"/>,
- <TAB>/// <see cref="FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide"/> and
- <TAB>/// <see cref="FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14"/>.
- <TAB>/// It reads
- <TAB>/// the app window's scale exactly as they do and holds its factor between 1.0 and 5.0, a
- <TAB>/// display scale of 100% to 500%.
- <TAB>/// If this reddens, the scale was not read, or read a value outside
- <TAB>/// that range, and every DIU comparison in those facts means nothing.
+ <TAB>///<TAB><TAB>CONTROL for the pixel-to-DIU conversion in <see cref="ControlFloorNotebookButtonMeasuresAtLeast23By23"/>, <see cref="FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide"/> and <see cref="FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14"/>.
+ <TAB>///<TAB><TAB>It reads the app window's scale exactly as they do and holds its factor between 1.0 and 5.0, a display scale of 100% to 500%.
+ <TAB>///<TAB><TAB>If this reddens, the scale was not read, or read a value outside that range, and every DIU comparison in those facts means nothing.
```

Base lines 274-279 become target lines 247-249:

```text
- <TAB>/// CONTROL for <see cref="TabbingFromTheDetailPageEntryReachesFloorExpandToggle"/>.
- <TAB>/// It
- <TAB>/// establishes only that the keyboard channel moves focus AT ALL.
- <TAB>/// If the walk reddens while
- <TAB>/// this stays green, the toggle is genuinely missing from the tab ring; if both redden, Tab
- <TAB>/// is not being delivered and the walk has detected nothing.
+ <TAB>///<TAB><TAB>CONTROL for <see cref="TabbingFromTheDetailPageEntryReachesFloorExpandToggle"/>.
+ <TAB>///<TAB><TAB>It establishes only that the keyboard channel moves focus AT ALL.
+ <TAB>///<TAB><TAB>If the walk reddens while this stays green, the toggle is genuinely missing from the tab ring; if both redden, Tab is not being delivered and the walk has detected nothing.
```

Base lines 299-306 become target lines 269-272:

```text
- <TAB>/// CONTROL for <see cref="FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide"/>.
- <TAB>/// The
- <TAB>/// notebook button sits in the same header row and was not touched this session, so it reads
- <TAB>/// the same rectangle channel against an unchanged control.
- <TAB>/// If both reddens, the measurement
- <TAB>/// channel is broken; if only the toggle reddens, the toggle's own footprint has regressed.
- <TAB>/// Its own control, for the conversion of its pixels to DIU, is
- <TAB>/// <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/>.
+ <TAB>///<TAB><TAB>CONTROL for <see cref="FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide"/>.
+ <TAB>///<TAB><TAB>The notebook button sits in the same header row and was not touched this session, so it reads the same rectangle channel against an unchanged control.
+ <TAB>///<TAB><TAB>If both reddens, the measurement channel is broken; if only the toggle reddens, the toggle's own footprint has regressed.
+ <TAB>///<TAB><TAB>Its own control, for the conversion of its pixels to DIU, is <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/>.
```

Base lines 328-334 become target lines 294-296:

```text
- <TAB>/// CONTROL for
- <TAB>/// <see cref="FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14"/>.
- <TAB>/// It
- <TAB>/// establishes that the element the clearance is measured AGAINST is the sidebar's scroll
- <TAB>/// viewport and not some other ancestor a tree change redirected the lookup to.
- <TAB>/// If the
- <TAB>/// clearance fact reddens while this stays green, the gutter reservation has genuinely gone.
+ <TAB>///<TAB><TAB>CONTROL for <see cref="FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14"/>.
+ <TAB>///<TAB><TAB>It establishes that the element the clearance is measured AGAINST is the sidebar's scroll viewport and not some other ancestor a tree change redirected the lookup to.
+ <TAB>///<TAB><TAB>If the clearance fact reddens while this stays green, the gutter reservation has genuinely gone.
```

Base lines 354-357 become target lines 316-317:

```text
- <TAB>/// CONTROL for
- <TAB>/// <see cref="AddAreaButtonIsAbsentWhileTheFloorIsCollapsedAndPresentAfterTheExpandToggleIsActivated"/>.
- <TAB>/// A sibling control of the collapsed card IS present, which is what distinguishes "the add-area
- <TAB>/// button is not shown" from "this session is looking at nothing".
+ <TAB>///<TAB><TAB>CONTROL for <see cref="AddAreaButtonIsAbsentWhileTheFloorIsCollapsedAndPresentAfterTheExpandToggleIsActivated"/>.
+ <TAB>///<TAB><TAB>A sibling control of the collapsed card IS present, which is what distinguishes "the add-area button is not shown" from "this session is looking at nothing".
```

Base lines 374-376 become target lines 334-335:

```text
- <TAB>/// Fact (a) of contract C2 section 3's assertable set.
- <TAB>/// Control:
- <TAB>/// <see cref="ControlOneTabPressFromPageEntryMovesFocusOffTheEntryElement"/>.
+ <TAB>///<TAB><TAB>Fact (a) of contract C2 section 3's assertable set.
+ <TAB>///<TAB><TAB>Control: <see cref="ControlOneTabPressFromPageEntryMovesFocusOffTheEntryElement"/>.
```

Base lines 414-418 become target lines 373-375:

```text
- <TAB>/// Fact (b) of contract C2 section 3's assertable set.
- <TAB>/// Control:
- <TAB>/// <see cref="ControlFloorNotebookButtonMeasuresAtLeast23By23"/>.
- <TAB>/// Control for the conversion
- <TAB>/// of its pixels to DIU: <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/>.
+ <TAB>///<TAB><TAB>Fact (b) of contract C2 section 3's assertable set.
+ <TAB>///<TAB><TAB>Control: <see cref="ControlFloorNotebookButtonMeasuresAtLeast23By23"/>.
+ <TAB>///<TAB><TAB>Control for the conversion of its pixels to DIU: <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/>.
```

Base lines 451-455 become target lines 408-410:

```text
- <TAB>/// Fact (c) of contract C2 section 3's assertable set — the MASTER-163 ratchet.
- <TAB>/// Control:
- <TAB>/// <see cref="ControlTheSidebarScrollViewportResolvesAsAScrollViewerWiderThanAFloorCard"/>.
- <TAB>/// Control for the conversion of its pixels to DIU:
- <TAB>/// <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/>.
+ <TAB>///<TAB><TAB>Fact (c) of contract C2 section 3's assertable set — the MASTER-163 ratchet.
+ <TAB>///<TAB><TAB>Control: <see cref="ControlTheSidebarScrollViewportResolvesAsAScrollViewerWiderThanAFloorCard"/>.
+ <TAB>///<TAB><TAB>Control for the conversion of its pixels to DIU: <see cref="ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5"/>.
```

Base lines 492-494 become target lines 447-448:

```text
- <TAB>/// Fact (d) of contract C2 section 3's assertable set.
- <TAB>/// Control:
- <TAB>/// <see cref="ControlFloorDeleteButtonIsPresentWhileTheFloorIsCollapsed"/>.
+ <TAB>///<TAB><TAB>Fact (d) of contract C2 section 3's assertable set.
+ <TAB>///<TAB><TAB>Control: <see cref="ControlFloorDeleteButtonIsPresentWhileTheFloorIsCollapsed"/>.
```

#### `DungeonMaster.App.UiTests/UiTestEnvironment.cs`

Base lines 7-8 become target lines 7:

```text
- /// Locates the two things every session in this project needs: the Appium server endpoint and
- /// the unpackaged <c>DungeonMaster.App.exe</c> under test.
+ ///<TAB><TAB>Locates the two things every session in this project needs: the Appium server endpoint and the unpackaged <c>DungeonMaster.App.exe</c> under test.
```

Base lines 57 become target lines 56:

```text
- <TAB>/// Absolute path to the built <c>DungeonMaster.App.exe</c>.
+ <TAB>///<TAB><TAB>Absolute path to the built <c>DungeonMaster.App.exe</c>.
```

Base lines 95-96 become target lines 94:

```text
- <TAB>/// Walks upward from the test assembly until it finds an ancestor carrying BOTH a
- <TAB>/// <c>.git</c> entry and a <c>src/DungeonMaster.App</c> directory.
+ <TAB>///<TAB><TAB>Walks upward from the test assembly until it finds an ancestor carrying BOTH a <c>.git</c> entry and a <c>src/DungeonMaster.App</c> directory.
```

#### `DungeonMaster.App.UiTests/UiaFocus.cs`

Base lines 7 become target lines 7:

```text
- /// Reads which element holds the keyboard focus out of a UIA page source document.
+ ///<TAB><TAB>Reads which element holds the keyboard focus out of a UIA page source document.
```

Base lines 39 become target lines 39:

```text
- <TAB>/// The <c>AutomationId</c> of the deepest node flagged <c>HasKeyboardFocus="True"</c>.
+ <TAB>///<TAB><TAB>The <c>AutomationId</c> of the deepest node flagged <c>HasKeyboardFocus="True"</c>.
```


## 4. Per-file figures

Each task's shape command and its base and predicted outputs are frozen as LF files beside this one: `shape-<task>-base-fe3c111.txt` (the command at `fe3c111` in the worktree) and `shape-<task>-expected.txt` (the same command over the predicted copy's project root). `diff --strip-trailing-cr <base> <expected> | grep -c '^[<>]'` printed 28 for T1 and 14 for T2: every file line and the TOTAL line differ, by DOCX at least.

The T1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-1842-unit-ui-test-summary-shape/src/DungeonMaster.App.UnitTests AppSessionSwitchParityTests.cs Assets/ObjectAssets/ObjectKindInfoTests.cs Controls/BookmarkTabShapeNotchTests.cs DatabasePathSelectionTests.cs Fixtures/AppFixture.cs Fixtures/AppFixtureTests.cs Fixtures/AppTestCollection.cs Fixtures/FakeDispatcher.cs Theme/BindablePropertyDefaultTests.cs Theme/DmThemeResolutionTests.cs Theme/MauiConversionMatrixTests.cs Theme/MauiPropertyTypeTests.cs ViewModels/FloorScopedRefreshTests.cs`

The T2 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-1842-unit-ui-test-summary-shape/src/DungeonMaster.App.UiTests AppSession.cs AppSessionDatabaseTests.cs DungeonListPageInteractionTests.cs FloorSidebarAutomationTests.cs UiTestEnvironment.cs UiaFocus.cs`

T1 base (`shape-T1-base-fe3c111.txt`):

```text
AppSessionSwitchParityTests.cs LF=100 CR=100 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=2 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=58c73a4d9aed7a69 CODEX=b91ee27038332322 DOCW=94d666839992e516 DOCX=06be97d3d3732893
Assets/ObjectAssets/ObjectKindInfoTests.cs LF=217 CR=217 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=6 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=bb0b6a746e9fa22d CODEX=8d38ddf8a1822251 DOCW=b0d3500b8c053078 DOCX=0be6f645e8c5989c
Controls/BookmarkTabShapeNotchTests.cs LF=129 CR=129 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=0 NOTFORM=6 MIDSENT=0 XMLBAD=0 CODE=ef3d1fcafcfecb9a CODEX=b9a2f50521fe7bdc DOCW=9da8647371fb3b7f DOCX=923c05b34a6b7737
DatabasePathSelectionTests.cs LF=207 CR=207 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=4 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=f959d710e248c176 CODEX=ff7d9ea8607c7b9e DOCW=3f0ea9e436556c3b DOCX=ccebbae77fedce1d
Fixtures/AppFixture.cs LF=132 CR=132 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=3 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=9b4c4035460c52c7 CODEX=0eb9fcb18a2e1775 DOCW=ff18dbfa1e45c843 DOCX=0417311ec0d940a0
Fixtures/AppFixtureTests.cs LF=142 CR=142 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=5 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=b98699ade29de977 CODEX=bc8f26e5f4f0903a DOCW=5f5f90c89d312b68 DOCX=4820eec6b92c08ac
Fixtures/AppTestCollection.cs LF=28 CR=28 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=1 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=d6ec071f23b2a24c CODEX=5b289a22de34dbe3 DOCW=940c8d2e1a779c4a DOCX=010b7fa877ee231b
Fixtures/FakeDispatcher.cs LF=117 CR=117 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=f072d54842a446c4
Theme/BindablePropertyDefaultTests.cs LF=384 CR=384 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=6 NOTFORM=10 MIDSENT=0 XMLBAD=0 CODE=37762c4f1d81e402 CODEX=e2abd7520899658d DOCW=d3233c46fa6a17d9 DOCX=b45649ddfc382ea0
Theme/DmThemeResolutionTests.cs LF=349 CR=349 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=1 NOTFORM=8 MIDSENT=0 XMLBAD=0 CODE=e09b3f948be7b17f CODEX=b3227611dcb23a60 DOCW=bf6a410a8286b5ee DOCX=6108a2ed5884734a
Theme/MauiConversionMatrixTests.cs LF=436 CR=436 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=7 NOTFORM=8 MIDSENT=0 XMLBAD=0 CODE=c3b5d1cd466190ae CODEX=19f334e6db203764 DOCW=cac41910e5a6f024 DOCX=3e143cb5110d2946
Theme/MauiPropertyTypeTests.cs LF=482 CR=482 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=5 NOTFORM=11 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=b717b209d8e810f7
ViewModels/FloorScopedRefreshTests.cs LF=417 CR=417 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=0 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=1b975a9efd26e442 CODEX=0fff9ad0595fda89 DOCW=abae91c7990a8164 DOCX=95ef69d47b9b30be
TOTAL FILES=13 SUMMARIES=107 SUMBLOCKS=45 NOTFORM=62 FILESNOTFORM=13 MIDSENT=0 XMLBAD=0
```

T1 predicted (`shape-T1-expected.txt`):

```text
AppSessionSwitchParityTests.cs LF=97 CR=97 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=58c73a4d9aed7a69 CODEX=b91ee27038332322 DOCW=94d666839992e516 DOCX=08310d3c4ee359f7
Assets/ObjectAssets/ObjectKindInfoTests.cs LF=214 CR=214 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=8 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=bb0b6a746e9fa22d CODEX=8d38ddf8a1822251 DOCW=b0d3500b8c053078 DOCX=5c67f3a07c6a8ae6
Controls/BookmarkTabShapeNotchTests.cs LF=116 CR=116 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ef3d1fcafcfecb9a CODEX=b9a2f50521fe7bdc DOCW=9da8647371fb3b7f DOCX=cb9b243d8276ddca
DatabasePathSelectionTests.cs LF=204 CR=204 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f959d710e248c176 CODEX=ff7d9ea8607c7b9e DOCW=3f0ea9e436556c3b DOCX=ac92340dc251e815
Fixtures/AppFixture.cs LF=129 CR=129 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=9b4c4035460c52c7 CODEX=0eb9fcb18a2e1775 DOCW=ff18dbfa1e45c843 DOCX=a8ffab835f30dd2b
Fixtures/AppFixtureTests.cs LF=139 CR=139 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=8 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=b98699ade29de977 CODEX=bc8f26e5f4f0903a DOCW=5f5f90c89d312b68 DOCX=1d80def67dd322c1
Fixtures/AppTestCollection.cs LF=26 CR=26 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=d6ec071f23b2a24c CODEX=5b289a22de34dbe3 DOCW=940c8d2e1a779c4a DOCX=e9ee5b3a163edc05
Fixtures/FakeDispatcher.cs LF=115 CR=115 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=35e8bfb5041dfce3
Theme/BindablePropertyDefaultTests.cs LF=368 CR=368 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=37762c4f1d81e402 CODEX=e2abd7520899658d DOCW=d3233c46fa6a17d9 DOCX=9c428d0c9d7ff6ce
Theme/DmThemeResolutionTests.cs LF=339 CR=339 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e09b3f948be7b17f CODEX=b3227611dcb23a60 DOCW=bf6a410a8286b5ee DOCX=8239047d391005a9
Theme/MauiConversionMatrixTests.cs LF=415 CR=415 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=15 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c3b5d1cd466190ae CODEX=19f334e6db203764 DOCW=cac41910e5a6f024 DOCX=7c90b030338ad105
Theme/MauiPropertyTypeTests.cs LF=461 CR=461 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=b9c388cc43b21905
ViewModels/FloorScopedRefreshTests.cs LF=410 CR=410 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=1b975a9efd26e442 CODEX=0fff9ad0595fda89 DOCW=abae91c7990a8164 DOCX=131edf4a68268e44
TOTAL FILES=13 SUMMARIES=107 SUMBLOCKS=107 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T2 base (`shape-T2-base-fe3c111.txt`):

```text
AppSession.cs LF=528 CR=528 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=3d9d5712339d42ae
AppSessionDatabaseTests.cs LF=290 CR=290 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=7 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=aebd914e5ef6ce21 CODEX=2f9a3e785ac1c1aa DOCW=55ff34783cae80fe DOCX=15a06036060f51bb
DungeonListPageInteractionTests.cs LF=108 CR=108 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=a91dcaaea6f15b5b CODEX=14d3c8b7a5e465a0 DOCW=e1b4be0ab0ea2e68 DOCX=5d635c101eb95343
FloorSidebarAutomationTests.cs LF=649 CR=649 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=18 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=eaac2b2d6429db2c
UiTestEnvironment.cs LF=126 CR=126 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=6 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=ff3f06973ad09dfa CODEX=3f255ae05a6d9401 DOCW=d2c9e5c65e89e047 DOCX=7c317c37e11a8b97
UiaFocus.cs LF=82 CR=82 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=2 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=6d33989c685d87f5 CODEX=124b554c9fd0b8d3 DOCW=0d47f6f6cf0e888c DOCX=61746e78abcec149
TOTAL FILES=6 SUMMARIES=91 SUMBLOCKS=50 NOTFORM=41 FILESNOTFORM=6 MIDSENT=0 XMLBAD=0
```

T2 predicted (`shape-T2-expected.txt`):

```text
AppSession.cs LF=519 CR=519 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=e7a1cb906a38f62d
AppSessionDatabaseTests.cs LF=286 CR=286 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=10 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=aebd914e5ef6ce21 CODEX=2f9a3e785ac1c1aa DOCW=55ff34783cae80fe DOCX=9b3959e6d565c7e0
DungeonListPageInteractionTests.cs LF=108 CR=108 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a91dcaaea6f15b5b CODEX=14d3c8b7a5e465a0 DOCW=e1b4be0ab0ea2e68 DOCX=c0882fc4490e1dd7
FloorSidebarAutomationTests.cs LF=603 CR=603 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=34 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=dc283f43946f67e2
UiTestEnvironment.cs LF=124 CR=124 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ff3f06973ad09dfa CODEX=3f255ae05a6d9401 DOCW=d2c9e5c65e89e047 DOCX=ef49cdebc0c46ced
UiaFocus.cs LF=82 CR=82 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6d33989c685d87f5 CODEX=124b554c9fd0b8d3 DOCW=0d47f6f6cf0e888c DOCX=032c786e1c104aee
TOTAL FILES=6 SUMMARIES=91 SUMBLOCKS=91 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

Per file, the predicted line keeps the base CR=LF, LONECR=0, BOM=0, SUMMARIES, MIDSENT=0, XMLBAD=0, CODE, CODEX and DOCW; SUMBLOCKS rises to SUMMARIES, NOTFORM falls to 0, DOCX moves, and LF falls by the lines joined (net of R6's added `</summary>`, `<remarks>` lines). LF in command order: T1 97, 214, 116, 204, 129, 139, 26, 115, 368, 339, 415, 461, 410 (deltas -3, -3, -13, -3, -3, -3, -2, -2, -16, -10, -21, -21, -7, net -107); T2 519, 286, 108, 603, 124, 82 (deltas -9, -4, 0, -46, -2, 0, net -61). `DungeonListPageInteractionTests.cs` and `UiaFocus.cs` change no line count: each of their out-of-form elements is SPACE-ONLY.

R6 check: `grep -c '/// <remarks>' <file>` printed 1 for `Theme/MauiConversionMatrixTests.cs` and 1 for `Theme/MauiPropertyTypeTests.cs` at the base, 2 and 3 on the predicted copy; `grep -c '<para>' <file>` printed 3 and 5 on both (no `<para>` added or lost). R7 check: `grep -c 'behaviour-preserving' Theme/MauiPropertyTypeTests.cs` printed 0 at the base and 1 on the predicted copy, and 0 on T1 control e's copy.

## 5. Controls

Each control is a copy of one finished worktree file, made in the implementer's (or reviewer's) scratch directory under `<copy root>/<id>/<relative path>`, one copy root per control (never the worktree), with exactly one byte replacement whose old bytes occur exactly once in the file, done in Python on bytes (never `sed` or `grep -v`, which strip CR). In the tables `\r`, `\n` and `\t` name the single bytes 0x0D, 0x0A and 0x09, and the new bytes column is the exact byte string the replacement writes. The architect ran every control on its predicted copy (the old bytes occurred once in each); a finished file whose shape line equals the predicted one has byte-identical `///` and code lines, so these are the outputs the finished file must give. Each shape command over one file prints exactly two lines, the file line and a TOTAL line; both are given.

What each shows. (a) a joined sentence re-wrapped: NOTFORM sees it, DOCW does not; (b) a changed word: DOCW sees it; (c) two words joined with no space: only DOCX sees it; (d) one LF terminator: CR=LF and NOTFORM see it, DOCX (CR excluded) does not; T1 (e) the hyphen joined with a space, D8's rejected option 2: only DOCX sees it; T1 (f) the `</para>` line of a new `<remarks>` dropped: XMLBAD sees it; T2 (e) one text line left with the one-space prefix, the reading R5 rejects: NOTFORM sees it, DOCW does not.

#### T1: `Theme/MauiPropertyTypeTests.cs` (each copy at `<copy root>/<id>/Theme/MauiPropertyTypeTests.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> Theme/MauiPropertyTypeTests.cs` printed (file line, then TOTAL line) |
|---|---|---|---|
| a | `a return type and a declaring type.` | `a return type\r\n\t///\t\tand a declaring type.` | `Theme/MauiPropertyTypeTests.cs LF=462 CR=462 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=15 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=248fbc3c92e0ffa9`; `TOTAL FILES=1 SUMMARIES=16 SUMBLOCKS=15 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| b | `preferring the CLR property` | `preferring the CLR member` | `Theme/MauiPropertyTypeTests.cs LF=461 CR=461 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=cf0093bc33ce7343 DOCX=66755677473fd06e`; `TOTAL FILES=1 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| c | `the MAUI object model proper` | `the MAUI objectmodel proper` | `Theme/MauiPropertyTypeTests.cs LF=461 CR=461 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=06601d0f3ae4681f`; `TOTAL FILES=1 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| d | `\t///\t\tNothing here trusts a version literal.\r\n` | `\t///\t\tNothing here trusts a version literal.\n` | `Theme/MauiPropertyTypeTests.cs LF=461 CR=460 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=15 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=b9c388cc43b21905`; `TOTAL FILES=1 SUMMARIES=16 SUMBLOCKS=15 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| e | `any behaviour-preserving edit` | `any behaviour- preserving edit` | `Theme/MauiPropertyTypeTests.cs LF=461 CR=461 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=d431ee82758293da`; `TOTAL FILES=1 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| f | `\t///\t\t</para>\r\n\t/// </remarks>\r\n\t[Fact]` | `\t/// </remarks>\r\n\t[Fact]` | `Theme/MauiPropertyTypeTests.cs LF=460 CR=460 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 MIDSENT=0 XMLBAD=1 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=415a89535f519e18`; `TOTAL FILES=1 SUMMARIES=16 SUMBLOCKS=16 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=1` |

Control d's DOCX equals the predicted file's (`shape-T1-expected.txt`): DOCX excludes CR.

#### T2: `AppSession.cs` (each copy at `<copy root>/<id>/AppSession.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> AppSession.cs` printed (file line, then TOTAL line) |
|---|---|---|---|
| a | `in a directory of its own under <see cref="SessionDatabaseRoot"/>.` | `in a directory of its own under\r\n\t///\t\t<see cref="SessionDatabaseRoot"/>.` | `AppSession.cs LF=520 CR=520 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=29 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=86535bd04a96f2d8`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=29 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| b | `Creates nothing on disk.` | `Writes nothing on disk.` | `AppSession.cs LF=519 CR=519 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=65ba092eb9857fed DOCX=e4ec7d1d062f158e`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| c | `then the path in double quotes.` | `then the pathin double quotes.` | `AppSession.cs LF=519 CR=519 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=b9695b692698a8c0`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=30 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| d | `\t///\t\tCreates nothing on disk.\r\n` | `\t///\t\tCreates nothing on disk.\n` | `AppSession.cs LF=519 CR=518 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=29 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=e7a1cb906a38f62d`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=29 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| e | `\t///\t\tHow long a condition wait keeps re-reading before it gives up.\r\n` | `\t/// How long a condition wait keeps re-reading before it gives up.\r\n` | `AppSession.cs LF=519 CR=519 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=29 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=f0cae9ff294ac8e2`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=29 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |

## 6. The session tip over `src` (T3)

`census-base-fe3c111-src.txt` beside this file is `summary_shape.py census C:/dm-wt/20261210-1842-unit-ui-test-summary-shape/src` at `fe3c111` (419 lines: 418 file lines and the TOTAL line); `census-expected-src.txt` is the same command over the predicted copy of `src` (every `*.cs` file, bin and obj skipped, with section 3's targets applied and every other file byte-identical to `fe3c111`; the sha256 comparison of the predicted copy against the base copy printed `FILES 517 517 DIFFER 19`). Both LF. TOTAL lines: base `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1569 NOTFORM=585 FILESNOTFORM=106 MIDSENT=31 XMLBAD=0`; expected `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1672 NOTFORM=482 FILESNOTFORM=87 MIDSENT=31 XMLBAD=0`. `diff census-base-fe3c111-src.txt census-expected-src.txt | grep -c '^[<>]'` printed 40 (19 file lines and the TOTAL line, each side). The fields that move are LF, CR, SUMBLOCKS, NOTFORM and DOCX on the 19 files; CODE, CODEX and DOCW move on no file.

Per-project TOTAL lines (`summary_shape.py census <root>/src/DungeonMaster.<project>`), base then predicted:

- App.UnitTests (15 lines printed): `TOTAL FILES=14 SUMMARIES=116 SUMBLOCKS=54 NOTFORM=62 FILESNOTFORM=13 MIDSENT=0 XMLBAD=0`; `TOTAL FILES=14 SUMMARIES=116 SUMBLOCKS=116 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`.
- App.UiTests (10 lines printed): `TOTAL FILES=9 SUMMARIES=101 SUMBLOCKS=60 NOTFORM=41 FILESNOTFORM=6 MIDSENT=0 XMLBAD=0`; `TOTAL FILES=9 SUMMARIES=101 SUMBLOCKS=101 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`.
- Unchanged, base equal to predicted (the Gate 3 figures of discussion D5): DungeonMaster.Tests (140 lines printed) `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=497 NOTFORM=345 FILESNOTFORM=55 MIDSENT=23 XMLBAD=0`; App.Tests (38 lines printed) `TOTAL FILES=37 SUMMARIES=239 SUMBLOCKS=106 NOTFORM=133 FILESNOTFORM=30 MIDSENT=8 XMLBAD=0`. These equal discussion.md's figures (345 in 55 files, 133 in 30). The tip `src` NOTFORM of 482 is 345 + 133 + the 4 `Migrations/` summaries of the backlog row filed by 20261210-0108-summary-shape-batch ("Settle the 4 `<summary>` elements in `src/DungeonMaster.Infrastructure/Migrations` ...").

No-code-line and no-word check over the whole tree, without git: `grep -v '^TOTAL ' <census> | cut -d' ' -f1,4,5,11,12,13` keeps each file's path, LONECR, BOM, CODE, CODEX and DOCW. Applied to `census-base-fe3c111-src.txt` and to `census-expected-src.txt`, the two 418-line outputs are identical (`diff` printed nothing, exit 0). Control: the same with `-f1,14` (path and DOCX) gives `diff ... | grep -c '^[<>]'` = 38, the 19 edited files on each side.

## 7. Builds

### 7.1 Solution and App.UiTests builds

On the predicted copy (scratch, bin and obj not copied), `dotnet build <copy>/src/DungeonMaster.sln --no-incremental` exited 0 and printed `Build succeeded.`, `    0 Warning(s)` and `    0 Error(s)` (10 `->` lines); `dotnet build <copy>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental` exited 0 and printed the same three lines. App.UiTests is not in `DungeonMaster.sln` (`grep -n 'csproj' src/DungeonMaster.sln` lists 8 projects, App.UiTests not among them). Its tests are not run: they drive the packaged app through Appium, and no task changes a code line (CODEX). On the predicted copy `dotnet test <copy>/src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj --no-build` printed `Passed!  - Failed:     0, Passed:   238, Skipped:     0, Total:   238` once an empty `.git` marker stood at the copy root (without it 3 tests that locate the repository root failed with "No ancestor ... holds both a '.git' entry", a property of the copy, not of the change); the other suites' totals at `fe3c111` are the orchestrator's probe (DungeonMaster.Tests 1065, App.Tests 152).

### 7.2 Documentation builds

- `dotnet build <root>/src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: on the base copy and on the predicted copy it exited 0, printed `88 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed `CS1591 DungeonMaster.App.UnitTests.csproj src 74`, `CS1591 DungeonMaster.App.csproj obj 28`, `CS1591 DungeonMaster.Domain.csproj src 74` and `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines.
- `dotnet build <root>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: on both copies exit 0, `24 Warning(s)`, `0 Error(s)`, and `doc_diag.py` printed `CS1591 DungeonMaster.App.UiTests.csproj src 48` and `TOTAL LINES=48 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines.

Must-fire control, run by the architect on a scratch copy of the predicted tree (`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig` and `src`, bin, obj and TestResults excluded) with three byte replacements made in Python, the old bytes of each occurring once in its file:

| File | Old bytes | New bytes |
|---|---|---|
| `src/DungeonMaster.App.UnitTests/Fixtures/AppTestCollection.cs` | `Declares <see cref="AppFixture"/> as` | `Declares <see cref="NoSuchMember"/> as` |
| `src/DungeonMaster.App.UnitTests/Theme/MauiPropertyTypeTests.cs` | `\t///\t\t</para>\r\n\t/// </remarks>\r\n\t[Fact]` | `\t/// </remarks>\r\n\t[Fact]` |
| `src/DungeonMaster.App.UiTests/AppSession.cs` | `of its own under <see cref="SessionDatabaseRoot"/>.` | `of its own under <see cref="NoSuchMember"/>.` |

The App.UnitTests documentation build of that copy exited 0, printed `91 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed, among its lines, `CS1570 DungeonMaster.App.UnitTests.csproj src 4`, `CS1574 DungeonMaster.App.UnitTests.csproj src 2` and `TOTAL LINES=182 NON1591=6 APPSRC1591=0 APPCS1570=0`. The App.UiTests documentation build of it exited 0, printed `25 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed `CS1574 DungeonMaster.App.UiTests.csproj src 2` and `TOTAL LINES=50 NON1591=2 APPSRC1591=0 APPCS1570=0`, among its lines. So NON1591 fires in both edited projects, on a rewritten summary and on a new `<remarks>`.

## 8. The orchestrator's git evidence

No task runs git (`.sir/lessons.md` line 49 at `fe3c111`). Predicted from a line diff of the base copy against the predicted copy (Python `difflib.SequenceMatcher`, no junk heuristic, lines split on LF), which `git diff --minimal --numstat fe3c111 <tip> -- src` in the worktree should print, one line per file (added, tab, deleted, tab, path), 19 lines in byte order of path, totals 158 added and 326 deleted, and no added or deleted line that is not a `///` line (the same diff counted 0). For every file the counts equal the minimal ones: an exact longest-common-subsequence computation over the same lines gave the same added and deleted figures for all 19 (`SAME` on each). The orchestrator may confirm the prediction before the freeze with `git diff --no-index --minimal --numstat` over the architect's base and predicted copies.

```text
18	27	src/DungeonMaster.App.UiTests/AppSession.cs
5	9	src/DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs
1	1	src/DungeonMaster.App.UiTests/DungeonListPageInteractionTests.cs
42	88	src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs
3	5	src/DungeonMaster.App.UiTests/UiTestEnvironment.cs
2	2	src/DungeonMaster.App.UiTests/UiaFocus.cs
2	5	src/DungeonMaster.App.UnitTests/AppSessionSwitchParityTests.cs
2	5	src/DungeonMaster.App.UnitTests/Assets/ObjectAssets/ObjectKindInfoTests.cs
10	23	src/DungeonMaster.App.UnitTests/Controls/BookmarkTabShapeNotchTests.cs
2	5	src/DungeonMaster.App.UnitTests/DatabasePathSelectionTests.cs
3	6	src/DungeonMaster.App.UnitTests/Fixtures/AppFixture.cs
3	6	src/DungeonMaster.App.UnitTests/Fixtures/AppFixtureTests.cs
2	4	src/DungeonMaster.App.UnitTests/Fixtures/AppTestCollection.cs
2	4	src/DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs
10	26	src/DungeonMaster.App.UnitTests/Theme/BindablePropertyDefaultTests.cs
8	18	src/DungeonMaster.App.UnitTests/Theme/DmThemeResolutionTests.cs
19	40	src/DungeonMaster.App.UnitTests/Theme/MauiConversionMatrixTests.cs
21	42	src/DungeonMaster.App.UnitTests/Theme/MauiPropertyTypeTests.cs
3	10	src/DungeonMaster.App.UnitTests/ViewModels/FloorScopedRefreshTests.cs
```

## 9. Gate 2 decisions

- D7, the 3 `<summary>` elements holding a `<para>` (R6; `Theme/MauiConversionMatrixTests.cs:167-183`, `Theme/MauiPropertyTypeTests.cs:287-297` and `:353-366` at `fe3c111`). Discussion D3 left their handling to this phase. Decided at Gate 2: option 1. Option 1: move each `<para>` block into a new `<remarks>` directly after `</summary>`, reflowed one sentence per line, as R7 of the 20261209-1756-app-summary-docs contract did for 4 production elements; App.UnitTests tip NOTFORM=0; words unchanged (DOCW, which ignores the six structural tags, is unchanged on every file). Option 2: leave the 3 as they are; measured on a scratch copy with the other 59 App.UnitTests elements rewritten, App.UnitTests census `TOTAL FILES=14 SUMMARIES=116 SUMBLOCKS=113 NOTFORM=3 FILESNOTFORM=2 MIDSENT=0 XMLBAD=0` (`Theme/MauiConversionMatrixTests.cs` NOTFORM=1, `Theme/MauiPropertyTypeTests.cs` NOTFORM=2); Gate 3 carries a backlog row naming the 3. Option 3: drop the `<para>` and `</para>` lines and fold their sentences into the `<summary>`, one per line: reaches the form but turns a separate note into summary text, which changes what a tooltip shows first (judgment; not measured).
- D8, the hyphen of R7 (arises only under D7 option 1). Decided at Gate 2: option 1. Option 1: join `behaviour-` and `preserving` with no space, giving the compound the wrap split. Option 2: join with one space, `behaviour- preserving`, which keeps the text a renderer shows today (XML collapses the line break to a space) but reads as a typo; T1 control e is exactly that reading, and only DOCX tells the two apart.

## 10. Not in scope, each with its route

- DungeonMaster.Tests (345 out-of-form summaries in 55 files) and App.Tests (133 in 30): Gate 3 rewrites the backlog row filed by 20261210-0108-summary-shape-batch ("Bring the 581 `<summary>` elements in the four test projects ...") to those two projects and figures (discussion D5).
- The other `///` description lines of App.UiTests that keep a one-space prefix (`<remarks>`, `<param>` and other elements' text, untouched by R8): `grep -rhE '^[[:space:]]*/// [^<[:space:]]' --include=*.cs` over the project root counted 245 lines at the base and 129 on the predicted copy (controls: `<TAB>/// Text.` counts 1, `<TAB>/// <summary>` and `<TAB>///<TAB><TAB>Text.` count 0). No backlog row holds them (the I1 description-line indentation program of `.sir/lessons.md` line 39 filed none); Gate 3 carries a row.
- Running App.UiTests' Appium suite: it is compiled and documentation-built, and no code line changes.
