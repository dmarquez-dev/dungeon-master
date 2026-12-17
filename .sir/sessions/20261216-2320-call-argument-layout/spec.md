# call-argument-layout

Finish the dotnet-format call layout across `src` without changing a token: wrap every one-line call or object construction with two or more arguments in the four test projects (the test-project row), repair the partly wrapped and misindented calls in production (the production-layout row's parts (1) and (2)) and in the test projects, and leave only the kept lines K2-K5 on one line.

## Context

Base `main` at `a46cfdf`. The population is the 409 `.cs` files under `src` outside `obj/`, `bin/` and `Migrations/` (`contracts/files-T18.txt`). At this base TWOARG2 prints 1582 lines (1579 in the test projects), `ctok.pl wrapind` 71, and the earlier `ctok.pl partwrap` 34, which reproduces the discussion's figures (orchestrator's run in the worktree). The corrected `ctok.pl partwrap` (C1 section 4.0) prints 25: the other 9 are one-argument calls whose generic type list holds a comma, such as `AddScoped<IPipelineBehavior<OrderingCommand, Result>>(_ =>` at `DispatcherTests.cs:26`, which the discussion's Context wrongly read as a lambda opened on the call line. The work touches 147 files, not the discussion's 150: `DisplayScaleTests.cs`, `ThemeTokenParityTests.cs` and `DispatcherTests.cs` hold only kept lines or false positives and come out byte-identical. It wraps 1460 calls on 1334 base lines, repairs 75 call sites and 20 misindented arrow bodies, moves 39 `=>` bodies and adds 275 blank lines, 4165 lines in all (`contracts/sites-a46cfdf.txt`). Each file is proven by a token hash that must equal the base, byte facts with predicted line counts, and three layout censuses the build cannot replace. The architect applied the rules to all 150 files in the worktree and restored them afterwards. The transformed tree built clean (the solution and App.UiTests) and passed 238, 1065 and 152 tests, so no test that reads source text breaks on the new layout (C1 sections 9.2-9.3).

## Definition of done

- [ ] DoD1. T1's 5 production files are in form: `prove.pl` over `files-T1.txt` prints `TOTAL PASS=5 FAIL=0`, at 13 more lines than at `a46cfdf` (the 5 partly wrapped calls and `App.xaml.cs` 132 repaired by R-REWRAP, `TileCoordinateHelper.cs` 52 by R-ARROWIND).
- [ ] DoD2. T2's 6 App.Tests Graphics files are in form: `TOTAL PASS=5 FAIL=0`, 246 more lines.
- [ ] DoD3. T3's 4 App.Tests Graphics files are in form: `TOTAL PASS=5 FAIL=0`, 280 more lines.
- [ ] DoD4. T4's 9 App.Tests Views files are in form: `TOTAL PASS=5 FAIL=0`, 343 more lines.
- [ ] DoD5. T5's 16 files (other App.Tests folders and App.UiTests) are in form: `TOTAL PASS=5 FAIL=0`, 274 more lines.
- [ ] DoD6. T6's 11 App.UnitTests files are in form: `TOTAL PASS=5 FAIL=0`, 401 more lines.
- [ ] DoD7. T7's 15 DungeonMaster.Tests App/Theme and App/Accessibility files are in form: `TOTAL PASS=5 FAIL=0`, 113 more lines.
- [ ] DoD8. T8's 12 DungeonMaster.Tests App/AsyncDiscipline, Layout, ViewModels and Views files are in form: `TOTAL PASS=5 FAIL=0`, 220 more lines.
- [ ] DoD9. T9's 5 DungeonMaster.Tests AppCore root and Editor files are in form: `TOTAL PASS=5 FAIL=0`, 229 more lines.
- [ ] DoD10. T10's 5 DungeonMaster.Tests AppCore/Map files are in form: `TOTAL PASS=5 FAIL=0`, 334 more lines.
- [ ] DoD11. T11's 3 files (`MapHitTesterTests.cs`, AppCore/Presentation) are in form: `TOTAL PASS=5 FAIL=0`, 422 more lines.
- [ ] DoD12. T12's 13 DungeonMaster.Tests Application Common and Commands files are in form: `TOTAL PASS=5 FAIL=0`, 226 more lines.
- [ ] DoD13. T13's 15 DungeonMaster.Tests Application Queries and Validators files are in form: `TOTAL PASS=5 FAIL=0`, 179 more lines.
- [ ] DoD14. T14's 3 DungeonMaster.Tests Domain files are in form: `TOTAL PASS=5 FAIL=0`, 295 more lines.
- [ ] DoD15. T15's 9 DungeonMaster.Tests Domain files are in form: `TOTAL PASS=5 FAIL=0`, 221 more lines.
- [ ] DoD16. T16's 6 DungeonMaster.Tests Infrastructure/Persistence/Repositories files are in form: `TOTAL PASS=5 FAIL=0`, 223 more lines.
- [ ] DoD17. T17's 10 other DungeonMaster.Tests Infrastructure files are in form: `TOTAL PASS=5 FAIL=0`, 146 more lines.
- [ ] DoD18. Every changed line belongs to a site of `contracts/sites-a46cfdf.txt` and is laid out as C1 section 1 prescribes for it, blank lines only at its `B1` entries.
- [ ] DoD19. No token changes in any of the 409 files: every `ctok.pl hash` line equals `contracts/ctok-base-a46cfdf.txt`.
- [ ] DoD20. Bytes kept in all 409 files: each `fcheck.pl` line equals `contracts/fcheck-tip-expected.txt` (CRLF only, `loneCR=0`, `BOM=no`, `SPACELED=0`, the base whitespace-free hash, the predicted LF and blank counts; the 262 files outside the lists unchanged).
- [ ] DoD21. At the tip TWOARG2 over the 409 files prints exactly the 122 kept lines of `contracts/twoarg2-tip-expected.txt` (K2 2, K3 1, K4 94, K5 25).
- [ ] DoD22. At the tip `ctok.pl partwrap` and `ctok.pl wrapind` print nothing over the 409 files.
- [ ] DoD23. The instruments can fail: `controls.pl` output equals `contracts/controls-expected.txt`, and each editing task's run on an unedited copy prints the CHECK lines of C1 section 6.2.
- [ ] DoD24. No `DungeonMaster.App.exe` runs before the first build; the Debug solution builds from a fresh compile (`--no-incremental`, the first build) with `0 Warning(s)` and `0 Error(s)`.
- [ ] DoD25. App.UiTests, outside the solution, builds with `0 Warning(s)` and `0 Error(s)`; its Appium suite is not run, and the token hash stands for its behaviour.
- [ ] DoD26. Every solution suite passes with unchanged totals: App.UnitTests 238, DungeonMaster.Tests 1065, App.Tests 152.
- [ ] DoD27. The population is still the 409 files of `files-T18.txt`.
- [ ] DoD28. Only the 147 files of `files-T1.txt` to `files-T17.txt` change, each in its own task's commit (git evidence, the orchestrator's).
- [ ] DoD29. Gate 3 removes the test-project row and trims the production-layout row to its part (3), after grepping `.sir/backlog.md` for rows that borrow either row's terms by position or subject, CRLF kept (the orchestrator's).
- [ ] DoD30. Gate 3 carries one backlog row asking dm-conventions section 3 to state that attribute argument lists are exempt from the wrapping rule, naming the 94 kept and the 5 wrapped attribute lines (the orchestrator's).
- [ ] DoD31. The kept lines K1-K5 are recorded in this spec with file, base line and reason (Scope).

## Scope

T1-T17 edit their disjoint file sets in parallel with `Edit`. They never build and never run git, following C1 section 1 site by site from `sites-a46cfdf.txt`: L1, L2, L3, R-TAIL and R-ARROW as in the earlier session; R-COLL (a collection expression of two or more elements holding a census call opens one element per line, its `[` and `]` on their own lines); R-INIT (an object or array initializer holding a census call opens, `{` and `}` on their own lines, since the inline form fails IDE0055); R-REWRAP (a partly wrapped or misindented call gets every argument on its own line one tab deeper than its `(` line, a multi-line argument moving as a block); R-ARROWIND (a body under a line-ending `=>` moves as a block to one tab deeper); and B1 (one blank line after a simple statement in a block that now spans lines, at the 275 listed points). Each task proves its files with `prove.pl` before and after its edits. T18 verifies the tip after all seventeen. The orchestrator runs the git evidence after T18 and before T18's review, and makes the backlog edits at Gate 3.

Kept on one line (base lines at `a46cfdf`, C1 section 1.5):

- K1: `async (…) =>` lambda parameter lists, which are not calls; TWOARG2 does not report them.
- K2: `src/DungeonMaster.Application/DependencyInjection.cs` 158, 179. `string.Join` sits inside an interpolation hole, and wrapping it would change the literal token (the earlier session's K2).
- K3: `src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonWriteRepository.cs` 52. `ConfigureAwaitDisciplineTests` requires every Infrastructure `await ` line to hold `.ConfigureAwait(false)` (the earlier session's K3).
- K4: the 94 attribute argument lists, `[InlineData(` 91 and `[GeneratedRegex(` 3, in 13 files listed in C1 section 1.5. An `[InlineData]` row is a row of a data table, not a call statement. Gate 2 D1.
- K5: 25 TWOARG2 lines on 22 base lines whose `(` is inside a string literal or an interpolation hole. There are 13 calls inside holes, on 10 base lines (`ShippedPackKindsTests.cs` 48, 49; `FloorSidebarAutomationTests.cs` 269 twice, 353, 375 twice, 418; `SemanticDescriptionTests.cs` 503; `ThemeHygieneTests.cs` 512; `ThemeTokenParityTests.cs` 131; `MigrationTargetModelTypeNamesTests.cs` 51 twice). The other 12 are call-shaped text in strings, one per base line (`AsyncVoidIsSignatureForcedTests.cs` 37; `AsyncVoidUnitsAreGuardedTests.cs` 24, 33, 61; `DiscardedTasksAreAbsentTests.cs` 25; `TokenNamingTests.cs` 522; `NavigationLoadIsObservedTests.cs` 13; `PlaceVertexOutcomeIsEnsuredTests.cs` 25, 29; `RenameObjectRotationClockwiseMembersMigrationTests.cs` 178, 184, 213). Wrapping any of them changes a literal token, which D6 forbids.

### Not in scope

- The production-layout row's part (3), one-line `=>` bodies outside calls (uncounted): it stays open in that row, which Gate 3 trims to it (DoD29).
- Unwrapping the 5 attribute lines that already wrap their arguments (`MutationOutcomeExtensionsTests.cs` 26, 30, 34; `MauiHostFixture.cs` 147, 218): wrapping is the convention's literal reading, so they are left as they are. Gate 3 names them in the DoD30 row.
- Running the App.UiTests Appium suite: nothing is deferred, since an unchanged token stream cannot change what the suite tests (DoD25).
- The backlog rows the discussion left untouched (D10): they stay in the backlog unchanged.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are the discussion's base figures right | Yes: TWOARG2 1582, partwrap 34 (earlier `ctok.pl`), wrapind 71 over 409 files | 1 | Orchestrator's census in the worktree at `a46cfdf`, scratch `orch/base/` |
| Is every partwrap line real | No: 9 of the 34 are one-argument calls with a generic comma; the corrected `ctok.pl` prints 25 | 1 | C1 section 4.0; `DispatcherTests.cs:26` read with `cat -A`; `fx-partwrap.cs` lines 38-48 in `controls-expected.txt` |
| How many files change | 147: three of the discussion's 150 come out byte-identical | 1 | C1 section 1.5; orchestrator's check of `fcheck-tip-expected.txt` against the base `fcheck.pl` run (137 files grow, 10 are indentation-only) |
| Which TWOARG2 lines are not calls to wrap | 94 attribute argument lists (K4) and 25 `(` inside literals or holes (K5); no local-function header | 1 | C1 section 2.2 classification; orchestrator's breakdown of `twoarg2-tip-expected.txt` (94, 3, 25) |
| Does any test read source in a way a wrap breaks (D5) | No: every suite passed on the transformed tree, so no line beyond K2-K5 is kept | 1 | C1 sections 9.2-9.3, the architect's sample build and test run |
| Layout of collections, initializers, partly wrapped and misindented calls, arrow bodies (D4) | C1 rules R-COLL, R-INIT, R-REWRAP and R-ARROWIND, each with a real before and after | 1 | C1 sections 1.2-1.3; the discipline's §7 `new ItemDto` example (`disciplines/test.md` 342-349); the measured IDE0055 failure of the inline initializer (C1 section 3) |
| Does the build check argument and bracket indentation | No: `ctok.pl wrapind`, extended to `[` and `{`, checks it | 1 | C1 sections 3, 4.0; `fx-wrapind.cs` lines 36-61 |
| Do the controls survive git's line-ending conversion | Yes: `controls.pl` writes every fixture from byte strings; the earlier contract's `fx-blank.txt` no longer reproduced (`CR=5 LF=5 CRLF=5` against `CR=3 LF=5 CRLF=3`) | 1 | `git ls-files --eol` (`i/lf w/crlf`); orchestrator's controls run, `diff --strip-trailing-cr` empty |
| Byte state at base | All 409 files CRLF, `loneCR=0`, `BOM=no`, `SPACELED=0` | 1 | Orchestrator's `fcheck.pl` run |
| Are the predicted line counts the rules' own | Yes: for each of the 409 files, tip LF minus base LF equals its `adds=` sum and tip minus base blank lines equals its `B1` entries; 4165 and 275 in all, 0 mismatches | 1 | Orchestrator's check of `fcheck-tip-expected.txt` against `sites-a46cfdf.txt` |
| How the files are split | 17 editing tasks, owns disjoint and each equal to its `files-T<n>.txt` (147 files); T1 production on sir-backend-engineer, T2-T17 on sir-test-engineer | 1 | Orchestrator: duplicates 0, owns-to-list mismatches 0 |
| Build concurrency and injections | No two builds at once (shared `obj`/`bin`); T1-T17 run no `dotnet` and inject only into scratch copies; only T18 builds | 1 | C1 section 9.5; `.sir/lessons.md` line 29 |
| Is App.UiTests built by the solution | No: T18 builds its project file separately, and that build checks its style (an injected IDE0055 failed it) | 1 | `grep -c UiTests` over the .sln printed 0; C1 section 3 |
| Is the Appium suite run (D8) | No: it needs the app running and a WinAppDriver session; App.UiTests is proven by its build and token hash | Discussion D8 | C1 section 9.1; T18 criterion 3 |
| Do the frozen criteria run as written | Yes: the controls `diff` printed nothing; each task's pre-edit run printed its criterion 3 lines; the population `diff` printed nothing; every base figure in criteria 4, 7 and 8 matches the orchestrator's census per list | 1 | Orchestrator's runs, scratch `orch/v/` |
| Agents and models | Implementers and reviewers on opus; sir-git on haiku, handed each file's owning project and the 72-column body wrap | Discussion D9 | `.sir/lessons.md` lines 31 and 82 |

## Contracts

- [C1: layout rules, instruments and frozen data](contracts/C1-measurement.md). Its data files: `contracts/files-T1.txt` to `files-T18.txt`, `twoarg2-base-a46cfdf.txt`, `twoarg2-tip-expected.txt`, `ctok-base-a46cfdf.txt`, `fcheck-tip-expected.txt`, `partwrap-base-a46cfdf.txt`, `partwrap-tip-expected.txt`, `wrapind-base-a46cfdf.txt`, `wrapind-tip-expected.txt`, `sites-a46cfdf.txt` and `controls-expected.txt`. The fixtures live inside `controls.pl`.

## Open questions

None. Gate 2 decided D1 (the 94 attribute argument lists stay on one line, K4) and D2 (the orchestrator's rows DoD28-DoD31 as drafted), each as recommended. No answer changed a criterion, a figure or a command. T1-T17 10 criteria each, T18 11: 181 criteria in all.
