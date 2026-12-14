sir-sdlc 1.0.62 — Gate 3 report — 20261214-1937-i1-and-migration-summaries

**Decisions needed:** none — E1 was resolved at Gate 1 with no deferred action, and no blocking finding was raised. Gate 3 asks one spec routing disposition (spec.md Not in scope): the description-line row's figures, which this session moves. As Gate 1 decided (discussion D2, D8), the `Migrations/` summary row (20261210-0108-summary-shape-batch) and the I1 row (20261210-2300-app-tests-summary-shape) are removed from `.sir/backlog.md`.

## 2. Acceptance criteria

- **T1** · backend · 23 criteria · 23 met
- **T2** · test · 16 criteria · 16 met
- **T3** · backend · 18 criteria · 18 met

57 criteria, 57 met (`validate.mjs criteria manifest.json`). Demonstrations, in the review files' own words (52 tagged criteria across 47 rows):

- **T1 11, T2 9, T3 7** · reviewer-reproduced: `summary_shape.py selftest` last line `SELFTEST PASS=29 FAIL=0`
- **T1 12, T2 10, T3 8** · reviewer-reproduced: `desc_shape.py selftest` last line `SELFTEST PASS=30 FAIL=0`
- **T1 13, T3 9** · reviewer-reproduced: `sentence_lines.py selftest` last line `SELFTEST PASS=6 FAIL=0`
- **T1 1** · reviewer-reproduced: Infrastructure summary command printed 3 lines, TOTAL `TOTAL FILES=2 SUMMARIES=4 SUMBLOCKS=4 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; diff against `shape-T1-mig-expected.txt` exit 0; control 6
- **T1 2** · reviewer-reproduced: App.Core summary command printed 3 lines, TOTAL `TOTAL FILES=2 SUMMARIES=9 SUMBLOCKS=9 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; diff against `shape-T1-core-expected.txt` exit 0; control 4
- **T1 3** · reviewer-reproduced: App.Core description command printed 3 lines, TOTAL `TOTAL FILES=2 ONESPACE=0 I1=0 DESC=33 DTAB=0 DEND=19 DMID=7 FILESOUT=2`; diff against `desc-T1-core-expected.txt` exit 0; control 6
- **T1 4** · reviewer-reproduced: Infrastructure description command printed 3 lines, TOTAL `TOTAL FILES=2 ONESPACE=0 I1=0 DESC=23 DTAB=0 DEND=0 DMID=0 FILESOUT=0` (DESC 13 and 10); diff against `desc-T1-mig-expected.txt` exit 0; control 6
- **T1 5** · reviewer-reproduced: `i1.awk` count 0, 0, 0, 0 on the worktree files and 2, 1, 25, 13 on the `36352b3` copies; fixture printed exactly `-:2` and `-:3`
- **T1 6** · reviewer-reproduced: DOCW equal to `shape-T1-core-base-36352b3.txt` and `shape-T1-mig-base-36352b3.txt` on all 4, compared against the base files, which reproduce from the committed blobs (diff exit 0, both)
- **T1 7** · reviewer-reproduced: CODE and CODEX equal to the same base files on all 4; every changed line of `T1.diff` is a `///` line; `/// <inheritdoc />` and code lines keep their eight-space indentation
- **T1 8** · reviewer-reproduced: LF 114, 47 (App.Core) and 115, 64 (Infrastructure); base 110, 45 and 122, 64
- **T1 9** · reviewer-reproduced: CR equal to LF and LONECR=0 on all 4; BOM=0 on both App.Core files, BOM=1 on both migrations
- **T1 10** · reviewer-reproduced: `<para>`, `</para>`, `<remarks>`, `</remarks>` counts 3,3,2,2 / 2,2,1,1 / 5,5,1,1 / 4,4,1,1, equal to C1 section 4.3
- **T1 14** · injected defect, reviewer-reproduced: control a: the criterion's summary, description and `COUNT 0` lines exactly (SUMBLOCKS=2 NOTFORM=1)
- **T1 15** · injected defect, reviewer-reproduced: control b: the criterion's lines exactly, DOCW=fc9d83a5705747cf
- **T1 16** · injected defect, reviewer-reproduced: control c: the criterion's lines exactly, only DOCX moved, to b60da70bd8ae3fba
- **T1 17** · injected defect, reviewer-reproduced: control d: the criterion's lines exactly, CR=114 against LF=115, NOTFORM=1
- **T1 18** · injected defect, reviewer-reproduced: control e: the criterion's lines exactly, XMLBAD=1
- **T1 19** · injected defect, reviewer-reproduced: control f: the criterion's lines exactly, MIDSENT=1, DESC=12, sentence_lines output ending `COUNT 1`
- **T1 20** · injected defect, reviewer-reproduced: control h: the criterion's lines exactly (new bytes lead with 8 spaces), NOTFORM=1
- **T1 21** · injected defect, reviewer-reproduced: control i: the criterion's lines exactly, DMID=1, FILESOUT=1
- **T1 22** · injected defect, reviewer-reproduced: control j: the criterion's lines exactly (new bytes a tab, `///` and 9 spaces), I1=1, DTAB=1
- **T1 23** · injected defect, reviewer-reproduced: control g: the criterion's lines exactly on `ctl/g/Interop/CapturedSubscription.cs`, LF=112, I1=1, DTAB=1, DEND=16
- **T2 1** · reviewer-reproduced: desc command printed 5 lines; diff against `desc-T2-expected.txt` EXIT=0; TOTAL `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=85 DTAB=0 DEND=49 DMID=18 FILESOUT=4`; base-vs-expected control 10
- **T2 2** · reviewer-reproduced: summary command printed 5 lines; diff against `shape-T2-expected.txt` EXIT=0; TOTAL `TOTAL FILES=4 SUMMARIES=36 SUMBLOCKS=36 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; control 8
- **T2 3** · reviewer-reproduced: `i1.awk` count 0 on each of the 4 files; fixture printed exactly `-:2` and `-:3`
- **T2 4** · reviewer-reproduced: DOCW equal to `shape-T2-base-36352b3.txt` on all 4 (ff18dbfa1e45c843, 5f5f90c89d312b68, 7b51befcce852cf8, cac41910e5a6f024), compared against the base file
- **T2 5** · reviewer-reproduced: CODE and CODEX equal to the base file on all 4, compared against the base file
- **T2 6** · reviewer-reproduced: LF 137, 141, 123, 417 (base 129, 139, 115, 415)
- **T2 7** · reviewer-reproduced: CR equal to LF, LONECR=0, BOM=0 on all 4
- **T2 8** · reviewer-reproduced: tag counts AppFixture 2 2 2 2 1 1, AppFixtureTests 1 1 0 0 0 0, FakeDispatcher 2 2 1 1 0 0, MauiConversionMatrixTests 1 1 0 0 0 0, equal to C1 section 4.3
- **T2 11** · injected defect, reviewer-reproduced: control b: both instruments printed the criterion's lines (DOCW=b08663f33ba49bf0, DOCX=87801372d4455ad2); worktree sha256 91ebb130... unchanged
- **T2 12** · injected defect, reviewer-reproduced: control c: the criterion's lines (DOCX=3358dc4f1ba91d2f, DOCW unchanged)
- **T2 13** · injected defect, reviewer-reproduced: control d: the criterion's lines (CR=122, DOCX=95b7b14de09d2e98)
- **T2 14** · injected defect, reviewer-reproduced: control e: the criterion's lines (LF=122, XMLBAD=1, DOCW=4e415a94eb560d9f, DOCX=03134f21ce802c8d)
- **T2 15** · injected defect, reviewer-reproduced: control g: the criterion's lines (summary LF=120, DOCX=cae47e2c093ed0b8; desc I1=1 DESC=23 DTAB=1 DEND=15 DMID=6)
- **T2 16** · injected defect, reviewer-reproduced: control i: the criterion's lines (summary DOCX=1b92e07d584c4914; desc DESC=23 DMID=6)
- **T3 1** · reviewer-reproduced: summary census over `src` against `census-expected-src.txt` DIFFEXIT=0; TOTAL `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2154 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; base-vs-expected control 18
- **T3 2** · reviewer-reproduced: cuts `-f1,4,5,11,12,13` diff clean (DIFFEXIT=0, 418 and 418 lines); the `-f1,14` DOCX control printed 16, the 8 session paths on each side; every file line has 14 fields
- **T3 3** · reviewer-reproduced: Infrastructure census 21 lines, last `TOTAL FILES=20 SUMMARIES=27 SUMBLOCKS=27 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`
- **T3 4** · reviewer-reproduced: description census against `desc-census-expected-src.txt` DIFFEXIT=0; TOTAL `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3301 DTAB=184 DEND=1226 DMID=452 FILESOUT=133`; control 18
- **T3 5** · reviewer-reproduced: `i1.awk` over `src` (418 `.cs` files) printed 0; fixture `-:2`, `-:3`
- **T3 6** · reviewer-reproduced: `sentence_lines.py count` printed exactly `COUNT 0`
- **T3 15** · injected defect: `docctl.py`'s four byte triples equal C1 section 7.2's table; copy byte-identical to the worktree except those 4 files; `docctl.log` ends `EXIT=0`; `doc_diag.py` printed `CS1570 DungeonMaster.App.UnitTests.csproj src 2`, `CS1570 DungeonMaster.Infrastructure.csproj src 4`, `CS1574 DungeonMaster.App.Core.csproj src 2`, `CS1574 DungeonMaster.Infrastructure.csproj src 2`, last `TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=2`
- **T3 16** · reviewer-reproduced: orchestrator's and reviewer's `git diff --minimal --numstat 36352b3 HEAD -- src` each diff against `numstat-expected.txt` DIFFEXIT=0; 8 lines, 95 added, 76 deleted
- **T3 17** · reviewer-reproduced: `-U0` diff: 171 `///` lines, 0 other (orchestrator's pipeline and the reviewer's own hunk parser `u0count.py` both, the parser firing `OTHER 1` on a fixture code line; the orchestrator's predicate fired 1 on its fixture)
- **T3 18** · reviewer-reproduced: `git show HEAD:<path> | awk -f i1.awk` printed nothing for all 8 files; at `36352b3` 2, 1, 25, 13, 4, 1, 3, 1 (orchestrator) and 25, 13, 1, 2 on four paths (reviewer); fixture `-:2`, `-:3`

Untagged and met: T3 10-14, from T3's saved logs (fresh `--no-incremental` Debug solution build first, `0 Warning(s)`, `0 Error(s)`; DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152, all `Passed!`; App.UnitTests documentation build `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`). Every row is in `reviews/T1.md` to `reviews/T3.md`.

**Coverage**, as mapped at Gate 2 and checked at Gate 3: all 13 definition-of-done rows met. The orchestrator-run evidence for DoD2 and DoD13 (T3 criteria 16-18) was handed to T3's reviewer, who re-ran it, and the review records it reviewer-reproduced. C1 declares no contract operation, and its rules and instruments are `applied`.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** none for this session. Only `///` lines change (T3 criterion 17), so there is no behaviour to observe, and discussion.md lists none. Three human checks are still open in `.sir/backlog.md` from earlier sessions. Each row carries its full steps, and each runs against the main checkout once this merges:

- **Floor-name column width in DIU** (asked by 2026-09-16-floor-sidebar-keyboard-route): (1) build `src/DungeonMaster.App/DungeonMaster.App.csproj` with `-f net10.0-windows10.0.19041.0 -c Debug` and launch the built `win-x64/DungeonMaster.App.exe`; (2) open a dungeon whose floor name ends in an ellipsis; (3) read the `FloorNameLabel` pixel width with Accessibility Insights or Inspect; (4) divide by the display scale. Pass: the DIU width, the scale, the name and its truncated text are recorded.
- **Release-build UI stalls profile** (asked by 2026-09-18-drawsessionresult-none-rejection): (1) build with `-c Release` and launch the Release exe; (2) with a profiler attached, close a polygon with the Draw tool; (3) rename a floor in its notebook and close it, timing the save and the close separately; (4) record each duration and its hottest frames. Pass: all three actions have a Release-build duration recorded with the tool that measured it.
- **Visual Studio solution build and F5** (asked by 20261103-2239-app-follow-ups): (1) open `src/DungeonMaster.sln` in Visual Studio and build the solution; (2) with `DungeonMaster.App` as the startup project and no target framework chosen by hand, press F5. Pass: no MSB3270 error, and F5 opens the app window.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · f93d007
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 64e5893
- **T3** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · no commit (verification only, owns nothing)

T1 and T2 ran in parallel, editing with Python and Edit only, with every control on a copy in their own scratch. T3 ran alone after them and was the only task to build. sir-git made the two task commits on haiku. T1's first commit `7ca79e5` was amended to `f93d007` to unwrap its message body against the repository's history; the tree `1e5b273` is unchanged. At spec, sir-architect decomposed the work on opus.

**Change surface:** `36352b3..f93d007` on `docs/i1-and-migration-summaries`, 2 commits, 8 files changed, 95 insertions, 76 deletions (`git diff --stat 36352b3 HEAD` in the worktree, last line). Every changed line is a `///` line (T3 criterion 17). `git diff 36352b3..f93d007` shows the full diff. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare.

**Advisory findings:** none.

## 5. Metrics

- **userInteractions:** 3 (Gate 1, Gate 2 and this Gate 3; the closeout question is inside Gate 3)
- **escalationsRaised:** 1 (E1, Gate 1's scope question)
- **reviewRounds:** 0
