# unit-ui-test-summary-shape

Bring every out-of-form `<summary>` element in `src/DungeonMaster.App.UnitTests` and `src/DungeonMaster.App.UiTests` into dotnet-format section 9 form, words unchanged.

## Context

Base `main` at `fe3c111`. This is the App.UnitTests and App.UiTests slice of the backlog row filed by 20261210-0108-summary-shape-batch ("Bring the 581 `<summary>` elements in the four test projects ..."). `summary_shape.py census` per project root at `fe3c111` (re-run by the architect and by the orchestrator): App.UnitTests `NOTFORM=62 FILESNOTFORM=13`, App.UiTests `NOTFORM=41 FILESNOTFORM=6`, equal to discussion.md. The architect read all 103 elements. App.UnitTests holds 36 single sentences wrapped across lines, 23 multi-sentence elements with a sentence crossing a line, and 3 holding a `<para>`. App.UiTests holds 14 whose only defect is the one-space `/// ` prefix, 10 that also wrap one sentence, and 17 that also wrap several. No element needs a word changed. Contract C1 holds every target byte, figure and control with its command.

## Definition of done

- [ ] DoD1. Every `<summary>` in App.UnitTests is in section 9 form: its `summary_shape.py census` TOTAL line reads `SUMBLOCKS=116 NOTFORM=0` (from 54 and 62).
- [ ] DoD2. Every `<summary>` in App.UiTests is in section 9 form: its census TOTAL line reads `SUMBLOCKS=101 NOTFORM=0` (from 60 and 41).
- [ ] DoD3. Each of the 103 elements reads exactly its target in C1 section 3: each task's `summary_shape.py shape` output equals its `shape-T<n>-expected.txt` (the must-fire controls diff base against expected at 28 and 14 lines).
- [ ] DoD4. The 3 `<para>` blocks move into new `<remarks>` directly after their `</summary>` (D7): `grep -c '/// <remarks>'` reads 2 in `Theme/MauiConversionMatrixTests.cs` and 3 in `Theme/MauiPropertyTypeTests.cs` (1 and 1 at base), with `<para>` counts unchanged at 3 and 5.
- [ ] DoD5. The compound split across base lines 293-294 of `Theme/MauiPropertyTypeTests.cs` joins with no space (D8): `behaviour-preserving` counts 1 (0 at base).
- [ ] DoD6. Words unchanged and no non-`///` line changed: DOCW, CODE and CODEX equal the base for every one of the 418 `src` files (cols diff clean; the DOCX control prints 38).
- [ ] DoD7. Line endings and encoding preserved in the 19 edited files: CR equals LF, LONECR=0, BOM=0; LF net -107 (App.UnitTests) and -61 (App.UiTests).
- [ ] DoD8. No stray change anywhere in `src`: the tip census over `src` equals `census-expected-src.txt`, TOTAL `SUMBLOCKS=1672 NOTFORM=482 FILESNOTFORM=87` (control diff prints 40).
- [ ] DoD9. The Gate 3 figures for the backlog row are measured at the tip: DungeonMaster.Tests `NOTFORM=345 FILESNOTFORM=55`, App.Tests `NOTFORM=133 FILESNOTFORM=30`.
- [ ] DoD10. The Debug solution builds from a fresh compile (`--no-incremental`, the task's first build) with `0 Warning(s)` and `0 Error(s)`, and App.UiTests (outside the solution) builds the same way.
- [ ] DoD11. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD12. The App.UnitTests and App.UiTests documentation builds print `TOTAL LINES=176 NON1591=0` and `TOTAL LINES=48 NON1591=0`, and their must-fire control (a broken cref in each project and a dropped `</para>` in a new `<remarks>`) prints `NON1591=6` and `NON1591=2`.
- [ ] DoD13. The session changes only `///` lines of exactly the 19 owned files: `git diff --minimal --numstat fe3c111 HEAD -- src` in the worktree prints C1 section 8's 19 lines (158 added, 326 deleted), and every `+` or `-` line of the `-U0` diff is a `///` line. The orchestrator runs both commands after T3 and before its review.

## Scope

T1: the 62 App.UnitTests elements of C1 section 3.1, each re-broken at sentence boundaries with its tags on their own lines; the 3 `<para>` blocks move into new `<remarks>` (D7), and the split compound joins with no space (D8). T2: the 41 App.UiTests elements of C1 section 3.2, the same way, every summary text line taking the two-tab prefix in place of `/// `. T3 verifies the tip.

### Not in scope

- DungeonMaster.Tests (345 out-of-form summaries in 55 files) and App.Tests (133 in 30): Gate 3 rewrites the backlog row filed by 20261210-0108-summary-shape-batch to those two projects and figures (discussion D5).
- The other `///` description lines of App.UiTests that keep a one-space prefix (`<remarks>`, `<param>` and other elements' text): 245 at base, 129 after this session (C1 section 10's grep, with controls). No backlog row holds them, so Gate 3 carries a row.
- Running App.UiTests' Appium suite: it is compiled and documentation-built, and no code line changes.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are discussion.md's census figures right | Yes: 62 in 13 files and 41 in 6, per file as listed | 1 | `summary_shape.py census` at `fe3c111`, by the architect and the orchestrator |
| Why each element is out of form | WRAP-ONE 36, WRAP-MANY 23, PARA 3 (App.UnitTests); SPACE-ONLY 14, SPACE+WRAP-ONE 10, SPACE+WRAP-MANY 17 (App.UiTests); no other reason | 1 | C1 section 1.1; the architect's predictor asserted the opener, closer, trailing whitespace and terminal period of every element |
| Do sentence boundaries need judgment | No: splitting at sentence boundaries and splitting after lines ending in `.` agree on all 100 non-`<para>` elements | 1 | C1 rule R3 |
| How the App.UiTests prefix changes | `/// ` becomes `///<TAB><TAB>` on summary text lines (indentation moves, as discussion D3 allows) | 1 | `disciplines/test.md` line 413; C1 rule R5 |
| How the 3 `<para>` elements are handled | Each `<para>` block moves into a new `<remarks>` directly after `</summary>`, one sentence per line (Gate 2 decision D7, option 1) | Gate 2 | C1 rule R6 and section 9; R7 of the 20261209-1756-app-summary-docs contract |
| How the split compound joins | With no space, `behaviour-preserving` (Gate 2 decision D8, option 1) | Gate 2 | C1 rule R7 and section 9 |
| Census population equals the tracked files | Yes: the 418 paths the `src` census walks equal `git ls-tree -r --name-only fe3c111 -- src` filtered to `*.cs` | 1 | Orchestrator: sorted lists, `diff` exit 0, 418 each |
| Predicted git numstat | 19 lines, 158 added, 326 deleted, identical to C1 section 8 | 1 | Orchestrator: `git diff --no-index --minimal --numstat` over the architect's base and predicted copies, `src` source lines, `diff` exit 0 |
| Build concurrency | No two builds in one worktree; only T3 builds, after T1 and T2; T1 and T2 run Python and Edit only, in parallel | 1 | `.sir/lessons.md` lines 29 and 42; manifest `dependsOn` |
| Injected defects in the shared tree | None: every control runs on a copy in the task's scratch | 1 | C1 sections 5 and 7.2 |
| Build-warning evidence | T3's solution build runs first and with `--no-incremental` | 1 | `.sir/lessons.md` line 74 |
| Does DOCW alone prove words unchanged | No: it is blind to a lost space and to the hyphen reading, so the exact DOCX match carries it | 1 | T1 controls c and e, T2 control c (the orchestrator re-ran all 11 controls: 11 of 11 match) |
| Documentation-build reach | The App.UnitTests doc build reaches every project it compiles; NON1591 fires in both edited projects | 1 | C1 section 7.2; orchestrator re-ran both at `fe3c111`: `TOTAL LINES=176 NON1591=0`, `TOTAL LINES=48 NON1591=0` |
| App.UiTests verification | Built and documentation-built separately; its Appium tests are not run | 1 | Not in `DungeonMaster.sln`; orchestrator's probe of its csproj build, exit 0 |

## Contracts

- [C1 — section 9 form for the App.UnitTests and App.UiTests summaries, and the instruments](contracts/C1-summary-form-unit-ui.md), with `contracts/shape-T1-{base-fe3c111,expected}.txt`, `contracts/shape-T2-{base-fe3c111,expected}.txt` and `contracts/census-{base-fe3c111,expected}-src.txt`, and the reused `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py`.

## Open questions

None. Gate 2 decided D7 (the 3 `<para>` blocks move into new `<remarks>`) and D8 (`behaviour-preserving`, no space), both as drafted.
