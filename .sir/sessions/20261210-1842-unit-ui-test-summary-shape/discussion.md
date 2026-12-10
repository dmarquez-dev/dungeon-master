# unit-ui-test-summary-shape

Bring every out-of-form `<summary>` element in `src/DungeonMaster.App.UnitTests` and `src/DungeonMaster.App.UiTests` into dotnet-format section 9 form, words unchanged, taking the next slice of `.sir/backlog.md` line 43.

## Context

- PR mode · gh ready. Preflight found no CLAUDE.md or auto-memory line overriding the closeout. Base `main` at `fe3c111`.
- Convention: dotnet-format section 9 (`C:\Users\dmarq\Development\Repos\dm-conventions\backend\dotnet-format.md`): tag descriptions on a new line indented two tabs from `///`; complete sentences; line breaks only at sentence boundaries, never a sentence across `///` lines.
- Backlog row taken: `.sir/backlog.md` line 43 (20261210-0108-summary-shape-batch: the 581 out-of-form `<summary>` elements in the four test projects, one project per session), the App.UnitTests and App.UiTests slices.
- Instrument: `summary_shape.py` at `.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py` (frozen in that session; per lesson 77 the only source for an out-of-form count). Its SUMBLOCKS regex is the section 9 form; NOTFORM = SUMMARIES - SUMBLOCKS; MIDSENT counts two-sentence lines inside in-form blocks; CODEX hashes every non-`///` line byte-exactly; DOCW hashes the doc words with whitespace and structural tags removed. The spec phase runs its selftest before freezing any figure.
- Census at `fe3c111`, `python -I summary_shape.py census <project root>`, TOTAL lines as printed:
  - App.UnitTests: `TOTAL FILES=14 SUMMARIES=116 SUMBLOCKS=54 NOTFORM=62 FILESNOTFORM=13 MIDSENT=0 XMLBAD=0`.
  - App.UiTests: `TOTAL FILES=9 SUMMARIES=101 SUMBLOCKS=60 NOTFORM=41 FILESNOTFORM=6 MIDSENT=0 XMLBAD=0`.
  - These equal line 43's figures at `787176f` (62 in 13 files, 41 in 6).
  - App.UnitTests files out of form (NOTFORM): AppSessionSwitchParityTests.cs 2, Assets/ObjectAssets/ObjectKindInfoTests.cs 2, Controls/BookmarkTabShapeNotchTests.cs 6, DatabasePathSelectionTests.cs 2, Fixtures/AppFixture.cs 3, Fixtures/AppFixtureTests.cs 3, Fixtures/AppTestCollection.cs 2, Fixtures/FakeDispatcher.cs 2, Theme/BindablePropertyDefaultTests.cs 10, Theme/DmThemeResolutionTests.cs 8, Theme/MauiConversionMatrixTests.cs 8, Theme/MauiPropertyTypeTests.cs 11, ViewModels/FloorScopedRefreshTests.cs 3.
  - App.UiTests files out of form (NOTFORM): AppSession.cs 16, AppSessionDatabaseTests.cs 3, DungeonListPageInteractionTests.cs 1, FloorSidebarAutomationTests.cs 16, UiTestEnvironment.cs 3, UiaFocus.cs 2.
- Same-ref census of the other two test projects (for the line 43 rewrite): DungeonMaster.Tests NOTFORM=345 FILESNOTFORM=55; App.Tests NOTFORM=133 FILESNOTFORM=30.

## Decisions

- D1 (Gate 1, track): Standard.
- D2 (Gate 1, E1 `ambiguous`, answered "UnitTests + UiTests", the recommended option): scope is all 103 out-of-form `<summary>` elements in App.UnitTests (62, 13 files) and App.UiTests (41, 6 files), brought into section 9 form. DungeonMaster.Tests and App.Tests stay on line 43 (and line 41); route: Gate 3 rewrites line 43 to those two projects.
- D3: words unchanged; only `///` line breaks, indentation and the placement of the `<summary>` tags move; CRLF terminators and tab indentation kept; every non-`///` line byte-identical (CODEX unchanged), doc words unchanged (DOCW unchanged); every edited file byte-checked (CR = LF, LONECR 0, BOM unchanged) per lessons 20 and 68. Where a summary's text cannot reach section 9 form without changing words (for example a fragment that is not a sentence, or a `<para>` inside `<summary>`), the spec phase decides the handling and states it in a criterion; anything it leaves out of scope names its route in the same sentence (lesson 76).
- D4: one doc-only task per project (App.UnitTests, App.UiTests), implementers on opus, then one verify task on opus: census of both projects against frozen expected per-file figures (NOTFORM 0 everywhere, MIDSENT 0, XMLBAD 0, CODEX unchanged), a fresh Debug solution build run first or with `--no-incremental` with its three summary lines quoted (lesson 74), the App.UiTests build, and every test suite.
- D5: at Gate 3, line 43 is rewritten to DungeonMaster.Tests 345 (55 files) and App.Tests 133 (30 files); no other backlog row changes on this session's account.
- D6: branch `docs/unit-ui-test-summary-shape`; no human checks (no behaviour change).
