# app-tests-summary-shape

Bring every out-of-form `<summary>` in `src/DungeonMaster.App.Tests` and the 129 one-space `///` description lines in `src/DungeonMaster.App.UiTests` into dotnet-format section 9 form, words unchanged.

## Context

Base `main` at `02972d6`. This takes the App.Tests slices of `.sir/backlog.md` lines 41 and 43 (rows filed by 20261209-1949-summary-sentences-handler-check and 20261210-0108-summary-shape-batch) and the whole of line 44 (filed by 20261210-1842-unit-ui-test-summary-shape), per discussion D2. At base, by the frozen instruments re-run by the architect and the orchestrator: App.Tests `summary_shape.py census` `NOTFORM=133 FILESNOTFORM=30 MIDSENT=8`, `sentence_lines.py count` `COUNT 56`; App.UiTests line 44's `git grep` 129 lines. The architect read all 141 App.Tests elements (WRAP-ONE 86, WRAP-MANY 46, MIDSENT-ONLY 8, PARA 1) and the 36 App.UiTests segments that hold the 129 lines. No element needs a word changed. Contract C1 holds every target byte, figure and control with its command; `desc_shape.py`, new in C1, measures description lines outside `<summary>`. The work follows 20261210-1842-unit-ui-test-summary-shape's shape and instruments.

## Definition of done

- [ ] DoD1. Every `<summary>` in App.Tests is in section 9 form: its `summary_shape.py census` TOTAL line reads `SUMBLOCKS=239 NOTFORM=0 MIDSENT=0 XMLBAD=0` (from 106, 133 and 8).
- [ ] DoD2. No two-sentence summary text line is left in App.Tests: `sentence_lines.py count` prints `COUNT 0` (56 at base), and `COUNT 325` over `src` (381).
- [ ] DoD3. No one-space description line is left in App.UiTests: line 44's own `git grep` prints 0 at the tip (129 at base), and `desc_shape.py census` reads `ONESPACE=0 I1=4 DESC=149 DTAB=4 DEND=4 DMID=1` (the 4 being the I1 lines routed below, and R9's colon).
- [ ] DoD4. Each rewritten element and segment reads exactly its target in C1 section 3: each task's `summary_shape.py shape` output equals its `shape-T<n>-expected.txt`, and T3's `desc_shape.py shape` output equals `desc-T3-expected.txt` (must-fire controls diff base against expected at 32, 36, 12 and 14 lines).
- [ ] DoD5. The two `<para>` blocks of `Graphics/FloorMapDrawableExecutionTests.cs` move into a new `<remarks>` directly after `</summary>` (D8): `/// <remarks>` counts 1 there (0 at base), `<para>` stays 2.
- [ ] DoD6. Words unchanged and no non-`///` line changed: LONECR, BOM, CODE, CODEX and DOCW equal the base for every one of the 418 `src` files (cols diff clean; the DOCX control prints 76).
- [ ] DoD7. Line endings and encoding preserved in the 38 edited files: CR equals LF, LONECR=0, BOM=0; LF net -68 (T1), -77 (T2) and -58 (T3).
- [ ] DoD8. No stray change anywhere in `src`: the tip census over `src` equals `census-expected-src.txt`, TOTAL `SUMBLOCKS=1805 NOTFORM=349 FILESNOTFORM=57 MIDSENT=23` (control diff prints 78).
- [ ] DoD9. The Gate 3 figures for lines 41 and 43 are measured at the tip: DungeonMaster.Tests `NOTFORM=345 FILESNOTFORM=55` and `COUNT 325`.
- [ ] DoD10. The Debug solution builds from a fresh compile (`--no-incremental`, the verify task's first build) with `0 Warning(s)` and `0 Error(s)`, and App.UiTests (outside the solution) builds the same way.
- [ ] DoD11. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD12. The App.Tests and App.UiTests documentation builds print `TOTAL LINES=130 NON1591=0` and `TOTAL LINES=48 NON1591=0`, and their must-fire controls print `NON1591=6` and `NON1591=2`.
- [ ] DoD13. The session changes only `///` lines of exactly the 38 owned files: `git diff --minimal --numstat 02972d6 HEAD -- src` in the worktree prints C1 section 8's 38 lines (284 added, 487 deleted), and every `+` or `-` line of the `-U0` diff is a `///` line. The orchestrator runs both, and line 44's `git grep` at the tip, after T4 and before its review.

## Scope

T1: the 79 App.Tests elements in Behaviors, Converters and Graphics (15 files), re-broken one sentence per two-tab line, the `<para>` blocks of one element moving into a new `<remarks>` (D8). T2: the 62 elements in Hosting, Interop and Views (17 files), the same way. T3: the 36 App.UiTests segments (6 files) that hold line 44's 129 lines, each rebuilt one sentence per two-tab line, tag-only lines untouched (D11). T4 verifies the tip.

### Not in scope

- DungeonMaster.Tests (345 out-of-form summaries in 55 files; 325 two-sentence summary lines): Gate 3 rewrites `.sir/backlog.md` line 41 to DungeonMaster.Tests 325 and line 43 to DungeonMaster.Tests 345 in 55 files, and removes line 44 (discussion D2 and D6).
- The 4 App.UiTests I1 lines in 3 elements that hold none of line 44's 129 (`AppSession.cs` 142 and 144-145, `UiaFocus.cs` 41 at `02972d6`; discussion D4): Gate 3 carries a row.
- The I1 population elsewhere in `src` (198 lines in 17 files at base by the I1 program; 58 lines in 13 files after this session): no backlog row holds it, so Gate 3 carries a row.
- Description lines outside `<summary>` elsewhere in `src` that wrap a sentence or hold two (`desc_shape.py census` over `src` after this session: `DESC=2949 DTAB=202 DEND=1233 DMID=455` in 133 files, an upper bound): no backlog row holds them, so Gate 3 carries a row.
- Running App.UiTests' Appium suite: it is compiled and documentation-built, and no code line changes.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are discussion.md's base figures right | Yes: App.Tests NOTFORM 133 in 30 files, MIDSENT 8, line-41 count 56; App.UiTests 129 lines in 6 files | 1 | `summary_shape.py census`, `sentence_lines.py count` and line 44's `git grep` at `02972d6`, by the architect and the orchestrator |
| Which App.Tests elements are rewritten | The 133 NOTFORM plus the 8 in-form-shaped elements holding a two-sentence line: 141 in 32 files, holding all 56 line-41 lines | 1 | C1 rule R5; `Views/KeyChordTests.cs` and `Views/ZoomLevelGuardTests.cs` join the 30 files |
| Which App.UiTests lines are rewritten | Every segment of description lines outside `<summary>` that holds one of the 129, rebuilt whole: 36 segments in 26 elements, 140 I1 lines (the 129 and 11 that start with an inline tag and continue their sentences) | 1 | C1 rule R7 and section 2.5 |
| Does the I1 figure for App.UiTests equal the 129 (discussion D4) | No: 144. 11 of the 15 extra lines are rewritten inside R7's segments; the other 4, in 3 elements holding none of the 129, stay, and Gate 3 carries a row (C1's D12, option 1, as D4 directs) | 1 | C1 section 2.5: `comm -23` of the two sorted lists printed nothing; `desc_shape.py` I1 agrees with the I1 awk program |
| How a period-ended lead-in is broken (`MASTER-160.`, `UNITS.` and two more) | On its own line, as the boundary regex every count shares gives (C1's D9, option 1); joining it to the next sentence would leave line 41's count at 1 and fail lines 41 and 44 | 1 | C1 rule R8; T3 control f |
| What happens to the one sentence ending in a colon before a list | It keeps its colon (C1's D10, option 1); a period would change punctuation, which discussion D3 forbids | Discussion D3 | C1 rule R9; the line is DEND's fourth at the tip |
| Do sentence boundaries need judgment | No: every rewritten text was checked for abbreviations and short line-final tokens; no period inside a sentence is a boundary | 1 | C1 rule R3 |
| Words unchanged and the writing route | `Edit` only; no base doc line holds a backslash-u escape and no file a lone CR; non-ASCII text (25 em dashes, one section sign) is kept | 1 | C1 rule W1; `.sir/lessons.md` lines 20 and 68 |
| Census population equals the tracked files | Yes: `summary_shape.py census` over the worktree's `src` equals the frozen base file (`diff` exit 0), and it skips `bin` and `obj` (it still equals it after the probe build) | 1 | Orchestrator, at `02972d6` |
| Predicted git numstat | 38 lines, 284 added, 487 deleted, identical to C1 section 8; the predicted diff changes 771 lines, none outside `///` | 1 | Orchestrator: `git diff --no-index --minimal --numstat` and `-U0` per owned file over the architect's base and predicted copies; control line counted 1 |
| Build concurrency | No two builds in one worktree; only T4 builds, after T1-T3; T1-T3 run Python and Edit only, in parallel | 1 | `.sir/lessons.md` lines 29 and 74; manifest `dependsOn` |
| Injected defects in the shared tree | None: every control and must-fire edit runs on a copy in the task's scratch | 1 | C1 sections 5 and 7.2 |
| Build-warning evidence | T4's solution build runs first and with `--no-incremental` | 1 | `.sir/lessons.md` line 74 |
| Suite totals | DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152 | 1 | Orchestrator's probe `dotnet test` in the worktree at `02972d6` |
| Documentation-build figures | App.Tests `TOTAL LINES=130 NON1591=0`, App.UiTests `TOTAL LINES=48 NON1591=0` | 1 | Orchestrator re-ran both criteria commands in the worktree at `02972d6`; architect on base and predicted copies |

## Contracts

- [C1 — section 9 form for the App.Tests summaries and the App.UiTests description lines, and the instruments](contracts/C1-summary-desc-form.md), with `contracts/desc_shape.py`, `contracts/shape-T{1,2,3}-{base-02972d6,expected}.txt`, `contracts/desc-T3-{base-02972d6,expected}.txt` and `contracts/census-{base-02972d6,expected}-src.txt`, and the reused `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py` and `../20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py`.

## Open questions

None. Gate 2 decided D8 (the two `<para>` blocks move into a new `<remarks>`), D11 (App.UiTests tag-only lines keep their one-space bytes) and D13 (the orchestrator fills DoD13 from git after T4), each as drafted.
