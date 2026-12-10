sir-sdlc 1.0.62 — Gate 3 report — 20261210-0108-summary-shape-batch

**Decisions needed:** none blocking — Gate 3 asks a disposition on 2 findings in section 4. E1 was resolved at Gate 1 and left no deferred action, and no blocking finding was raised.

## 2. Acceptance criteria

- **T1** · backend · 12 criteria · 12 met
- **T2** · backend · 13 criteria · 13 met
- **T3** · test · 15 criteria · 15 met
- **T4** · test · 15 criteria · 15 met
- **T5** · backend · 17 criteria · 17 met

72 criteria, 72 met (`validate.mjs criteria manifest.json`). Demonstrations, in the review files' own words (67 tagged criteria across 33 rows):

- **T1 1-8** · reviewer-reproduced: shape run `TOTAL FILES=7 SUMMARIES=58 SUMBLOCKS=58 NOTFORM=0`; App.Core census `NOTFORM=0`; `diff --strip-trailing-cr` against shape-T1-expected.txt empty; DOCW, CODE and CODEX identical to base for all 7 files; LF deltas -2, -11, -1, -2, -1, -1, -2 (20 joins); CR=LF, LONECR=0, BOM=0; selftest `SELFTEST PASS=29 FAIL=0`.
- **T1 9** · injected defect, reviewer-reproduced: control a on the reviewer's own copy (occurrences 1) printed exactly row a's two lines (LF=54, NOTFORM=1, DOCX=c80fc8537fecd76d).
- **T1 10** · injected defect, reviewer-reproduced: control b printed exactly row b's two lines (DOCW=5ec64da4914881ca, DOCX=56773e4cb6ee920d).
- **T1 11** · injected defect, reviewer-reproduced: control c printed exactly row c's two lines (DOCW c74cc39f2ad12253 unchanged, DOCX=419e75540898263c).
- **T1 12** · injected defect, reviewer-reproduced: control d printed exactly row d's two lines (LF=53, CR=52, NOTFORM=1).
- **T2 1-9** · reviewer-reproduced: shape run `TOTAL FILES=2 SUMMARIES=3 SUMBLOCKS=3 NOTFORM=0`; Application census `NOTFORM=0`; Infrastructure census `SUMBLOCKS=23 NOTFORM=4 FILESNOTFORM=2`, the two non-TOTAL NOTFORM lines being the Migrations files; expected-shape diff empty; DOCW, CODE and CODEX equal to base; LF=18 and LF=144; CR=LF, LONECR=0, BOM=0; selftest `SELFTEST PASS=29 FAIL=0`.
- **T2 10** · injected defect, reviewer-reproduced: control a on the reviewer's own copy (old bytes occur 1) printed exactly the criterion's two lines (LF=145, NOTFORM=1, DOCX=a4428d64f1c75d5e).
- **T2 11** · injected defect, reviewer-reproduced: control b printed exactly the criterion's two lines (DOCW=5abab6bb7d7774cc, DOCX=934dc5fc6bd39c00).
- **T2 12** · injected defect, reviewer-reproduced: control c printed exactly the criterion's two lines (DOCW unchanged, DOCX=5f9057ce4b0fc6ba).
- **T2 13** · injected defect, reviewer-reproduced: control d printed exactly the criterion's two lines (LF=144, CR=143, NOTFORM=1); worktree file sha256 4fa21cfb...dcb1cb before and after the controls.
- **T3 1-10** · reviewer-reproduced: `sentence_lines.py count` over App.UnitTests printed exactly `COUNT 0`; shape run `NOTFORM=51 MIDSENT=0`; App.UnitTests census `SUMBLOCKS=54 NOTFORM=62 MIDSENT=0`; expected-shape diff empty; DOCW, CODE and CODEX equal to base on all 8 files; LF +3, +3, +1, +2, +5, +3, +9, +7; CR=LF, LONECR=0, BOM=0; both selftests pass (29/0 and 6/0).
- **T3 11** · injected defect, reviewer-reproduced: control a on the reviewer's own copy (old bytes once) equals the criterion (MIDSENT=1, DOCX=57601d15bb77be88, the `:85:` hit, `COUNT 1`).
- **T3 12** · injected defect, reviewer-reproduced: control b equals the criterion (MIDSENT=0, DOCX=7eb83184a17328e1, the `:98:` hit, `COUNT 1`).
- **T3 13** · injected defect, reviewer-reproduced: control c equals the criterion (SUMBLOCKS=6, NOTFORM=1, DOCX=f8fbb8dd8ebb9911, `COUNT 0`).
- **T3 14** · injected defect, reviewer-reproduced: control d equals the criterion (DOCW=94be059ed8674c4b, DOCX=243a390d27075644, `COUNT 0`).
- **T3 15** · injected defect, reviewer-reproduced: control e equals the criterion (LF=117, CR=116, SUMBLOCKS=4, NOTFORM=3, `COUNT 0`).
- **T4 1-10** · reviewer-reproduced: `sentence_lines.py count` over App.UiTests printed exactly `COUNT 0`; shape run `NOTFORM=36 MIDSENT=0`; App.UiTests census `SUMBLOCKS=60 NOTFORM=41 MIDSENT=0`; expected-shape diff empty; DOCW, CODE and CODEX equal to base on all 4 files; LF +3, +2, +2, +29; CR=LF, LONECR=0, BOM=0; both selftests pass (29/0 and 6/0).
- **T4 11** · injected defect, reviewer-reproduced: control a (old bytes once) equals the criterion (MIDSENT=1, DOCX=16bcbb67db088703; `AppSession.cs:72: ...`, `COUNT 1`).
- **T4 12** · injected defect, reviewer-reproduced: control b equals the criterion (DOCX=e11eb454fed944c5, MIDSENT=0; `AppSession.cs:97: ...`, `COUNT 1`).
- **T4 13** · injected defect, reviewer-reproduced: control c equals the criterion (only DOCX moves, to 05017c30a46c7b05; `COUNT 0`).
- **T4 14** · injected defect, reviewer-reproduced: control d equals the criterion (DOCW=fe3a42301df269ff, DOCX=f1a5b91d7fff1b3e; `COUNT 0`).
- **T4 15** · injected defect, reviewer-reproduced: control e equals the criterion (LF=528 CR=527 SUMBLOCKS=13 NOTFORM=17 DOCX=3d9d5712339d42ae; `COUNT 0`).
- **T5 1** · reviewer-reproduced: `sentence_lines.py count .../src/DungeonMaster.App.UnitTests` printed one line, `COUNT 0`.
- **T5 2** · reviewer-reproduced: the same over `.../src/DungeonMaster.App.UiTests` printed one line, `COUNT 0`.
- **T5 3** · reviewer-reproduced: rowcount 382 lines, last `COUNT 381`; `cut | cut | sort | uniq -c` printed exactly `1 COUNT 381`, `56 DungeonMaster.App.Tests`, `325 DungeonMaster.Tests`.
- **T5 4** · reviewer-reproduced: tip census over src diffs clean against census-expected-src.txt (exit 0); TOTAL `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1569 NOTFORM=585 FILESNOTFORM=106 MIDSENT=31 XMLBAD=0`; base-vs-expected control 44.
- **T5 5** · reviewer-reproduced: `-f1,4,5,11,12,13` cuts diff clean (exit 0), 418 lines each; `-f1,14` control 42; the 21 DOCX-changed paths equal numstat.txt's paths.
- **T5 6-7** · reviewer-reproduced: summary_shape selftest `SELFTEST PASS=29 FAIL=0`; sentence_lines selftest `SELFTEST PASS=6 FAIL=0`.
- **T5 13** · reviewer-reproduced, diag only: `doc_diag.py` on docbuild-unit.log last line `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`; log `88 Warning(s)`, `0 Error(s)`, 6 `->` lines.
- **T5 14** · reviewer-reproduced, diag only: `doc_diag.py` on docbuild-ui.log last line `TOTAL LINES=48 NON1591=0 APPSRC1591=0 APPCS1570=0`; log `24 Warning(s)`, `0 Error(s)`.
- **T5 15** · injected defect: mkcopy.py's five replacements match C1 section 7.2 row for row, each asserted once; docctl-unit.log diag printed `CS1570 DungeonMaster.App.Core.csproj src 4`, `CS1574 DungeonMaster.App.UnitTests.csproj src 2`, `CS1574 DungeonMaster.Application.csproj src 2`, `CS1574 DungeonMaster.Infrastructure.csproj src 2`, last `TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=4`; 0 `dm-wt` paths in the log.
- **T5 16** · injected defect: docctl-ui.log diag printed `CS1574 DungeonMaster.App.UiTests.csproj src 2`, last `TOTAL LINES=50 NON1591=2 APPSRC1591=0 APPCS1570=0`; FILES line points at the copy's AppSession.cs; 0 `dm-wt` paths.
- **T5 17** · reviewer-reproduced, predicate control only: orchestrator's numstat (21 lines) is identical to C1 section 8's block (`diff --strip-trailing-cr` exit 0), sums 160 added and 114 deleted; the `-U0` diff holds 274 `+`/`-` content lines in 21 files, 0 failing `^[-+][ \t]*///`, control `+\tint x = 1;` fails the predicate.

Untagged and met from T5's saved logs: T5 8 (Debug solution build `0 Warning(s)`, `0 Error(s)` from a full compile), T5 9-11 (DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152, all passed), T5 12 (App.UiTests build `0 Warning(s)`, `0 Error(s)`). Every row is in `reviews/T1.md` to `reviews/T5.md`.

**Coverage**, as mapped at Gate 2 and checked at Gate 3: all 13 definition-of-done rows met, each covered at Gate 2; C1 declares no contract operation, and its rules and instruments are `applied`.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** none for this session, as Gate 1 listed (no behaviour change). Three human checks are still open in `.sir/backlog.md` from earlier sessions. Each row carries its full steps, and each runs against the main checkout once this merges:

- **Floor-name column width in DIU** (asked by 2026-09-16-floor-sidebar-keyboard-route): (1) build `src/DungeonMaster.App/DungeonMaster.App.csproj` with `-f net10.0-windows10.0.19041.0 -c Debug` and launch the built `win-x64/DungeonMaster.App.exe`; (2) open a dungeon whose floor name ends in an ellipsis; (3) read the `FloorNameLabel` pixel width with Accessibility Insights or Inspect; (4) divide by the display scale. Pass: the DIU width, the scale, the name and its truncated text are recorded.
- **Release-build UI stalls profile** (asked by 2026-09-18-drawsessionresult-none-rejection): (1) build with `-c Release` and launch the Release exe; (2) with a profiler attached, close a polygon with the Draw tool; (3) rename a floor in its notebook and close it, timing the save and the close separately; (4) record each duration and its hottest frames. Pass: all three actions have a Release-build duration recorded with the tool that measured it.
- **Visual Studio solution build and F5** (asked by 20261103-2239-app-follow-ups): (1) open `src/DungeonMaster.sln` in Visual Studio and build the solution; (2) with `DungeonMaster.App` as the startup project and no target framework chosen by hand, press F5. Pass: no MSB3270 error, and F5 opens the app window.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · 8d26f7f
- **T2** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · c401173
- **T3** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · c0875ca
- **T4** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 787176f
- **T5** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · no commit (verification only, `owns` empty)

T1 to T4 ran in parallel on Python-only edits; T5 ran alone after them, and was the only task to build. sir-git made the four task commits on haiku.

**Change surface:** `19bee2d..787176f` on `docs/summary-shape-batch`, 4 commits, 21 files changed, 160 insertions, 114 deletions (`git diff --shortstat 19bee2d 787176f`). Every changed line is a `///` line (T5 criterion 17). `git diff 19bee2d..787176f` shows the full diff. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

Session conduct: 2

- `reviews/T2.md` A2 (T2): the reviewer was handed a diff scoped to T2's 2 owned paths and cannot speak for the rest of the worktree. The implementer's report lists no writes outside `owns`.
- `reviews/T5.md` A2 (orchestrator, T5 criterion 17): the orchestrator first extracted C1 section 8's expected numstat from every ```text block in C1 (417 lines, diff exit 1). It discarded that as the wrong instrument, and the section-8-only extraction that replaced it agrees with the reviewer's own (C1 lines 898-918).

Test and CI concerns: 2, in `reviews/T2.md` (A1) and `reviews/T5.md` (A1).

## 5. Metrics

- **userInteractions:** 3 (Gate 1, Gate 2 and this Gate 3; the closeout question is inside Gate 3)
- **escalationsRaised:** 1 (E1, Gate 1's scope question)
- **reviewRounds:** 0
