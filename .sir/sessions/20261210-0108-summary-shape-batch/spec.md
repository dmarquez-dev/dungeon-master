# summary-shape-batch

Clear the next slice of the dotnet-format section 9 summary-shape backlog, words unchanged: every out-of-form `<summary>` in production code outside the generated migrations into section 9 form, and each two-sentence `<summary>` text line in App.UnitTests and App.UiTests split one sentence per line.

## Context

Base `main` at `19bee2d`. Backlog row "Bring the 21 `<summary>` elements in `src/DungeonMaster.App.Core` (20, in 7 files) and `src/DungeonMaster.Application` (1)..." (filed by 20261209-2129-production-summary-sentences) and the App.UnitTests and App.UiTests slices of row "Put each sentence of the 450 two-sentence `<summary>` text lines in the four test projects..." (filed by 20261209-1949-summary-sentences-handler-check). `summary_shape.py census` per project root at `19bee2d` (re-run by the orchestrator): App.Core `NOTFORM=20 FILESNOTFORM=7`, Application `NOTFORM=1`, Infrastructure `NOTFORM=5 FILESNOTFORM=3`, App and Domain 0. Infrastructure's 5 is 1 hand-written summary (`Persistence/Repositories/DungeonReadRepository.cs`) plus 4 in two generated migration files (space-indented, BOM, the two at line 7 holding `<para>` blocks inside `<summary>`), which the discussion's census could not see; the discussion's "Infrastructure 1" is corrected to that split here. All 22 production elements in scope are out of form for one reason, a single sentence wrapped across lines, so each is fixed by joining its lines with one space. `sentence_lines.py count`: App.UnitTests 33 lines in 8 files, App.UiTests 36 in 4, `src` 450. Contract C1 holds every target byte, figure and control with its command.

## Definition of done

- [ ] DoD1. Every `<summary>` in `src/DungeonMaster.App.Core` and `src/DungeonMaster.Application` is in section 9 form: each project's `summary_shape.py census` TOTAL line reads `NOTFORM=0` (App.Core `SUMBLOCKS=117`, Application `SUMBLOCKS=146`).
- [ ] DoD2. Every `<summary>` in `src/DungeonMaster.Infrastructure` outside `Migrations/` is in section 9 form, and the 4 migration summaries are untouched: Infrastructure's census TOTAL reads `SUMBLOCKS=23 NOTFORM=4 FILESNOTFORM=2`, the two non-TOTAL lines with NOTFORM above 0 being the two migration files.
- [ ] DoD3. No `<summary>` text line in `src/DungeonMaster.App.UnitTests` or `src/DungeonMaster.App.UiTests` holds two sentences: `sentence_lines.py count` prints `COUNT 0` for each project root.
- [ ] DoD4. Each of the 22 production elements and 69 test lines reads exactly its target bytes in C1 section 3 (each task's `summary_shape.py shape` output equals its `shape-T<n>-expected.txt`).
- [ ] DoD5. No other summary in App.UnitTests or App.UiTests is reshaped (D4 of discussion.md): their census TOTAL lines keep SUMBLOCKS and NOTFORM at base (54/62 and 60/41), only MIDSENT moving to 0.
- [ ] DoD6. Words, punctuation and inline tags unchanged, and no non-`///` line changed, in any of the 418 `src` files: path, LONECR, BOM, CODE, CODEX and DOCW of the tip census equal the base census for every file.
- [ ] DoD7. Line endings and encoding preserved in the 21 edited files: CR equals LF, LONECR=0, BOM=0.
- [ ] DoD8. No stray change anywhere in `src`: the tip `summary_shape.py census` over `src` equals `census-expected-src.txt`.
- [ ] DoD9. Backlog row 41's remainder is the two projects it keeps: `sentence_lines.py count` over `src` ends `COUNT 381`, 325 lines under `DungeonMaster.Tests/` and 56 under `DungeonMaster.App.Tests/`.
- [ ] DoD10. The Debug solution builds from a fresh compile (`--no-incremental`, the task's first build) with `0 Warning(s)` and `0 Error(s)`, and App.UiTests (outside the solution) builds the same way.
- [ ] DoD11. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD12. The documentation builds of App.UnitTests (reaching Domain, Application, App.Core, Infrastructure, App on net10.0) and App.UiTests print `TOTAL LINES=176 NON1591=0` and `TOTAL LINES=48 NON1591=0`, and their must-fire control, five broken doc references across the five edited projects, prints `NON1591=10` and `NON1591=2`.
- [ ] DoD13. The session changes only `///` lines of exactly the 21 owned files: `git diff --minimal --numstat 19bee2d HEAD -- src` in the worktree prints C1 section 8's 21 lines (160 added, 114 deleted), and every `+` or `-` line of the `-U0` diff is a `///` line; run by the orchestrator after T5, before its review.

## Scope

Production (T1, T2): the 22 out-of-form summaries of C1 section 3.1, each wrapped sentence joined onto one line. Test projects (T3, T4): the 69 two-sentence lines of C1 section 3.2, each split at its sentence boundary, each piece keeping the hit line's own prefix. T5 verifies the tip.

### Not in scope

- The 4 summaries in `src/DungeonMaster.Infrastructure/Migrations` (generated code, space-indented; two hold `<para>` inside `<summary>`): left as they are by Gate 2 decision D8; Gate 3 carries them to `.sir/backlog.md` as a new row.
- Out-of-form summaries in App.UnitTests (62 at base) and App.UiTests (41) beyond the 69 split lines (discussion D4); any split element that already wrapped a sentence stays out of form, by Gate 2 decision D9 (split only).
- Backlog row 41's DungeonMaster.Tests (325) and App.Tests (56) lines, which stay on the row.
- Running App.UiTests' Appium suite: it is compiled and documentation-built, and no code line changes.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Why each of the 22 production elements is out of form | One sentence wrapped across 2 lines (21) or 3 (`DungeonReadRepository.cs`); joining with one space reaches the form with no word changed | 1 | C1 1.1 P2; orchestrator's independent transform reproduced `census-expected-src.txt` byte for byte |
| Infrastructure's NOTFORM figure | 5, not the discussion's 1: the other 4 are space-indented migration summaries the discussion's census could not open | 1 | `summary_shape.py census .../src/DungeonMaster.Infrastructure` TOTAL `NOTFORM=5 FILESNOTFORM=3`; `.editorconfig:49-51` marks `Migrations/*.cs` `generated_code = true` |
| Is every predicate match on the 69 lines a real sentence boundary | Yes; each line holds exactly one match, so 69 lines become 138 | 1 | C1 1.2 S2, S5 (architect read all 69) |
| Prefix of a split piece | The hit line's own prefix, byte for byte (27 App.UiTests lines carry `<TAB>/// `) | 1 | discussion D4 ("only line 41's two-sentence lines move"); C1 1.2 S3 |
| Census population equals the tracked files | Yes: the 418 paths the `src` census walks equal `git ls-tree -r --name-only 19bee2d -- src` filtered to `*.cs` | 1 | Orchestrator: sorted lists, `diff` exit 0, 418 each |
| Which instrument counts the row | `sentence_lines.py`; MIDSENT is blind inside out-of-form elements | 1 | C1 2.1-2.2; T3 and T4 control b |
| Does DOCW prove words unchanged | Not alone: it is blind to a lost space, so the exact DOCX match against the expected file carries it | 1 | C1 2.1; T1 and T2 control c |
| Build concurrency | No two builds in one worktree; only T5 builds, after T1-T4; T1-T4 run Python only and run in parallel | 1 | `.sir/lessons.md` lines 29 and 42; manifest `dependsOn` |
| Injected defects in the shared tree | None: every control runs on a copy in the task's scratch | 1 | C1 sections 5 and 7.2 |
| Build-warning evidence | T5's solution build runs first and with `--no-incremental` | 1 | `.sir/lessons.md` line 74 |
| Documentation-build reach | The App.UnitTests and App.UiTests doc builds together reach all five edited projects; NON1591 fires in each | 1 | C1 7.2; orchestrator re-ran both at `19bee2d`: `TOTAL LINES=176 NON1591=0`, `TOTAL LINES=48 NON1591=0` |
| App.UiTests verification | Built and documentation-built separately; its Appium tests are not run | 1 | Not in `DungeonMaster.sln`; orchestrator's probe of its csproj build, exit 0 |

## Contracts

- [C1 — section 9 form for production summaries, one sentence per summary line in App.UnitTests and App.UiTests, and the instruments](contracts/C1-summary-shape-batch.md), with `contracts/shape-T1..T4-{base-19bee2d,expected}.txt` and `contracts/census-{base-19bee2d,expected}-src.txt`, and the reused `../20261209-1756-app-summary-docs/contracts/summary_shape.py`, `doc_diag.py` and `../20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py`.

## Open questions

None. Gate 2 decided D8 (the 4 migration summaries stay as they are, and Gate 3 files a backlog row naming them) and D9 (split only, each piece keeping the hit line's own prefix), both as drafted.
