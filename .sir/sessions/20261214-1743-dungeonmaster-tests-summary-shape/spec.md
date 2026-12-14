# dungeonmaster-tests-summary-shape

Bring every out-of-form `<summary>` in `src/DungeonMaster.Tests` and the 8 I1 `///` description lines (DungeonMaster.Tests 4, App.UiTests 4) into dotnet-format section 9 form, words unchanged.

## Context

Base `main` at `52af12f`. This takes three backlog rows whole (discussion D2): the two-sentence summary-line row filed by 20261209-1949-summary-sentences-handler-check (325 lines, all in DungeonMaster.Tests), the DungeonMaster.Tests summary row filed by 20261210-0108-summary-shape-batch (345 out-of-form summaries in 55 files), and the App.UiTests I1 row filed by 20261210-2300-app-tests-summary-shape (4 lines); and the DungeonMaster.Tests slice (4 lines) of that session's I1 row "outside App.UiTests". At base, by the frozen instruments re-run by the architect and the orchestrator: DungeonMaster.Tests `summary_shape.py census` `SUMBLOCKS=497 NOTFORM=345 FILESNOTFORM=55 MIDSENT=23`, `sentence_lines.py count` `COUNT 325` (also over `src`), `desc_shape.py census` I1 58 over `src` in 13 files. The architect read all 367 rewritten elements (345 out of form, 22 in form but holding a two-sentence line) in 62 files, and the 8 I1 lines in 5 files. 87 of the elements hold `<para>` blocks inside `<summary>`. Contract C1 holds every target byte (`C1-targets.md`), figure and control with its command. The work follows 20261210-2300-app-tests-summary-shape's shape and instruments.

## Definition of done

- [ ] DoD1. Every `<summary>` in `src/DungeonMaster.Tests` is in section 9 form: its census TOTAL line reads `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=842 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` (base SUMBLOCKS 497, NOTFORM 345, FILESNOTFORM 55, MIDSENT 23).
- [ ] DoD2. No two-sentence summary text line is left: `sentence_lines.py count` prints exactly `COUNT 0` over `src/DungeonMaster.Tests` and over `src` (325 at base), and over a copy of each task's files (68, 52, 56, 63, 38, 48 at base).
- [ ] DoD3. The 8 I1 lines are in form: `desc_shape.py` I1 and `i1.awk` read 0 in each of the 5 files (2, 1, 1, 3, 1 at base), in the worktree and at the committed tip; `desc_shape.py census` over `src/DungeonMaster.App.UiTests` reads `I1=0` (4), and over `src` `I1=50` (58), the `i1.awk` second count 50 (58).
- [ ] DoD4. Every rewritten element and I1 site reads exactly its target in `C1-targets.md`: each task's `summary_shape.py shape` output equals its `shape-T<n>-expected.txt` (and `shape-T6-ui-expected.txt`), and each `desc_shape.py shape` I1 output its `desc-*-expected.txt` (must-fire controls diff base against expected at 10, 20, 14, 12, 28, 52, 4, and 4, 6, 6 lines).
- [ ] DoD5. Block content leaves `<summary>` without loss (Gate 2 decision D8): per file, `<para>` and `</para>` counts unchanged and `<remarks>`/`</remarks>` rising by that file's new `<remarks>` (86 across the 64 files), as C1 section 4.3's table gives.
- [ ] DoD6. Words unchanged and no non-`///` line changed: per task, DOCW, CODE and CODEX equal the base file's; over all 418 `src` files, path, LONECR, BOM, CODE, CODEX and DOCW equal the base census (cols diff exit 0; the DOCX control prints 128).
- [ ] DoD7. Line endings and encoding preserved in the 64 edited files: CR equals LF, LONECR=0, BOM=0; LF per file as C1 section 4.2 gives (net -136, -126, -90, -68, -77, -38 and +4).
- [ ] DoD8. No stray change in `src`: the tip census over `src` equals `census-expected-src.txt`, TOTAL `SUMBLOCKS=2150 NOTFORM=4 FILESNOTFORM=2 MIDSENT=0 XMLBAD=0` (the 4 being the `Migrations/` summaries; control diff 130).
- [ ] DoD9. The description-line figures Gate 3 needs are measured at the tip: `desc_shape.py census` over `src/DungeonMaster.Tests` `TOTAL FILES=139 ONESPACE=0 I1=0 DESC=1076 DTAB=102 DEND=372 DMID=139 FILESOUT=29` and over `src` `TOTAL FILES=418 ONESPACE=0 I1=50 DESC=3276 DTAB=196 DEND=1238 DMID=454 FILESOUT=133`.
- [ ] DoD10. The Debug solution builds from a fresh compile (`--no-incremental`, T7's first build) with `0 Warning(s)` and `0 Error(s)`, and App.UiTests (outside the solution) builds the same way.
- [ ] DoD11. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD12. The DungeonMaster.Tests and App.UiTests documentation builds print `TOTAL LINES=1042 NON1591=0` and `TOTAL LINES=48 NON1591=0`, and their must-fire controls print `NON1591=8` and `NON1591=2`.
- [ ] DoD13. The session changes only `///` lines of exactly the 64 owned files: `git diff --minimal --numstat 52af12f HEAD -- src` in the worktree prints the 64 lines of `numstat-expected.txt` (1106 added, 1637 deleted), and every `+` or `-` line of the `-U0` diff is a `///` line. The orchestrator runs both, and T7 criterion 23's `git show` reads, after T7 and before its review.

## Scope

T1-T4: the rewritten elements of `src/DungeonMaster.Tests/App/Theme` (248 out of form, and those holding a two-sentence line; 24 files, split 4, 9, 6, 5), T3 also rebuilding ThemeHygieneTests.cs's two I1 table lines. T5: the 13 App files outside Theme. T6: the 25 AppCore, Application, Domain and Infrastructure files, plus the 6 I1 lines in two Infrastructure files and `src/DungeonMaster.App.UiTests/AppSession.cs` and `UiaFocus.cs`. Each element re-broken one sentence per two-tab line; `<para>` blocks move from `<summary>` into a `<remarks>` directly after it (D8). T1-T6 run Python and `Edit` only, in parallel. T7 verifies the tip and runs every build.

### Not in scope

- The 4 `Migrations/` summaries (tip `src` NOTFORM 4): the Migrations backlog row filed by 20261210-0108-summary-shape-batch holds them, unchanged by this session.
- The other 50 I1 lines (App.Core 3, App.UnitTests 9, Infrastructure `Migrations/` 38): Gate 3 trims the I1 row "outside App.UiTests" filed by 20261210-2300-app-tests-summary-shape to them (discussion D4 and D6).
- Description lines outside `<summary>` (existing `<remarks>`, `<param>`, `<returns>` text, and the text D8 moves into new `<remarks>`): the description-line row filed by 20261210-2300-app-tests-summary-shape holds them and stays open; Gate 3 restates its DungeonMaster.Tests and `src` figures from DoD9 (D8).
- Running App.UiTests' Appium suite: it is compiled and documentation-built, and no code line changes.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are discussion.md's base figures right | Yes: DungeonMaster.Tests NOTFORM 345 in 55 files, MIDSENT 23, two-sentence count 325, I1 58 in 13 files over `src`, the 8 in scope | 1 | `summary_shape.py census`, `sentence_lines.py count`, `desc_shape.py census` and `i1.awk` re-run at `52af12f` by the architect and the orchestrator |
| Which elements are rewritten | The 345 NOTFORM plus the 22 in-form-shaped elements holding a two-sentence line: 367 in 62 files, holding all 325 two-sentence lines | 1 | C1 rule R5 |
| Where moved blocks go when a `<remarks>` already follows `</summary>` (C1 D9, 3 elements) | First inside that `<remarks>`, directly after its opener, its own lines keeping their bytes; never a second `<remarks>` on one member | 1 | C1 rule R6 and section 9 D9, option 1; DOCW unchanged (measured) |
| What happens to a sentence ending in a colon (C1 D10, 5 sites) | It keeps its colon (discussion D3 forbids a punctuation change); where it would end a summary it moves with what it introduces into the `<remarks>` | Discussion D3 | C1 rule R9; 20261210-2300-app-tests-summary-shape D10 |
| Boundaries R3's regex misses (C1 D13: `.</b> ` x3, `. contracts/` x2, all in moved `<para>` text) | Broken there too, one sentence per line (rule 411) | 1 | C1 rule R11; a four-pattern scan of all 367 elements found exactly these five |
| How a period-ended fragment is broken (C1 D14, the 18 sites its section 9 lists, such as `Anti-vacuity.`, `MASTER-109.`) | On its own line, as R3 gives; joining it would raise MIDSENT and the two-sentence count | 1 | C1 rule R8; 20261210-2300-app-tests-summary-shape D9 |
| Prefix of moved text whose base indent is not two tabs (C1 D15: three-tab `<para>` text in 3 Infrastructure files, D12's five-tab `<description>` text) | Exactly two tabs (rule 408); `desc_shape.py` DTAB=0 on the three files | 1 | C1 rule R6, section 4.4 |
| Words unchanged and the writing route | `Edit` only; no doc line of the 64 files holds a backslash-u escape and none a lone CR; non-ASCII text (em dash, ellipsis, arrow, section sign, en dash) kept | 1 | C1 rule W1; `.sir/lessons.md` lines 20 and 68 |
| Census population equals the tracked files | Yes: `summary_shape.py census` over the worktree's `src` equals `census-base-52af12f-src.txt` (diff exit 0), also after the probe builds, since it skips `bin` and `obj` | 1 | Orchestrator, at `52af12f` |
| Do the frozen controls fire as written | Yes: all 38 controls (a-f per task, g for T3 and T6) re-run by the orchestrator on the architect's predicted copy print exactly their table rows, which the criteria quote; the same checker against the base copy failed all 38 | 1 | Orchestrator, C1 section 5 |
| Predicted git numstat | 64 lines, 1106 added, 1637 deleted, equal to `numstat-expected.txt`, no `+`/`-` line outside `///` | 1 | Orchestrator: `git diff --no-index --minimal --numstat` and `-U0` per owned file, worktree against predicted copy |
| Build concurrency | No two builds in one worktree; only T7 builds, after T1-T6; T1-T6 run Python and `Edit` only, in parallel | 1 | C1 section 7.3; `.sir/lessons.md` lines 29 and 74; manifest `dependsOn` |
| Injected defects in the shared tree | None: every control and must-fire edit runs on a copy in the task's scratch | 1 | C1 sections 5 and 7.2 |
| Build-warning evidence | T7's solution build runs first and with `--no-incremental` | 1 | `.sir/lessons.md` line 74 |
| Suite totals | DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152 | 1 | Orchestrator's probe and T7 criteria 13-15 run as written in the worktree at `52af12f` |
| Documentation-build figures | DungeonMaster.Tests `TOTAL LINES=1042 NON1591=0`, App.UiTests `TOTAL LINES=48 NON1591=0`, with the `EXIT=` line the criteria append | 1 | Orchestrator ran T7 criteria 17 and 18 as written at `52af12f`; architect on base and predicted copies |
| Who runs the git evidence (DoD13, T7 criteria 21-23) | The orchestrator, after T7 and before its review, handing the output to the reviewer; `git show <ref>:<path>` carries `MSYS_NO_PATHCONV=1` | 1 | `.sir/lessons.md` line 49; 20261210-2300-app-tests-summary-shape D13; sir-shell rule 9 |

## Contracts

- [C1 — section 9 form for the DungeonMaster.Tests summaries and the eight I1 lines, and the instruments](contracts/C1-dmtests-summary-form.md), with `contracts/C1-targets.md`, `contracts/shape-T{1..6,6-ui}-{base-52af12f,expected}.txt`, `contracts/desc-T{3,6,6-ui}-{base-52af12f,expected}.txt`, `contracts/census-{base-52af12f,expected}-src.txt`, `contracts/numstat-expected.txt` and `contracts/i1.awk`, and the reused `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py`, `../20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py` and `../20261210-2300-app-tests-summary-shape/contracts/desc_shape.py`.

## Open questions

None. Gate 2 decided D8 (the 87 `<para>` blocks move into a `<remarks>` after `</summary>`, and Gate 3 restates the description-line row's figures), D11 (`App/Theme/ThemeHygieneTests.cs:95-114` split, table lines at two tabs) and D12 (`Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs:12-64` moved from line 16, text at two tabs), each as drafted.
