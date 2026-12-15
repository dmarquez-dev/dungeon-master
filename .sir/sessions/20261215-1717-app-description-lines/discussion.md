# app-description-lines

Bring the `///` description lines outside `<summary>` in `src/DungeonMaster.App` into dotnet-format section 9 form (`../dm-conventions/backend/dotnet-format.md`), words unchanged, as the next one-project slice of the description-line backlog row at `.sir/backlog.md:41` (20261210-2300-app-tests-summary-shape), as it reads at `97dbf47`.

## Context

- Base: `main` at `97dbf47` (preflight printed `head` `97dbf47e85a475880b634649a66f4f32802d7c4a`; `git.integration` `pr`).
- PR mode · gh ready. No CLAUDE.md or auto-memory line overrides the PR closeout (preflight `claudeMd: []`, `memory: []`).
- Re-measured at `97dbf47` in the main checkout (git status at session start: only untracked `__pycache__/` directories under three earlier sessions' `contracts/`, no tracked change):
  - `python -B .sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py selftest` prints `SELFTEST PASS=30 FAIL=0`.
  - `python -B .sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py census src` prints `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3254 DTAB=171 DEND=1101 DMID=375 FILESOUT=110`, every figure equal to row 41's at `57f09ef`.
  - Summed per first path segment from that census's per-file lines (DESC, DMID, DTAB, DEND, files with any of the three, files): App 778, 123, 9, 377, 38, 79; App.Core 280, 0, 0, 1, 1, 23; App.Tests 305, 56, 60, 191, 29, 37; App.UiTests 149, 0, 0, 1, 1, 9; App.UnitTests 251, 57, 0, 159, 12, 14; Application 213, 0, 0, 0, 0, 76; Domain 161, 0, 0, 0, 0, 21; Infrastructure 41, 0, 0, 0, 0, 20; DungeonMaster.Tests 1076, 139, 102, 372, 29, 139. The four row-41 projects match the row exactly. App.Core's and App.UiTests' one DEND line each are row 41's kept exceptions E1 and E2.
  - The 38 out-of-form files in scope (census per-file lines under `DungeonMaster.App/` with any of DTAB, DEND, DMID above 0, counted with `grep -E "^DungeonMaster.App/" | grep -vE "DTAB=0 DEND=0 DMID=0$" | wc -l`; DESC / DTAB / DEND / DMID), all under `src/DungeonMaster.App/`:
    - `Behaviors/CanvasLongPressDetector.cs` 12/0/7/3, `Behaviors/DispatcherLongPressTimer.cs` 11/0/5/3, `Behaviors/HoverOrLongPressBehavior.cs` 15/0/9/3
    - `Controls/BookmarkTabShape.cs` 4/0/1/0, `Controls/DmCard/DmCard.xaml.cs` 8/0/7/2, `Controls/DmInlineEditor/DmInlineEditor.xaml.cs` 6/0/5/2, `Controls/DmPopup/DmPopup.xaml.cs` 12/0/9/6, `Controls/NotebookAffordance.cs` 14/0/9/3, `Controls/NotebookView/NotebookView.xaml.cs` 40/0/29/9
    - `Converters/GuidEqualityConverter.cs` 11/0/1/0, `Converters/NotNullConverter.cs` 11/0/1/0
    - `DatabasePathSelection.cs` 22/0/9/2, `MauiProgram.cs` 17/0/6/2
    - `Graphics/FloorMapDrawable.cs` 62/0/32/14, `Graphics/FloorMapPalette.cs` 19/0/6/2
    - `Platforms/MacCatalyst/PlatformCanvasCursor.MacCatalyst.cs` 5/0/3/1, `Platforms/Windows/App.xaml.cs` 32/0/27/11, `Platforms/Windows/PlatformCanvasCursor.Windows.cs` 7/0/5/2
    - `Services/Navigation/ShellNavigationService.cs` 5/0/4/1, `Services/Platform/CanvasCursorShape.cs` 6/0/5/2, `Services/Platform/PlatformCanvasCursor.Unsupported.cs` 19/0/14/7, `Services/Platform/PlatformPointer.Unsupported.cs` 4/0/3/1, `Services/Platform/PlatformPointer.cs` 10/0/7/1
    - `Theme/DmTheme.cs` 57/0/33/8
    - `ViewModels/CreateDungeonViewModel.cs` 5/0/3/1, `ViewModels/DungeonDetailViewModel.cs` 28/0/11/3, `ViewModels/DungeonHeaderViewModel.cs` 10/0/6/2, `ViewModels/FloorListViewModel.cs` 29/0/11/2, `ViewModels/IDungeonEditingContext.cs` 31/0/21/6, `ViewModels/MapCanvasViewModel.cs` 27/0/5/2, `ViewModels/UpdatePlacedObjectArgs.cs` 8/0/2/0
    - `Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs` 7/0/5/1, `Views/DungeonDetailPage/DrawSessionResultGuard.cs` 6/0/3/0, `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` 67/0/45/13, `Views/DungeonDetailPage/PaletteThumb.cs` 17/0/10/3, `Views/DungeonDetailPage/ToolTileView.xaml.cs` 9/9/7/2, `Views/DungeonDetailPage/ZoomLevelGuard.cs` 5/0/2/0, `Views/DungeonListPage/DungeonListPage.xaml.cs` 14/0/9/3
- DEND is an upper bound: per row 41, a single-line element and a sentence ending in other punctuation count too, so a DEND line is not by itself a defect.
- No other backlog row is taken up in this batch: the user asked for the next batch, and row 41 is the arc the last six `.sir/log.md` sessions ran.

## Decisions

- D1 (Gate 1): track Standard; branch type `docs`, branch `docs/app-description-lines`.
- D2 (Gate 1, default): the slice is `src/DungeonMaster.App` alone, the 38 files listed under Context, following row 41's own sizing (one project per session). No escalation was raised.
- D3: words unchanged. Only `///` line breaks, indentation and the placement of tags move; CRLF terminators and each file's BOM state are kept; every non-`///` line stays byte-identical and the doc words unchanged, proven with the `CODEX` and `DOCW` fields of `summary_shape.py` (`.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py`), unchanged per file, as 20261214-2312-production-description-lines D3 did (`.sir/sessions/20261214-2312-production-description-lines/discussion.md`, Decisions D3). That session also used a word-boundary instrument, `doc_tokens.py`; the spec phase locates it in that session's contracts and reuses it if it applies. Every edited file is byte-checked (CR = LF, lone CR 0, BOM unchanged) per lessons at `.sir/lessons.md:20` and `:68`.
- D4: each in-scope description line ends in section 9 form: a `///` plus two-tab line, one sentence per line, no sentence across lines, so DMID and DTAB reach 0 over `src/DungeonMaster.App`. Each DEND line is read: one that is a sentence split across lines is joined into one line; one that legitimately ends otherwise (a single-line element, a list lead-in ending in `:`, other end punctuation) is either rebuilt into form without changing words or recorded by the spec phase as a kept exception with its reason. The spec phase fixes the DEND target per file at Gate 2.
- D5: the form instrument is `desc_shape.py` from `.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/`, re-run at the spec base; the spec phase may extend it in this session's own contracts only with a selftest that still passes its 30 existing cases. Run Python with `-B` (or `-I`) so it writes no `__pycache__` into a tracked session's `contracts/`.
- D6: the 38 files are split into disjoint task file sets that may run in parallel, sized by the spec phase (for example by folder); a final task verifies the tip with every build and suite.
- D7: implementers and reviewers on opus, sir-git on haiku; every commit brief hands sir-git the owning project of each file (`DungeonMaster.App`) and the repository's body wrap width of about 72 columns (lessons at `.sir/lessons.md:31` and `:82`).
- D8: verification orders the App documentation build first or runs it with `--no-incremental`, so the solution build's warning summary comes from a fresh compile (lesson at `.sir/lessons.md:74`); then the solution build and every test suite.
- D9: out of scope, with its route: the description lines of App.Tests, App.UnitTests and DungeonMaster.Tests stay in row 41, whose figures Gate 3 restates for the projects left at this session's tip; row 41 is trimmed, not removed.
