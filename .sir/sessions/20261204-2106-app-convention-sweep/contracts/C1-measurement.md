# C1 — measurement contract (app-convention-sweep)

Declarations only: the instruments every task's criteria cite, their controls, and the figures they
print at the session base `de3753c` (`de3753ccfa7c1123f343f6c7cab942f7b03ffbbd`). No task edits a
file in this directory. `WT` below is the session worktree `C:/dm-wt/20261204-2106-app-convention-sweep`;
`C1` is this directory, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261204-2106-app-convention-sweep/contracts`.
Every figure was produced by the architect running the command shown, in Git Bash, against `WT` at
`de3753c` with a clean working tree. `POST` figures were produced against a rehearsal copy of `src`
in the architect's scratch (not cited by any criterion) to prove each instrument can pass.

This contract defines rules and scratch-free instruments, not operations: nothing here is called
by product code (lessons.md:52, :61). Its end state at Gate 3 is `applied`.

## 1. Instruments (files in this directory)

| File | Role |
|---|---|
| `verify-blocks.pl` | `perl <C1>/verify-blocks.pl <WT> <spec>` counts each spec block, anchored at a line start, in the raw bytes of the named working-tree file, and prints `PASS`/`FAIL` per entry and `TOTAL PASS=<p> FAIL=<f>`. |
| `C1-T1.spec` | T1: the 10 `FloorMapDrawable.cs` summaries (new three-line form present once, single-line form absent), and the `FloorMapPalette`, `PackLoadResult`, `PackObjectEntry` declarations moved byte-for-byte (present once in the new file, absent from the old one). 26 entries. |
| `C1-T1-seams-split.spec` | T1, option A only (section 4): the two unsupported-platform bodies moved byte-for-byte into `PlatformCanvasCursor.Unsupported.cs` and `PlatformPointer.Unsupported.cs`, each new file carrying one `#if !WINDOWS && !MACCATALYST` line and one `#endif` line, and neither body left in `PlatformSeams.Unsupported.cs`. 8 entries. |
| `C1-T2.spec` | T2: 28 summaries (25 in 7 `DungeonMaster.App` files, 3 in `DrawState.cs`), the 8 `*Args` records, the two base lists and the constructor, each in its required form once and its old form absent. 78 entries. |
| `C1-T3.spec` | T3: 37 summaries (7 in 4 `DungeonMaster.App.Tests` files, 30 in 6 `DungeonMaster.App.UiTests` files). 74 entries. |
| `bytes.pl` | `perl <C1>/bytes.pl <file>...` reads each WORKING-TREE file as raw bytes and prints `CR LF CRLF LONECR SPACELED TRAILWS BOM` and `OK`/`BAD`, then `TOTAL OK=<n> BAD=<n> MISSING=<n>`. OK means CR == LF == CRLF, no lone CR, no line starting with a space, no space or tab before a line terminator, no UTF-8 BOM. |

Spec blocks were generated from the bytes of the files at `de3753c`; the summary text, indentation
(tab count) and every moved line are therefore the base bytes, not a retyping.

### 1.1 Controls run at authoring

- `verify-blocks.pl` at base: `T1 PASS=0 FAIL=26`, `T1-seams-split PASS=0 FAIL=8`, `T2 PASS=0 FAIL=78`,
  `T3 PASS=0 FAIL=74` (every entry fires: each new form is absent and each old form or moved block is
  present once). POST: every spec `FAIL=0`.
- Near-miss: in the POST copy, `NotebookKind.cs`'s `A single floor of a dungeon.` line indented
  `///<TAB>` (one tab) instead of two printed `TOTAL PASS=77 FAIL=1`, naming that entry; restored, `PASS=78 FAIL=0`.
- `bytes.pl`: fixture `a\r\nb\rc\n` printed `CR=2 LF=2 CRLF=1 LONECR=1 ... BAD`; fixture
  `a\r\nb\rc\n \td \r\n` printed `SPACELED=1 TRAILWS=1 ... BAD`; a BOM fixture printed `BOM=1 ... BAD`; a missing
  path printed `MISSING`. All 33 base files any task edits printed `OK` (`TOTAL OK=33 BAD=0 MISSING=0`).

## 2. Row :18 census (one top-level type per file, `DungeonMaster.App`)

```
grep -rn --include=*.cs --exclude-dir=obj --exclude-dir=bin -E '^[a-z ]*(class|struct|interface|enum|record) [A-Za-z_]' C:/dm-wt/20261204-2106-app-convention-sweep/src/DungeonMaster.App | sed -E 's#^.*/src/DungeonMaster.App/##' | awk -F: '{ f=$1; n=split(f,p,"/"); stem=p[n]; sub(/\..*$/,"",stem); t=$3; sub(/^[a-z ]*(class|struct|interface|enum|record) /,"",t); match(t,/^[A-Za-z_][A-Za-z0-9_]*/); name=substr(t,RSTART,RLENGTH); if (name!=stem) print f ":" $2 ": " name " (stem " stem ")" }'
```

The stem is the file name up to its FIRST dot, so a per-platform partial file named
`<Type>.<Platform>.cs` (`PlatformCanvasCursor.Windows.cs`) or a XAML code-behind
(`DmInlineEditor.xaml.cs`) matches its type; `PlatformSeams.Unsupported.cs` has stem `PlatformSeams`.
The type name is the first identifier after every lowercase modifier, so `readonly record struct`
yields `FloorMapPalette`, not `struct`.

Output at `de3753c` (5 lines, 4 files):

```
Assets/ObjectAssets/ObjectPackRegistry.cs:54: PackLoadResult (stem ObjectPackRegistry)
Assets/ObjectAssets/PackManifest.cs:10: PackObjectEntry (stem PackManifest)
Graphics/FloorMapDrawable.cs:40: FloorMapPalette (stem FloorMapDrawable)
Services/Platform/PlatformSeams.Unsupported.cs:32: PlatformCanvasCursor (stem PlatformSeams)
Services/Platform/PlatformSeams.Unsupported.cs:50: PlatformPointer (stem PlatformSeams)
```

- Population (the `grep` stage alone, piped to `wc -l`): 78 declaration lines at base, across the 75
  `.cs` files `find <WT>/src/DungeonMaster.App -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' | wc -l`
  counts. POST (option A): 78.
- Control that must match: base output contains `Graphics/FloorMapDrawable.cs:40: FloorMapPalette`.
- Near-miss that must not: `Platforms/Windows/PlatformCanvasCursor.Windows.cs:8` is in the population
  (`grep` stage) and absent from the output.
- Second-way count: `grep -rn ... -E '^[^<TAB> /#].*\b(class|struct|interface|enum|record)\b'` over the
  same root, minus lines the primary predicate matches, printed nothing: no unindented line naming
  a type keyword escapes the population.
- POST control (option A): the `grep` stage lists `Graphics/FloorMapPalette.cs:33` and
  `Services/Platform/PlatformCanvasCursor.Unsupported.cs:32`, so the moved types are still examined;
  the full census prints nothing.

## 3. Row :19 censuses

### 3.1 Single-line summaries

```
grep -rn --include=*.cs --exclude-dir=obj --exclude-dir=bin -E '/// <summary>.*</summary>' <paths>
```

Base: 75 lines in 19 files over `<WT>/src` (35 in 8 `DungeonMaster.App` files, 3 in
`DungeonMaster.App.Core/Editor/DrawState.cs`, 7 in 4 `DungeonMaster.App.Tests` files, 30 in 6
`DungeonMaster.App.UiTests` files; `grep -rc ... | grep -v ':0$'`). Second-way count:
`grep -rh --include=*.cs --exclude-dir=obj --exclude-dir=bin -F '<summary>' <WT>/src | grep -c -F '</summary>'`
printed 75, and the same pipeline filtered by `grep -v -c -E '/// <summary>.*</summary>'` printed 0.
No summary at base opens with text on the `<summary>` line and closes on another line (two greps,
both empty). Control that must match: `NotebookKind.cs:11` (`/// <summary>A single floor of a dungeon.</summary>`).
Near-miss that must not: a three-line `/// <summary>` opener, e.g. `NotebookSaveArgs.cs:3`.

### 3.2 One-line `*Args` records

```
grep -rn --include=*.cs --exclude-dir=obj --exclude-dir=bin -E 'record [A-Za-z]+Args[(][A-Za-z]' <WT>/src
```

Base: 8 lines, all in `src/DungeonMaster.App/ViewModels/`. Near-miss: `record [A-Za-z]+Args[(]` alone
also matches `NotebookSaveArgs.cs:14` and `UpdatePlacedObjectArgs.cs:20`, already wrapped, which the
full predicate does not.

### 3.3 Base lists and constructor (the row's own checks)

```
grep -n -F -e "public partial class DungeonDetailViewModel : ObservableObject, IQueryAttributable, IDungeonEditingContext" -e "public DungeonDetailViewModel(AppDispatcher dispatcher, INavigationService navigation)" <WT>/src/DungeonMaster.App/ViewModels/DungeonDetailViewModel.cs
grep -n -F "INavigationService navigation) : ObservableObject" <WT>/src/DungeonMaster.App/ViewModels/DungeonListViewModel.cs
```

Base: `23:` and `54:`; `17:`. The required forms are in `C1-T2.spec` (dotnet-format.md section 3 and
section 6; repo precedent `CreateDungeonViewModel.cs:14` `<TAB><TAB>: ObservableObject` after a
primary-constructor list, `ICommand.cs:9` `<TAB>: IRequest<Result>` after a bare declaration).

## 4. `PlatformSeams.Unsupported.cs`: the two options

Option A (split, recommended at Gate 2): the file is deleted; `Services/Platform/PlatformCanvasCursor.Unsupported.cs`
and `Services/Platform/PlatformPointer.Unsupported.cs` each hold one body, each wrapped in
`#if !WINDOWS && !MACCATALYST` ... `#endif`, verified by `C1-T1-seams-split.spec`. The census in
section 2 then prints nothing.

Option B (keep, with the reason recorded): the file keeps both bodies and gains a recorded reason
beside them; `C1-T1-seams-split.spec` is not run, and the census prints exactly the two
`Services/Platform/PlatformSeams.Unsupported.cs` lines.

## 5. Line counts each edit implies (`LF` field of `bytes.pl`)

A summary adds 2 lines; an `*Args` record adds one line per parameter; the base list adds 1 line and
the constructor 2. Base -> required:

| Task | File (under `src/`) | Base | Required |
|---|---|---|---|
| T1 | `DungeonMaster.App/Graphics/FloorMapDrawable.cs` | 908 | 855 (lines 13-85, palette and its trailing blank, removed: -73; 10 summaries: +20) |
| T1 | `DungeonMaster.App/Assets/ObjectAssets/ObjectPackRegistry.cs` | 58 | 52 (lines 53-58, blank and record, removed) |
| T1 | `DungeonMaster.App/Assets/ObjectAssets/PackManifest.cs` | 12 | 8 (lines 9-12, blank and record, removed) |
| T2 | `DungeonMaster.App/Behaviors/BehaviorCursorShape.cs` | 4 | 6 |
| T2 | `DungeonMaster.App/Behaviors/CanvasLongPressDetector.cs` | 103 | 111 |
| T2 | `DungeonMaster.App/Behaviors/HoverOrLongPressBehavior.cs` | 161 | 169 |
| T2 | `DungeonMaster.App/Controls/DmInlineEditor/DmInlineEditor.xaml.cs` | 482 | 486 |
| T2 | `DungeonMaster.App/Controls/NotebookView/NotebookKind.cs` | 16 | 22 |
| T2 | `DungeonMaster.App/Controls/NotebookView/NotebookView.xaml.cs` | 499 | 511 |
| T2 | `DungeonMaster.App/Services/Platform/CanvasCursorShape.cs` | 30 | 40 |
| T2 | `DungeonMaster.App.Core/Editor/DrawState.cs` | 16 | 22 |
| T2 | `DungeonMaster.App/ViewModels/AddAreaWithOutlineArgs.cs` | 10 | 12 |
| T2 | `DungeonMaster.App/ViewModels/MoveAreaOutlineArgs.cs` | 11 | 14 |
| T2 | `DungeonMaster.App/ViewModels/PlaceObjectArgs.cs` | 14 | 19 |
| T2 | `DungeonMaster.App/ViewModels/RemoveAreaArgs.cs` | 8 | 10 |
| T2 | `DungeonMaster.App/ViewModels/RemovePlacedObjectArgs.cs` | 9 | 11 |
| T2 | `DungeonMaster.App/ViewModels/ReorderFloorArgs.cs` | 8 | 10 |
| T2 | `DungeonMaster.App/ViewModels/UpdateAreaArgs.cs` | 12 | 17 |
| T2 | `DungeonMaster.App/ViewModels/UpdateFloorArgs.cs` | 11 | 15 |
| T2 | `DungeonMaster.App/ViewModels/DungeonDetailViewModel.cs` | 285 | 288 |
| T2 | `DungeonMaster.App/ViewModels/DungeonListViewModel.cs` | 108 | 109 |
| T3 | `DungeonMaster.App.Tests/Behaviors/HoverOrLongPressBehaviorTests.cs` | 273 | 275 |
| T3 | `DungeonMaster.App.Tests/Graphics/MapTestScene.cs` | 158 | 162 |
| T3 | `DungeonMaster.App.Tests/Hosting/MauiHostCollection.cs` | 12 | 14 |
| T3 | `DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs` | 297 | 303 |
| T3 | `DungeonMaster.App.UiTests/AppSession.cs` | 509 | 525 |
| T3 | `DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs` | 280 | 288 |
| T3 | `DungeonMaster.App.UiTests/DungeonListPageInteractionTests.cs` | 100 | 106 |
| T3 | `DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` | 606 | 620 |
| T3 | `DungeonMaster.App.UiTests/UiTestEnvironment.cs` | 114 | 126 |
| T3 | `DungeonMaster.App.UiTests/UiaFocus.cs` | 78 | 82 |

Base figures: `tr -cd '\n' < <file> | wc -c` at `de3753c`, each equal to its CR count. Required
figures: base plus the delta the edit implies, and equal to the POST rehearsal's figure.

## 6. Build and test baseline (orchestrator's probe at `de3753c`)

`dotnet build C:/dm-wt/20261204-2106-app-convention-sweep/src/DungeonMaster.sln`: exit 0, `0 Warning(s)`,
`0 Error(s)`. `dotnet test C:/dm-wt/20261204-2106-app-convention-sweep/src/DungeonMaster.sln --no-build`:
exit 0; `DungeonMaster.App.UnitTests` 238/238, `DungeonMaster.Tests` 1048/1048, `DungeonMaster.App.Tests`
150/150. `DungeonMaster.App.UiTests` is not in `src/DungeonMaster.sln` (its csproj comment says so,
and `grep -c UiTests src/DungeonMaster.sln` printed 0); it builds on its own with
`dotnet build C:/dm-wt/20261204-2106-app-convention-sweep/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj`.
`grep -icE "warning|error"` prints 2 on a clean build (lessons.md:18), so a clean build is shown by
quoting its `Build succeeded.`, `0 Warning(s)` and `0 Error(s)` lines.
