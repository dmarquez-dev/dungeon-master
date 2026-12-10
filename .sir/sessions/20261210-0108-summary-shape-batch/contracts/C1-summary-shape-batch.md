# C1: Section 9 form for production summaries, one sentence per summary line in App.UnitTests and App.UiTests, and the instruments

Session 20261210-0108-summary-shape-batch. Frozen at Gate 2. Every figure below was measured by the architect in the worktree `C:/dm-wt/20261210-0108-summary-shape-batch` at `19bee2d` (named "base"), or on the architect's scratch copy of `src` with section 3's targets applied (named "predicted"), with the command beside it. The architect read no git; the base copy is a byte copy of the worktree, and its census equals the worktree's for all nine projects (`summary_shape.py census` per project root, compared with `diff -q`). Session-relative name: `C1` is this file, in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-0108-summary-shape-batch/contracts/`, beside the ten LF files named in sections 4 and 6. Every rule and instrument here is a rule whose end state is `applied`; none is an operation another task calls.

Gate 2 decided both questions the draft carried (section 9): D8, the four summaries in `src/DungeonMaster.Infrastructure/Migrations` stay as they are and Gate 3 files a backlog row naming them; and D9, split only. The rules below are written to those decisions; section 9 records the options rejected.

## 1. The rules

Source: dotnet-format section 9, "## 9. XML Documentation Comments": heading at line 413 and rule at line 421 of this session's `disciplines/backend.md`; heading at line 408 and rule at line 416 of `disciplines/test.md` (same text): tag text on a new line indented `///` plus two tabs, complete sentences ending with a period, and "Line breaks occur only at sentence boundaries. Never break a sentence across multiple `///` lines. Each new `///` continuation line begins a new sentence."

### 1.1 Production (T1, T2): every out-of-form summary outside the generated migrations

- P1. The elements rewritten are exactly the 22 listed in section 3.1: every `<summary>` element in `src/DungeonMaster.App.Core` (20, in 7 files), `src/DungeonMaster.Application` (1) and `src/DungeonMaster.Infrastructure` (1) that `summary_shape.py` counts in NOTFORM at `19bee2d`, except the 4 in `src/DungeonMaster.Infrastructure/Migrations` (Gate 2 decision D8, section 9). Census at `19bee2d` (`summary_shape.py census <worktree>/src/DungeonMaster.<project>`, TOTAL line): App.Core `NOTFORM=20 FILESNOTFORM=7`, Application `NOTFORM=1 FILESNOTFORM=1`, Infrastructure `NOTFORM=5 FILESNOTFORM=3`, App `NOTFORM=0`, Domain `NOTFORM=0`.
- P2. Why each is out of form (the architect read all 22 and their bytes): every one is a single sentence wrapped across two lines (21 elements) or three lines (`DungeonReadRepository.cs` base lines 19-21). In all 22 the opener is exactly `<indent>/// <summary>`, every text line is `<indent>///<TAB><TAB>` then non-whitespace text with no trailing whitespace, the closer is `<indent>/// </summary>`, and the last text line ends with `.`. None holds a sentence boundary (`\.\s+[A-Z0-9<("]` matches none of the joined texts), none holds `<para>`, and no text line ends with a hyphen. So every one is out of form for exactly one reason, the wrap, and none needs a word changed to reach the form: no Gate 2 decision arises from production elements outside the migrations.
- P3. The target: the element's text lines are replaced by one line, `<indent>///<TAB><TAB>` followed by the texts after `///<TAB><TAB>` of its text lines joined with exactly one space (0x20), CRLF-terminated. `<indent>` is the opener's leading tabs (none or one). Section 3.1 gives the exact result for each.

### 1.2 Test projects (T3, T4): split only (Gate 2 decision D9)

- S1. The lines rewritten are exactly the 69 that `sentence_lines.py count` lists at `19bee2d`: 33 in `src/DungeonMaster.App.UnitTests` (8 files) and 36 in `src/DungeonMaster.App.UiTests` (4 files), each a text line of a `<summary>` element holding a match of `\.\s+[A-Z0-9<("]`.
- S2. Each such line is replaced by one line per piece, where the pieces are the line's text (after its prefix) split at every match of `(?<=\.)\s+(?=[A-Z0-9<("])`; the whitespace matched is dropped and nothing else is. Every one of the 69 lines holds exactly one match, so each becomes exactly two lines (33 become 66, 36 become 72).
- S3. Prefix rule: every piece line takes the hit line's own prefix byte for byte, that is its leading tabs, `///` and the whitespace after `///` exactly as they stand (`<TAB>///<TAB><TAB>`, `///<TAB><TAB>` or `<TAB>/// `). 33 of the 33 App.UnitTests lines and 9 of the 36 App.UiTests lines carry a two-tab prefix; 27 App.UiTests lines carry `<TAB>/// ` (one space), in `AppSession.cs`, `AppSessionDatabaseTests.cs` and `FloorSidebarAutomationTests.cs`, and their pieces keep that one-space prefix. (Counted with `grep -c` over the two `sentence_lines.py count` outputs: 27 lines matching `^[^:]*:[0-9]*: <T>/// `, 9 matching `^[^:]*:[0-9]*: <T>///<T><T>`.)
- S4. Nothing else in either project changes (D4): no other line of a summary element holding a hit moves, so a sentence that already ran across lines keeps running across them, and every element that was out of form stays out of form. The split leaves a one-word line wherever one side of a boundary holds a single word, the end of a sentence begun on the line before or the start of one continued on the line after: 14 of the 138 piece lines are a single token (`against.`, `Only`, `lifetime.`, `XAML`, `PREFERENCE.`, `type.`, `A`, `It` twice, `The`, and `Control:` four times; counted from section 3.2's listing with `awk 'NF==1'`).
- S5. A sentence boundary is a match of the backlog row's predicate. The architect read all 69 lines: every match is a real sentence boundary. Periods inside tokens on those lines (`1.25`, `16.8`, `2.5`, `DungeonListPage.xaml`, `Application.Current`, `DungeonMaster.App.App`) are not followed by whitespace and are not matches.

### 1.3 Every task

- W1. Words, punctuation and inline tags are unchanged: only the bytes between a sentence's end and the next line's prefix (T3, T4) or the CRLF plus prefix at a wrap point, replaced by one space (T1, T2), change.
- W2. Nothing else changes: no non-`///` line, no other `///` line, no other file. CRLF terminators throughout; no file gains or loses a BOM (none of the 21 files has one: BOM=0 on every line of section 4); LONECR=0 before and after (section 4).
- W3. Writing the files (`.sir/lessons.md` line 20 at `19bee2d`): `Edit` only, never `Write` on an existing file and never `sed -i`; `Edit` strips trailing whitespace from `new_string`, so never end a `new_string` on whitespace and key each edit on text. No target line ends on whitespace. Non-ASCII text is kept as it stands: target lines hold U+2014 EM DASH (UTF-8 `E2 80 94`) in `Editor/MapEditorState.cs` (two on one line), `AppSession.cs` (one) and `FloorSidebarAutomationTests.cs` (one) (counted over section 3's listings); 13 of the 21 files hold U+2014 somewhere, and `Theme/MauiPropertyTypeTests.cs` also holds U+2026 HORIZONTAL ELLIPSIS (`E2 80 A6`) on a line no task touches (a scratch scan of each file's decoded text for characters above U+007F).

## 2. The instruments

All three are frozen by earlier sessions, cited by absolute path, used unchanged, read no git, and run against a root or log given as an argument.

### 2.1 Form and fingerprints: `summary_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py <mode> ...` (modes `selftest`, `census <root>`, `shape <root> <relative path>...`); its docstring defines every field. SUMBLOCKS counts elements in the section 9 form, NOTFORM = SUMMARIES - SUMBLOCKS, MIDSENT counts text lines of SUMBLOCKS elements matching the row's predicate, DOCW hashes the doc text with all whitespace removed, CODE and CODEX hash the non-`///` lines (CODEX exactly), DOCX hashes every `///` line exactly (CR excluded), and LF, CR, LONECR and BOM are byte counts. `shape` and `census` print one line per file and then a `TOTAL FILES=...` line; a `shape` over one file prints exactly two lines.

Measured: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py selftest` printed `SELFTEST PASS=29 FAIL=0` as its last line.

Fitness for this session's projects:

- It reads App.Core, Application, Infrastructure, App.UnitTests and App.UiTests like any other C# project (the census walk over `src` lists 418 files, bin and obj skipped).
- It cannot count a space-indented summary as in form: SUMBLOCKS requires the opener to start the line with tabs only. The 4 summaries in `src/DungeonMaster.Infrastructure/Migrations` (`20260818232300_UtcDateTimeTimestampsAndScaleWithoutStoreDefault.cs` lines 7, 43, 55 and `20261105195218_RenameObjectRotationClockwiseMembers.cs` line 7, four-space indented, both files BOM=1) are why Infrastructure reads NOTFORM=5, not the discussion's 1 (Gate 2 decision D8).
- DOCW is blind to a lost or added space: control c of T1 and T2 (section 5) joins two words with no space and moves only DOCX. So the exact-target check (DOCX, against the expected file) is what proves W1, and DOCW alone does not.
- MIDSENT is blind to a two-sentence line inside an out-of-form element (control b of T3 and T4); `sentence_lines.py` is the row's count there.

### 2.2 The row's count: `sentence_lines.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py <mode> ...` (modes `selftest`, `count <root>`). It implements backlog line 41's own definition. Measured: `selftest` printed `SELFTEST PASS=6 FAIL=0` as its last line; `count` printed `COUNT 33` for `C:/dm-wt/20261210-0108-summary-shape-batch/src/DungeonMaster.App.UnitTests`, `COUNT 36` for `.../src/DungeonMaster.App.UiTests`, `COUNT 0` for App.Core, Application, Infrastructure, Domain and App, and `COUNT 450` for `.../src`; over the predicted copies `COUNT 0` for App.UnitTests and App.UiTests and `COUNT 381` for `src` (325 lines under `DungeonMaster.Tests/`, 56 under `DungeonMaster.App.Tests/`; `cut -d: -f1 | cut -d/ -f1 | sort | uniq -c` over the listing).

Fitness:

- It enters a summary only at a line whose text after leading TABS is exactly `/// <summary>`. In the five edited projects the only openers it cannot enter are the 4 space-indented migration summaries above (counted with a scratch scan for `///` lines holding `<summary>` whose text after leading tabs is not exactly `/// <summary>`: 4 in Infrastructure, 0 in the other four); their `<para>` lines hold sentence boundaries it does not count. Under Gate 2 decision D8 they are out of scope, so the blind spot costs nothing this session; it is reported, not filled.
- It prints hit lines in the console's code page: `python -I -c "import sys;print(sys.stdout.encoding)"` redirected to a file printed `cp1252` here, so an EM DASH on a hit line prints as byte 0x97 and a character outside cp1252 would raise. COUNT is unaffected. Every hit line a criterion quotes is ASCII.
- It splits on CRLF, so a summary line ending on a lone LF merges with the next line; when that merged line is the closer, the count runs on past it into the following lines (T1 control d printed a hit inside a `<param>` element and `COUNT 1`; T2 control d printed six `//` code-comment lines and `COUNT 6`). That only ever raises the count, so `COUNT 0` remains sound; CR=LF in the shape line is the check for a lost CR.

### 2.3 Documentation build: `doc_diag.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/doc_diag.py <build log>`. Its NON1591 field counts every C# diagnostic line whose code is not CS1591, from any project, so it sees a broken cref (CS1574) or malformed doc XML (CS1570) in any of the five edited projects; its APPSRC1591 and APPCS1570 fields are confined to `src\DungeonMaster.App\` and `src\DungeonMaster.App.Core\`. NON1591 is the field this session rests on. Section 7 measures that it fires in each of the five.

## 3. Targets

The base text lines of each element (3.1) or each hit line (3.2) and the lines they become, generated from the architect's predicted copies by a line diff against the base copy (`<TAB>` is one tab byte; every line is CRLF-terminated). Line numbers are 1-based: base lines at `19bee2d`, target lines in the predicted file. Totals: T1 20 hunks, 40 base lines to 20; T2 2 hunks, 5 base lines to 2; T3 30 hunks, 33 base lines to 66; T4 33 hunks, 36 base lines to 72 (adjacent hit lines form one hunk).

### 3.1 Production

### `src/DungeonMaster.App.Core/Editor/FloorReorderNearest.cs`

Base lines 4-5 become target line 4:

```text
///<TAB><TAB>What a vertical slice of the floor list is, for the purpose of deciding who owns a drop that landed on it.
```

Base lines 28-29 become target line 27:

```text
<TAB>///<TAB><TAB>The point landed INSIDE an element that carries its own <c>DropGestureRecognizer</c>, so that element's handler owns this drop and the list must not act on it.
```

### `src/DungeonMaster.App.Core/Editor/MapEditorState.cs`

Base lines 27-28 become target line 27:

```text
<TAB>///<TAB><TAB>The distance in device-independent units a pointer must travel before a press on an object becomes a drag.
```

Base lines 48-49 become target line 47:

```text
<TAB>///<TAB><TAB>Gets or sets the identifier of the floor currently selected in the sidebar, or null when no floor is selected.
```

Base lines 122-123 become target line 120:

```text
<TAB>///<TAB><TAB>Gets the tile the pointer grabbed the dragged area by, or null when no drag is in progress.
```

Base lines 133-134 become target line 130:

```text
<TAB>///<TAB><TAB>Gets or sets the screen point a pan gesture started from, or null when no pan is in progress.
```

Base lines 152-153 become target line 148:

```text
<TAB>///<TAB><TAB>Gets or sets the identifier of the object under the cursor — the canvas highlight that follows it — or null when the cursor is over no object.
```

Base lines 161-162 become target line 156:

```text
<TAB>///<TAB><TAB>Gets or sets the identifier of the selected object, the popup target set on click or long press, or null when nothing is selected.
```

Base lines 186-187 become target line 180:

```text
<TAB>///<TAB><TAB>Gets the identifier of the object pressed but not yet disambiguated into a click or a drag, or null when no press is pending.
```

Base lines 195-196 become target line 188:

```text
<TAB>///<TAB><TAB>Gets the screen point the pending object press started from, or null when no press is pending.
```

Base lines 212-213 become target line 204:

```text
<TAB>///<TAB><TAB>Gets or sets the floor-absolute pixel position the dragged object is being previewed at, or null when no drag preview is showing.
```

Base lines 221-222 become target line 212:

```text
<TAB>///<TAB><TAB>Gets or sets a value indicating whether a long press has already been handled, which prevents the end of the interaction re-triggering a click.
```

Base lines 354-355 become target line 344:

```text
<TAB>///<TAB><TAB>Promotes a pending object press to a confirmed drag once the pointer has moved further than <see cref="ObjectDragThreshold"/> from the anchor.
```

### `src/DungeonMaster.App.Core/Interop/CapturedSubscription.cs`

Base lines 4-5 become target line 4:

```text
///<TAB><TAB>Holds an event subscription against the exact target it was made on, so that unsubscribing never depends on that target still being resolvable.
```

### `src/DungeonMaster.App.Core/Map/MapHitTester.cs`

Base lines 20-21 become target line 20:

```text
<TAB>///<TAB><TAB>Returns the area whose outline polygon contains the given pixel point, preferring the smallest such area, or null when none does.
```

Base lines 106-107 become target line 105:

```text
<TAB>///<TAB><TAB>Returns the placed object whose axis-aligned bounding box contains the given floor-absolute canvas point, preferring the smallest such object, or null when none does.
```

### `src/DungeonMaster.App.Core/Map/TileCoordinateHelper.cs`

Base lines 6-7 become target line 6:

```text
///<TAB><TAB>Provides static utility methods for converting between tile-grid coordinates and pixel positions, and for snapping raw pixel positions to the nearest grid point.
```

### `src/DungeonMaster.App.Core/Timing/ILongPressTimer.cs`

Base lines 4-5 become target line 4:

```text
///<TAB><TAB>A one-shot delay whose <see cref="Elapsed"/> event is raised on the same thread that called <see cref="Start"/>.
```

### `src/DungeonMaster.App.Core/Timing/OptimisticGhostSequence.cs`

Base lines 4-5 become target line 4:

```text
///<TAB><TAB>The tail of an optimistic-visual cycle: the placeholder is torn down only after the refresh that replaces it has completed.
```

Base lines 26-27 become target line 25:

```text
<TAB>///<TAB><TAB>Awaits <paramref name="refreshAsync"/> to completion and only then runs <paramref name="clearPlaceholder"/>.
```

### `src/DungeonMaster.Application/Features/Dungeons/Queries/GetFloorDetail/GetFloorDetailQuery.cs`

Base lines 7-8 become target line 7:

```text
///<TAB><TAB>Query that retrieves the projection of a single floor of a dungeon, so a mutation that changes one floor can refresh that floor without reloading the whole dungeon detail.
```

### `src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonReadRepository.cs`

Base lines 19-21 become target line 19:

```text
<TAB>///<TAB><TAB>The one projection of a floor to a <see cref="FloorDto"/>, shared by <see cref="GetDetailAsync"/> and <see cref="GetFloorDetailAsync"/> so a floor read on its own cannot drift from the same floor read as part of the full dungeon detail.
```

### 3.2 Test projects

### `src/DungeonMaster.App.UnitTests/Controls/BookmarkTabShapeNotchTests.cs`

Base line 55 becomes target lines 55-56:

```text
<TAB>///<TAB><TAB>against.
<TAB>///<TAB><TAB>Every height below is chosen relative to it, so a changed default would move
```

Base line 68 becomes target lines 69-70:

```text
<TAB>///<TAB><TAB>and the apex must stay strictly below the top edge.
<TAB>///<TAB><TAB>Height 10 is the case MASTER-148 is
```

Base line 72 becomes target lines 74-75:

```text
<TAB>///<TAB><TAB>strictly below the top edge, so neither of those cases discriminates against it.
<TAB>///<TAB><TAB>Only
```

### `src/DungeonMaster.App.UnitTests/Fixtures/AppFixture.cs`

Base line 10 becomes target lines 10-11:

```text
///<TAB><TAB>and no WinUI.
///<TAB><TAB>Constructed once per test collection.
```

Base lines 47-48 become target lines 48-51:

```text
<TAB>///<TAB><TAB>The constructed <see cref="DungeonMaster.App.App"/>.
<TAB>///<TAB><TAB>Non-null for the fixture's whole
<TAB>///<TAB><TAB>lifetime.
<TAB>///<TAB><TAB><c>Application.Current</c> is this instance while the fixture is alive.
```

### `src/DungeonMaster.App.UnitTests/Fixtures/AppFixtureTests.cs`

Base line 21 becomes target lines 21-22:

```text
<TAB>///<TAB><TAB>A key no theme dictionary declares.
<TAB>///<TAB><TAB>Deliberately not a plausible token name, so that
```

### `src/DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs`

Base line 85 becomes target lines 85-86:

```text
<TAB>///<TAB><TAB>Never raised.
<TAB>///<TAB><TAB>See the remarks on <see cref="FakeDispatcherTimer"/>.
```

Base line 97 becomes target lines 98-99:

```text
<TAB>///<TAB><TAB>as never raised.
<TAB>///<TAB><TAB>No fixture code calls this; a test that wants a tick calls it itself.
```

### `src/DungeonMaster.App.UnitTests/Theme/BindablePropertyDefaultTests.cs`

Base line 13 becomes target lines 13-14:

```text
///<TAB><TAB>Drift guard for the bindable properties whose C# defaults mirror a typography token.
///<TAB><TAB>XAML
```

Base line 63 becomes target lines 64-65:

```text
<TAB>///<TAB><TAB>The numeric bindable defaults under guard.
<TAB>///<TAB><TAB>The declaring type is a <see cref="Type"/>
```

Base line 74 becomes target lines 76-77:

```text
<TAB>///<TAB><TAB>The font-family bindable defaults under guard.
<TAB>///<TAB><TAB>A family default drifts exactly the way a
```

Base line 96 becomes target lines 99-100:

```text
<TAB>///<TAB><TAB>Guards the numeric case set.
<TAB>///<TAB><TAB>A <c>[Theory]</c> whose <c>MemberData</c> returned nothing
```

Base line 335 becomes target lines 339-340:

```text
<TAB>///<TAB><TAB><c>BindableProperty</c> field.
<TAB>///<TAB><TAB>Derived by resolving them, never counted from the table.
```

### `src/DungeonMaster.App.UnitTests/Theme/DmThemeResolutionTests.cs`

Base line 59 becomes target lines 59-60:

```text
<TAB>///<TAB><TAB>Guards the accessor scan every fact below it depends on.
<TAB>///<TAB><TAB>Reading zero accessors passes
```

Base line 73 becomes target lines 74-75:

```text
<TAB>///<TAB><TAB>Guards the live merged dictionaries.
<TAB>///<TAB><TAB>Every comparison below is against a key the fixture
```

Base line 279 becomes target lines 281-282:

```text
<TAB>///<TAB><TAB>Every public static property <c>DmTheme</c> exposes.
<TAB>///<TAB><TAB>Each one is a call site of the
```

### `src/DungeonMaster.App.UnitTests/Theme/MauiConversionMatrixTests.cs`

Base line 41 becomes target lines 41-42:

```text
<TAB>///<TAB><TAB>The conversions the table records as ACCEPTED, other than the identity.
<TAB>///<TAB><TAB>Restated from
```

Base line 57 becomes target lines 58-59:

```text
<TAB>///<TAB><TAB>absences from <c>WideningConversions</c>.
<TAB>///<TAB><TAB>An absence nothing re-measures is a claim,
```

Base line 71 becomes target lines 73-74:

```text
<TAB>///<TAB><TAB>The colour the <c>Color-&gt;Brush</c> probe uses.
<TAB>///<TAB><TAB>Not a named colour, so that reading
```

Base line 170 becomes target lines 173-174:

```text
<TAB>///<TAB><TAB>PREFERENCE.
<TAB>///<TAB><TAB>Under <c>AppFixture</c> the application's merged theme dictionaries are
```

Base lines 173-174 become target lines 177-180:

```text
<TAB>///<TAB><TAB><c>Button</c>; the MAUI default of <c>-1</c> is never observed here.
<TAB>///<TAB><TAB>Asserting the
<TAB>///<TAB><TAB>default would fail over correct behaviour.
<TAB>///<TAB><TAB>"Unchanged" is also the stronger claim: it
```

Base line 347 becomes target lines 353-354:

```text
<TAB>///<TAB><TAB>by a symbol reference that would fail the build under TreatWarningsAsErrors.
<TAB>///<TAB><TAB>It stays
```

Base lines 383-384 become target lines 390-393:

```text
<TAB>///<TAB><TAB>type.
<TAB>///<TAB><TAB>Every instance comes through <see cref="AppFixture.Construct{T}"/>, so a
<TAB>///<TAB><TAB>construction failure is reported as the resource or element it could not resolve.
<TAB>///<TAB><TAB>A
```

### `src/DungeonMaster.App.UnitTests/Theme/MauiPropertyTypeTests.cs`

Base line 47 becomes target lines 47-48:

```text
<TAB>///<TAB><TAB>the whole guard exists for.
<TAB>///<TAB><TAB>Restated from
```

Base line 62 becomes target lines 63-64:

```text
<TAB>///<TAB><TAB>Properties whose declared type is the same whatever element carries them.
<TAB>///<TAB><TAB>Restated from
```

Base line 129 becomes target lines 131-132:

```text
<TAB>///<TAB><TAB>the thing being read.
<TAB>///<TAB><TAB>Nothing here trusts a version literal.
```

Base line 288 becomes target lines 291-292:

```text
<TAB>///<TAB><TAB>This is MASTER-109's behavioural half, satisfied inside this assembly.
<TAB>///<TAB><TAB>It reads the
```

Base line 353 becomes target lines 357-358:

```text
<TAB>///<TAB><TAB>MEASURED, not assumed.
<TAB>///<TAB><TAB>Sweeping every exported type instead reports
```

Base line 356 becomes target lines 361-362:

```text
<TAB>///<TAB><TAB>"<c>BackgroundColor</c> is a <c>Color</c>".
<TAB>///<TAB><TAB>Nothing in <c>Internals</c> is an element a
```

Base line 409 becomes target lines 415-416:

```text
<TAB>///<TAB><TAB>Returns every declaration of a property name in the resolved MAUI assembly.
<TAB>///<TAB><TAB>A dotted
```

### `src/DungeonMaster.App.UiTests/AppSession.cs`

Base line 72 becomes target lines 72-73:

```text
<TAB>///<TAB><TAB>The session id the server issued.
<TAB>///<TAB><TAB>Non-null once the session is open.
```

Base line 96 becomes target lines 97-98:

```text
<TAB>/// <see cref="SessionDatabaseRoot"/>.
<TAB>/// Creates nothing on disk.
```

Base line 298 becomes target lines 300-301:

```text
<TAB>/// <see cref="ElementTimeout"/>.
<TAB>/// The wait is the driver's implicit wait — a condition wait on
```

### `src/DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs`

Base line 29 becomes target lines 29-30:

```text
<TAB>/// a blank value, one containing a double quote, and one ending in a backslash.
<TAB>/// Built here rather
```

Base line 251 becomes target lines 252-253:

```text
<TAB>/// One session directory a test owns.
<TAB>/// Removes it on dispose, and the session database root too
```

### `src/DungeonMaster.App.UiTests/DungeonListPageInteractionTests.cs`

Base line 27 becomes target lines 27-28:

```text
<TAB>///<TAB><TAB>The floating action button on the dungeon list page.
<TAB>///<TAB><TAB>Declared in DungeonListPage.xaml.
```

Base line 32 becomes target lines 33-34:

```text
<TAB>///<TAB><TAB>The title label inside the shared popup chrome.
<TAB>///<TAB><TAB>Declared in DmPopup.xaml.
```

### `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs`

Base line 119 becomes target lines 119-120:

```text
<TAB>///<TAB><TAB>The card-body layout of one floor.
<TAB>///<TAB><TAB>Contract C2 section 1.
```

Base line 124 becomes target lines 125-126:

```text
<TAB>///<TAB><TAB>The expand chevron, a Button since T2.
<TAB>///<TAB><TAB>Contract C2 section 1.
```

Base line 129 becomes target lines 131-132:

```text
<TAB>///<TAB><TAB>The per-floor notebook button, unchanged this session.
<TAB>///<TAB><TAB>Contract C2 section 1.
```

Base line 134 becomes target lines 137-138:

```text
<TAB>///<TAB><TAB>The per-floor delete button, unchanged this session.
<TAB>///<TAB><TAB>Contract C2 section 1.
```

Base line 139 becomes target lines 143-144:

```text
<TAB>///<TAB><TAB>The reorder handle, widened by T3.
<TAB>///<TAB><TAB>Contract C2 section 1.
```

Base line 144 becomes target lines 149-150:

```text
<TAB>///<TAB><TAB>The "+ Add area" button, IsVisible-gated on IsExpanded.
<TAB>///<TAB><TAB>Contract C2 section 1.
```

Base line 149 becomes target lines 155-156:

```text
<TAB>/// The sidebar's scroll viewport: the parent of the first floor card.
<TAB>/// It declares no
```

Base line 161 becomes target lines 168-169:

```text
<TAB>/// The smallest edge, in device-independent units, Microsoft's touch minimum sets.
<TAB>/// It still
```

Base line 163 becomes target lines 171-172:

```text
<TAB>/// keeps, and both edges of the notebook control.
<TAB>/// The toggle's WIDTH is no longer held to it:
```

Base line 165 becomes target lines 174-175:

```text
<TAB>/// the space around the chevron.
<TAB>/// Compared with a measurement converted to DIU; see the class
```

Base line 172 becomes target lines 182-183:

```text
<TAB>/// minimum width is overridden.
<TAB>/// It is 32 because that is the 40 pixels the bound allowed when
```

Base line 174 becomes target lines 185-186:

```text
<TAB>/// move to DIU neither loosened nor tightened it.
<TAB>/// Before the override the implicit Button
```

Base lines 177-178 become target lines 189-192:

```text
<TAB>/// reddens the fact.
<TAB>/// After it, the toggle measured 21x55 pixels at 1.25 scale on 2026-12-01,
<TAB>/// 16.8 DIU wide, well inside the bound.
<TAB>/// The predicted composition is the 14-DIU chevron glyph
```

Base line 180 becomes target lines 194-195:

```text
<TAB>/// that is 45 pixels at a 2.5 scale, which the old 40-pixel bound refused.
<TAB>/// A measured width
```

Base line 219 becomes target lines 234-235:

```text
<TAB>/// THE APPARATUS CONTROL for every other fact in this class.
<TAB>/// If this reddens, nothing else in this
```

Base line 239 becomes target lines 255-256:

```text
<TAB>/// <see cref="FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14"/>.
<TAB>/// It reads
```

Base line 241 becomes target lines 258-259:

```text
<TAB>/// display scale of 100% to 500%.
<TAB>/// If this reddens, the scale was not read, or read a value outside
```

Base lines 256-257 become target lines 274-277:

```text
<TAB>/// CONTROL for <see cref="TabbingFromTheDetailPageEntryReachesFloorExpandToggle"/>.
<TAB>/// It
<TAB>/// establishes only that the keyboard channel moves focus AT ALL.
<TAB>/// If the walk reddens while
```

Base line 279 becomes target lines 299-300:

```text
<TAB>/// CONTROL for <see cref="FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide"/>.
<TAB>/// The
```

Base line 281 becomes target lines 302-303:

```text
<TAB>/// the same rectangle channel against an unchanged control.
<TAB>/// If both reddens, the measurement
```

Base line 307 becomes target lines 329-330:

```text
<TAB>/// <see cref="FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14"/>.
<TAB>/// It
```

Base line 309 becomes target lines 332-333:

```text
<TAB>/// viewport and not some other ancestor a tree change redirected the lookup to.
<TAB>/// If the
```

Base line 350 becomes target lines 374-375:

```text
<TAB>/// Fact (a) of contract C2 section 3's assertable set.
<TAB>/// Control:
```

Base lines 389-390 become target lines 414-417:

```text
<TAB>/// Fact (b) of contract C2 section 3's assertable set.
<TAB>/// Control:
<TAB>/// <see cref="ControlFloorNotebookButtonMeasuresAtLeast23By23"/>.
<TAB>/// Control for the conversion
```

Base line 424 becomes target lines 451-452:

```text
<TAB>/// Fact (c) of contract C2 section 3's assertable set — the MASTER-163 ratchet.
<TAB>/// Control:
```

Base line 464 becomes target lines 492-493:

```text
<TAB>/// Fact (d) of contract C2 section 3's assertable set.
<TAB>/// Control:
```

## 4. Per-file figures

Each task's shape command and its base and predicted outputs are frozen as LF files beside this one: `shape-<task>-base-19bee2d.txt` (the command at `19bee2d` in the worktree) and `shape-<task>-expected.txt` (the same command over the predicted copy). `diff <base> <expected> | grep -c '^[<>]'` prints 16, 6, 18 and 10 for T1, T2, T3 and T4: every file line and the TOTAL line differ, by DOCX at least.

The T1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-0108-summary-shape-batch/src/DungeonMaster.App.Core Editor/FloorReorderNearest.cs Editor/MapEditorState.cs Interop/CapturedSubscription.cs Map/MapHitTester.cs Map/TileCoordinateHelper.cs Timing/ILongPressTimer.cs Timing/OptimisticGhostSequence.cs`

The T2 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-0108-summary-shape-batch/src DungeonMaster.Application/Features/Dungeons/Queries/GetFloorDetail/GetFloorDetailQuery.cs DungeonMaster.Infrastructure/Persistence/Repositories/DungeonReadRepository.cs`

The T3 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-0108-summary-shape-batch/src/DungeonMaster.App.UnitTests Controls/BookmarkTabShapeNotchTests.cs Fixtures/AppFixture.cs Fixtures/AppFixtureTests.cs Fixtures/FakeDispatcher.cs Theme/BindablePropertyDefaultTests.cs Theme/DmThemeResolutionTests.cs Theme/MauiConversionMatrixTests.cs Theme/MauiPropertyTypeTests.cs`

The T4 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261210-0108-summary-shape-batch/src/DungeonMaster.App.UiTests AppSession.cs AppSessionDatabaseTests.cs DungeonListPageInteractionTests.cs FloorSidebarAutomationTests.cs`

T1 base (`shape-T1-base-19bee2d.txt`):

```text
Editor/FloorReorderNearest.cs LF=201 CR=201 LONECR=0 BOM=0 SUMMARIES=14 SUMBLOCKS=12 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=3b2b1e5afd6ffd07 CODEX=a1d8dea45f5dabf6 DOCW=7d7b4c035cc27d49 DOCX=e9d4db7d2cc52164
Editor/MapEditorState.cs LF=415 CR=415 LONECR=0 BOM=0 SUMMARIES=27 SUMBLOCKS=16 NOTFORM=11 MIDSENT=0 XMLBAD=0 CODE=ce356bfc8c88d1fc CODEX=059f754a44c42e3a DOCW=3f8611fbd6cb2986 DOCX=48bfcdd5e33fd4c2
Interop/CapturedSubscription.cs LF=111 CR=111 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=4 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=d31df09409829a15 CODEX=9cc3e06c1bc76076 DOCW=62c3cce31a200e28 DOCX=cd16916544565cdb
Map/MapHitTester.cs LF=179 CR=179 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=1 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=6407c0056fe0be27 CODEX=a0fbe823cbf178d4 DOCW=40f944e90a0f2d67 DOCX=89699287268aab68
Map/TileCoordinateHelper.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=2 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=a3cbaa894ef6a707 CODEX=b83afbaa0cebecc7 DOCW=28265478b48d1f86 DOCX=d81f177e03bbcb6d
Timing/ILongPressTimer.cs LF=46 CR=46 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=0de4786d11b18d0f DOCX=04147ecc5a9850a8
Timing/OptimisticGhostSequence.cs LF=55 CR=55 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=0 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=f640745962f876d2 CODEX=7a83352edf5cad12 DOCW=c74cc39f2ad12253 DOCX=f605a0750bace693
TOTAL FILES=7 SUMMARIES=58 SUMBLOCKS=38 NOTFORM=20 FILESNOTFORM=7 MIDSENT=0 XMLBAD=0
```

T1 predicted (`shape-T1-expected.txt`):

```text
Editor/FloorReorderNearest.cs LF=199 CR=199 LONECR=0 BOM=0 SUMMARIES=14 SUMBLOCKS=14 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=3b2b1e5afd6ffd07 CODEX=a1d8dea45f5dabf6 DOCW=7d7b4c035cc27d49 DOCX=e507ff7928f7ca62
Editor/MapEditorState.cs LF=404 CR=404 LONECR=0 BOM=0 SUMMARIES=27 SUMBLOCKS=27 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ce356bfc8c88d1fc CODEX=059f754a44c42e3a DOCW=3f8611fbd6cb2986 DOCX=ade7af37d16511b4
Interop/CapturedSubscription.cs LF=110 CR=110 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=d31df09409829a15 CODEX=9cc3e06c1bc76076 DOCW=62c3cce31a200e28 DOCX=b2ce0e30a81993a2
Map/MapHitTester.cs LF=177 CR=177 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=6407c0056fe0be27 CODEX=a0fbe823cbf178d4 DOCW=40f944e90a0f2d67 DOCX=651cb9a82d91bb56
Map/TileCoordinateHelper.cs LF=52 CR=52 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=a3cbaa894ef6a707 CODEX=b83afbaa0cebecc7 DOCW=28265478b48d1f86 DOCX=2df31ccf1e1e0911
Timing/ILongPressTimer.cs LF=45 CR=45 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=0de4786d11b18d0f DOCX=7da588e5aceae299
Timing/OptimisticGhostSequence.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f640745962f876d2 CODEX=7a83352edf5cad12 DOCW=c74cc39f2ad12253 DOCX=ce156ce461531e12
TOTAL FILES=7 SUMMARIES=58 SUMBLOCKS=58 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T2 base (`shape-T2-base-19bee2d.txt`):

```text
DungeonMaster.Application/Features/Dungeons/Queries/GetFloorDetail/GetFloorDetailQuery.cs LF=19 CR=19 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=0 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=f01177c79f961c62 CODEX=09879f3d2d48f217 DOCW=444a1225a5a1dbe6 DOCX=cf5debbb80f9ca27
DungeonMaster.Infrastructure/Persistence/Repositories/DungeonReadRepository.cs LF=146 CR=146 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=e81c4f04d3070fbf CODEX=4d6ae6858995a1c7 DOCW=275c925cc8352b42 DOCX=39a9f9d4fd16bc83
TOTAL FILES=2 SUMMARIES=3 SUMBLOCKS=1 NOTFORM=2 FILESNOTFORM=2 MIDSENT=0 XMLBAD=0
```

T2 predicted (`shape-T2-expected.txt`):

```text
DungeonMaster.Application/Features/Dungeons/Queries/GetFloorDetail/GetFloorDetailQuery.cs LF=18 CR=18 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f01177c79f961c62 CODEX=09879f3d2d48f217 DOCW=444a1225a5a1dbe6 DOCX=42b7c697223411c3
DungeonMaster.Infrastructure/Persistence/Repositories/DungeonReadRepository.cs LF=144 CR=144 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e81c4f04d3070fbf CODEX=4d6ae6858995a1c7 DOCW=275c925cc8352b42 DOCX=e4511fc35fa65e37
TOTAL FILES=2 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T3 base (`shape-T3-base-19bee2d.txt`):

```text
Controls/BookmarkTabShapeNotchTests.cs LF=126 CR=126 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=0 NOTFORM=6 MIDSENT=0 XMLBAD=0 CODE=ef3d1fcafcfecb9a CODEX=b9a2f50521fe7bdc DOCW=9da8647371fb3b7f DOCX=6d183a1df36e5b63
Fixtures/AppFixture.cs LF=129 CR=129 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=3 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=9b4c4035460c52c7 CODEX=0eb9fcb18a2e1775 DOCW=ff18dbfa1e45c843 DOCX=d8995842ec87baa5
Fixtures/AppFixtureTests.cs LF=141 CR=141 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=5 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=b98699ade29de977 CODEX=bc8f26e5f4f0903a DOCW=5f5f90c89d312b68 DOCX=db4071aa5931cea3
Fixtures/FakeDispatcher.cs LF=115 CR=115 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 MIDSENT=1 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=82c2822ff80f087d
Theme/BindablePropertyDefaultTests.cs LF=379 CR=379 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=6 NOTFORM=10 MIDSENT=0 XMLBAD=0 CODE=37762c4f1d81e402 CODEX=e2abd7520899658d DOCW=d3233c46fa6a17d9 DOCX=bd33de95bdb553c7
Theme/DmThemeResolutionTests.cs LF=346 CR=346 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=1 NOTFORM=8 MIDSENT=0 XMLBAD=0 CODE=e09b3f948be7b17f CODEX=b3227611dcb23a60 DOCW=bf6a410a8286b5ee DOCX=eca66dd94034a861
Theme/MauiConversionMatrixTests.cs LF=427 CR=427 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=7 NOTFORM=8 MIDSENT=0 XMLBAD=0 CODE=c3b5d1cd466190ae CODEX=19f334e6db203764 DOCW=cac41910e5a6f024 DOCX=d41a6980952a814b
Theme/MauiPropertyTypeTests.cs LF=475 CR=475 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=5 NOTFORM=11 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=0f8350c0912544ad
TOTAL FILES=8 SUMMARIES=83 SUMBLOCKS=32 NOTFORM=51 FILESNOTFORM=8 MIDSENT=1 XMLBAD=0
```

T3 predicted (`shape-T3-expected.txt`):

```text
Controls/BookmarkTabShapeNotchTests.cs LF=129 CR=129 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=0 NOTFORM=6 MIDSENT=0 XMLBAD=0 CODE=ef3d1fcafcfecb9a CODEX=b9a2f50521fe7bdc DOCW=9da8647371fb3b7f DOCX=923c05b34a6b7737
Fixtures/AppFixture.cs LF=132 CR=132 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=3 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=9b4c4035460c52c7 CODEX=0eb9fcb18a2e1775 DOCW=ff18dbfa1e45c843 DOCX=0417311ec0d940a0
Fixtures/AppFixtureTests.cs LF=142 CR=142 LONECR=0 BOM=0 SUMMARIES=8 SUMBLOCKS=5 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=b98699ade29de977 CODEX=bc8f26e5f4f0903a DOCW=5f5f90c89d312b68 DOCX=4820eec6b92c08ac
Fixtures/FakeDispatcher.cs LF=117 CR=117 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=f072d54842a446c4
Theme/BindablePropertyDefaultTests.cs LF=384 CR=384 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=6 NOTFORM=10 MIDSENT=0 XMLBAD=0 CODE=37762c4f1d81e402 CODEX=e2abd7520899658d DOCW=d3233c46fa6a17d9 DOCX=b45649ddfc382ea0
Theme/DmThemeResolutionTests.cs LF=349 CR=349 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=1 NOTFORM=8 MIDSENT=0 XMLBAD=0 CODE=e09b3f948be7b17f CODEX=b3227611dcb23a60 DOCW=bf6a410a8286b5ee DOCX=6108a2ed5884734a
Theme/MauiConversionMatrixTests.cs LF=436 CR=436 LONECR=0 BOM=0 SUMMARIES=15 SUMBLOCKS=7 NOTFORM=8 MIDSENT=0 XMLBAD=0 CODE=c3b5d1cd466190ae CODEX=19f334e6db203764 DOCW=cac41910e5a6f024 DOCX=3e143cb5110d2946
Theme/MauiPropertyTypeTests.cs LF=482 CR=482 LONECR=0 BOM=0 SUMMARIES=16 SUMBLOCKS=5 NOTFORM=11 MIDSENT=0 XMLBAD=0 CODE=6b84ff96a3f4b901 CODEX=a843386008e07ce9 DOCW=d0ae5f6892ad4242 DOCX=b717b209d8e810f7
TOTAL FILES=8 SUMMARIES=83 SUMBLOCKS=32 NOTFORM=51 FILESNOTFORM=8 MIDSENT=0 XMLBAD=0
```

T4 base (`shape-T4-base-19bee2d.txt`):

```text
AppSession.cs LF=525 CR=525 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 MIDSENT=1 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=ac33c169a7ec52de
AppSessionDatabaseTests.cs LF=288 CR=288 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=7 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=aebd914e5ef6ce21 CODEX=2f9a3e785ac1c1aa DOCW=55ff34783cae80fe DOCX=a621d1de74c8df39
DungeonListPageInteractionTests.cs LF=106 CR=106 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=2 XMLBAD=0 CODE=a91dcaaea6f15b5b CODEX=14d3c8b7a5e465a0 DOCW=e1b4be0ab0ea2e68 DOCX=4e1ef8cd84513c50
FloorSidebarAutomationTests.cs LF=620 CR=620 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=18 NOTFORM=16 MIDSENT=6 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=d48f5ef311c4c545
TOTAL FILES=4 SUMMARIES=78 SUMBLOCKS=42 NOTFORM=36 FILESNOTFORM=4 MIDSENT=9 XMLBAD=0
```

T4 predicted (`shape-T4-expected.txt`):

```text
AppSession.cs LF=528 CR=528 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=3d9d5712339d42ae
AppSessionDatabaseTests.cs LF=290 CR=290 LONECR=0 BOM=0 SUMMARIES=10 SUMBLOCKS=7 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=aebd914e5ef6ce21 CODEX=2f9a3e785ac1c1aa DOCW=55ff34783cae80fe DOCX=15a06036060f51bb
DungeonListPageInteractionTests.cs LF=108 CR=108 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=a91dcaaea6f15b5b CODEX=14d3c8b7a5e465a0 DOCW=e1b4be0ab0ea2e68 DOCX=5d635c101eb95343
FloorSidebarAutomationTests.cs LF=649 CR=649 LONECR=0 BOM=0 SUMMARIES=34 SUMBLOCKS=18 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=dd2b97200eb50f61 CODEX=5d40c02def86b821 DOCW=60491b120e54ce66 DOCX=eaac2b2d6429db2c
TOTAL FILES=4 SUMMARIES=78 SUMBLOCKS=42 NOTFORM=36 FILESNOTFORM=4 MIDSENT=0 XMLBAD=0
```

Per file, the predicted line keeps the base CR=LF, LONECR=0, BOM=0, SUMMARIES, XMLBAD=0, CODE, CODEX and DOCW; DOCX moves to the predicted value. T1 and T2: SUMBLOCKS rises and NOTFORM falls by the elements the file holds, and LF falls by the wrap lines joined (T1 deltas in command order -2, -11, -1, -2, -1, -1, -2, net -20; T2 -1, -2, net -3). T3 and T4: SUMBLOCKS and NOTFORM are unchanged (S4), MIDSENT falls to 0, and LF rises by the hit lines split (T3 +3, +3, +1, +2, +5, +3, +9, +7, net +33; T4 +3, +2, +2, +29, net +36).

## 5. Controls

Each control is a copy of one finished worktree file, made in the implementer's (or reviewer's) scratch directory under `<copy root>/<id>/<relative path>`, one copy root per control (never the worktree), with exactly one byte replacement whose old bytes occur exactly once in the file, done in Python on bytes (never `sed` or `grep -v`, which strip CR). In the tables `\r`, `\n` and `\t` name the single bytes 0x0D, 0x0A and 0x09, and the new bytes column is the exact byte string the replacement writes. The architect ran every control on its predicted copy (the old bytes occurred once in each); a finished file whose shape line equals the predicted one has byte-identical `///` and code lines, so these are the outputs the finished file must give. Every shape command over one file prints exactly two lines, the file line and a TOTAL line; both are given.

What each shows. T1 and T2: (a) a joined sentence re-wrapped: NOTFORM sees it, DOCW does not; (b) a changed word: DOCW sees it; (c) two words joined with no space: only DOCX sees it, DOCW (whitespace removed) does not, which is why the exact-target check is required; (d) one LF terminator: CR=LF sees a lost CR, DOCX (CR excluded) does not. T3 and T4: (a) a split re-joined inside an element in form: MIDSENT and `sentence_lines.py` both see it; (b) a split re-joined inside an element out of form: `sentence_lines.py` sees it, MIDSENT does not; (c) T3, the reflow reading rejected at Gate 2 (D9 option 3) on one element: NOTFORM and DOCX see it; T4, the two-tab prefix reading rejected at Gate 2 (D9 option 2) on one line: only DOCX sees it; (d) a changed word: DOCW sees it; (e) one LF terminator: CR=LF sees it.

#### T1: `Timing/OptimisticGhostSequence.cs` (each copy at `<copy root>/<id>/Timing/OptimisticGhostSequence.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> Timing/OptimisticGhostSequence.cs` printed (file line, then TOTAL line) |
|---|---|---|---|
| a | `only then runs <paramref name="clearPlaceholder"/>.` | `only then runs\r\n\t///\t\t<paramref name="clearPlaceholder"/>.` | `Timing/OptimisticGhostSequence.cs LF=54 CR=54 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=f640745962f876d2 CODEX=7a83352edf5cad12 DOCW=c74cc39f2ad12253 DOCX=c80fc8537fecd76d`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| b | `it has completed.` | `it has finished.` | `Timing/OptimisticGhostSequence.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f640745962f876d2 CODEX=7a83352edf5cad12 DOCW=5ec64da4914881ca DOCX=56773e4cb6ee920d`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| c | `only after the refresh` | `only after therefresh` | `Timing/OptimisticGhostSequence.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f640745962f876d2 CODEX=7a83352edf5cad12 DOCW=c74cc39f2ad12253 DOCX=419e75540898263c`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| d | `only then runs <paramref name="clearPlaceholder"/>.\r\n` | `only then runs <paramref name="clearPlaceholder"/>.\n` | `Timing/OptimisticGhostSequence.cs LF=53 CR=52 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=f640745962f876d2 CODEX=7a83352edf5cad12 DOCW=c74cc39f2ad12253 DOCX=ce156ce461531e12`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |

Control d's DOCX equals the predicted file's (`shape-T1-expected.txt`): DOCX excludes CR.

#### T2: `Persistence/Repositories/DungeonReadRepository.cs` (each copy at `<copy root>/<id>/Persistence/Repositories/DungeonReadRepository.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> Persistence/Repositories/DungeonReadRepository.cs` printed (file line, then TOTAL line) |
|---|---|---|---|
| a | `read as part of the full dungeon detail.` | `read as part\r\n\t///\t\tof the full dungeon detail.` | `Persistence/Repositories/DungeonReadRepository.cs LF=145 CR=145 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=e81c4f04d3070fbf CODEX=4d6ae6858995a1c7 DOCW=275c925cc8352b42 DOCX=a4428d64f1c75d5e`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| b | `cannot drift from` | `cannot diverge from` | `Persistence/Repositories/DungeonReadRepository.cs LF=144 CR=144 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e81c4f04d3070fbf CODEX=4d6ae6858995a1c7 DOCW=5abab6bb7d7774cc DOCX=934dc5fc6bd39c00`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| c | `and <see cref="GetFloorDetailAsync"/> so` | `and<see cref="GetFloorDetailAsync"/> so` | `Persistence/Repositories/DungeonReadRepository.cs LF=144 CR=144 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=e81c4f04d3070fbf CODEX=4d6ae6858995a1c7 DOCW=275c925cc8352b42 DOCX=5f9057ce4b0fc6ba`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` |
| d | `read as part of the full dungeon detail.\r\n` | `read as part of the full dungeon detail.\n` | `Persistence/Repositories/DungeonReadRepository.cs LF=144 CR=143 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=e81c4f04d3070fbf CODEX=4d6ae6858995a1c7 DOCW=275c925cc8352b42 DOCX=e4511fc35fa65e37`; `TOTAL FILES=1 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |

#### T3: `Fixtures/FakeDispatcher.cs` (each copy at `<copy root>/<id>/Fixtures/FakeDispatcher.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> Fixtures/FakeDispatcher.cs` printed (file line, then TOTAL line) |
|---|---|---|---|
| a | `Never raised.\r\n\t///\t\tSee the remarks` | `Never raised. See the remarks` | `Fixtures/FakeDispatcher.cs LF=116 CR=116 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 MIDSENT=1 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=57601d15bb77be88`; `TOTAL FILES=1 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 FILESNOTFORM=1 MIDSENT=1 XMLBAD=0` |
| b | `as never raised.\r\n\t///\t\tNo fixture code` | `as never raised. No fixture code` | `Fixtures/FakeDispatcher.cs LF=116 CR=116 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=7eb83184a17328e1`; `TOTAL FILES=1 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| c | `does not report it\r\n\t///\t\tas never raised.\r\n` | `does not report it as never raised.\r\n` | `Fixtures/FakeDispatcher.cs LF=116 CR=116 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=6 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=f8fbb8dd8ebb9911`; `TOTAL FILES=1 SUMMARIES=7 SUMBLOCKS=6 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| d | `a test that wants a tick calls it itself.` | `a test that needs a tick calls it itself.` | `Fixtures/FakeDispatcher.cs LF=117 CR=117 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=94be059ed8674c4b DOCX=243a390d27075644`; `TOTAL FILES=1 SUMMARIES=7 SUMBLOCKS=5 NOTFORM=2 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| e | `\t///\t\tSee the remarks on <see cref="FakeDispatcherTimer"/>.\r\n` | `\t///\t\tSee the remarks on <see cref="FakeDispatcherTimer"/>.\n` | `Fixtures/FakeDispatcher.cs LF=117 CR=116 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=4 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=f55f480d64f40861 CODEX=639865c86962efab DOCW=7b51befcce852cf8 DOCX=f072d54842a446c4`; `TOTAL FILES=1 SUMMARIES=7 SUMBLOCKS=4 NOTFORM=3 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |

`sentence_lines.py count <copy root>/a` printed exactly two lines, `Fixtures/FakeDispatcher.cs:85: <T>///<T><T>Never raised. See the remarks on <see cref="FakeDispatcherTimer"/>.` and `COUNT 1`; `sentence_lines.py count <copy root>/b` printed exactly two lines, `Fixtures/FakeDispatcher.cs:98: <T>///<T><T>as never raised. No fixture code calls this; a test that wants a tick calls it itself.` and `COUNT 1`; for c, d and e it printed exactly `COUNT 0`.

#### T4: `AppSession.cs` (each copy at `<copy root>/<id>/AppSession.cs`)

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root>/<id> AppSession.cs` printed (file line, then TOTAL line) |
|---|---|---|---|
| a | `The session id the server issued.\r\n\t///\t\tNon-null` | `The session id the server issued. Non-null` | `AppSession.cs LF=527 CR=527 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 MIDSENT=1 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=16bcbb67db088703`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 FILESNOTFORM=1 MIDSENT=1 XMLBAD=0` |
| b | `<see cref="SessionDatabaseRoot"/>.\r\n\t/// Creates nothing on disk.` | `<see cref="SessionDatabaseRoot"/>. Creates nothing on disk.` | `AppSession.cs LF=527 CR=527 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=e11eb454fed944c5`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| c | `\t/// Creates nothing on disk.\r\n` | `\t///\t\tCreates nothing on disk.\r\n` | `AppSession.cs LF=528 CR=528 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=05017c30a46c7b05`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| d | `Non-null once the session is open.` | `Non-null after the session is open.` | `AppSession.cs LF=528 CR=528 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=fe3a42301df269ff DOCX=f1a5b91d7fff1b3e`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=14 NOTFORM=16 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |
| e | `\t///\t\tNon-null once the session is open.\r\n` | `\t///\t\tNon-null once the session is open.\n` | `AppSession.cs LF=528 CR=527 LONECR=0 BOM=0 SUMMARIES=30 SUMBLOCKS=13 NOTFORM=17 MIDSENT=0 XMLBAD=0 CODE=ccf54e57a969059d CODEX=cdd5dda7ae5b13fa DOCW=62fc83cdd32654fd DOCX=3d9d5712339d42ae`; `TOTAL FILES=1 SUMMARIES=30 SUMBLOCKS=13 NOTFORM=17 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0` |

`sentence_lines.py count <copy root>/a` printed exactly two lines, `AppSession.cs:72: <T>///<T><T>The session id the server issued. Non-null once the session is open.` and `COUNT 1`; `sentence_lines.py count <copy root>/b` printed exactly two lines, `AppSession.cs:97: <T>/// <see cref="SessionDatabaseRoot"/>. Creates nothing on disk.` and `COUNT 1`; for c, d and e it printed exactly `COUNT 0`.

## 6. The session tip over `src` (T5)

`census-base-19bee2d-src.txt` beside this file is `summary_shape.py census C:/dm-wt/20261210-0108-summary-shape-batch/src` at `19bee2d` (419 lines: 418 file lines and the TOTAL line); `census-expected-src.txt` is the same command over the predicted copy of `src` (every `*.cs` file, bin and obj skipped, with section 3's targets applied and every other file byte-identical to `19bee2d`). Both LF. TOTAL lines: base `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1547 NOTFORM=607 FILESNOTFORM=115 MIDSENT=41 XMLBAD=0`; expected `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1569 NOTFORM=585 FILESNOTFORM=106 MIDSENT=31 XMLBAD=0`. `diff census-base-19bee2d-src.txt census-expected-src.txt | grep -c '^[<>]'` prints 44 (21 file lines and the TOTAL line, each side). The fields that move are, per project, exactly: App.Core 7 files (LF, CR, SUMBLOCKS, NOTFORM, DOCX), Application 1 and Infrastructure 1 (the same five), App.UnitTests 8 (LF, CR, DOCX; MIDSENT on 1), App.UiTests 4 (LF, CR, DOCX; MIDSENT on 3); CODE, CODEX and DOCW move on no file of any project.

Per-project TOTAL lines (`summary_shape.py census <root>/src/DungeonMaster.<project>`), base then predicted:

- App.Core: `TOTAL FILES=23 SUMMARIES=117 SUMBLOCKS=97 NOTFORM=20 FILESNOTFORM=7 MIDSENT=0 XMLBAD=0`; `TOTAL FILES=23 SUMMARIES=117 SUMBLOCKS=117 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`.
- Application: `TOTAL FILES=76 SUMMARIES=146 SUMBLOCKS=145 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0`; `TOTAL FILES=76 SUMMARIES=146 SUMBLOCKS=146 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`.
- Infrastructure: `TOTAL FILES=20 SUMMARIES=27 SUMBLOCKS=22 NOTFORM=5 FILESNOTFORM=3 MIDSENT=0 XMLBAD=0`; `TOTAL FILES=20 SUMMARIES=27 SUMBLOCKS=23 NOTFORM=4 FILESNOTFORM=2 MIDSENT=0 XMLBAD=0` (the 4 are the migration summaries, Gate 2 decision D8).
- App.UnitTests: `TOTAL FILES=14 SUMMARIES=116 SUMBLOCKS=54 NOTFORM=62 FILESNOTFORM=13 MIDSENT=1 XMLBAD=0`; `TOTAL FILES=14 SUMMARIES=116 SUMBLOCKS=54 NOTFORM=62 FILESNOTFORM=13 MIDSENT=0 XMLBAD=0`.
- App.UiTests: `TOTAL FILES=9 SUMMARIES=101 SUMBLOCKS=60 NOTFORM=41 FILESNOTFORM=6 MIDSENT=9 XMLBAD=0`; `TOTAL FILES=9 SUMMARIES=101 SUMBLOCKS=60 NOTFORM=41 FILESNOTFORM=6 MIDSENT=0 XMLBAD=0`.
- Unchanged, base equal to predicted: App `NOTFORM=0` (79 files), Domain `NOTFORM=0` (21), App.Tests `SUMMARIES=239 SUMBLOCKS=106 NOTFORM=133 FILESNOTFORM=30 MIDSENT=8` (37), DungeonMaster.Tests `SUMMARIES=842 SUMBLOCKS=497 NOTFORM=345 FILESNOTFORM=55 MIDSENT=23` (139).

No-code-line and no-word check over the whole tree, without git: `grep -v '^TOTAL ' <census> | cut -d' ' -f1,4,5,11,12,13` keeps each file's path, LONECR, BOM, CODE, CODEX and DOCW. Applied to `census-base-19bee2d-src.txt` and to `census-expected-src.txt`, the two 418-line outputs are identical (`diff` printed nothing, exit 0). Control: the same with `-f1,14` (path and DOCX) gives `diff ... | grep -c '^[<>]'` = 42, the 21 edited files on each side. The census walk lists 418 files; that these equal `git ls-files src` filtered to `*.cs` is the orchestrator's to confirm, since no task runs git.

## 7. Builds

### 7.1 Solution and App.UiTests builds

On the predicted copy (scratch, bin and obj not copied), `dotnet build <copy>/src/DungeonMaster.sln --no-incremental` exited 0 and printed `Build succeeded.`, `    0 Warning(s)` and `    0 Error(s)`; `dotnet build <copy>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental` exited 0 and printed the same three lines. App.UiTests is not in `DungeonMaster.sln` (`grep -n 'csproj' src/DungeonMaster.sln` lists 8 projects, App.UiTests not among them), so it needs its own build. Its tests are not run: they drive the packaged app through Appium, and no task changes a code line (CODEX), so its compile and documentation builds are the evidence.

### 7.2 Documentation builds

Two builds reach all five edited projects with documentation generation on (the global property flows to project references):

- `dotnet build <root>/src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false` compiles Domain, Application, App.Core, Infrastructure, App (net10.0) and App.UnitTests (its log's `->` lines). On the base copy and on the predicted copy it exited 0, printed `88 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed `CS1591 DungeonMaster.App.UnitTests.csproj src 74`, `CS1591 DungeonMaster.App.csproj obj 28`, `CS1591 DungeonMaster.Domain.csproj src 74` and `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines.
- `dotnet build <root>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`: on both copies exit 0, `24 Warning(s)`, `0 Error(s)`, and `doc_diag.py` printed `CS1591 DungeonMaster.App.UiTests.csproj src 48` and `TOTAL LINES=48 NON1591=0 APPSRC1591=0 APPCS1570=0`, among `FILES` lines.

The App documentation build of the earlier sessions (`DungeonMaster.App.csproj`) is not needed: App is not edited, and the App.UnitTests build compiles App's net10.0 target and every project it references.

Must-fire control, run by the architect on a scratch copy of the predicted tree (`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig` and `src`, bin and obj excluded) with five byte replacements made in Python, the old bytes of each occurring once in its file:

| File | Old bytes | New bytes |
|---|---|---|
| `src/DungeonMaster.App.Core/Timing/OptimisticGhostSequence.cs` | `only then runs <paramref name="clearPlaceholder"/>.` | `only then runs <paramref name="clearPlaceholder">.` |
| `src/DungeonMaster.Application/Features/Dungeons/Queries/GetFloorDetail/GetFloorDetailQuery.cs` | `so a mutation that changes` | `so a <see cref="NoSuchMember"/> mutation that changes` |
| `src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonReadRepository.cs` | `shared by <see cref="GetDetailAsync"/> and` | `shared by <see cref="NoSuchMember"/> and` |
| `src/DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs` | `See the remarks on <see cref="FakeDispatcherTimer"/>.` | `See the remarks on <see cref="NoSuchMember"/>.` |
| `src/DungeonMaster.App.UiTests/AppSession.cs` | `\t/// <see cref="SessionDatabaseRoot"/>.\r\n` | `\t/// <see cref="NoSuchMember"/>.\r\n` |

The App.UnitTests documentation build of that copy exited 0, printed `93 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed, among its lines, `CS1570 DungeonMaster.App.Core.csproj src 4`, `CS1574 DungeonMaster.App.UnitTests.csproj src 2`, `CS1574 DungeonMaster.Application.csproj src 2`, `CS1574 DungeonMaster.Infrastructure.csproj src 2` and `TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=4`. The App.UiTests documentation build of it exited 0, printed `25 Warning(s)` and `0 Error(s)`, and `doc_diag.py` printed `CS1574 DungeonMaster.App.UiTests.csproj src 2` and `TOTAL LINES=50 NON1591=2 APPSRC1591=0 APPCS1570=0`, among its lines. So NON1591 fires in each of the five edited projects.

## 8. The orchestrator's git evidence

No task runs git (`.sir/lessons.md` line 49 at `19bee2d`). Predicted from a minimal line diff of the base copy against the predicted copy (Python `difflib.SequenceMatcher`, no junk heuristic), which `git diff --minimal --numstat 19bee2d <tip> -- src` in the worktree should print, one line per file (added, tab, deleted, tab, path), 21 lines in byte order of path (`LC_ALL=C sort` on the path field), totals 160 added and 114 deleted, and no added or deleted line that is not a `///` line:

```text
2	4	src/DungeonMaster.App.Core/Editor/FloorReorderNearest.cs
11	22	src/DungeonMaster.App.Core/Editor/MapEditorState.cs
1	2	src/DungeonMaster.App.Core/Interop/CapturedSubscription.cs
2	4	src/DungeonMaster.App.Core/Map/MapHitTester.cs
1	2	src/DungeonMaster.App.Core/Map/TileCoordinateHelper.cs
1	2	src/DungeonMaster.App.Core/Timing/ILongPressTimer.cs
2	4	src/DungeonMaster.App.Core/Timing/OptimisticGhostSequence.cs
6	3	src/DungeonMaster.App.UiTests/AppSession.cs
4	2	src/DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs
4	2	src/DungeonMaster.App.UiTests/DungeonListPageInteractionTests.cs
58	29	src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs
6	3	src/DungeonMaster.App.UnitTests/Controls/BookmarkTabShapeNotchTests.cs
6	3	src/DungeonMaster.App.UnitTests/Fixtures/AppFixture.cs
2	1	src/DungeonMaster.App.UnitTests/Fixtures/AppFixtureTests.cs
4	2	src/DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs
10	5	src/DungeonMaster.App.UnitTests/Theme/BindablePropertyDefaultTests.cs
6	3	src/DungeonMaster.App.UnitTests/Theme/DmThemeResolutionTests.cs
18	9	src/DungeonMaster.App.UnitTests/Theme/MauiConversionMatrixTests.cs
14	7	src/DungeonMaster.App.UnitTests/Theme/MauiPropertyTypeTests.cs
1	2	src/DungeonMaster.Application/Features/Dungeons/Queries/GetFloorDetail/GetFloorDetailQuery.cs
1	3	src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonReadRepository.cs
```

## 9. Gate 2 decisions and the options rejected

- D8, the 4 migration summaries. Decided at Gate 2: option 1, leave them, and Gate 3 files a backlog row naming the 4; Infrastructure tip NOTFORM=4. Rejected option 2 (re-indent the two that need only that, `20260818232300_...cs` lines 43-46 and 55-57, giving their `///` lines tab indentation inside a space-indented file): T2 owns that migration file as well, Infrastructure tip NOTFORM=2, and sections 3.1, 4 and 6 gain those targets. Rejected option 3 (all four, moving each `<para>` out of `<summary>` into `<remarks>`): beyond D3, which lets only line breaks and indentation move; T2 owns both migration files and Infrastructure tip NOTFORM=0.
- D9, the test-project split. Decided at Gate 2: option 1, split only, S1-S4. Rejected option 2 (split, every piece taking `<indent>///<TAB><TAB>`): only the 27 one-space App.UiTests lines differ; their pieces change prefix, so each of those elements mixes two prefixes; T4's DOCX values and targets change, nothing else (control c of T4 is exactly that change on one line). Rejected option 3 (reflow every summary element holding a hit, one sentence per `///<TAB><TAB>` line, as the production session's S2 did): measured on a scratch copy, 52 elements reflowed, App.UnitTests NOTFORM 62 to 39 and App.UiTests 41 to 25, 127 lines added and 168 deleted over the same 12 files, `sentence_lines.py` COUNT 0 in both; 3 of the 52 hold `<para>` and stay out of form, and one (`Theme/MauiPropertyTypeTests.cs` base lines 289-290) wraps `behaviour-` / `preserving`, where joining needs a rule about the hyphen.
