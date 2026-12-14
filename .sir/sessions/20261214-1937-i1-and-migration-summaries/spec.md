# i1-and-migration-summaries

Bring the last 50 I1 `///` description lines under `src` and the 4 out-of-form `<summary>` elements in `src/DungeonMaster.Infrastructure/Migrations` into dotnet-format section 9 form, words unchanged, closing the two backlog rows that hold them.

## Context

Base `main` at `36352b3`. Two backlog rows close here (discussion D2, D8): the Migrations summary row filed by 20261210-0108-summary-shape-batch (4 summaries in 2 migration files; Gate 1 E1 chose to reformat them rather than exempt `Migrations/`), and the I1 row filed by 20261210-2300-app-tests-summary-shape and trimmed by 20261214-1743-dungeonmaster-tests-summary-shape (50 lines in 8 files: App.Core 3, App.UnitTests 9, the same two migrations 38). At base, re-run by the architect and the orchestrator in the worktree: `summary_shape.py census src` `SUMBLOCKS=2150 NOTFORM=4 FILESNOTFORM=2`, `desc_shape.py census src` `I1=50 DESC=3276 DTAB=196 DEND=1238 DMID=454 FILESOUT=133`, `i1.awk` 50 over `src`. The two migrations are hand-written docs on EF-scaffolded, space-indented code with a BOM; `.editorconfig:49-51` marks them `generated_code = true` and `charset = utf-8-bom` (discussion.md cites `:49-50`; line 51 is the charset). Contract C1 holds every target byte (`C1-targets.md`), figure and control with its command; the work follows 20261214-1743-dungeonmaster-tests-summary-shape's rules and instruments.

## Definition of done

- [ ] DoD1. Every `<summary>` under `src` is in section 9 form: `summary_shape.py census` over `src` ends `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2154 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0` (base SUMBLOCKS 2150, NOTFORM 4, FILESNOTFORM 2), and over `src/DungeonMaster.Infrastructure` ends `TOTAL FILES=20 SUMMARIES=27 SUMBLOCKS=27 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`, the Migrations row's own census (base SUMBLOCKS 23, NOTFORM 4).
- [ ] DoD2. No I1 line is left under `src`: `desc_shape.py census` over `src` reads `I1=0` (50 at base), the `i1.awk` count over `src` is 0 (50), and at the committed tip `git show HEAD:<path> | awk -f i1.awk` prints nothing for each of the 8 files (2, 1, 25, 13, 4, 1, 3 and 1 at base).
- [ ] DoD3. Every rebuilt element reads exactly its target in `C1-targets.md`: the six per-task `summary_shape.py shape` and `desc_shape.py shape` outputs equal their `contracts/*-expected.txt` files (must-fire controls diff base against expected at 6, 4, 6, 6, 8 and 10 lines).
- [ ] DoD4. Each migration `<summary>`'s `<para>` blocks move into one new `<remarks>` directly after it, adding no description-line defect (discussion D5): over the two migration files `desc_shape.py` reads `I1=0 DESC=23 DTAB=0 DEND=0 DMID=0` (base `I1=38 DESC=0`), `<remarks>` and `</remarks>` go 0 to 1 per file, and `<para>`/`</para>` stay 5 and 4.
- [ ] DoD5. Words and code unchanged: per file DOCW, CODE and CODEX equal the base file's, and over all 418 `src` files path, LONECR, BOM, CODE, CODEX and DOCW equal the base census (cols diff exit 0; the DOCX control prints 16).
- [ ] DoD6. Line endings and encoding kept in the 8 edited files: CR equals LF, LONECR=0, BOM=1 on the two migrations and 0 on the other six; LF per file 114, 47, 115, 64 (T1) and 137, 141, 123, 417 (T2).
- [ ] DoD7. No stray change in `src`: the tip `summary_shape.py census` over `src` equals `census-expected-src.txt` (control diff 18).
- [ ] DoD8. The description-line row's figures are measured at the tip: `desc_shape.py census` over `src` equals `desc-census-expected-src.txt`, TOTAL `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3301 DTAB=184 DEND=1226 DMID=452 FILESOUT=133` (control diff 18), with C1 section 6's per-project figures for Gate 3.
- [ ] DoD9. No two-sentence summary line under `src`: `sentence_lines.py count src` prints exactly `COUNT 0`, now seeing the 4 migration summaries (control f).
- [ ] DoD10. The Debug solution builds from a fresh compile (`--no-incremental`, T3's first build) with `0 Warning(s)` and `0 Error(s)`.
- [ ] DoD11. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD12. The App.UnitTests documentation build, which compiles all three changed projects, prints `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`, and its must-fire copy prints `TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=2`.
- [ ] DoD13. The session changes only `///` lines of exactly the 8 owned files: `git diff --minimal --numstat 36352b3 HEAD -- src` in the worktree prints the 8 lines of `numstat-expected.txt` (95 added, 76 deleted), and every `+` or `-` line of the `-U0` diff is a `///` line (171, none other). The orchestrator runs both, and T3 criterion 18's `git show` reads, after T3 and before its review.

## Scope

T1: the two App.Core files (3 single-line I1 elements) and the two migrations (4 summaries rebuilt one sentence per two-tab line, 9 `<para>` blocks moved into 2 new `<remarks>`). T2: the four App.UnitTests files (9 single-line I1 elements). Each single-line element becomes opening tag line, one two-tab line per sentence, closing tag line. T1 and T2 run Python and `Edit` only, in parallel; T3 verifies the tip and runs every build.

### Not in scope

- Description lines outside `<summary>` that are not I1 (for example `AppFixture.cs:57-58`, a two-tab `<returns>` sentence across two lines): the description-line row filed by 20261210-2300-app-tests-summary-shape holds them and stays open; Gate 3 restates its figures from DoD8, since this session moves them (DESC +25, DTAB -12, DEND -12, DMID -2 over `src`).
- The space-led `/// <inheritdoc />` lines of the migration files: in no row's census (I1 and DESC skip a one-tag line), so nothing to route; they keep their bytes.
- Running App.UiTests' Appium suite: no file of `src/DungeonMaster.App.UiTests` changes, so nothing routes.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are discussion.md's base figures right | Yes: I1 50 in 8 files over `src`, NOTFORM 4 in 2 migration files, Infrastructure census 27/23/4; one citation slip, `.editorconfig:49-50` for `:49-51` | 1 | The six task commands and both `src` censuses re-run by the orchestrator in the worktree at `36352b3` equal the frozen base files; `grep -n` over `.editorconfig` |
| Which elements change | The 4 migration summaries and the 12 single-line I1 elements outside them (9 `<param>`, 2 `<returns>`, 1 `<typeparam>`) | 1 | C1 rules R5 and R7; the predictor's CLASS lines |
| Does any sentence need a word changed to reach the form (discussion D5) | No | 1 | DOCW unchanged on all 8 predicted files; DTAB, DEND, DMID 0 over the two migrations (C1 section 4.2) |
| How a period-ended fragment is broken (`MASTER-029.`, `MASTER-075 / INFRA-008.`, `MASTER-130 / CORE-024.`, `Not honoured.`, `Never invoked.`) | On its own line, as R3 gives; joining it would raise DMID or MIDSENT | 1 | C1 rule R8; 20261214-1743-dungeonmaster-tests-summary-shape D14 |
| Boundaries the R3 regex misses, colon-ended sentences | None in this population | 1 | C1 rule R3: the precedent's four-pattern scan and abbreviation scan printed `SCAN-TOTAL 0` |
| Form of the moved `<para>` and `</para>` lines | `<lead>///<TAB><TAB><para>`, the form of 332 of the 359 such lines in `src` | 1 | C1 rule R6 |
| Does editing two released migrations break `disciplines/database.md:8` ("A released migration is never edited") | No, read as forbidding a change to what a released migration does: every non-`///` line stays byte-identical, so every operation it runs is as released | Discussion D2 | T1 criterion 8 (CODE, CODEX), T3 criteria 2 and 17 |
| Does a tab-led `///` among space-indented code build clean | Yes: `generated_code = true` exempts the migrations from IDE0055; solution build `0 Warning(s)` and the documentation build clean on the predicted copy | 1 | C1 sections 7.1 and 7.2; `.editorconfig:49-51` |
| Words unchanged and the writing route | `Edit` only; a BOM survives an `Edit` (measured on a scratch copy); no backslash-u escape or lone CR in the 8 files; the em dash in `FakeDispatcher.cs:48` kept | 1 | C1 rule W1; `.sir/lessons.md` lines 20 and 68 |
| Census population equals the tracked files | Yes: both censuses over the worktree equal the base files, and are unchanged by the builds (they skip `bin` and `obj`) | 1 | Orchestrator at `36352b3`; C1 section 6 |
| Do the frozen controls fire as written | Yes: all 16 control criteria re-run by the orchestrator on the architect's predicted copy print exactly the lines they quote; the same checker on the base copy failed all 16 | 1 | Orchestrator, C1 section 5 |
| Predicted git numstat | 8 lines, 95 added, 76 deleted, equal to `numstat-expected.txt`; 171 `+`/`-` lines, all `///` | 1 | Orchestrator: `git diff --no-index --minimal --numstat` and `-U0` per owned file, worktree against predicted copy (tab-byte pattern, both controls passing) |
| Build concurrency | No two builds in one worktree; only T3 builds, after T1 and T2, which run Python and `Edit` only, in parallel | 1 | C1 section 7.3; `.sir/lessons.md` lines 29 and 74; manifest `dependsOn` |
| Injected defects in the shared tree | None: every control and the documentation must-fire run on a copy in the task's scratch | 1 | C1 sections 5 and 7.2 |
| Build-warning evidence | T3's solution build runs first and with `--no-incremental` | 1 | `.sir/lessons.md` line 74 |
| Suite totals | DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152; App.Tests cannot run from a scratch copy (MAX_PATH), so T3 runs every suite in the worktree | 1 | Orchestrator's probe at `36352b3`; C1 section 7.1 |
| Documentation-build figures | `TOTAL LINES=176 NON1591=0` at base, `TOTAL LINES=186 NON1591=10` on the must-fire copy, with the four CS1570/CS1574 lines T3 criterion 15 names | 1 | Orchestrator ran T3 criteria 14 and 15 as written |
| Who runs the git evidence (DoD13, T3 criteria 16-18) | The orchestrator, after T3 and before its review, handing the output to the reviewer; `git show <ref>:<path>` carries `MSYS_NO_PATHCONV=1` | 1 | `.sir/lessons.md` line 49; sir-shell rule 9 |
| Agents | T1 `sir-backend-engineer` (production files in App.Core and Infrastructure), T2 `sir-test-engineer` (App.UnitTests), T3 `sir-backend-engineer` (verification, owns nothing); all on opus | Discussion D7 | manifest.json |

## Contracts

- [C1 — section 9 form for the last 50 I1 lines and the four Migrations summaries, and the instruments](contracts/C1-i1-migration-form.md), with `contracts/C1-targets.md`, `contracts/{shape,desc}-{T1-core,T1-mig,T2}-{base-36352b3,expected}.txt`, `contracts/{census,desc-census}-{base-36352b3,expected}-src.txt` and `contracts/numstat-expected.txt`, and the reused `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py`, `../20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py`, `../20261210-2300-app-tests-summary-shape/contracts/desc_shape.py` and `../20261214-1743-dungeonmaster-tests-summary-shape/contracts/i1.awk`.

## Open questions

None. Gate 2 decided D9 (the rebuilt `///` lines of the two migrations are led by one tab per four base spaces, code lines keeping their spaces; C1 section 9, option 1, as drafted) and D10 (the draft's T1 criterion 1 duplicated criterion 2 and was dropped, its section 9, D2 and D5 citation moved into the surviving criterion, now T1 criterion 1; T1 23 criteria, 57 in all).
