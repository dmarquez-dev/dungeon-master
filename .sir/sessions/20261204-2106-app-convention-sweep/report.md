sir-sdlc 1.0.62 — Gate 3 report — 20261204-2106-app-convention-sweep

## 1. Decisions needed

**D1:** E1 split the `<param>` half of the convention row off at Gate 1. Append it to `.sir/backlog.md` as this row? *Measure the public members of `DungeonMaster.App` whose parameters lack a `<param>` tag (the earlier figure of 14 was an upper bound with known false positives) and document them with the other undocumented public sites there; in the same pass put the 57 single-line `<param>` tags in 14 `DungeonMaster.App` files (`git grep -c -E '/// <param name="[^"]*">.*</param>' 140c763 -- 'src/DungeonMaster.App/*.cs'`) into the dotnet-format §9 own-line form. No build sets `GenerateDocumentationFile`, so `name=` values are unchecked; check: a documentation-generating build of `DungeonMaster.App` reports no CS1573, with a control member stripped of one `<param>` that must report it, and the grep above prints nothing.*

- **Append as drafted** ← *recommended*: it is the Gate 1 answer to E1, written as work with its instrument, and it folds the single-line `<param>` tags this session left in place into the same pass.
- **Append without the single-line `<param>` half**: keeps the row to the measurement E1 named, leaving the 57 one-line tags with no row.

## 2. Acceptance criteria

- **T1** · backend · 14 criteria · 14 met
- **T2** · backend · 8 criteria · 8 met
- **T3** · test · 7 criteria · 7 met

All 29 criteria carry a demonstration tag; each is one row:

- **T1-1** · met · reviewer-reproduced: C1 section 2 census, run exactly as written against the worktree, printed nothing (`census-exit=0`)
- **T1-2** · met · reviewer-reproduced: grep and sed stages piped to `wc -l` printed `78`; output holds `Graphics/FloorMapPalette.cs:33:`, `Services/Platform/PlatformCanvasCursor.Unsupported.cs:35:` and the control `Platforms/Windows/PlatformCanvasCursor.Windows.cs:8:`, which the full census (empty) excludes
- **T1-3** · met · red step, reviewer-reproduced: `verify-blocks.pl ... C1-T1.spec` ends `TOTAL PASS=26 FAIL=0`; the implementer's pre-edit run `PASS=0 FAIL=26`
- **T1-4** · met · red step, reviewer-reproduced: `verify-blocks.pl ... C1-T1-seams-split.spec` ends `TOTAL PASS=8 FAIL=0`; the implementer's pre-edit run `PASS=0 FAIL=8`
- **T1-5** · met · reviewer-reproduced: `test -e .../PlatformSeams.Unsupported.cs` exit 1; `git status --porcelain` shows ` D`
- **T1-6** · met · reviewer-reproduced: over PlatformCanvasCursor.Unsupported.cs, `grep -c -F "NEEDS A THIRD BODY IN THIS FILE"` 0, `grep -c -F ".Unsupported.cs"` 4; both rules stated as governing every `*.Unsupported.cs` seam body
- **T1-7** · met · reviewer-reproduced: over PlatformPointer.Unsupported.cs, `grep -c -F "PlatformCanvasCursor.Unsupported.cs"` 1, `grep -c -F "remarks in this file"` 0
- **T1-8** · met · reviewer-reproduced: `grep -h -x -E` over the five new files printed 5 lines: Graphics once, Assets.ObjectAssets twice, Services.Platform twice
- **T1-9** · met · reviewer-reproduced: `grep -c -E "/// <summary>.*</summary>"` printed 0 for each of the five new files
- **T1-10** · met · reviewer-reproduced: bytes.pl over the 8 paths ended `TOTAL OK=8 BAD=0 MISSING=0`, LONECR, SPACELED, TRAILWS, BOM all 0
- **T1-11** · met · reviewer-reproduced: bytes.pl LF field 855 (FloorMapDrawable.cs), 52 (ObjectPackRegistry.cs), 8 (PackManifest.cs)
- **T1-12** · met · reviewer-reproduced: `grep -c '<Compile'` over DungeonMaster.App.csproj printed 0; csproj absent from `git status --porcelain --untracked-files=all`
- **T1-13** · met · reviewer-reproduced: `dotnet build .../src/DungeonMaster.sln` exit 0: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`
- **T1-14** · met · reviewer-reproduced: `dotnet test .../src/DungeonMaster.sln --no-build` exit 0; `Passed: 238` App.UnitTests, `Passed: 1048` DungeonMaster.Tests, `Passed: 150` App.Tests
- **T2-1** · met · red step, reviewer-reproduced: the summary grep over App and App.Core printed nothing (exit 1); the implementer's pre-edit run: 28 lines, NotebookKind.cs:11 among them
- **T2-2** · met · red step, reviewer-reproduced: the Args grep over `src` printed nothing (exit 1); the implementer's pre-edit run: 8 lines
- **T2-3** · met · red step, reviewer-reproduced: both C1 §3.3 greps (C1-measurement.md:104-105) printed nothing (exit 1 each); the implementer's pre-edit run: `23:`, `54:`, `17:`
- **T2-4** · met · red step, reviewer-reproduced: `verify-blocks.pl ... C1-T2.spec` ends `TOTAL PASS=78 FAIL=0`; each of the 18 files compared with `git show 9f1c234:<path>` after removing all whitespace and every `///` printed `TOTAL SAME=18 DIFF=0`, with a must-fail control; the implementer's pre-edit `PASS=0 FAIL=78`
- **T2-5** · met · reviewer-reproduced: bytes.pl over the 18 working-tree paths ends `TOTAL OK=18 BAD=0 MISSING=0`, every line LONECR=0 SPACELED=0 TRAILWS=0 BOM=0
- **T2-6** · met · reviewer-reproduced: the LF field matches C1-measurement.md §5's Required column for all 18 files
- **T2-7** · met · reviewer-reproduced: `dotnet build .../src/DungeonMaster.sln` exit 0: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`
- **T2-8** · met · reviewer-reproduced: `dotnet test .../src/DungeonMaster.sln --no-build` run three times by the reviewer, each exit 0 with 238/238, 1048/1048, 150/150 passed
- **T3-1** · met · red step, reviewer-reproduced: the summary grep over App.Tests and App.UiTests printed nothing (exit 1); the implementer's pre-edit run: 37 lines, UiaFocus.cs:28 among them
- **T3-2** · met · red step, reviewer-reproduced: `verify-blocks.pl ... C1-T3.spec` ends `TOTAL PASS=74 FAIL=0`; the implementer's pre-edit `PASS=0 FAIL=74`
- **T3-3** · met · reviewer-reproduced: bytes.pl over the 10 working-tree paths ends `TOTAL OK=10 BAD=0 MISSING=0`, every file LONECR=0 SPACELED=0 TRAILWS=0 BOM=0
- **T3-4** · met · reviewer-reproduced: LF fields 275, 162, 14, 303, 525, 288, 106, 620, 126, 82, each equal to C1-measurement.md §5's Required figure
- **T3-5** · met · reviewer-reproduced: `dotnet build .../DungeonMaster.App.UiTests.csproj`, run first and alone, exit 0: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`
- **T3-6** · met · reviewer-reproduced: `dotnet build .../DungeonMaster.sln`, run after it, exit 0: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`
- **T3-7** · met · reviewer-reproduced: `dotnet test .../DungeonMaster.sln --no-build` exit 0: 238/238 App.UnitTests, 1048/1048 DungeonMaster.Tests, 150/150 App.Tests

Every row lives in `reviews/T1.md`, `reviews/T2.md` and `reviews/T3.md`.

**Coverage** as mapped at Gate 2, amended where an amendment changed a contract, and checked at Gate 3: definition-of-done items 1-10 met by their covering tasks, and the one contract row (`C1-measurement.md`, a rule) `applied`, prediction confirmed. Exceptions:

- **Item 11** · uncovered at Gate 2, the orchestrator's · met: at `140c763` in the worktree the two `grep -rn` checks over `src` and the two C1 §3.3 `grep -n -F` checks each printed nothing, exit 1; the same predicates at `de3753c` find 75 summary lines, 8 Args lines and `DungeonDetailViewModel.cs:23`, `:54`, `DungeonListViewModel.cs:17`
- **Item 12** · uncovered at Gate 2, the orchestrator's · applied after approval: the backlog edit this gate makes

**Limits:** none — every verification command ran in the worktree.

**Human checks:** none. Gate 1 listed none and no review asked for one. The backlog's rows with manual steps (the floor drag handle, the floor-name width, the UI stall profiling, the Visual Studio F5 launch) describe work not yet done, not observations of finished work.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · 9f1c234
- **T2** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · 9f71084
- **T3** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 140c763

Also dispatched: sir-architect (opus) for the decomposition, and sir-git (haiku) for `init-session` and the three task commits.

**Change surface:** `de3753c..140c763` (`git merge-base main chore/app-convention-sweep` to the branch tip), 3 commits, 36 files changed, 388 insertions, 192 deletions (`git diff --stat`); the full diff is `git diff de3753c..140c763`. GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

Contract gaps: 1

- `.sir/sessions/20261204-2106-app-convention-sweep/contracts/C1-measurement.md:71`: says `PlatformCanvasCursor.Unsupported.cs` declares the class at line 32; at `140c763` it is at line 35, because the rewritten remarks run 3 lines longer. No criterion fixes that line. (T1)

Session conduct: 2

- T2's instrument: `verify-blocks.pl` counts only the new block (present once) and the old form (absent), so it printed `TOTAL PASS=78 FAIL=0` while the implementer's first pass held two duplicated lines in `DungeonListViewModel.cs`; criterion 6's LF figures and the whitespace-insensitive text comparison caught it. Bound for `.sir/lessons.md` if carried. (T2)
- T3's implementer: its text comparison had no negative control; the reviewer's must-fail controls covered the gap. Bound for `.sir/lessons.md` if carried. (T3)

Test and CI concerns: 1, in `reviews/T2.md`.

Cosmetics: 1, in `reviews/T1.md`.

**Spec routing** (`spec.md` Not in scope, routed to the backlog):

- `src/DungeonMaster.App/Services/Platform/PlatformCanvasCursor.cs:14-16` at `140c763`: the remarks say "Both target frameworks supply an implementing declaration" and that a third target framework without a third implementation is a compile error; the csproj lists three (`DungeonMaster.App.csproj:9`), and `net10.0` takes its body from `PlatformCanvasCursor.Unsupported.cs`. (Gate 2 D2)
- `src/DungeonMaster.Tests/App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs:131-132` at `140c763`: the summary calls its fixture the shape of `Graphics/FloorMapDrawable.cs` line 291; `grep -c 'TODO(macOS)'` over that file prints 0.

**First seen at this gate** (not a section-4 group; asked with the dispositions):

- `FloorMapDrawableAllocationTests.MovedAreas_AllocateNoMorePerFrameThanUnmovedOnes` failed once in five App.Tests runs, moved 17209 bytes per frame against unmoved 17208 (`reviews/T2.md`). The test file is unchanged on this branch, and the code under test changed only by moving `FloorMapPalette` out of `FloorMapDrawable.cs` and expanding summaries; `BytesPerFrame` divides one thread's allocation delta by the frame count, so one stray allocation during the moved measurement can tip it. Whether it also fails at `de3753c` is unmeasured.
- `.sir/backlog.md`'s UI-stall profiling row cites `NotebookView.xaml.cs:258` at `4d874be` for `OnNameCommitted`; this session's summary expansions moved it to `:270` at `140c763`.

## 5. Metrics

- **userInteractions** · 3: Gate 1, Gate 2 and this gate, the closeout question among this gate's prompts
- **escalationsRaised** · 1: E1, raised and answered at Gate 1
- **reviewRounds** · 0: the sum of the per-task rounds above
