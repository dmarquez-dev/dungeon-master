# app-param-docs: frozen measurements and doc plan

Draft for Gate 2 of session `20261208-2034-app-param-docs`. Every figure below was measured by
sir-architect in the worktree `C:/dm-wt/20261208-2034-app-param-docs` at `516c652`, with the command
named beside it. Tip figures marked *predicted* were measured on predicted tip bytes: copies of all
79 `.cs` files under `src/DungeonMaster.App` outside obj and bin, with the change applied
mechanically in the architect's scratch directory (placeholder one-sentence text for new
descriptions; the 19 rewrites of section 7 as the re-broken text given there), then read by the
same instrument. 36 of the 79 files change.

Instruments (frozen, in this directory):

- `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261208-2034-app-param-docs/contracts/doc_shape.py`, per-file shape of the doc comments. Its docstring defines every field.
- `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261208-2034-app-param-docs/contracts/param_census.py`, documented members whose parameter count exceeds their `<param>` count.

## 1. The form (dotnet-format section 9)

Source: `backend.md` section 9 of this session's disciplines. A `<param>` (or `<summary>`) element
is in the section 9 form when it is exactly what `doc_shape.py` counts as `BLOCKS` (or `SUMBLOCKS`):

```
<indent>/// <param name="X">
<indent>///<TAB><TAB><one complete sentence ending with a period>
<indent>/// </param>
```

One or more text lines, each a complete sentence ending with a period, a line break only between
sentences; `<indent>` is the declaration's own leading tabs; CRLF on every line; no trailing
whitespace. A reformatted single-line tag moves its text verbatim onto the text line.

## 2. Commands

Before any build: `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe"` must report no task (a running
App locks `src/DungeonMaster.App/bin`, lesson 29). No two builds run at once (one worktree, shared
`bin/` and `obj/`).

Documentation build (the plain `-p:GenerateDocumentationFile=true` form fails `DungeonMaster.Domain`
on CS1591 under TreatWarningsAsErrors before the App compiles), output captured to a log file:

```
dotnet build C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App/DungeonMaster.App.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false > <log> 2>&1
```

Base: exit 0; it builds net10.0, net10.0-maccatalyst and net10.0-windows10.0.19041.0.
It writes `C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.xml`
(the windows TFM only; MacCatalyst files are not in it, so they are measured by CS1591 alone).

Measurements on `<log>` (base figures):

- D1 App diagnostic codes: `grep -F 'DungeonMaster.App.csproj' <log> | grep -oE '(warning|error) [A-Z]+[0-9]+' | sort | uniq -c` prints `218 warning CS1591` and nothing else.
- D2 App diagnostics other than CS1591: `grep -F 'DungeonMaster.App.csproj' <log> | grep -E '(warning|error) [A-Z]+[0-9]+' | grep -vc 'warning CS1591'` prints `0`.
- D3 CS1573 lines: `grep -F 'DungeonMaster.App.csproj' <log> | grep -c 'warning CS1573'` prints `0`.
- D4 distinct CS1591 sites outside obj: `grep -F 'DungeonMaster.App.csproj' <log> | grep -E 'warning CS1591' | grep -vF '\obj\' | sed -E 's/ \[.*$//' | sort -u | wc -l` prints `16` (106 raw lines before `sort -u`).
- D5 CS1591 lines inside obj (the filter's control): `grep -F 'DungeonMaster.App.csproj' <log> | grep -E 'warning CS1591' | grep -F '\obj\' | wc -l` prints `112`.

Census: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261208-2034-app-param-docs/contracts/param_census.py C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.xml`, run after the documentation build. Base: `TOTAL=32 MEMBERS=121`.

Shape: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261208-2034-app-param-docs/contracts/doc_shape.py C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App <relative paths>`.

Regression gates (base, run in this order after the documentation build):

- `dotnet build C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.sln` prints `Build succeeded.`, `    0 Warning(s)`, `    0 Error(s)`.
- `dotnet test C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.sln --no-build` prints three `Passed!` lines: `Failed:     0, Passed:   238` (DungeonMaster.App.UnitTests), `Failed:     0, Passed:  1065` (DungeonMaster.Tests), `Failed:     0, Passed:   150` (DungeonMaster.App.Tests).

Row grep (no git): `grep -r -h -E '/// <param name="[^"]*">.*</param>' --include='*.cs' --exclude-dir=obj --exclude-dir=bin C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App | wc -l` prints `57` at base. Its control, multi-line openers: `grep -r -h -E '/// <param name="[^"]*">$' --include='*.cs' --exclude-dir=obj --exclude-dir=bin C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App | wc -l` prints `95` at base.

## 3. Base shape (36 files: T1 13, T2 6, T3 6, T5 11)

```
Controls/NotebookView/NotebookSaveArgs.cs LF=20 CR=20 LONECR=0 BOM=0 SINGLE=5 PARAMS=6 BLOCKS=1 SUMMARIES=1 SUMBLOCKS=1 CODE=06af19116da686cc DOC=0a2e8bd4281a7498
Controls/NotebookView/NotebookTarget.cs LF=21 CR=21 LONECR=0 BOM=0 SINGLE=5 PARAMS=6 BLOCKS=1 SUMMARIES=1 SUMBLOCKS=1 CODE=86bb4bef681bda14 DOC=db8531e9561dfe5b
Controls/NotebookView/NotebookView.xaml.cs LF=511 CR=511 LONECR=0 BOM=0 SINGLE=2 PARAMS=2 BLOCKS=0 SUMMARIES=18 SUMBLOCKS=13 CODE=5603092508c11e27 DOC=57c05189f2b21e7b
Graphics/FloorMapPalette.cs LF=77 CR=77 LONECR=0 BOM=0 SINGLE=11 PARAMS=11 BLOCKS=0 SUMMARIES=3 SUMBLOCKS=2 CODE=36010ce3682b2c4f DOC=970c5d5e9eef1d4b
ViewModels/AddAreaWithOutlineArgs.cs LF=12 CR=12 LONECR=0 BOM=0 SINGLE=2 PARAMS=2 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=af54a0cce46a967a DOC=3c0b1f2dadab809e
ViewModels/MoveAreaOutlineArgs.cs LF=14 CR=14 LONECR=0 BOM=0 SINGLE=3 PARAMS=3 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=a95232141028b342 DOC=d20294410a322948
ViewModels/PlaceObjectArgs.cs LF=19 CR=19 LONECR=0 BOM=0 SINGLE=5 PARAMS=5 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=fa545e9b03e73186 DOC=d1222a08dea642db
ViewModels/RemoveAreaArgs.cs LF=10 CR=10 LONECR=0 BOM=0 SINGLE=2 PARAMS=2 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=88f1dcb0082d381e DOC=ac31171cd9e378cd
ViewModels/RemovePlacedObjectArgs.cs LF=11 CR=11 LONECR=0 BOM=0 SINGLE=2 PARAMS=2 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=0 CODE=1837c96f770d86b6 DOC=36465edab8ac1f6c
ViewModels/ReorderFloorArgs.cs LF=10 CR=10 LONECR=0 BOM=0 SINGLE=2 PARAMS=2 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=c9c61a4e9f875520 DOC=650d61a008b3412b
ViewModels/UpdateAreaArgs.cs LF=17 CR=17 LONECR=0 BOM=0 SINGLE=5 PARAMS=5 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=0 CODE=a31cb6e889be0bd5 DOC=dcab935a2dcfd73f
ViewModels/UpdateFloorArgs.cs LF=15 CR=15 LONECR=0 BOM=0 SINGLE=4 PARAMS=4 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=0 CODE=491919a1441e5f51 DOC=6f1ac3e946954c8c
ViewModels/UpdatePlacedObjectArgs.cs LF=25 CR=25 LONECR=0 BOM=0 SINGLE=5 PARAMS=5 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=0 CODE=8f0afda86ff53dcf DOC=b6b6fb30d3205913
Graphics/FloorMapDrawable.cs LF=855 CR=855 LONECR=0 BOM=0 SINGLE=4 PARAMS=8 BLOCKS=0 SUMMARIES=38 SUMBLOCKS=26 CODE=626c6877b862c90b DOC=73df008b9a55ae61
Converters/GuidEqualityConverter.cs LF=60 CR=60 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=4 SUMMARIES=3 SUMBLOCKS=0 CODE=f2d9e8fe2bc1a251 DOC=b90d2fe37f3fee3a
Converters/NotNullConverter.cs LF=59 CR=59 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=4 SUMMARIES=3 SUMBLOCKS=0 CODE=f284c435091118d2 DOC=9f56664727076f80
ViewModels/CreateDungeonViewModel.cs LF=84 CR=84 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=7 SUMBLOCKS=4 CODE=7fc1b8486f14f0dd DOC=b424050a789b1e44
ViewModels/DungeonListViewModel.cs LF=109 CR=109 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=7 SUMBLOCKS=7 CODE=e5bb91a9bf465a4c DOC=c9cd7d8c54b30232
Views/DungeonDetailPage/DungeonDetailPage.xaml.cs LF=2760 CR=2760 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=1 SUMMARIES=24 SUMBLOCKS=10 CODE=d37e4c65bd1e7d89 DOC=304e1855795f8c51
Assets/ObjectAssets/ObjectPackRegistry.cs LF=52 CR=52 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=0 SUMBLOCKS=0 CODE=8574ff7ea94bfaaf DOC=e3b0c44298fc1c14
Assets/ObjectAssets/PackLoadResult.cs LF=9 CR=9 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=0 SUMBLOCKS=0 CODE=9e86e237a5afc1e9 DOC=e3b0c44298fc1c14
Behaviors/BehaviorCursorShape.cs LF=6 CR=6 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=a6695dae945b495b DOC=54740bf4e23a8e3e
Platforms/MacCatalyst/AppDelegate.cs LF=9 CR=9 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=0 SUMBLOCKS=0 CODE=08db298a3484c49e DOC=e3b0c44298fc1c14
Platforms/MacCatalyst/Program.cs LF=15 CR=15 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=0 SUMBLOCKS=0 CODE=a49cc0169c8fc2c9 DOC=e3b0c44298fc1c14
Platforms/Windows/App.xaml.cs LF=211 CR=211 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=5 SUMBLOCKS=1 CODE=7aae6988cb3f7421 DOC=b93a0a3cb6dce170
Behaviors/CanvasLongPressDetector.cs LF=111 CR=111 LONECR=0 BOM=0 SINGLE=0 PARAMS=1 BLOCKS=0 SUMMARIES=7 SUMBLOCKS=4 CODE=dfa688e996082c0e DOC=190f460953b88d0a
Behaviors/DispatcherLongPressTimer.cs LF=101 CR=101 LONECR=0 BOM=0 SINGLE=0 PARAMS=1 BLOCKS=0 SUMMARIES=2 SUMBLOCKS=0 CODE=30580d89f92799af DOC=6881667b68aff3f7
Behaviors/HoverOrLongPressBehavior.cs LF=169 CR=169 LONECR=0 BOM=0 SINGLE=0 PARAMS=1 BLOCKS=0 SUMMARIES=7 SUMBLOCKS=4 CODE=f039b564afbad02b DOC=fc7559cdcedd5697
DatabasePathSelection.cs LF=139 CR=139 LONECR=0 BOM=0 SINGLE=0 PARAMS=5 BLOCKS=4 SUMMARIES=4 SUMBLOCKS=2 CODE=a14de1797eb7301b DOC=b3dfe95fe84e8259
Services/Platform/PlatformCanvasCursor.cs LF=32 CR=32 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=1 SUMMARIES=2 SUMBLOCKS=2 CODE=0725d20141fe4b03 DOC=88a9a8d046208a9b
ViewModels/DungeonDetailViewModel.cs LF=288 CR=288 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=2 SUMMARIES=12 SUMBLOCKS=9 CODE=542e2aeb3b91f3f4 DOC=fc76d60b8e75a1b2
ViewModels/DungeonHeaderViewModel.cs LF=99 CR=99 LONECR=0 BOM=0 SINGLE=0 PARAMS=3 BLOCKS=2 SUMMARIES=6 SUMBLOCKS=4 CODE=df40027393da7aff DOC=c8ec6565597c44fb
ViewModels/FloorListViewModel.cs LF=271 CR=271 LONECR=0 BOM=0 SINGLE=0 PARAMS=9 BLOCKS=7 SUMMARIES=9 SUMBLOCKS=6 CODE=0d53078d169bdfe6 DOC=72a346eae2d05b0e
ViewModels/MapCanvasViewModel.cs LF=384 CR=384 LONECR=0 BOM=0 SINGLE=0 PARAMS=10 BLOCKS=8 SUMMARIES=12 SUMBLOCKS=6 CODE=7fd0fedc948f4b5c DOC=6a91b4997771a23b
Views/DungeonDetailPage/PaletteThumb.cs LF=161 CR=161 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=3 SUMMARIES=6 SUMBLOCKS=2 CODE=13f3573751849641 DOC=776725485b220e6b
Views/DungeonListPage/DungeonListPage.xaml.cs LF=187 CR=187 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=1 SUMMARIES=2 SUMBLOCKS=2 CODE=9c74b7e5ffb24208 DOC=ca91ad39b2169077
```

Tree-wide (T-WIDE), over every `.cs` file under `src/DungeonMaster.App` outside obj and bin:

```
find C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -printf '%P\n' | xargs python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261208-2034-app-param-docs/contracts/doc_shape.py C:/dm-wt/20261208-2034-app-param-docs/src/DungeonMaster.App | awk '{for(i=2;i<=NF;i++){split($i,a,"=");s[a[1]]+=a[2]}} END {print "FILES="NR, "PARAMS="s["PARAMS"], "BLOCKS="s["BLOCKS"], "SINGLE="s["SINGLE"]}'
```

Base: `FILES=79 PARAMS=152 BLOCKS=76 SINGLE=57`, so 19 `<param>` elements are neither single-line nor
in the section 9 form. A second, separate script agrees: 95 multi-line openers, 76 conforming, 19
not. The awk sums whole fields on purpose: a first draft that grepped `BLOCKS=[0-9]+` also matched
inside `SUMBLOCKS=` and printed BLOCKS=382.

## 4. Tip shape (predicted)

### T1, exact (layout only: LF = base + 2 x SINGLE, DOC and CODE equal to base)

```
Controls/NotebookView/NotebookSaveArgs.cs LF=30 CR=30 LONECR=0 BOM=0 SINGLE=0 PARAMS=6 BLOCKS=6 SUMMARIES=1 SUMBLOCKS=1 CODE=06af19116da686cc DOC=0a2e8bd4281a7498
Controls/NotebookView/NotebookTarget.cs LF=31 CR=31 LONECR=0 BOM=0 SINGLE=0 PARAMS=6 BLOCKS=6 SUMMARIES=1 SUMBLOCKS=1 CODE=86bb4bef681bda14 DOC=db8531e9561dfe5b
Controls/NotebookView/NotebookView.xaml.cs LF=515 CR=515 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=18 SUMBLOCKS=13 CODE=5603092508c11e27 DOC=57c05189f2b21e7b
Graphics/FloorMapPalette.cs LF=99 CR=99 LONECR=0 BOM=0 SINGLE=0 PARAMS=11 BLOCKS=11 SUMMARIES=3 SUMBLOCKS=2 CODE=36010ce3682b2c4f DOC=970c5d5e9eef1d4b
ViewModels/AddAreaWithOutlineArgs.cs LF=16 CR=16 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=1 SUMBLOCKS=1 CODE=af54a0cce46a967a DOC=3c0b1f2dadab809e
ViewModels/MoveAreaOutlineArgs.cs LF=20 CR=20 LONECR=0 BOM=0 SINGLE=0 PARAMS=3 BLOCKS=3 SUMMARIES=1 SUMBLOCKS=1 CODE=a95232141028b342 DOC=d20294410a322948
ViewModels/PlaceObjectArgs.cs LF=29 CR=29 LONECR=0 BOM=0 SINGLE=0 PARAMS=5 BLOCKS=5 SUMMARIES=1 SUMBLOCKS=1 CODE=fa545e9b03e73186 DOC=d1222a08dea642db
ViewModels/RemoveAreaArgs.cs LF=14 CR=14 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=1 SUMBLOCKS=1 CODE=88f1dcb0082d381e DOC=ac31171cd9e378cd
ViewModels/RemovePlacedObjectArgs.cs LF=15 CR=15 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=1 SUMBLOCKS=0 CODE=1837c96f770d86b6 DOC=36465edab8ac1f6c
ViewModels/ReorderFloorArgs.cs LF=14 CR=14 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=1 SUMBLOCKS=1 CODE=c9c61a4e9f875520 DOC=650d61a008b3412b
ViewModels/UpdateAreaArgs.cs LF=27 CR=27 LONECR=0 BOM=0 SINGLE=0 PARAMS=5 BLOCKS=5 SUMMARIES=1 SUMBLOCKS=0 CODE=a31cb6e889be0bd5 DOC=dcab935a2dcfd73f
ViewModels/UpdateFloorArgs.cs LF=23 CR=23 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=4 SUMMARIES=1 SUMBLOCKS=0 CODE=491919a1441e5f51 DOC=6f1ac3e946954c8c
ViewModels/UpdatePlacedObjectArgs.cs LF=35 CR=35 LONECR=0 BOM=0 SINGLE=0 PARAMS=5 BLOCKS=5 SUMMARIES=1 SUMBLOCKS=0 CODE=8f0afda86ff53dcf DOC=b6b6fb30d3205913
```

### T2 (DOC changes; LF is the figure when every new description is one sentence, plus 1 per further sentence)

```
Graphics/FloorMapDrawable.cs LF=863 CR=863 LONECR=0 BOM=0 SINGLE=0 PARAMS=9 BLOCKS=9 SUMMARIES=38 SUMBLOCKS=26 CODE=626c6877b862c90b
Converters/GuidEqualityConverter.cs LF=72 CR=72 LONECR=0 BOM=0 SINGLE=0 PARAMS=8 BLOCKS=8 SUMMARIES=3 SUMBLOCKS=0 CODE=f2d9e8fe2bc1a251
Converters/NotNullConverter.cs LF=71 CR=71 LONECR=0 BOM=0 SINGLE=0 PARAMS=8 BLOCKS=8 SUMMARIES=3 SUMBLOCKS=0 CODE=f284c435091118d2
ViewModels/CreateDungeonViewModel.cs LF=87 CR=87 LONECR=0 BOM=0 SINGLE=0 PARAMS=1 BLOCKS=1 SUMMARIES=7 SUMBLOCKS=4 CODE=7fc1b8486f14f0dd
ViewModels/DungeonListViewModel.cs LF=115 CR=115 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=4 SUMMARIES=7 SUMBLOCKS=7 CODE=e5bb91a9bf465a4c
Views/DungeonDetailPage/DungeonDetailPage.xaml.cs LF=2762 CR=2762 LONECR=0 BOM=0 SINGLE=0 PARAMS=3 BLOCKS=3 SUMMARIES=24 SUMBLOCKS=10 CODE=d37e4c65bd1e7d89
```

These include T2's 5 rewrites of section 7 (FloorMapDrawable `paletteSource` twice, `streamSource`,
`imageFactory`: 14 text lines become 11; DungeonDetailPage `e`: 3 become 2), so PARAMS equals BLOCKS
in all 6 files. The rewrites leave DOC unchanged (re-breaking is whitespace only): on the predicted
bytes FloorMapDrawable.cs DOC is `a6d447f21b4ccc06` with and without them.

### T3 (DOC changes; one-sentence figure, plus 1 per further sentence)

```
Assets/ObjectAssets/ObjectPackRegistry.cs LF=67 CR=67 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=3 SUMBLOCKS=3 CODE=8574ff7ea94bfaaf
Assets/ObjectAssets/PackLoadResult.cs LF=24 CR=24 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=4 SUMMARIES=1 SUMBLOCKS=1 CODE=9e86e237a5afc1e9
Behaviors/BehaviorCursorShape.cs LF=22 CR=22 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=4 SUMBLOCKS=4 CODE=a6695dae945b495b
Platforms/MacCatalyst/AppDelegate.cs LF=13 CR=13 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=08db298a3484c49e
Platforms/MacCatalyst/Program.cs LF=18 CR=18 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=1 SUMBLOCKS=1 CODE=a49cc0169c8fc2c9
Platforms/Windows/App.xaml.cs LF=212 CR=212 LONECR=0 BOM=0 SINGLE=0 PARAMS=0 BLOCKS=0 SUMMARIES=5 SUMBLOCKS=1 CODE=7aae6988cb3f7421
```

These assume `/// <inheritdoc/>` (one line) on each `CreateMauiApp` override. Where a `CreateMauiApp`
carries a section 9 `<summary>` block instead, that file's LF and CR are 2 higher and its SUMMARIES
and SUMBLOCKS 1 higher (AppDelegate.cs LF=15 SUMMARIES=2 SUMBLOCKS=2; App.xaml.cs LF=214 SUMMARIES=6
SUMBLOCKS=2).

### T5, exact (re-breaking only: DOC and CODE equal to base, LF = base minus the lines the re-breaking saves)

```
Behaviors/CanvasLongPressDetector.cs LF=111 CR=111 LONECR=0 BOM=0 SINGLE=0 PARAMS=1 BLOCKS=1 SUMMARIES=7 SUMBLOCKS=4 CODE=dfa688e996082c0e DOC=190f460953b88d0a
Behaviors/DispatcherLongPressTimer.cs LF=101 CR=101 LONECR=0 BOM=0 SINGLE=0 PARAMS=1 BLOCKS=1 SUMMARIES=2 SUMBLOCKS=0 CODE=30580d89f92799af DOC=6881667b68aff3f7
Behaviors/HoverOrLongPressBehavior.cs LF=169 CR=169 LONECR=0 BOM=0 SINGLE=0 PARAMS=1 BLOCKS=1 SUMMARIES=7 SUMBLOCKS=4 CODE=f039b564afbad02b DOC=fc7559cdcedd5697
DatabasePathSelection.cs LF=139 CR=139 LONECR=0 BOM=0 SINGLE=0 PARAMS=5 BLOCKS=5 SUMMARIES=4 SUMBLOCKS=2 CODE=a14de1797eb7301b DOC=b3dfe95fe84e8259
Services/Platform/PlatformCanvasCursor.cs LF=31 CR=31 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=2 SUMBLOCKS=2 CODE=0725d20141fe4b03 DOC=88a9a8d046208a9b
ViewModels/DungeonDetailViewModel.cs LF=286 CR=286 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=4 SUMMARIES=12 SUMBLOCKS=9 CODE=542e2aeb3b91f3f4 DOC=fc76d60b8e75a1b2
ViewModels/DungeonHeaderViewModel.cs LF=98 CR=98 LONECR=0 BOM=0 SINGLE=0 PARAMS=3 BLOCKS=3 SUMMARIES=6 SUMBLOCKS=4 CODE=df40027393da7aff DOC=c8ec6565597c44fb
ViewModels/FloorListViewModel.cs LF=269 CR=269 LONECR=0 BOM=0 SINGLE=0 PARAMS=9 BLOCKS=9 SUMMARIES=9 SUMBLOCKS=6 CODE=0d53078d169bdfe6 DOC=72a346eae2d05b0e
ViewModels/MapCanvasViewModel.cs LF=382 CR=382 LONECR=0 BOM=0 SINGLE=0 PARAMS=10 BLOCKS=10 SUMMARIES=12 SUMBLOCKS=6 CODE=7fd0fedc948f4b5c DOC=6a91b4997771a23b
Views/DungeonDetailPage/PaletteThumb.cs LF=159 CR=159 LONECR=0 BOM=0 SINGLE=0 PARAMS=4 BLOCKS=4 SUMMARIES=6 SUMBLOCKS=2 CODE=13f3573751849641 DOC=776725485b220e6b
Views/DungeonListPage/DungeonListPage.xaml.cs LF=186 CR=186 LONECR=0 BOM=0 SINGLE=0 PARAMS=2 BLOCKS=2 SUMMARIES=2 SUMBLOCKS=2 CODE=9c74b7e5ffb24208 DOC=ca91ad39b2169077
```

T5's 14 rewrites take 34 text lines to 23 (LF falls by 11 over the 11 files, per the lines above).

### Tip-wide (after T5)

- T-WIDE (section 3) prints `FILES=79 PARAMS=171 BLOCKS=171 SINGLE=0` (base `FILES=79 PARAMS=152 BLOCKS=76 SINGLE=57`).
- T-WIDE's must-fail control: copy the tip `ViewModels/MapCanvasViewModel.cs` alone into `<scratch>/ViewModels/`, split its text line `///<TAB><TAB>The floor identifier, the object identifier, and the object's new position, rotation, and scale.` after `identifier,` onto two `///<TAB><TAB>` lines, and run T-WIDE with `<scratch>` in place of both worktree paths: it prints `FILES=1 PARAMS=10 BLOCKS=9 SINGLE=0` (measured on the predicted tip copy).
- Row grep prints `0` (base 57); its opener control prints `171` (base 95, + 57 reformatted, + 13 T2, + 6 T3; the rewrites add no opener).
- D2 `0`, D3 `0`, D4 `0` (base 16), D5 greater than 0 (base 112).
- Census: `TOTAL=26`, member lines exactly the 26 of section 6.

## 5. Doc plan (what T2 and T3 add, and where)

Every new element is in the section 1 form, placed directly above the declaration it documents, inside
that declaration's existing doc block where one exists, at the declaration's own indentation. No code
line, `//` comment or blank line changes, except the one enum line in `BehaviorCursorShape.cs`
(`CODE` equal to base is the instrument for that). No existing doc line changes except the 57
single-line tags (T1, T2) and the text lines of the 19 elements of section 7 (T2, T5).

T2, `<param>` elements, in declaration order, after `/// </summary>` and before any `<returns>`:

- `Converters/GuidEqualityConverter.cs:52` `ConvertBack`: `value`, `targetTypes`, `parameter`, `culture` (before its `/// <returns>`).
- `Converters/NotNullConverter.cs:51` `ConvertBack`: `value`, `targetType`, `parameter`, `culture` (before its `/// <returns>`).
- `Graphics/FloorMapDrawable.cs:593` `ScreenToCanvas`: `screen`.
- `ViewModels/CreateDungeonViewModel.cs:12` type doc (primary constructor): `dispatcher`.
- `ViewModels/DungeonListViewModel.cs:15` type doc (primary constructor): `dispatcher`, `navigation`.
- `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:96` constructor: `viewModel`.
- And the 4 single-line tags in `Graphics/FloorMapDrawable.cs` (lines 295, 296, 321, 346) reformatted as in T1.
- And sites 1 to 5 of section 7 re-broken to their targets.

T5: sites 6 to 19 of section 7 re-broken to their targets, in 11 files; nothing else.

T3, the 16 CS1591 sites outside obj (D4 at base):

- `Assets/ObjectAssets/ObjectPackRegistry.cs`: `<summary>` on the type (line 6) and on `AvailablePacks` (line 8); `<summary>` plus `<param>` `packId` and `cancellationToken` on `LoadPackAsync` (line 11). No `<returns>`.
- `Assets/ObjectAssets/PackLoadResult.cs`: `<summary>` plus `<param>` `DisplayName`, `Paths`, `CategoryOrder`, `Categories` on the record (line 5). The compiler carries record `<param>` text to the primary constructor and the positional properties, which clears all 6 of its CS1591 sites (measured on a scratch record: no CS1591 for a documented positional property; same as `NotebookSaveArgs.cs` at base).
- `Behaviors/BehaviorCursorShape.cs`: the one-line `public enum BehaviorCursorShape { Hand, IBeam, Arrow }` becomes the multi-line form of `Controls/NotebookView/NotebookKind.cs`: `public enum BehaviorCursorShape`, `{`, then each member preceded by its own `<summary>` block one tab in, members separated by one blank line, `Hand,` `IBeam,` `Arrow` in that order with no trailing comma, `}`. Whitespace aside, the tokens are unchanged, so CODE stays `a6695dae945b495b`.
- `Platforms/MacCatalyst/AppDelegate.cs`: `<summary>` on the type, above `[Register("AppDelegate")]` (line 5); `CreateMauiApp` (line 8) gets `/// <inheritdoc/>` (precedent `Behaviors/HandCursorBehavior.cs:21` on a `protected override`) or a `<summary>` block.
- `Platforms/MacCatalyst/Program.cs`: `<summary>` on the type (line 6). Its `//` comments stay.
- `Platforms/Windows/App.xaml.cs:27` `CreateMauiApp`: `/// <inheritdoc/>` or a `<summary>` block.

## 6. Residual census (the tip census prints exactly these member lines, order not asserted)

22 private members and 4 generated members (WinUI XamlTypeInfo `GetXamlType`, no declaration in any
`src/DungeonMaster.App` `.cs` file outside obj). Out of scope: section 9 binds public members, and
generated code is not source.

```
M:DungeonMaster.App.Controls.DmCard.TrackTrailingFocus(Microsoft.Maui.Controls.View,Microsoft.Maui.Controls.View)  params=2 tags=0
M:DungeonMaster.App.Controls.NotebookView.BuildRibbonBrush(System.String,System.Single)  params=2 tags=0
M:DungeonMaster.App.Controls.NotebookView.Darken(Microsoft.Maui.Graphics.Color,System.Single)  params=2 tags=0
M:DungeonMaster.App.Controls.NotebookView.SetRibbonHeight(Microsoft.Maui.Controls.Border,System.Double,System.Boolean)  params=3 tags=0
M:DungeonMaster.App.DungeonMaster_App_XamlTypeInfo.XamlMetaDataProvider.GetXamlType(System.String)  params=1 tags=0
M:DungeonMaster.App.DungeonMaster_App_XamlTypeInfo.XamlMetaDataProvider.GetXamlType(System.Type)  params=1 tags=0
M:DungeonMaster.App.Graphics.FloorMapDrawable.DistanceLabelFor(System.Int32)  params=1 tags=0
M:DungeonMaster.App.Graphics.FloorMapDrawable.DrawAreas(Microsoft.Maui.Graphics.ICanvas,DungeonMaster.App.Graphics.FloorMapPalette@)  params=2 tags=0
M:DungeonMaster.App.Graphics.FloorMapDrawable.GetEffectiveOffset(System.Guid)  params=1 tags=0
M:DungeonMaster.App.Graphics.FloorMapDrawable.LoadOrGetImage(DungeonMaster.Domain.Entities.Floors.ObjectKind)  params=1 tags=0
M:DungeonMaster.App.Graphics.FloorMapDrawable.ToPixel(DungeonMaster.Domain.ValueObjects.TilePoint,System.Int32,System.Int32)  params=3 tags=0
M:DungeonMaster.App.Views.DungeonDetail.ObjectPaletteView.BuildThumbButton(DungeonMaster.Domain.Entities.Floors.ObjectKind)  params=1 tags=0
M:DungeonMaster.App.Views.DungeonDetail.PaletteThumb.BuildContent(DungeonMaster.Domain.Entities.Floors.ObjectKind,System.String)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.DropTargetWithin(Microsoft.Maui.Controls.View)  params=1 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.OnFloorCardDragOver(System.Object,Microsoft.Maui.Controls.DragEventArgs)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.OnFloorCardDropReceived(System.Object,System.EventArgs)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.OnFloorDragEnded(System.Object,System.EventArgs)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.OnFloorDragStarted(System.Object,System.EventArgs)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.OnFloorListDragLeave(System.Object,Microsoft.Maui.Controls.DragEventArgs)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.OnFloorListDragOver(System.Object,Microsoft.Maui.Controls.DragEventArgs)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.OnFloorListDrop(System.Object,Microsoft.Maui.Controls.DropEventArgs)  params=2 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.ReorderFocusedFloorAsync(System.Boolean)  params=1 tags=0
M:DungeonMaster.App.Views.DungeonDetailPage.RestoreFloorCardFocus(System.Guid)  params=1 tags=0
M:DungeonMaster.App.WinUI.App.GetXamlType(System.String)  params=1 tags=0
M:DungeonMaster.App.WinUI.App.GetXamlType(System.Type)  params=1 tags=0
M:DungeonMaster.App.WinUI.App.MergeTheme(Microsoft.UI.Xaml.ResourceDictionary,System.String,Microsoft.UI.Xaml.ResourceDictionary[])  params=3 tags=0
```

A line-for-line check: `grep '^M:' <this file> | sort` against the census output with its `TOTAL=` line
removed and sorted.

The 6 public members the base census also lists, which T2 removes from it:

- `GuidEqualityConverter.ConvertBack` (4 params, 0 tags), `Converters/GuidEqualityConverter.cs:52`
- `NotNullConverter.ConvertBack` (4, 0), `Converters/NotNullConverter.cs:51`
- `FloorMapDrawable.ScreenToCanvas` (1, 0), `Graphics/FloorMapDrawable.cs:593`
- `CreateDungeonViewModel` primary constructor (1, 0), `ViewModels/CreateDungeonViewModel.cs:12`
- `DungeonListViewModel` primary constructor (2, 0), `ViewModels/DungeonListViewModel.cs:15`
- `DungeonDetailPage` constructor (1, 0), `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:96`

## 7. The 19 multi-line `<param>` elements not in the section 9 form (in scope by Gate 2 decision D2)

Population: T-WIDE at base (section 3), PARAMS 152 minus BLOCKS 76 minus SINGLE 57; listed by a
separate script that walks every multi-line opener and checks each text line (95 openers, 76
conforming, these 19 not). Each breaks a sentence across `///` lines.

**Target rule (dotnet-format section 9).** Keep the element's opener and closer lines as they are.
Join its text lines with single spaces, then break that text after every sentence-ending period
followed by a space, so each `///<TAB><TAB>` line holds exactly one complete sentence ending with a
period. The words, punctuation, inline tags and order stay exactly as they were: only line breaks
move, which is why DOC does not change. The target lines below were produced that way on the base
text. A different wording is permitted only where the implementer's report names it, quotes the
base text below, and says why; the reviewer then judges whether it keeps the meaning.

`<TAB>` stands for one tab character. `Base` gives the opener's line at `516c652` (from `grep -n`) and
the text lines as they stand; `Target` gives the text lines to write. Indentation before `///` is the
opener's own.

### Owned by T2 (5)

1. `Graphics/FloorMapDrawable.cs:68` `paletteSource` (4 lines to 3)
   - Base:
     - `Supplies the frame's colours. Declared here and immutable thereafter, so nothing has to`
     - `resolve a theme at a call site. Tests pass a fixed palette because <see cref="DmTheme"/>`
     - `needs an <c>Application.Current</c> that the App.Tests host, which runs outside a MAUI`
     - `host, cannot create.`
   - Target:
     - `Supplies the frame's colours.`
     - `Declared here and immutable thereafter, so nothing has to resolve a theme at a call site.`
     - `Tests pass a fixed palette because <see cref="DmTheme"/> needs an <c>Application.Current</c> that the App.Tests host, which runs outside a MAUI host, cannot create.`
2. `Graphics/FloorMapDrawable.cs:87` `paletteSource` (4 lines to 3): base and target identical to site 1.
3. `Graphics/FloorMapDrawable.cs:93` `streamSource` (2 lines to 2)
   - Base:
     - `Takes an app-package-relative asset path and yields the stream to decode. Defaults to`
     - `<c>FileSystem.OpenAppPackageFileAsync</c>.`
   - Target:
     - `Takes an app-package-relative asset path and yields the stream to decode.`
     - `Defaults to <c>FileSystem.OpenAppPackageFileAsync</c>.`
4. `Graphics/FloorMapDrawable.cs:97` `imageFactory` (4 lines to 3)
   - Base:
     - `Decodes an open stream into an image the drawable then owns. Defaults to`
     - `<c>PlatformImage.FromStream</c>. Together with <paramref name="streamSource"/> this is what`
     - `makes disposal observable without a MAUI host: a real <c>PlatformImage</c> cannot be asked`
     - `whether it was disposed, and it cannot be decoded at all outside a host.`
   - Target:
     - `Decodes an open stream into an image the drawable then owns.`
     - `Defaults to <c>PlatformImage.FromStream</c>.`
     - `Together with <paramref name="streamSource"/> this is what makes disposal observable without a MAUI host: a real <c>PlatformImage</c> cannot be asked whether it was disposed, and it cannot be decoded at all outside a host.`
5. `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2660` `e` (3 lines to 2)
   - Base:
     - `The drag-over, from a floor card or from the list itself. The same drag reaches this`
     - `twice when the platform bubbles a card's drag-over up to the list, and the method is`
     - `idempotent so that costs nothing.`
   - Target:
     - `The drag-over, from a floor card or from the list itself.`
     - `The same drag reaches this twice when the platform bubbles a card's drag-over up to the list, and the method is idempotent so that costs nothing.`

### Owned by T5 (14)

6. `Behaviors/CanvasLongPressDetector.cs:46` `timer` (2 lines to 2)
   - Base:
     - `The one-shot delay. In the app this is a <c>DispatcherLongPressTimer</c> built on the`
     - `page's dispatcher; a test passes a hand-driven double instead of waiting on a clock.`
   - Target:
     - `The one-shot delay.`
     - `In the app this is a <c>DispatcherLongPressTimer</c> built on the page's dispatcher; a test passes a hand-driven double instead of waiting on a clock.`
7. `Behaviors/DispatcherLongPressTimer.cs:36` `dispatcher` (2 lines to 2)
   - Base:
     - `The dispatcher whose thread the tick is delivered on. In the app this is a`
     - `<c>VisualElement</c>'s <c>Dispatcher</c>, which is the UI thread's.`
   - Target:
     - `The dispatcher whose thread the tick is delivered on.`
     - `In the app this is a <c>VisualElement</c>'s <c>Dispatcher</c>, which is the UI thread's.`
8. `Behaviors/HoverOrLongPressBehavior.cs:55` `timerFactory` (2 lines to 2)
   - Base:
     - `Produces the timer for a view at the moment the behavior attaches to it. Called once per`
     - `attach; the result is disposed on detach.`
   - Target:
     - `Produces the timer for a view at the moment the behavior attaches to it.`
     - `Called once per attach; the result is disposed on detach.`
9. `DatabasePathSelection.cs:30` `inProcessOverride` (2 lines to 2)
   - Base:
     - `The in-process override. When it is neither null, empty nor whitespace it is returned`
     - `verbatim and <paramref name="commandLineArgs"/> is not inspected.`
   - Target:
     - `The in-process override.`
     - `When it is neither null, empty nor whitespace it is returned verbatim and <paramref name="commandLineArgs"/> is not inspected.`
10. `Services/Platform/PlatformCanvasCursor.cs:23` `platformView` (3 lines to 2)
    - Base:
      - `The canvas's native view, as handed over by <c>Handler?.PlatformView</c>. May be null`
      - `while the handler has not been created, and may be a type the platform does not`
      - `recognise; either case leaves the cursor alone.`
    - Target:
      - `The canvas's native view, as handed over by <c>Handler?.PlatformView</c>.`
      - `May be null while the handler has not been created, and may be a type the platform does not recognise; either case leaves the cursor alone.`
11. `ViewModels/DungeonDetailViewModel.cs:47` `dispatcher` (2 lines to 1)
    - Base:
      - `The application dispatcher, handed to each child so every command in the page's`
      - `editing surface goes through one pipeline.`
    - Target:
      - `The application dispatcher, handed to each child so every command in the page's editing surface goes through one pipeline.`
12. `ViewModels/DungeonDetailViewModel.cs:51` `navigation` (2 lines to 1)
    - Base:
      - `Route navigation behind an interface, so this type can be exercised without a live`
      - `navigation host and never reads a static ambient accessor.`
    - Target:
      - `Route navigation behind an interface, so this type can be exercised without a live navigation host and never reads a static ambient accessor.`
13. `ViewModels/DungeonHeaderViewModel.cs:15` `context` (2 lines to 1; no indentation before `///`)
    - Base:
      - `The dungeon-detail composition root, which owns the loaded dungeon identifier, the error`
      - `channel, and the whole-detail reload.`
    - Target:
      - `The dungeon-detail composition root, which owns the loaded dungeon identifier, the error channel, and the whole-detail reload.`
14. `ViewModels/FloorListViewModel.cs:20` `context` (2 lines to 1; no indentation before `///`)
    - Base:
      - `The dungeon-detail composition root, which owns the loaded dungeon identifier, the error`
      - `channel, the floor refresh, and the whole-detail reload.`
    - Target:
      - `The dungeon-detail composition root, which owns the loaded dungeon identifier, the error channel, the floor refresh, and the whole-detail reload.`
15. `ViewModels/FloorListViewModel.cs:38` `dto` (2 lines to 1)
    - Base:
      - `The loaded dungeon detail, or <see langword="null"/> when no dungeon is loaded, in`
      - `which case the collection is left empty.`
    - Target:
      - `The loaded dungeon detail, or <see langword="null"/> when no dungeon is loaded, in which case the collection is left empty.`
16. `ViewModels/MapCanvasViewModel.cs:25` `context` (3 lines to 2; no indentation before `///`)
    - Base:
      - `The dungeon-detail composition root, which owns the loaded dungeon identifier, the error`
      - `channel, and the floor refresh. Every command here changes exactly one floor, so each one`
      - `that succeeds refreshes that floor in place rather than reloading the whole detail.`
    - Target:
      - `The dungeon-detail composition root, which owns the loaded dungeon identifier, the error channel, and the floor refresh.`
      - `Every command here changes exactly one floor, so each one that succeeds refreshes that floor in place rather than reloading the whole detail.`
17. `ViewModels/MapCanvasViewModel.cs:347` `args` (3 lines to 2)
    - Base:
      - `The floor identifier, the object identifier, and the object's new position, rotation,`
      - `and scale. A caller that is not changing the scale omits it and the object is written`
      - `at <see cref="ObjectScale.Default"/>.`
    - Target:
      - `The floor identifier, the object identifier, and the object's new position, rotation, and scale.`
      - `A caller that is not changing the scale omits it and the object is written at <see cref="ObjectScale.Default"/>.`
18. `Views/DungeonDetailPage/PaletteThumb.cs:111` `onSelected` (4 lines to 2; the two dashes are U+2014 em dashes, kept as they are)
    - Base:
      - `Invoked with <paramref name="kind"/> when the chip is tapped. The two palettes`
      - `legitimately differ here and only here — the primary palette selects the object`
      - `directly, the secondary one raises an event for its owner — so the callback is a`
      - `parameter rather than something this factory decides.`
    - Target:
      - `Invoked with <paramref name="kind"/> when the chip is tapped.`
      - `The two palettes legitimately differ here and only here — the primary palette selects the object directly, the secondary one raises an event for its owner — so the callback is a parameter rather than something this factory decides.`
19. `Views/DungeonListPage/DungeonListPage.xaml.cs:26` `createPopup` (3 lines to 2)
    - Base:
      - `Produces a create-dungeon popup. It is a factory rather than a single instance because`
      - `the popup carries per-session form state and must be new on every click; the page`
      - `declares that one dependency instead of holding the container.`
    - Target:
      - `Produces a create-dungeon popup.`
      - `It is a factory rather than a single instance because the popup carries per-session form state and must be new on every click; the page declares that one dependency instead of holding the container.`

No site falls in a T1 or T3 file, so T1 stays layout-only and T3 is unchanged.
