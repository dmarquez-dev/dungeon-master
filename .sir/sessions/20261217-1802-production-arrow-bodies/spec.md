# production-arrow-bodies

Close backlog row 41: put every one-line `=>` body in the five production projects on its own line, one tab deeper than the line that holds `=>`, as dotnet-format §7 requires, changing no token.

## Context

Base `main` at `3c7bbb3`. The population is the 210 `.cs` files of `src/DungeonMaster.Domain`, `src/DungeonMaster.Application`, `src/DungeonMaster.Infrastructure`, `src/DungeonMaster.App.Core` and `src/DungeonMaster.App` outside `obj/`, `bin/` and `Migrations/` (`contracts/files-T5.txt`). The census `ctok.pl arrow` (C1 section 2) reads the C# token stream and prints 91 sites on 89 base lines in 30 files: `get` 41, `lambda-arg` 26, `lambda-chain` 8, `method` 6, `property` 6, `lead` 3, `lambda` 1 (`contracts/arrow-base-3c7bbb3.txt`). The discussion's sizing grep printed 168 lines. They split with nothing left over into those 89 lines, the 78 switch-expression arms that `ctok.pl arms` prints (kept, Gate 1 E1), and one `=>` inside an interpolation hole (kept). The orchestrator checked the split with a `diff` of the grep's `file:line` keys against the union of the three sets, 168 lines each, and the `diff` printed nothing. The move adds 96 lines and 8 blank lines over 27 files. The three leading-`=>` handlers change only indentation, which brings the total to 30 files. The architect applied the rules to all 30 files in the worktree and restored them afterwards. The transformed tree built with 0 warnings and 0 errors and passed 238, 1065 and 152 tests (C1 section 9.2).

## Definition of done

- [ ] DoD1. T1's 9 files (Domain, Application, Infrastructure, App.Core) are in form: `prove.pl` over `files-T1.txt` prints `TOTAL PASS=8 FAIL=0`, at 8 more lines and 0 more blank lines than at `3c7bbb3`. The three leading-`=>` bodies have their `=>` at the end of the line before (D4).
- [ ] DoD2. T2's 9 `src/DungeonMaster.App/Controls` files are in form: `TOTAL PASS=8 FAIL=0`, 36 more lines.
- [ ] DoD3. T3's 11 other `src/DungeonMaster.App` files are in form: `TOTAL PASS=8 FAIL=0`, 23 more lines, 3 of them blank (B1), and the 4 arms of `FloorMapDrawable.cs` still on one line.
- [ ] DoD4. T4's `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` is in form: `TOTAL PASS=8 FAIL=0`, 29 more lines, 5 of them blank (B1), and its 5 arms still on one line.
- [ ] DoD5. Every changed line belongs to a site of `contracts/sites-3c7bbb3.txt` and is laid out as C1 section 1 prescribes (A1-A4). Blank lines are added only at its 8 `B1` entries.
- [ ] DoD6. No token changes in any of the 210 files: each `ctok.pl hash` line equals `contracts/ctok-base-3c7bbb3.txt`.
- [ ] DoD7. Bytes are kept in all 210 files: each `fcheck.pl` line equals `contracts/fcheck-tip-expected.txt`. That means CRLF only, `loneCR=0`, `BOM=no`, `SPACELED=0`, the base whitespace-free hash, and the predicted LF and blank counts. The 183 files outside the move are unchanged.
- [ ] DoD8. Line structure and indentation match: each `shape.pl` line equals `contracts/shape-tip-expected.txt` (`TRAIL=0` everywhere), and `ctok.pl wrapind` prints nothing over the 210 files.
- [ ] DoD9. At the tip, `ctok.pl arrow` prints nothing over the 210 files.
- [ ] DoD10. The 78 switch-expression arm lines stay on one line: `ctok.pl arms` equals `contracts/arms-tip-expected.txt` per file, with counts.
- [ ] DoD11. Earlier sessions' layout holds: TWOARG2 prints only its 3 kept lines (`contracts/twoarg2-tip-expected.txt`) and `ctok.pl partwrap` prints nothing.
- [ ] DoD12. The instruments can fail: `controls.pl` output equals `contracts/controls-expected.txt`, and each editing task's `prove.pl` run on an unedited copy prints `TOTAL PASS=5 FAIL=3` with ARROW, FCHECK and SHAPE failing.
- [ ] DoD13. No `DungeonMaster.App.exe` runs before the first build. The Debug solution builds from a fresh compile (`--no-incremental`, the first build) with `0 Warning(s)` and `0 Error(s)`.
- [ ] DoD14. Every solution suite passes with unchanged totals: App.UnitTests 238, DungeonMaster.Tests 1065, App.Tests 152.
- [ ] DoD15. The population is still the 210 files of `files-T5.txt`.
- [ ] DoD16. Only the 30 files of `files-T1.txt` to `files-T4.txt` change, each in its own task's commit (git evidence, the orchestrator's).
- [ ] DoD17. Gate 3 removes row 41 (D9). Before the edit, the orchestrator greps `.sir/backlog.md` for rows that borrow its terms by position or subject. CRLF is kept (the orchestrator's).
- [ ] DoD18. Gate 3 carries one backlog row asking dotnet-format §7 to state that switch-expression arms stay on one line (D2). It names 78 arm lines in 5 production files and 40 in 4 test files at `3c7bbb3` (C1 section 12; the orchestrator's).
- [ ] DoD19. Gate 3 carries one backlog row for the four test projects' one-line `=>` bodies (D8). It names 249 census lines in 62 files at `3c7bbb3`, with the per-project and per-class figures of C1 section 12 (the orchestrator's).
- [ ] DoD20. The kept items K1 and K2 are recorded in this spec with file, base line and reason (Scope).

## Scope

T1-T4 edit disjoint file sets in parallel with `Edit`. They never build and never run git. Each applies C1 section 1 site by site from `sites-3c7bbb3.txt`:

- A1: the body leaves the `=>` line and goes one tab deeper than the line holding `=>`; any tail after the body stays attached to it.
- A2: two sites on one line are moved outermost first.
- A3: a multi-line body moves as a block.
- A4: a body whose line opens with `=>` takes the `=>` up to the end of the line before.
- B1: one blank line goes after a simple statement that now spans lines, at the 8 listed points.

Each task proves its files with `prove.pl` before and after its edits. T5 verifies the tip after all four. The orchestrator runs the git evidence before the reviews and before T5's review, and makes the backlog edits at Gate 3.

Kept on one line (base lines at `3c7bbb3`, C1 section 1.3):

- K1: the 78 switch-expression arms, in `src/DungeonMaster.App/Assets/ObjectAssets/ObjectKindInfo.cs` (61), `src/DungeonMaster.App/Platforms/Windows/PlatformCanvasCursor.Windows.cs` (5), `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` (5, base lines 1259-1262 and 1265), `src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` (4, base lines 802-805) and `src/DungeonMaster.App/Behaviors/HandCursorBehavior.cs` (3). An arm is a row of a lookup table, not a lambda or a member body (Gate 1 E1, D2).
- K2: `src/DungeonMaster.Application/DependencyInjection.cs` 179, `marker => marker.Name` inside an interpolation hole. Moving it would change the literal token, which row 41's "changing no token" forbids (D5). It is the only `=>` in a comment or literal in the 210 files.

### Not in scope

- The four test projects' one-line `=>` bodies (249 census lines in 62 files): no backlog row holds them, so Gate 3 carries one (DoD19, D8).
- Switch-expression arms anywhere (K1): Gate 3 carries the §7 amendment row (DoD18, D2).
- K2: row 41's own terms exclude it, so it leaves the backlog with row 41 (DoD17) and needs no row of its own.
- Splitting any call chain per dotnet-format §8, including the three chains whose tails ride along with a moved body (C1 section 11). Gate 2 D1 decided it is not done and no row is carried. `shape.pl` holds every line break other than the ones section 1 places, so a split chain fails SHAPE (T1-T4 criterion 8, T5 criterion 10).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| What is the population | 210 `.cs` files: App 79, Application 76, App.Core 23, Domain 21, Infrastructure 11 | 1 | C1 section 0.1 `find` and `git ls-tree -r --name-only 3c7bbb3` agree. The orchestrator re-ran the `find` and its `diff` against `files-T5.txt` printed nothing (210 lines). |
| Does the census find every in-scope `=>` | Yes: 91 sites on 89 lines in 30 files, and it leaves out only the 78 arms and K2 | 1 | C1 section 2.3. The orchestrator's `diff` of the sizing grep's 168 `file:line` keys against the union of `arrow-base`, `arms-base` and K2 (168) printed nothing. The 30 census files equal the union of `files-T1.txt` to `files-T4.txt` (`diff` empty, no file in two lists). |
| Can the census fail | Yes: it reports 18 must-report fixture lines and none of the must-not lines (arms, string, verbatim string, comment, interpolation hole, already-moved body) | 1 | C1 section 2.1. The orchestrator's `controls.pl` run, `diff --strip-trailing-cr` against `controls-expected.txt`, printed nothing. |
| Do the pre-edit runs fire | Yes: each list prints ARROW, FCHECK and SHAPE FAIL, `TOTAL PASS=5 FAIL=3`, with 11, 36, 20, 24 and 91 census lines | 1 | The orchestrator's `snap.pl` and `prove.pl` runs over copies of each list at `3c7bbb3` (COPIED 9, 9, 11, 1, 210). |
| Are the tip predictions the rules' own | Yes: 27 files change bytes, 30 change shape (exactly the owned files), LF +96, blank +8, whitespace-free hash unchanged everywhere, all CRLF | 1 | The orchestrator compared the base `fcheck.pl` and `shape.pl` output with `fcheck-tip-expected.txt` and `shape-tip-expected.txt`. The architect's check of each file's LF growth against its `adds=` sum found 0 mismatches. |
| Does the build check body indentation | No: an under-indented body built clean, while a space before `;` failed IDE0055. `wrapind` and the `shape.pl` IND hash check it | 1 | C1 section 3, the architect's builds of `src/DungeonMaster.Domain` |
| How deep do the D4 bodies go | Three tabs, one deeper than the parameter line that now holds `=>` | 1 | D3's wording. The repository already has this shape at `MutationOutcomeExtensions.cs` 32-37 and `TileCoordinateHelper.cs` 50-53 (C1 A4). |
| Where does B1 add a blank line | After the 8 simple statements that hold a site and are followed by neither a blank line nor `}`. This includes MauiProgram.cs 165-166 and DungeonDetailPage.xaml.cs 183-186, which already spanned two lines at base. Member declarations and compound headers get none | 1 | D6 and §5 (composed backend.md lines 227-274). `sites-3c7bbb3.txt` has 20 statement contexts: 5 in T3 (3 B1) and 15 in T4 (5 B1), by the orchestrator's count. |
| Does any test read source in a way the move breaks | No: every suite passed on the transformed tree | 1 | C1 sections 9.1-9.2, the architect's sample build and tests |
| Is App.UiTests built | No: it is not in the solution and references no production project | 1 | C1 section 3 (`grep -c UiTests` over the .sln printed 0; `grep -c ProjectReference` printed 0) |
| Build concurrency and injections | No two builds at once (shared `obj`/`bin`). T1-T4 run no `dotnet` and inject only into scratch copies; only T5 builds; nothing to order | 1 | C1 section 9.3; `.sir/lessons.md` line 29 |
| How the files are split | 4 editing tasks with disjoint owns, each equal to its `files-T<n>.txt` (9, 9, 11, 1), plus T5 verifying. Fewer tasks than the previous session's 17, which hit a rate limit | 1 | The orchestrator's `uniq -d` over the four lists printed nothing; `.sir/lessons.md` line 90 |
| Do the frozen commands run as written | Yes, for every command that runs at base: the controls `diff`, the snap and pre-edit prove for each list, T1's D4 greps (`:1`/`:0`, CR control 1), the population `diff`, and the tasklist log (2 lines, the second ending CRLF) | 1 | The orchestrator's runs, scratch `orch/v/` |
| Agents and models | Implementers and reviewers on opus. sir-git on haiku, handed each file's owning project, the 72-column body wrap, and the change kinds and counts from the review file | Discussion D10 | `.sir/lessons.md` lines 31, 82 and 92 |

## Contracts

- [C1: layout rules, instruments and frozen data](contracts/C1-measurement.md). Its data files are `contracts/files-T1.txt` to `files-T5.txt`, `arrow-base-3c7bbb3.txt`, `arrow-tip-expected.txt`, `arms-base-3c7bbb3.txt`, `arms-tip-expected.txt`, `ctok-base-3c7bbb3.txt`, `fcheck-tip-expected.txt`, `shape-tip-expected.txt`, `twoarg2-tip-expected.txt`, `partwrap-tip-expected.txt`, `wrapind-tip-expected.txt`, `sites-3c7bbb3.txt` and `controls-expected.txt`. It also holds the Gate 3 row figures `files-tests-3c7bbb3.txt`, `arrow-tests-3c7bbb3.txt` and `arms-tests-3c7bbb3.txt`. The fixtures live inside `controls.pl`.

## Open questions

None. Gate 2 decided both of its decisions as recommended. D1: the A1 layout stands at the three sites where a lambda's body carries the rest of a one-line call chain (C1 section 11), and no chain is split and no §8 row is filed. D2: DoD16-DoD20 are the orchestrator's rows, with the evidence coverage.md names. No answer changed a criterion, a figure or a command. T1 has 11 criteria, T2 10, T3 12, T4 12 and T5 13: 58 in all.
