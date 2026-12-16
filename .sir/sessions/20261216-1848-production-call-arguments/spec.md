# production-call-arguments

Put each argument of every one-line call or object construction with two or more arguments in the five production projects on its own line (dotnet-format section 3), with the section 5 blank line after each statement that then spans lines, changing no token, as the first slice of the call-site wrapping backlog row (filed by 20261207-1958-test-hygiene-follow-ups).

## Context

Base `main` at `ecf933b`. The population is the 210 `.cs` files of Domain, Application, Infrastructure, App.Core and App outside `obj/`, `bin/` and `Migrations/` (`contracts/files-T7.txt`). The discussion's census TWOARG prints 310 lines there (one per call, 303 distinct source lines, 49 files), re-run by the orchestrator in the worktree. This session's corrected census TWOARG2 (C1 section 2) drops the 4 `async` lambda parameter lists and prints 306. Three of those stay on one line (K2, K3 below), so 303 census calls in 47 files are wrapped: 707 argument lines, 46 `=>` bodies moved to their own line, 82 blank lines, 835 lines in all (`contracts/sites-ecf933b.txt` lists every site). The work is layout only and is proven per file by a token hash that must equal the base (`ctok.pl`), by byte facts with predicted line counts (`fcheck.pl`), and by two layout censuses the build cannot replace (`ctok.pl partwrap` and `wrapind`; the build does not check argument indentation, C1 section 3). The architect applied the rules to a scratch copy of all 47 files: it built clean and passed 238, 1065 and 152 tests (C1 section 9.3). Discussion D9's premise that this machine does not build `Platforms/MacCatalyst/Program.cs` is false: the solution build compiles `net10.0-maccatalyst` here (`DungeonMaster.App.csproj` line 9; the probe build log names `bin\Debug\net10.0-maccatalyst\maccatalyst-x64\DungeonMaster.App.dll`), so that file is build-checked too.

## Definition of done

- [ ] DoD1. T1's 16 Domain and App.Core files are in form: `prove.pl` over `files-T1.txt` prints `TOTAL PASS=5 FAIL=0`, at 97 more lines than at `ecf933b` (89 argument lines, 4 arrow moves, 4 blank lines).
- [ ] DoD2. T2's `DungeonDetailPage.xaml.cs` is in form: `TOTAL PASS=5 FAIL=0`, 165 more lines (135, 0, 30), and the four `async` lambda parameter lists (K1) still open and close on one line.
- [ ] DoD3. T3's `Graphics/FloorMapDrawable.cs` and `Controls/BookmarkTabShape.cs` are in form: `TOTAL PASS=5 FAIL=0`, 183 more lines (162, 0, 21).
- [ ] DoD4. T4's 9 App control files are in form: `TOTAL PASS=5 FAIL=0`, 199 more lines (157, 34, 8).
- [ ] DoD5. T5's 6 `Views/DungeonDetailPage` files other than the page are in form: `TOTAL PASS=5 FAIL=0`, 113 more lines (92, 7, 14).
- [ ] DoD6. T6's 13 remaining App files are in form: `TOTAL PASS=5 FAIL=0`, 78 more lines (72, 1, 5).
- [ ] DoD7. No token changes in any of the 210 files: every `ctok.pl hash` line equals `contracts/ctok-base-ecf933b.txt`.
- [ ] DoD8. Bytes kept in all 210 files: each `fcheck.pl` line equals `contracts/fcheck-tip-expected.txt` (CR = LF = CRLF, `loneCR=0`, `BOM=no`, `SPACELED=0`, the base whitespace-free hash, the predicted LF and blank counts; the 163 unedited files unchanged).
- [ ] DoD9. At the tip TWOARG2 over the 210 files prints exactly the three kept lines: `DependencyInjection.cs` 158 and 179 (K2) and `DungeonWriteRepository.cs` 52 (K3).
- [ ] DoD10. The instruments can fail: `controls.pl` output equals `contracts/controls-expected.txt` (token-hash controls ct1-ct4 DIFFER, cp1-cp2 EQUAL), and each editing task's run on an unedited copy prints `TOTAL PASS=3 FAIL=2`.
- [ ] DoD11. No `DungeonMaster.App.exe` runs before the first build; the Debug solution builds from a fresh compile (`--no-incremental`, the first build after the edits) with `0 Warning(s)` and `0 Error(s)`, including `net10.0-maccatalyst`.
- [ ] DoD12. Every suite passes with unchanged totals: App.UnitTests 238, DungeonMaster.Tests 1065, App.Tests 152.
- [ ] DoD13. The population is still the 210 files of `files-T7.txt`.
- [ ] DoD14. At the tip `ctok.pl partwrap` prints exactly the 5 partly wrapped calls of `contracts/partwrap-tip-expected.txt` and `ctok.pl wrapind` exactly the 2 pre-existing lines of `contracts/wrapind-tip-expected.txt`.
- [ ] DoD15. Only the 47 files of `files-T1.txt` to `files-T6.txt` change, each in its own task's commit (git evidence, the orchestrator's).
- [ ] DoD16. Gate 3 carries one backlog row for the layout gaps this session leaves: the 5 partly wrapped calls, the 2 pre-existing `wrapind` lines, and one-line `=>` bodies outside the census sites (section 7, not measured), with T7's `partwrap.log` and `wrapind.log` as its figures.
- [ ] DoD17. Gate 3 trims the call-site wrapping backlog row to the four test projects and restates its figures at the tip with TWOARG2 per project (at `ecf933b`: DungeonMaster.Tests 1046 in 93 files, App.Tests 385 in 28, App.UnitTests 89 in 9, App.UiTests 59 in 8; 1579 in 138), after grepping `.sir/backlog.md` for rows that borrow its terms by position or subject, CRLF kept.
- [ ] DoD18. The kept lines K1-K3 are recorded in this spec with file, base line and reason (Scope).

## Scope

T1-T6 edit their disjoint file sets in parallel with `Edit`, never build and never run git, following C1 section 1: L1 (the `(` ends its line; one argument per line one tab deeper; the last argument carries the `)` and everything after it, R-TAIL), L2 (nested census calls wrap relative to the line they land on), L3 (a one-argument outer call stays inline and its inner call's arguments go one tab deeper), R-ARROW (a `=>` whose body holds the call ends its line; the body starts one tab deeper; block bodies are not moved) and B1 (one blank line after a simple statement in a block that now spans lines, when the next line is neither blank nor `}`; not between member declarations nor after a compound-statement header). Each task proves its files with `prove.pl` before and after its edits. T7 verifies the tip after all six. The orchestrator runs the git evidence after T7 and before its review, and makes the two backlog edits at Gate 3.

Kept on one line (base lines by `sed -n` at `ecf933b`):

- K1 `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` 148, 188, 217, 2155: `+= async (_, _) =>` and `+= async (_, dir) =>` are lambda parameter lists, not calls (discussion D3); TWOARG2 does not report them.
- K2 `src/DungeonMaster.Application/DependencyInjection.cs` 158, 179: `string.Join` inside an interpolation hole; wrapping would put line breaks inside the hole (discussion D4).
- K3 `src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonWriteRepository.cs` 52: `FindAsync([id], cancellationToken).ConfigureAwait(false)`; `ConfigureAwaitDisciplineTests.ScopedFiles_EveryAwait_IsConfiguredFalse` requires every Infrastructure line holding `await ` to hold `.ConfigureAwait(false)` (`src/DungeonMaster.Tests/Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` lines 51-73), and wrapping the call fails it (architect's sample run, C1 section 9.3). Kept by Gate 2 D1.

### Not in scope

- The four test projects (1579 TWOARG2 lines in 138 files at `ecf933b`): they stay in the call-site wrapping backlog row, which Gate 3 trims to them (DoD17).
- The 5 partly wrapped calls, the 2 pre-existing `wrapind` lines and one-line `=>` bodies outside the census sites: Gate 3 carries a row (DoD16).
- Building `src/DungeonMaster.App.UiTests`: none of its files change and it is outside the solution; nothing is deferred.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are the discussion's base figures right | Yes: TWOARG prints 310 lines in 49 files over the five projects (303 distinct source lines) | 1 | Orchestrator's run in the worktree at `ecf933b`; the architect's equal run (C1 section 2.2) |
| What does the corrected census print, and does it still fire on calls | TWOARG2 prints 306 at base, the difference from TWOARG being exactly K1; its fixture prints the old five lines plus two new must-print lines and keeps three `async` lists silent | 1 | C1 section 2.1; `controls-expected.txt` `== TWOARG2` block, reproduced by the orchestrator (`diff` empty) |
| Are K2 the only calls inside an interpolation hole | Yes: of the 16 census lines holding a `"`, only these two | 1 | C1 rule K2 (each read); discussion Context |
| Can `DungeonWriteRepository.cs` 52 be wrapped | Not without failing the await guard test | 1 | `ConfigureAwaitDisciplineTests.cs` lines 51-73; C1 section 9.3. Asked at Gate 2 (D1) |
| Does this machine build `Platforms/MacCatalyst/Program.cs` | Yes, it compiles `net10.0-maccatalyst`; discussion D9 said no | 1 | `DungeonMaster.App.csproj` line 9; the orchestrator's probe build log; an injected IDE0055 there failed the architect's build (C1 section 3) |
| Does the build check argument indentation | No: a dedented argument built clean, so `ctok.pl wrapind` checks it | 1 | C1 section 3 |
| Layout of a wrapped call, nested calls, one-argument outer calls and tails | C1 rules L1, L2, L3, R-TAIL | 1 | `disciplines/backend.md` lines 174-197 (section 3); precedents `AreaOutlineGeometry.cs` 49, `DungeonDetailPage.xaml.cs` 2608 |
| Does a `=>` body holding the call move to its own line | Yes, 46 moves (R-ARROW) | 1 | `disciplines/backend.md` lines 335-362 (section 7). Asked at Gate 2 (D2) |
| Where do blank lines go | After simple statements in blocks only, 82 (B1) | 1 | `disciplines/backend.md` lines 227-274 (section 5, "Within Method Bodies"). Asked at Gate 2 (D2) |
| Are the predicted line counts the rules' own, not the transformer's | Yes: for every one of the 210 files, tip LF minus base LF equals its arguments plus arrow moves plus blank lines, and tip minus base blank lines equals its blank lines | 1 | Orchestrator's independent check of `fcheck-tip-expected.txt` against `twoarg2-base-ecf933b.txt` and `sites-ecf933b.txt`: 47 files change, 0 mismatches, totals 707, 46, 82 |
| How are partly wrapped calls found, and how many are there | `ctok.pl partwrap`, fixture in `controls-expected.txt`: 5 lines in 3 App files at base | 1 | C1 section 4.3; reproduced in the orchestrator's T7 base run |
| Byte state at base | All 210 files CRLF, `loneCR=0`, `BOM=no`, no space-led line | 1 | C1 section 5; orchestrator's `fcheck.pl` run |
| How the files are split | Six editing tasks, ownership disjoint (16, 1, 2, 9, 6, 13 files = 47), each `owns` equal to its `files-T<n>.txt`, every path an existing file | 1 | Orchestrator: pairwise duplicates 0; `owns` compared with each list |
| Build concurrency and injections | No two builds at once (shared `obj`/`bin`); T1-T6 run no `dotnet` and inject only into scratch copies; T7 builds after all six | 1 | C1 section 9.4; `.sir/lessons.md` line 29 |
| Do the frozen criteria run as written | Yes: at `ecf933b` the controls `diff` prints nothing, each task's pre-edit run prints `TOTAL PASS=3 FAIL=2`, T7's `tasklist` log is two lines, its population `diff` prints nothing, T2 criterion 11 prints 4 (and 1 on a wrapped copy) | 1 | Orchestrator's runs of the criterion commands, copied from manifest.json |
| Agents and models | T1-T7 `sir-backend-engineer` (backend: the formatting rules are composed there), on opus; sir-git on haiku, handed each file's owning project and the 72-column body wrap | Discussion D10 | manifest.json; `.sir/lessons.md` lines 31 and 82 |

## Contracts

- [C1 — layout rules, instruments and frozen data](contracts/C1-measurement.md), with `contracts/files-T1.txt` to `files-T7.txt`, `twoarg2-base-ecf933b.txt`, `twoarg2-tip-expected.txt`, `ctok-base-ecf933b.txt`, `fcheck-tip-expected.txt`, `partwrap-tip-expected.txt`, `wrapind-tip-expected.txt`, `sites-ecf933b.txt`, `controls-expected.txt` and the fixtures `fx-*.cs` and `fx-*.txt`.

## Open questions

None. Gate 2 decided D1 (K3 stays on one line), D2 (R-ARROW and B1 as drafted) and D3 (the orchestrator's rows DoD15-DoD18 as drafted), each as recommended. No answer changed a criterion, a figure or a command. T1 10, T2 11, T3 10, T4 10, T5 10, T6 10, T7 11: 72 criteria in all.
