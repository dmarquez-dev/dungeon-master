# C1: One sentence per `<summary>` line in App.Core, Application and Domain, and its instruments

Session 20261209-2129-production-summary-sentences. Frozen at Gate 2. Every figure below was measured by the architect in the worktree `C:/dm-wt/20261209-2129-production-summary-sentences` at `cd50df4`, or on the architect's scratch copies of the files with section 3's targets applied (named "predicted"), with the command beside it. Session-relative names: `C1` is this file, `C2` is `C2-mauiprogram-remark.md`, both in `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-2129-production-summary-sentences/contracts/`. Every rule and instrument here is a rule whose end state is `applied`; none is an operation another task calls.

## 1. The rule

Source: dotnet-format section 9, "## 9. XML Documentation Comments" in this session's `disciplines/backend.md` (heading at line 413, the rule at line 421 of that file): tag text on a new line indented `///` plus two tabs, complete sentences ending with a period, and "Line breaks occur only at sentence boundaries. Never break a sentence across multiple `///` lines. Each new `///` continuation line begins a new sentence."

- S1. The elements rewritten are exactly the 34 `<summary>` elements listed in section 3: every `<summary>` element in `src/DungeonMaster.App.Core`, `src/DungeonMaster.Application` and `src/DungeonMaster.Domain` that holds at least one of the 35 lines the backlog row's predicate matches (21, 11 and 3 lines; `sentence_lines.py count` per project root, section 2.2). The text lines of each such element are replaced by one line per sentence. Each new line is `<indent>///<TAB><TAB><sentence>`, where `<indent>` is the element's indent (tabs only, the same as its `/// <summary>` opener), CRLF-terminated, with no trailing whitespace.
- S2. Wrapped elements are reflowed, not only split. 18 of the 34 elements (16 in App.Core, 2 in Domain) are not in the section 9 form at `cd50df4`: one or more of their sentences already runs across two or three `///` lines (`summary_shape.py` counts them in NOTFORM, and its MIDSENT field cannot see their lines, which is why only 4 of App.Core's 21 lines and 0 of Domain's 2 wrapped lines show in MIDSENT). Splitting such a line at its boundary alone would leave a sentence broken across lines, which section 9 forbids. So for every element in section 3 the text is rebuilt as follows: the text after `///<TAB><TAB>` on each of the element's text lines is joined with one space, then split at each match of `(?<=\.)\s+(?=[A-Z0-9<("])`, and each piece becomes one line. The architect generated section 3 that way and read every result.
- S3. A sentence boundary is a match of the backlog row's predicate `\.\s+[A-Z0-9<("]`. The architect read all 35 lines and all 34 elements: every match is a real sentence boundary. No match is an abbreviation followed by a capital; periods inside tokens (`1.0.` in `PlacedObject.cs`, `"D"-format`) are not followed by whitespace and are not matches. One element (`Timing/ILongPressTimer.cs`, base lines 41-43) holds three sentences across two hit lines; every other element holds two sentences.
- S4. Words, punctuation and inline tags are unchanged. Every sentence in the 34 elements already ends with a period, so no word is added, removed or reworded; the only bytes that change are whitespace (the break after each boundary, and the wrap breaks S2 joins).
- S5. Nothing else changes: no other line of the 22 files, `///` or not, and no other file of the three projects. Summary elements that are out of form but hold no boundary (NOTFORM stays 20 in App.Core and 1 in Application at the session tip, section 6) and two-sentence lines in other elements (`<remarks>`, `<param>`, `<returns>`) are outside the backlog row and stay as they are.

Writing the files (`.sir/lessons.md` line 20 at `cd50df4`): `Edit` only, never `Write` on an existing file and never `sed -i`; `Edit` strips trailing whitespace from `new_string`, so key each edit on text and never end a `new_string` on a tab. None of the 22 files holds a lone CR (LONECR=0 in section 4), so LONECR=0 after the edit is a criterion. `Editor/FloorReorderNearest.cs` line 22 holds one non-ASCII character (U+2014 EM DASH, UTF-8 `E2 80 94`); the file has no BOM and must keep none (BOM=0).

## 2. The instruments

All run with the Python on the path, read no git, and are run against a root given as an argument. Neither is copied into this session; both are cited by absolute path and used unchanged.

### 2.1 Form and fingerprints: `summary_shape.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py <mode> ...` (modes `selftest`, `census <root>`, `shape <root> <relative path>...`), frozen by session 20261209-1756-app-summary-docs; its docstring defines every field. SUMBLOCKS counts elements in the section 9 form, NOTFORM = SUMMARIES - SUMBLOCKS, MIDSENT counts text lines of SUMBLOCKS elements matching the row's predicate, DOCW hashes the doc text with whitespace removed (unchanged by S1-S2, changed by any word), CODE and CODEX hash the non-`///` lines (unchanged by any doc-only edit), DOCX hashes every `///` line exactly (CR excluded), so it pins section 3's exact target bytes, and LF, CR, LONECR and BOM are byte counts.

Measured at `cd50df4`: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py selftest` printed `SELFTEST PASS=29 FAIL=0`; its fixtures include the backlog row's two controls (`/// <summary>\r\n///\t\tOne. Two.\r\n/// </summary>\r\n` gives MIDSENT 1; `/// <summary>\r\n///\t\tSmall (e.g. the sidebar) ones.\r\n/// </summary>\r\n` gives MIDSENT 0).

MIDSENT is blind to a two-sentence line inside an out-of-form element (S2), so it is not the row's count here; `sentence_lines.py` is.

### 2.2 The row's count: `sentence_lines.py`

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py <mode> ...` (modes `selftest`, `count <root>`), frozen by session 20261209-1949-summary-sentences-handler-check. It implements the backlog row's own definition: every `*.cs` file under the root, skipping `bin` and `obj`, CRLF bytes split on CRLF, each line strictly between an exact `/// <summary>` line and the next exact `/// </summary>` line (after leading tabs) that matches `\.\s+[A-Z0-9<("]`; it does not require the element to be in form. It shares no code with `summary_shape.py`.

Measured at `cd50df4`: `selftest` printed `SELFTEST PASS=6 FAIL=0` (fixtures: the row's two controls, 1 and 0, among them). `count` printed `COUNT 21` for `C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.App.Core`, `COUNT 11` for `.../src/DungeonMaster.Application` and `COUNT 3` for `.../src/DungeonMaster.Domain`, listing exactly the 35 lines of `discussion.md` (same files, same line numbers). Over the predicted copies of the three projects it printed `COUNT 0` for each.

The two instruments agree where both see: the 4 App.Core, 11 Application and 1 Domain lines MIDSENT counts are among the 35.

## 3. Targets

The base text lines of each element and the lines they become, generated from the architect's predicted copies (`<TAB>` is one tab byte; every line is CRLF-terminated). Line numbers are 1-based: base lines at `cd50df4`, target lines in the predicted file. "Base lines a-b" is the element's whole text, opener and closer excluded.

### `src/DungeonMaster.App.Core/Editor/CanvasRect.cs`

Base lines 4-5 (1 line holding a boundary) become target lines 4-5:

```text
///<TAB><TAB>Represents an axis-aligned rectangle in canvas pixels.
///<TAB><TAB>It exists because the MAUI graphics rectangle type is unavailable to this project, which takes no dependency on MAUI.
```

### `src/DungeonMaster.App.Core/Editor/FloorReorderDrop.cs`

Base lines 4-5 (1 line holding a boundary) become target lines 4-5:

```text
///<TAB><TAB>What a drop onto a floor card means.
///<TAB><TAB>Returned by <see cref="FloorReorderDrop.Decide"/> so the decision is testable in this project while the MAUI-touching work stays in the view.
```

Base lines 58-60 (1 line holding a boundary) become target lines 58-59:

```text
<TAB>///<TAB><TAB>The one property key the floor drag payload carries, holding the DRAGGED floor's identifier as an invariant "D"-format <see cref="System.Guid"/> string.
<TAB>///<TAB><TAB>Frozen by contract C1 section 1.
```

### `src/DungeonMaster.App.Core/Editor/FloorReorderKeys.cs`

Base lines 4-5 (1 line holding a boundary) become target lines 4-5:

```text
///<TAB><TAB>What a keyboard reorder keystroke means.
///<TAB><TAB>Returned by <see cref="FloorReorderKeys.Decide"/> so the decision is testable in this project while the MAUI-touching work stays in the view.
```

### `src/DungeonMaster.App.Core/Editor/FloorReorderNearest.cs`

Base lines 10-11 (1 line holding a boundary) become target lines 10-11:

```text
<TAB>///<TAB><TAB>A floor card.
<TAB>///<TAB><TAB>It carries a <c>DropGestureRecognizer</c> of its own AND it is a thing a reorder can name as its target.
```

Base lines 22-23 (1 line holding a boundary) become target lines 22-23:

```text
<TAB>///<TAB><TAB>Nobody.
<TAB>///<TAB><TAB>There is no band to resolve to, so the drop means nothing and stays silent — the same shape as contract C1 section 1's four silent returns.
```

Base lines 34-35 (1 line holding a boundary) become target lines 34-35:

```text
<TAB>///<TAB><TAB>The point missed every drop target.
<TAB>///<TAB><TAB>The list owns it, and resolves it to the floor card named by <see cref="FloorDropResolution.BandIndex"/>.
```

### `src/DungeonMaster.App.Core/Editor/MapEditorState.cs`

Base lines 40-41 (1 line holding a boundary) become target lines 40-41:

```text
<TAB>///<TAB><TAB>Raised after <see cref="SelectedFloorId"/> or <see cref="FocusedAreaId"/> changes to a different value.
<TAB>///<TAB><TAB>Setting either to the value it already holds raises nothing.
```

Base lines 95-96 (1 line holding a boundary) become target lines 95-96:

```text
<TAB>///<TAB><TAB>Gets the state of the outline-drawing interaction.
<TAB>///<TAB><TAB>Only <see cref="SetActiveTool"/> and <see cref="ResetDrawState"/> change it.
```

Base line 322 becomes target lines 322-323:

```text
<TAB>///<TAB><TAB>Ends an area move drag.
<TAB>///<TAB><TAB>Calling it when no drag is in progress is a no-op, not an error.
```

### `src/DungeonMaster.App.Core/Editor/ToolChange.cs`

Base lines 4-6 (1 line holding a boundary) become target lines 4-5:

```text
///<TAB><TAB>Describes what the view must do as a result of a tool change.
///<TAB><TAB>It is returned by <see cref="MapEditorState.SetActiveTool"/> so the decision is testable in this project while the MAUI-touching work stays in the page.
```

### `src/DungeonMaster.App.Core/Interop/CapturedSubscription.cs`

Base lines 41-42 (1 line holding a boundary) become target lines 41-42:

```text
<TAB>///<TAB><TAB>The target <see cref="Attach"/> subscribed to, held until <see cref="Detach"/> releases it.
<TAB>///<TAB><TAB>This reference, and not a fresh resolution, is what the unsubscribe runs against.
```

Base lines 70-72 (1 line holding a boundary) become target lines 70-71:

```text
<TAB>///<TAB><TAB>Resolves a target and subscribes to it, capturing it for the later detach.
<TAB>///<TAB><TAB>A no-op if a subscription is already held - so a caller that attaches twice subscribes once - and a no-op if the target does not resolve.
```

Base lines 91-92 (1 line holding a boundary) become target lines 90-91:

```text
<TAB>///<TAB><TAB>Unsubscribes from the captured target and releases it.
<TAB>///<TAB><TAB>A no-op if no subscription is held, so a second call unsubscribes nothing.
```

### `src/DungeonMaster.App.Core/Map/AreaOutlineGeometry.cs`

Base line 6 becomes target lines 6-7:

```text
///<TAB><TAB>Provides pure geometry over an area outline: translation, closed-polygon construction, point containment and area.
///<TAB><TAB>No MAUI type appears in this file.
```

Base line 11 becomes target lines 12-13:

```text
<TAB>///<TAB><TAB>Returns a new outline in which the end point and both control points of every segment are offset by the given tile delta.
<TAB>///<TAB><TAB>Null control points stay null.
```

### `src/DungeonMaster.App.Core/Map/MapDrawingSession.cs`

Base line 11 becomes target lines 11-12:

```text
<TAB>///<TAB><TAB>No placement attempt was made.
<TAB>///<TAB><TAB>Never returned by <see cref="MapDrawingSession.PlaceVertex"/>.
```

### `src/DungeonMaster.App.Core/Map/MapHitTester.cs`

Base lines 14-15 (1 line holding a boundary) become target lines 14-15:

```text
///<TAB><TAB>Provides hit testing over the presentation shapes the map canvas draws.
///<TAB><TAB>No MAUI type appears in this file.
```

### `src/DungeonMaster.App.Core/Timing/ILongPressTimer.cs`

Base lines 28-29 (1 line holding a boundary) become target lines 28-29:

```text
<TAB>///<TAB><TAB>Starts, or restarts, the delay.
<TAB>///<TAB><TAB>A call while a delay is running cancels that delay and begins a new one, so only the last <see cref="Start"/> can produce an <see cref="Elapsed"/>.
```

Base lines 41-43 (2 lines holding a boundary) become target lines 41-43:

```text
<TAB>///<TAB><TAB>Cancels a running delay.
<TAB>///<TAB><TAB>A no-op if none is running, and a no-op rather than a throw after the timer has been disposed.
<TAB>///<TAB><TAB>Once this returns on the owning thread, the pending tick will not be delivered.
```

### `src/DungeonMaster.Application/DependencyInjection.cs`

Base line 169 becomes target lines 169-170:

```text
<TAB>///<TAB><TAB>Returns a message naming the type when it implements more than one request marker, or <see langword="null"/> when it implements zero or one.
<TAB>///<TAB><TAB>Exposed for the test that proves this branch of the self-check fires.
```

### `src/DungeonMaster.Application/Common/Behaviors/ValidationFailureCollector.cs`

Base line 12 becomes target lines 12-13:

```text
<TAB>///<TAB><TAB>Runs each validator in turn and returns every failure, in validator order then rule order.
<TAB>///<TAB><TAB>An empty list means the command is valid.
```

### `src/DungeonMaster.Application/Common/Dispatch/Dispatcher.cs`

Base line 21 becomes target lines 21-22:

```text
<TAB>///<TAB><TAB>Gets the single invoker cache, keyed on the concrete request type.
<TAB>///<TAB><TAB>Exposed for tests that assert the memoisation and single-cache invariants.
```

Base line 82 becomes target lines 83-84:

```text
<TAB>///<TAB><TAB>Folds the registered behaviors around the handler, first-registered outermost.
<TAB>///<TAB><TAB>This is the only place the chain is built, so the ordering cannot differ between the three request paths.
```

### `src/DungeonMaster.Application/Common/Results/Result.cs`

Base line 34 becomes target lines 34-35:

```text
<TAB>///<TAB><TAB>Gets the individual validation failures.
<TAB>///<TAB><TAB>This is never <see langword="null"/>, and is empty unless the operation failed validation.
```

### `src/DungeonMaster.Application/Common/Results/ResultOfT.cs`

Base line 27 becomes target lines 27-28:

```text
<TAB>///<TAB><TAB>Gets the value returned by the operation.
<TAB>///<TAB><TAB>A failed result carries <see langword="default"/> of <typeparamref name="T"/>, because the failure factories never assign this property.
```

Base line 52 becomes target lines 53-54:

```text
<TAB>///<TAB><TAB>Gets the individual validation failures.
<TAB>///<TAB><TAB>This is never <see langword="null"/>, and is empty unless the operation failed validation.
```

Base line 117 becomes target lines 119-120:

```text
<TAB>///<TAB><TAB>Converts a <see cref="Result{T}"/> into a valueless <see cref="Result"/>, discarding only the value.
<TAB>///<TAB><TAB>The summary message, the category and every individual validation error are carried across, so a caller that reports the converted result still has the per-field validation text to show.
```

### `src/DungeonMaster.Application/Features/Dungeons/Commands/AddPlacedObject/AddPlacedObjectCommandValidator.cs`

Base line 13 becomes target lines 13-14:

```text
<TAB>///<TAB><TAB>Initializes a new instance of <see cref="AddPlacedObjectCommandValidator"/> with rules for all command fields.
<TAB>///<TAB><TAB>The scale bounds reference <see cref="ObjectScale"/> so that this validator cannot drift from the domain guard.
```

### `src/DungeonMaster.Application/Features/Dungeons/Commands/ReorderFloor/ReorderFloorCommandValidator.cs`

Base line 6 becomes target lines 6-7:

```text
///<TAB><TAB>Validates a <see cref="ReorderFloorCommand"/> before it is handled.
///<TAB><TAB>The upper bound on the new floor number depends on how many floors the dungeon holds and belongs to the aggregate, so only the lower bound is checked here.
```

### `src/DungeonMaster.Application/Features/Dungeons/Commands/UpdatePlacedObject/UpdatePlacedObjectCommandValidator.cs`

Base line 13 becomes target lines 13-14:

```text
<TAB>///<TAB><TAB>Initializes a new instance of <see cref="UpdatePlacedObjectCommandValidator"/> with rules for all command fields.
<TAB>///<TAB><TAB>The scale bounds reference <see cref="ObjectScale"/> so that this validator cannot drift from the domain guard.
```

### `src/DungeonMaster.Domain/Entities/MutationOutcome.cs`

Base lines 9-10 (1 line holding a boundary) become target lines 9-10:

```text
<TAB>///<TAB><TAB>No outcome was reported.
<TAB>///<TAB><TAB>No aggregate mutation ever returns this member, and the Application layer's mapping onto its result type rejects it.
```

### `src/DungeonMaster.Domain/Entities/Floors/PlacedObject.cs`

Base line 60 becomes target lines 60-61:

```text
<TAB>///<TAB><TAB>Gets the scale multiplier applied to this object.
<TAB>///<TAB><TAB>Default is 1.0.
```

### `src/DungeonMaster.Domain/ValueObjects/PathSegment.cs`

Base lines 35-36 (1 line holding a boundary) become target lines 35-36:

```text
<TAB>///<TAB><TAB>The geometric kind of this segment.
<TAB>///<TAB><TAB>Redeclared so that the primary constructor validates the control points against it: a positional record has no constructor body, so the initializer is the only hook.
```


## 4. Per-file figures

Each task's shape command and its base and predicted outputs are frozen as files beside this one, LF-terminated: `shape-<task>-base-cd50df4.txt` (the command at `cd50df4`) and `shape-<task>-expected.txt` (the same command over the predicted copies). `diff` of the two prints 24, 18 and 8 `<` or `>` lines for T1, T2 and T3 respectively (`diff <base> <expected> | grep -c '^[<>]'`): every file line and the TOTAL line differ, by DOCX at least.

The T1 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.App.Core Editor/CanvasRect.cs Editor/FloorReorderDrop.cs Editor/FloorReorderKeys.cs Editor/FloorReorderNearest.cs Editor/MapEditorState.cs Editor/ToolChange.cs Interop/CapturedSubscription.cs Map/AreaOutlineGeometry.cs Map/MapDrawingSession.cs Map/MapHitTester.cs Timing/ILongPressTimer.cs`

The T2 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.Application DependencyInjection.cs Common/Behaviors/ValidationFailureCollector.cs Common/Dispatch/Dispatcher.cs Common/Results/Result.cs Common/Results/ResultOfT.cs Features/Dungeons/Commands/AddPlacedObject/AddPlacedObjectCommandValidator.cs Features/Dungeons/Commands/ReorderFloor/ReorderFloorCommandValidator.cs Features/Dungeons/Commands/UpdatePlacedObject/UpdatePlacedObjectCommandValidator.cs`

The T3 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.Domain Entities/MutationOutcome.cs Entities/Floors/PlacedObject.cs ValueObjects/PathSegment.cs`

T1 base (`shape-T1-base-cd50df4.txt`):

```text
Editor/CanvasRect.cs LF=36 CR=36 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=3a969ff31472a054 CODEX=c4c1a2799e7d59d2 DOCW=164cb162eeabe95c DOCX=ea374f9113f299cf
Editor/FloorReorderDrop.cs LF=143 CR=143 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=4 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=926e98db7b314a58 CODEX=1b1a64cb02adbb89 DOCW=3167f8db14a3b541 DOCX=a6f4cf6157a01314
Editor/FloorReorderKeys.cs LF=91 CR=91 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=ca7fda9a3dd0a3b5 CODEX=4160e2633bdf2df3 DOCW=8ad6d6b51766afd2 DOCX=d67df62b4def41ff
Editor/FloorReorderNearest.cs LF=201 CR=201 LONECR=0 BOM=0 SUMMARIES=14 SUMBLOCKS=9 NOTFORM=5 MIDSENT=0 XMLBAD=0 CODE=3b2b1e5afd6ffd07 CODEX=a1d8dea45f5dabf6 DOCW=7d7b4c035cc27d49 DOCX=ef3cb7bf8d54aacf
Editor/MapEditorState.cs LF=414 CR=414 LONECR=0 BOM=0 SUMMARIES=27 SUMBLOCKS=14 NOTFORM=13 MIDSENT=1 XMLBAD=0 CODE=ce356bfc8c88d1fc CODEX=059f754a44c42e3a DOCW=3f8611fbd6cb2986 DOCX=c45bf0da689e3d5c
Editor/ToolChange.cs LF=22 CR=22 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=0 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=37600b34ff22437b CODEX=da55b7c188349dea DOCW=7c6df43d8a1dec66 DOCX=5e586631070fdba3
Interop/CapturedSubscription.cs LF=112 CR=112 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=1 NOTFORM=4 MIDSENT=0 XMLBAD=0 CODE=d31df09409829a15 CODEX=9cc3e06c1bc76076 DOCW=62c3cce31a200e28 DOCX=525fb7fd508a6f3b
Map/AreaOutlineGeometry.cs LF=198 CR=198 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=2 XMLBAD=0 CODE=25b0abb4f5dc9628 CODEX=c581c847e3512027 DOCW=bb46e6c5ccc95994 DOCX=c010b74465974865
Map/MapDrawingSession.cs LF=146 CR=146 LONECR=0 BOM=0 SUMMARIES=13 SUMBLOCKS=13 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=ce9cd4af1977b503 CODEX=9300d340acf47d14 DOCW=66bf6a89765ac5e8 DOCX=6e4d3ba50fa33388
Map/MapHitTester.cs LF=179 CR=179 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=0 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=6407c0056fe0be27 CODEX=a0fbe823cbf178d4 DOCW=40f944e90a0f2d67 DOCX=56c80c9aeaa2b0a5
Timing/ILongPressTimer.cs LF=46 CR=46 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=1 NOTFORM=3 MIDSENT=0 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=0de4786d11b18d0f DOCX=87486bff06cae3b8
TOTAL FILES=11 SUMMARIES=84 SUMBLOCKS=51 NOTFORM=33 FILESNOTFORM=9 MIDSENT=4 XMLBAD=0
```

T1 predicted (`shape-T1-expected.txt`):

```text
Editor/CanvasRect.cs LF=36 CR=36 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=3a969ff31472a054 CODEX=c4c1a2799e7d59d2 DOCW=164cb162eeabe95c DOCX=996b87a28545f022
Editor/FloorReorderDrop.cs LF=142 CR=142 LONECR=0 BOM=0 SUMMARIES=6 SUMBLOCKS=6 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=926e98db7b314a58 CODEX=1b1a64cb02adbb89 DOCW=3167f8db14a3b541 DOCX=cf5c9683ed1669a3
Editor/FloorReorderKeys.cs LF=91 CR=91 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ca7fda9a3dd0a3b5 CODEX=4160e2633bdf2df3 DOCW=8ad6d6b51766afd2 DOCX=a444cb146c74183a
Editor/FloorReorderNearest.cs LF=201 CR=201 LONECR=0 BOM=0 SUMMARIES=14 SUMBLOCKS=12 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=3b2b1e5afd6ffd07 CODEX=a1d8dea45f5dabf6 DOCW=7d7b4c035cc27d49 DOCX=e9d4db7d2cc52164
Editor/MapEditorState.cs LF=415 CR=415 LONECR=0 BOM=0 SUMMARIES=27 SUMBLOCKS=16 NOTFORM=11 MIDSENT=0 XMLBAD=0 CODE=ce356bfc8c88d1fc CODEX=059f754a44c42e3a DOCW=3f8611fbd6cb2986 DOCX=48bfcdd5e33fd4c2
Editor/ToolChange.cs LF=21 CR=21 LONECR=0 BOM=0 SUMMARIES=1 SUMBLOCKS=1 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=37600b34ff22437b CODEX=da55b7c188349dea DOCW=7c6df43d8a1dec66 DOCX=2a572bac3876551c
Interop/CapturedSubscription.cs LF=111 CR=111 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=4 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=d31df09409829a15 CODEX=9cc3e06c1bc76076 DOCW=62c3cce31a200e28 DOCX=cd16916544565cdb
Map/AreaOutlineGeometry.cs LF=200 CR=200 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=25b0abb4f5dc9628 CODEX=c581c847e3512027 DOCW=bb46e6c5ccc95994 DOCX=bcb5dbc7a0038b8c
Map/MapDrawingSession.cs LF=147 CR=147 LONECR=0 BOM=0 SUMMARIES=13 SUMBLOCKS=13 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=ce9cd4af1977b503 CODEX=9300d340acf47d14 DOCW=66bf6a89765ac5e8 DOCX=6516333820113e6d
Map/MapHitTester.cs LF=179 CR=179 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=1 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=6407c0056fe0be27 CODEX=a0fbe823cbf178d4 DOCW=40f944e90a0f2d67 DOCX=89699287268aab68
Timing/ILongPressTimer.cs LF=46 CR=46 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=0de4786d11b18d0f DOCX=04147ecc5a9850a8
TOTAL FILES=11 SUMMARIES=84 SUMBLOCKS=67 NOTFORM=17 FILESNOTFORM=5 MIDSENT=0 XMLBAD=0
```

T2 base (`shape-T2-base-cd50df4.txt`):

```text
DependencyInjection.cs LF=219 CR=219 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=156feba254574815 CODEX=17ec6b3c094db99d DOCW=be7d9cfed4d1eee4 DOCX=8f1991f8e6d8b4da
Common/Behaviors/ValidationFailureCollector.cs LF=52 CR=52 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=4e81913703af055a CODEX=b823e7ad1c56acf2 DOCW=0a8eccf812fa0460 DOCX=366feb6af9e38dcd
Common/Dispatch/Dispatcher.cs LF=209 CR=209 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=2 XMLBAD=0 CODE=f3c303f68c3e0964 CODEX=d66f5d089faef7b6 DOCW=da456ff153e8cf6b DOCX=75dc7227e9dd3f0f
Common/Results/Result.cs LF=93 CR=93 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=63cc21cc3f6ccaed CODEX=9a9e4a200dd5dd74 DOCW=4ab9c2b7865d997b DOCX=42be371f5eec5d78
Common/Results/ResultOfT.cs LF=141 CR=141 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=11 NOTFORM=0 MIDSENT=3 XMLBAD=0 CODE=501fbafbe46b666b CODEX=c61932d35fbb00f1 DOCW=9a48ae8013e67b74 DOCX=e17d7d0f656806be
Features/Dungeons/Commands/AddPlacedObject/AddPlacedObjectCommandValidator.cs LF=44 CR=44 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=3fc0bf482b0a2f57 CODEX=8c26c93565219a09 DOCW=40625db7c8511f12 DOCX=a7f0fa15cd058469
Features/Dungeons/Commands/ReorderFloor/ReorderFloorCommandValidator.cs LF=28 CR=28 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=90833b9f8a2cef34 CODEX=096ca0a5ee8f1bed DOCW=934a654947676e52 DOCX=04c74367f8a68c94
Features/Dungeons/Commands/UpdatePlacedObject/UpdatePlacedObjectCommandValidator.cs LF=43 CR=43 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=de93c25b56a1b2ce CODEX=ed886eabeaeaeebb DOCW=ae5206c78446283d DOCX=b42b9094d7f3e6ae
TOTAL FILES=8 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 FILESNOTFORM=0 MIDSENT=11 XMLBAD=0
```

T2 predicted (`shape-T2-expected.txt`):

```text
DependencyInjection.cs LF=220 CR=220 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=156feba254574815 CODEX=17ec6b3c094db99d DOCW=be7d9cfed4d1eee4 DOCX=84a9ee576f60cbe1
Common/Behaviors/ValidationFailureCollector.cs LF=53 CR=53 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=4e81913703af055a CODEX=b823e7ad1c56acf2 DOCW=0a8eccf812fa0460 DOCX=fc0d9c687d3e3ccf
Common/Dispatch/Dispatcher.cs LF=211 CR=211 LONECR=0 BOM=0 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=f3c303f68c3e0964 CODEX=d66f5d089faef7b6 DOCW=da456ff153e8cf6b DOCX=6fcbae26b2f2a3d3
Common/Results/Result.cs LF=94 CR=94 LONECR=0 BOM=0 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=63cc21cc3f6ccaed CODEX=9a9e4a200dd5dd74 DOCW=4ab9c2b7865d997b DOCX=5374dc928c639836
Common/Results/ResultOfT.cs LF=144 CR=144 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=11 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=501fbafbe46b666b CODEX=c61932d35fbb00f1 DOCW=9a48ae8013e67b74 DOCX=d13ea4022caa5ab8
Features/Dungeons/Commands/AddPlacedObject/AddPlacedObjectCommandValidator.cs LF=45 CR=45 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=3fc0bf482b0a2f57 CODEX=8c26c93565219a09 DOCW=40625db7c8511f12 DOCX=a299f6864455da29
Features/Dungeons/Commands/ReorderFloor/ReorderFloorCommandValidator.cs LF=29 CR=29 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=90833b9f8a2cef34 CODEX=096ca0a5ee8f1bed DOCW=934a654947676e52 DOCX=486b1dc1e6d322bf
Features/Dungeons/Commands/UpdatePlacedObject/UpdatePlacedObjectCommandValidator.cs LF=44 CR=44 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=de93c25b56a1b2ce CODEX=ed886eabeaeaeebb DOCW=ae5206c78446283d DOCX=84699de74782a7b9
TOTAL FILES=8 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

T3 base (`shape-T3-base-cd50df4.txt`):

```text
Entities/MutationOutcome.cs LF=28 CR=28 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=4 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=24d922fd9424f022 CODEX=476cb8042f03a093 DOCW=016e11376e26c9e0 DOCX=e4c306cc2dbca33b
Entities/Floors/PlacedObject.cs LF=63 CR=63 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=528598fec6fac5c5 CODEX=df1e0542d5ff893e DOCW=f04267dd9d96d378 DOCX=2835bd944791c7f8
ValueObjects/PathSegment.cs LF=90 CR=90 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=1 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=55861f4e4881747c CODEX=541455cb11e2d37c DOCW=7bb52aea44570342 DOCX=d6234e716c87994e
TOTAL FILES=3 SUMMARIES=14 SUMBLOCKS=12 NOTFORM=2 FILESNOTFORM=2 MIDSENT=1 XMLBAD=0
```

T3 predicted (`shape-T3-expected.txt`):

```text
Entities/MutationOutcome.cs LF=28 CR=28 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=24d922fd9424f022 CODEX=476cb8042f03a093 DOCW=016e11376e26c9e0 DOCX=f79db15036bd897c
Entities/Floors/PlacedObject.cs LF=64 CR=64 LONECR=0 BOM=0 SUMMARIES=7 SUMBLOCKS=7 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=528598fec6fac5c5 CODEX=df1e0542d5ff893e DOCW=f04267dd9d96d378 DOCX=73fd0662c1df5437
ValueObjects/PathSegment.cs LF=90 CR=90 LONECR=0 BOM=0 SUMMARIES=2 SUMBLOCKS=2 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=55861f4e4881747c CODEX=541455cb11e2d37c DOCW=7bb52aea44570342 DOCX=7c7a705bd34b95fc
TOTAL FILES=3 SUMMARIES=14 SUMBLOCKS=14 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

So, per file, the predicted line keeps the base CR=LF, LONECR=0, BOM=0, SUMMARIES, XMLBAD=0, CODE, CODEX and DOCW; MIDSENT is 0; SUMBLOCKS rises and NOTFORM falls by the number of wrapped elements the file holds; LF moves by the sentences added less the wrap lines joined; DOCX moves to the predicted value. LF deltas in command order: T1 +0, -1, +0, +0, +1, -1, -1, +2, +1, +0, +0 (net +1); T2 +1, +1, +2, +1, +3, +1, +1, +1 (net +11); T3 +0, +1, +0 (net +1). Several T1 and T3 files keep their LF count (a split and a join cancel), so LF does not discriminate there; DOCX does.

## 5. Controls

Each control is a copy of one finished worktree file, made in the implementer's (or reviewer's) scratch directory under `<copy root>/<relative path>`, never the worktree, with exactly one byte replacement whose old bytes occur exactly once in the file, done in Python on bytes (never `sed` or `grep -v`, which strip CR). In the tables `\r`, `\n` and `\t` name the single bytes 0x0D, 0x0A and 0x09 and `&#124;` is a literal `|`; every printed line begins with the relative path and a space, omitted here. The architect ran every control on its predicted copy; a finished file whose shape line equals the predicted one has byte-identical `///` lines and code lines, so these are the outputs the finished file must give. What each shows: (a) re-join: MIDSENT and `sentence_lines.py` see a re-joined line, DOCW (blind to whitespace) does not; (b) changed word: DOCW sees it; (c) sentence broken mid-line: NOTFORM sees it, DOCW and MIDSENT do not; (d) one LF terminator: CR=LF sees a lost CR, DOCX (CR excluded) does not, which is why both are required.

#### T1: `Timing/ILongPressTimer.cs`

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root> Timing/ILongPressTimer.cs` printed |
|---|---|---|---|
| a | `Cancels a running delay.\r\n\t///\t\tA no-op if none` | `Cancels a running delay. A no-op if none` | `LF=45 CR=45 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=1 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=0de4786d11b18d0f DOCX=2fb4bfaedc2a222d` |
| b | `the pending tick will not be delivered.` | `the pending tick will not be dispatched.` | `LF=46 CR=46 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=3 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=68bb609afceff0a6 DOCX=521bc7af24fd120c` |
| c | `\t///\t\tOnce this returns on the owning thread, the pending tick will not be delivered.\r\n` | `\t///\t\tOnce this returns on the owning thread, the pending\r\n\t///\t\ttick will not be delivered.\r\n` | `LF=47 CR=47 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=2 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=0de4786d11b18d0f DOCX=7948e01295a6f121` |
| d | `\t///\t\tOnce this returns on the owning thread, the pending tick will not be delivered.\r\n` | `\t///\t\tOnce this returns on the owning thread, the pending tick will not be delivered.\n` | `LF=46 CR=45 LONECR=0 BOM=0 SUMMARIES=4 SUMBLOCKS=2 NOTFORM=2 MIDSENT=0 XMLBAD=0 CODE=c935e9abdbb7aa4e CODEX=36ff6dc3cb2634c1 DOCW=0de4786d11b18d0f DOCX=04147ecc5a9850a8` |

`sentence_lines.py count <copy root>` on control a printed `Timing/ILongPressTimer.cs:41: <T>///<T><T>Cancels a running delay. A no-op if none is running, and a no-op rather than a throw after the timer has been disposed.` and `COUNT 1`.

#### T2: `Common/Results/ResultOfT.cs`

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root> Common/Results/ResultOfT.cs` printed |
|---|---|---|---|
| a | `Gets the value returned by the operation.\r\n\t///\t\tA failed result` | `Gets the value returned by the operation. A failed result` | `LF=143 CR=143 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=11 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=501fbafbe46b666b CODEX=c61932d35fbb00f1 DOCW=9a48ae8013e67b74 DOCX=730d971ca1f9606b` |
| b | `because the failure factories never assign this property.` | `because the failure factories never set this property.` | `LF=144 CR=144 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=11 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=501fbafbe46b666b CODEX=c61932d35fbb00f1 DOCW=06315d478359d2ea DOCX=b880845d4bc248e4` |
| c | `\t///\t\tConverts a <see cref="Result{T}"/> into a valueless <see cref="Result"/>, discarding only the value.\r\n` | `\t///\t\tConverts a <see cref="Result{T}"/> into a valueless\r\n\t///\t\t<see cref="Result"/>, discarding only the value.\r\n` | `LF=145 CR=145 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=10 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=501fbafbe46b666b CODEX=c61932d35fbb00f1 DOCW=9a48ae8013e67b74 DOCX=57b3a84b0a916bdf` |
| d | `\t///\t\tConverts a <see cref="Result{T}"/> into a valueless <see cref="Result"/>, discarding only the value.\r\n` | `\t///\t\tConverts a <see cref="Result{T}"/> into a valueless <see cref="Result"/>, discarding only the value.\n` | `LF=144 CR=143 LONECR=0 BOM=0 SUMMARIES=11 SUMBLOCKS=10 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=501fbafbe46b666b CODEX=c61932d35fbb00f1 DOCW=9a48ae8013e67b74 DOCX=d13ea4022caa5ab8` |

`sentence_lines.py count <copy root>` on control a printed `Common/Results/ResultOfT.cs:27: <T>///<T><T>Gets the value returned by the operation. A failed result carries <see langword="default"/> of <typeparamref name="T"/>, because the failure factories never assign this property.` and `COUNT 1`.

#### T3: `Entities/MutationOutcome.cs`

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root> Entities/MutationOutcome.cs` printed |
|---|---|---|---|
| a | `No outcome was reported.\r\n\t///\t\tNo aggregate` | `No outcome was reported. No aggregate` | `LF=27 CR=27 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=1 XMLBAD=0 CODE=24d922fd9424f022 CODEX=476cb8042f03a093 DOCW=016e11376e26c9e0 DOCX=e140881682d4da97` |
| b | `mapping onto its result type rejects it.` | `mapping onto its result type refuses it.` | `LF=28 CR=28 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=24d922fd9424f022 CODEX=476cb8042f03a093 DOCW=95742ffa4d223ac4 DOCX=c3f0717b460cc45d` |
| c | `\t///\t\tNo aggregate mutation ever returns this member, and the Application layer's mapping onto its result type rejects it.\r\n` | `\t///\t\tNo aggregate mutation ever returns this member, and the\r\n\t///\t\tApplication layer's mapping onto its result type rejects it.\r\n` | `LF=29 CR=29 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=4 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=24d922fd9424f022 CODEX=476cb8042f03a093 DOCW=016e11376e26c9e0 DOCX=8ff2ec2dda731873` |
| d | `\t///\t\tNo aggregate mutation ever returns this member, and the Application layer's mapping onto its result type rejects it.\r\n` | `\t///\t\tNo aggregate mutation ever returns this member, and the Application layer's mapping onto its result type rejects it.\n` | `LF=28 CR=27 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=4 NOTFORM=1 MIDSENT=0 XMLBAD=0 CODE=24d922fd9424f022 CODEX=476cb8042f03a093 DOCW=016e11376e26c9e0 DOCX=f79db15036bd897c` |

`sentence_lines.py count <copy root>` on control a printed `Entities/MutationOutcome.cs:9: <T>///<T><T>No outcome was reported. No aggregate mutation ever returns this member, and the Application layer's mapping onto its result type rejects it.` and `COUNT 1`.


## 6. The three projects at the session tip (T5)

`census-base-cd50df4-<project>.txt` beside this file is `summary_shape.py census` over `C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.<project>` at `cd50df4`; `census-expected-<project>.txt` is the same command over a scratch copy of every `*.cs` file of that project (bin and obj skipped) with section 3's targets applied and C2's target applied to `MauiProgram.cs`, every other file byte-identical to `cd50df4`. All eight files are LF. Their TOTAL lines:

- App.Core: base `TOTAL FILES=23 SUMMARIES=117 SUMBLOCKS=81 NOTFORM=36 FILESNOTFORM=11 MIDSENT=4 XMLBAD=0`; expected `TOTAL FILES=23 SUMMARIES=117 SUMBLOCKS=97 NOTFORM=20 FILESNOTFORM=7 MIDSENT=0 XMLBAD=0`.
- Application: base `TOTAL FILES=76 SUMMARIES=146 SUMBLOCKS=145 NOTFORM=1 FILESNOTFORM=1 MIDSENT=11 XMLBAD=0`; expected `TOTAL FILES=76 SUMMARIES=146 SUMBLOCKS=145 NOTFORM=1 FILESNOTFORM=1 MIDSENT=0 XMLBAD=0`.
- Domain: base `TOTAL FILES=21 SUMMARIES=105 SUMBLOCKS=103 NOTFORM=2 FILESNOTFORM=2 MIDSENT=1 XMLBAD=0`; expected `TOTAL FILES=21 SUMMARIES=105 SUMBLOCKS=105 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`.
- App: base `TOTAL FILES=79 SUMMARIES=461 SUMBLOCKS=461 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; expected `TOTAL FILES=79 SUMMARIES=461 SUMBLOCKS=461 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`.

`census-expected-App.txt` differs from its base only in the `MauiProgram.cs` line (C2). The tip check per project: `summary_shape.py census <worktree project root> > <scratch>/census-<project>.txt`, then `diff --strip-trailing-cr <scratch>/census-<project>.txt C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-2129-production-summary-sentences/contracts/census-expected-<project>.txt` prints nothing and exits 0. Control: the same diff with `census-base-cd50df4-<project>.txt` in place of the tip census printed 24, 18, 8 and 2 `<` or `>` lines for App.Core, Application, Domain and App (`diff ... | grep -c '^[<>]'`). The census walk lists 23, 76, 21 and 79 files; that these equal `git ls-files` for the four projects is the orchestrator's to confirm, since no task runs git.

The documentation build (section 7) and the solution build and tests (T5's criteria) complete the tip check.

## 7. Documentation build and its instrument

`python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/doc_diag.py <build log>`, frozen by session 20261209-1756-app-summary-docs and used unchanged. Fitness for this session's projects: its NON1591 field counts every C# diagnostic line whose code is not CS1591, from any project, so it sees a broken cref (CS1574) or malformed doc XML (CS1570) in Application or Domain; its APPSRC1591 and APPCS1570 fields are confined to `src\DungeonMaster.App\` and `src\DungeonMaster.App.Core\`, so they do not see Application or Domain, and NON1591 is the field this session rests on. No new instrument is needed.

`dotnet build <App.csproj> --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false` compiles Domain, Application, App.Core, Infrastructure and App (all three App target frameworks) with documentation generation on, since the global property flows to project references. On the architect's scratch copy of the five projects at `cd50df4` it exited 0 and `doc_diag.py` printed `TOTAL LINES=186 NON1591=0 APPSRC1591=0 APPCS1570=0`; on the predicted copy (sections 3 and C2 applied) it exited 0 and printed `TOTAL LINES=186 NON1591=0 APPSRC1591=0 APPCS1570=0`. The 186 lines are CS1591 only: 112 from App's generated `obj` sources and 74 from Domain.

Must-fire control, run by the architect on a scratch copy of `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig` and the predicted Domain, Application and App.Core projects (bin and obj excluded), with two byte replacements made in Python, each of old bytes occurring once in its file:

- `src/DungeonMaster.Domain/Entities/MutationOutcome.cs`: `No outcome was reported.` becomes `No outcome was reported by <see cref="NoSuchMember"/>.`
- `src/DungeonMaster.Application/Features/Dungeons/Commands/AddPlacedObject/AddPlacedObjectCommandValidator.cs`: `The scale bounds reference <see cref="ObjectScale"/> so` becomes `The scale bounds reference <see cref="ObjectScale"> so`

`dotnet build <copy>/src/DungeonMaster.App.Core/DungeonMaster.App.Core.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false > <log> 2>&1` exited 0 and `doc_diag.py <log>` printed, among its lines, `CS1570 DungeonMaster.Application.csproj src 4`, `CS1574 DungeonMaster.Domain.csproj src 2` and `TOTAL LINES=80 NON1591=6 APPSRC1591=0 APPCS1570=0`, against `TOTAL LINES=74 NON1591=0 APPSRC1591=0 APPCS1570=0` for the same build of the uninjected predicted copy and of the base copy. APPCS1570=0 under the injection is the measured evidence that the App-only fields are blind outside App and App.Core.
