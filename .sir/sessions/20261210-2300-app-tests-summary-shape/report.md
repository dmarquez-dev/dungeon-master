sir-sdlc 1.0.62 — Gate 3 report — 20261210-2300-app-tests-summary-shape

**Decisions needed:** none blocking. E1 was resolved at Gate 1 and left no deferred action, and no blocking finding was raised. Gate 3 asks three spec routing dispositions (spec.md Not in scope): the 4 App.UiTests I1 lines, the I1 lines elsewhere in `src`, and the description lines outside `<summary>` across `src`. The DungeonMaster.Tests item is applied as Gate 1 decided (discussion D6): backlog lines 41 and 43 are trimmed to DungeonMaster.Tests, and line 44 is removed.

## 2. Acceptance criteria

- **T1** · test · 16 criteria · 16 met
- **T2** · test · 14 criteria · 14 met
- **T3** · test · 17 criteria · 17 met
- **T4** · backend · 23 criteria · 23 met

70 criteria, 70 met (`validate.mjs criteria manifest.json`). Demonstrations, in the review files' own words (65 tagged criteria across 55 rows):

- **T1 1** · reviewer-reproduced: T1 `summary_shape.py shape` command printed 16 lines, last `TOTAL FILES=15 SUMMARIES=115 SUMBLOCKS=115 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`
- **T1 2** · reviewer-reproduced: `sentence_lines.py count` over Behaviors, Converters, Graphics printed `COUNT 0` three times, no other lines
- **T1 3** · reviewer-reproduced: diff against `shape-T1-expected.txt` empty, `EXIT 0`; base-vs-expected control printed 32
- **T1 4, 5** · reviewer-reproduced: `rcmp.py` against `shape-T1-base-02972d6.txt`: DOCW equal on all 15 rows, `grep -c '=NE'` printed 0; same comparison: CODE and CODEX equal on all 15 rows; scan of the T1 diff printed `PLUS non-doc 0 MINUS non-doc 0`
- **T1 6** · reviewer-reproduced: `LF 147, 66, 269, 237, 75, 172, 104, 307, 41, 130, 183, 160, 204, 74, 77`, `DELTAS -4, -2, -6, -7, -3, -1, -6, -12, -7, -6, -5, -2, -1, -1, -5 NET -68` against the base file
- **T1 7** · reviewer-reproduced: all 15 rows CR equal to LF, LONECR=0, BOM=0; `PLUS trailing ws 0`
- **T1 8** · reviewer-reproduced: worktree `grep -c '/// <remarks>'` 1 and `grep -c '<para>'` 2; base bytes (`cat-file --filters 02972d6:...`) 0 and 2; `</para>` 2 at both
- **T1 9, T2 8, T3 10, T4 9** · reviewer-reproduced: `summary_shape.py selftest` last line `SELFTEST PASS=29 FAIL=0`
- **T1 10, T2 9, T4 10** · reviewer-reproduced: `sentence_lines.py selftest` last line `SELFTEST PASS=6 FAIL=0`
- **T3 9, T4 11** · reviewer-reproduced: `desc_shape.py selftest` last line `SELFTEST PASS=30 FAIL=0`
- **T1 11** · injected defect, reviewer-reproduced: control a on the reviewer's own copy (old bytes once): output equals the criterion's two lines and `COUNT 0`
- **T1 12** · injected defect, reviewer-reproduced: control b: `DOCW=21e8f82448479f18 DOCX=1b0bb699334fc592`, lines as stated, `COUNT 0`
- **T1 13** · injected defect, reviewer-reproduced: control c: `DOCX=6991a8d532c08633`, DOCW unchanged, lines as stated, `COUNT 0`
- **T1 14** · injected defect, reviewer-reproduced: control d: `LF=41 CR=40`, `NOTFORM=1`, lines as stated, `COUNT 0`
- **T1 15** · injected defect, reviewer-reproduced: control e: `LF=40`, `XMLBAD=1`, `DOCX=d1e0f1d404a82f22`, lines as stated, `COUNT 0`
- **T1 16** · injected defect, reviewer-reproduced: control f: `MIDSENT=1`, `DOCX=b57667b66fc1ea09`, the `:24:` hit line and `COUNT 1`
- **T2 1** · reviewer-reproduced: T2 `summary_shape.py shape` command printed 18 lines, TOTAL exactly `TOTAL FILES=17 SUMMARIES=95 SUMBLOCKS=95 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`
- **T2 2** · reviewer-reproduced: `sentence_lines.py count` printed `COUNT 0` for each of Hosting, Interop, Views
- **T2 3** · reviewer-reproduced: diff against `shape-T2-expected.txt` printed only `DIFF_EXIT=0`; base-vs-expected control printed 36
- **T2 4, 5** · reviewer-reproduced: reviewer's `cmp.py` against `shape-T2-base-02972d6.txt`: DOCW equal on all 17 files; `DOCWORDS_EQ True` x17 independently; CODE and CODEX equal to the base file on all 17; `NONDOC_EQ True` x17 independently
- **T2 6** · reviewer-reproduced: `LF 88, 14, 299, 103, 147, 59, 372, 114, 271, 112, 111, 69, 88, 120, 105, 198, 117`, `DELTAS -5, 0, -4, -10, -5, -5, -9, -4, -8, -7, -9, -5, -1, -5, 1, -5, 4 NET -77`
- **T2 7** · reviewer-reproduced: CR=LF, LONECR=0, BOM=0 on every file; `ALL_CRLF True` and `DOC_TRAIL_WS 0` x17
- **T2 10** · injected defect, reviewer-reproduced: control a, implementer's and reviewer's copies: `SUMBLOCKS=9 NOTFORM=1`, `DOCX=795f830be2a01106`, `COUNT 0`, as specified; worktree sha256 `caf9a911...028f2` unchanged
- **T2 11** · injected defect, reviewer-reproduced: control b: `DOCW=3515ef767963947e`, `DOCX=2e7bea0e918a9161`, `COUNT 0`
- **T2 12** · injected defect, reviewer-reproduced: control c: only DOCX moves, to `fc8ce7745a80f9b8`, `COUNT 0`
- **T2 13** · injected defect, reviewer-reproduced: control d: `LF=117 CR=116`, `SUMBLOCKS=9 NOTFORM=1`, DOCX unchanged at `94310ad8b5874269`
- **T2 14** · injected defect, reviewer-reproduced: control e: `MIDSENT=1`, `DOCX=567b600bf35b5a78`, the `:17:` hit line then `COUNT 1`
- **T3 1** · reviewer-reproduced: `desc_shape.py shape` over the 6 files printed 7 lines, `TOTAL FILES=6 ONESPACE=0 I1=4 DESC=127 DTAB=4 DEND=4 DMID=1 FILESOUT=3`; diff against `desc-T3-expected.txt` empty, exit 0; base-vs-expected control printed 14
- **T3 2** · reviewer-reproduced: `desc_shape.py census` over App.UiTests printed 10 lines ending `TOTAL FILES=9 ONESPACE=0 I1=4 DESC=149 DTAB=4 DEND=4 DMID=1 FILESOUT=3`
- **T3 3** · reviewer-reproduced: `summary_shape.py shape` over the 6 files printed 7 lines, `TOTAL FILES=6 SUMMARIES=91 SUMBLOCKS=91 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`; diff against `shape-T3-expected.txt` empty, exit 0; base-vs-expected control printed 12
- **T3 4, 5** · reviewer-reproduced: reviewer's `cmp.py` against `shape-T3-base-02972d6.txt`: DOCW equal on all 6 files; same comparison: CODE and CODEX equal on all 6 files; 0 changed non-`///` lines in the saved T3 diff
- **T3 6** · reviewer-reproduced: LF 500, 284, 105, 580, 120, 75; deltas -19, -2, -3, -23, -4, -7; net -58
- **T3 7** · reviewer-reproduced: CR==LF, LONECR=0, BOM=0 on all 6 files
- **T3 8** · reviewer-reproduced: `grep -cE '^[[:space:]]*/// </?para>'` per file 12, 2, 4, 8, 0, 4, the same at `02972d6`; four-line control printed 2; exact bytes covered by criterion 3's DOCX match
- **T3 11** · injected defect: control a on the reviewer's own copy (old bytes once): both instruments' two lines exactly as stated (LF=581, DOCX=fb3cacfc4720f6ae, DESC=56, DEND=2); worktree sha256 `f9de67d7...74e5ef` unchanged
- **T3 12** · injected defect: control b: DOCW=7b900920403a8ad3, lines exactly as stated; worktree unchanged
- **T3 13** · injected defect: control c: DOCX=ec87b685c7679d81, DOCW unchanged, lines exactly as stated; worktree unchanged
- **T3 14** · injected defect: control d: CR=579, lines exactly as stated; worktree unchanged
- **T3 15** · injected defect: control e: ONESPACE=1 I1=1 DTAB=1, lines exactly as stated; worktree unchanged
- **T3 16** · injected defect: control f: DMID=1 DESC=54 LF=579, lines exactly as stated; worktree unchanged
- **T3 17** · injected defect: control g: DOCX=fae884bbab2f5e45, every other field at its finished value, lines exactly as stated; worktree unchanged
- **T4 1** · reviewer-reproduced: `summary_shape.py census` over `src` (419 lines) vs `census-expected-src.txt`: `diff exit=0`; TOTAL `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=1805 NOTFORM=349 FILESNOTFORM=57 MIDSENT=23 XMLBAD=0`; base-vs-expected control 78
- **T4 2** · reviewer-reproduced: `-f1,4,5,11,12,13` cuts: `diff exit=0`, 418 and 418 lines; `-f1,14` control 76; fields checked against the census header
- **T4 3** · reviewer-reproduced: App.Tests census 38 lines, last `TOTAL FILES=37 SUMMARIES=239 SUMBLOCKS=239 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`
- **T4 4** · reviewer-reproduced: `sentence_lines.py count` over App.Tests printed 1 line, `COUNT 0`
- **T4 5** · reviewer-reproduced: over `src`: 326 lines, last `COUNT 325` (381 - 56)
- **T4 6** · reviewer-reproduced: DungeonMaster.Tests census 140 lines, last `TOTAL FILES=139 SUMMARIES=842 SUMBLOCKS=497 NOTFORM=345 FILESNOTFORM=55 MIDSENT=23 XMLBAD=0`
- **T4 7** · reviewer-reproduced: over DungeonMaster.Tests: 326 lines, last `COUNT 325`
- **T4 8** · reviewer-reproduced: `desc_shape.py census` over App.UiTests 10 lines, last `TOTAL FILES=9 ONESPACE=0 I1=4 DESC=149 DTAB=4 DEND=4 DMID=1 FILESOUT=3`
- **T4 17, 18** · reviewer-reproduced: `doc_diag.py docbuild-apptests.log`, re-run: last line `TOTAL LINES=130 NON1591=0 APPSRC1591=0 APPCS1570=0`; log `65 Warning(s)`, `0 Error(s)`; `doc_diag.py docbuild-ui.log`, re-run: last line `TOTAL LINES=48 NON1591=0 APPSRC1591=0 APPCS1570=0`; log `24 Warning(s)`, `0 Error(s)`
- **T4 19** · injected defect: `doc_diag.py docctl-apptests.log`, re-run: `CS1570 DungeonMaster.App.Tests.csproj src 4`, `CS1574 DungeonMaster.App.Tests.csproj src 2`, `TOTAL LINES=136 NON1591=6 APPSRC1591=0 APPCS1570=0`; CS1570 at `FloorMapDrawableExecutionTests.cs(20,1)`, CS1574 at `FakeLongPressTimer.cs(6,31)`, both under `T4\copy`
- **T4 20** · injected defect: `doc_diag.py docctl-ui.log`, re-run: `CS1574 DungeonMaster.App.UiTests.csproj src 2`, `TOTAL LINES=50 NON1591=2 APPSRC1591=0 APPCS1570=0`; CS1574 at `copy\...\FloorSidebarAutomationTests.cs(47,84)`
- **T4 21** · reviewer-reproduced: `git diff --minimal --numstat 02972d6 HEAD -- src`: 38 lines, `diff --strip-trailing-cr` against C1 lines 2338-2375 exit 0, `added=284 deleted=487`; orchestrator's control exit 1; reviewer's near-miss (KeyChordTests `2\t1` to `2\t2`) printed `30c30`, exit 1
- **T4 22** · reviewer-reproduced: `git diff --minimal -U0 02972d6 HEAD -- src`: 771 sign lines, `grep -cvE '^[+-][[:space:]]*///'` 0, control 1; Python on LF bytes `PM 771 NONDOC 0 PLUS 284 MINUS 487`
- **T4 23** · reviewer-reproduced: line 44's `git grep ... HEAD ... | wc -l` 0 (129 at `02972d6`); over the three row controls only `\t/// Text.` matched (`od -c`), `-c` 1

Untagged and met: T4 12-16, from T4's saved logs (fresh `--no-incremental` Debug solution build first, `0 Warning(s)`, `0 Error(s)`; DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152, all `Passed!`; App.UiTests build `0 Warning(s)`, `0 Error(s)`). Every row is in `reviews/T1.md` to `reviews/T4.md`.

**Coverage**, as mapped at Gate 2 and checked at Gate 3: all 13 definition-of-done rows met. DoD13 is the orchestrator's own row, accepted at Gate 2 (D13), and its evidence was re-run at this gate in the worktree at `51cfcbb`: the numstat equals C1 section 8's 38 lines (284 added, 487 deleted), and 0 of the 771 changed lines fall outside `///`, each with a control that fired. C1 declares no contract operation, and its rules and instruments are `applied`.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** none for this session, as Gate 1 listed (discussion D7: no behaviour change). Three human checks are still open in `.sir/backlog.md` from earlier sessions. Each row carries its full steps, and each runs against the main checkout once this merges:

- **Floor-name column width in DIU** (asked by 2026-09-16-floor-sidebar-keyboard-route): (1) build `src/DungeonMaster.App/DungeonMaster.App.csproj` with `-f net10.0-windows10.0.19041.0 -c Debug` and launch the built `win-x64/DungeonMaster.App.exe`; (2) open a dungeon whose floor name ends in an ellipsis; (3) read the `FloorNameLabel` pixel width with Accessibility Insights or Inspect; (4) divide by the display scale. Pass: the DIU width, the scale, the name and its truncated text are recorded.
- **Release-build UI stalls profile** (asked by 2026-09-18-drawsessionresult-none-rejection): (1) build with `-c Release` and launch the Release exe; (2) with a profiler attached, close a polygon with the Draw tool; (3) rename a floor in its notebook and close it, timing the save and the close separately; (4) record each duration and its hottest frames. Pass: all three actions have a Release-build duration recorded with the tool that measured it.
- **Visual Studio solution build and F5** (asked by 20261103-2239-app-follow-ups): (1) open `src/DungeonMaster.sln` in Visual Studio and build the solution; (2) with `DungeonMaster.App` as the startup project and no target framework chosen by hand, press F5. Pass: no MSB3270 error, and F5 opens the app window.

## 3. What ran

- **T1** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 97e4480
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 51cfcbb
- **T3** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 840d885
- **T4** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · no commit (verification only, `owns` empty)

T1, T2 and T3 ran in parallel, editing with Python and Edit only, with every control on a copy in their own scratch. T4 ran alone after them and was the only task to build. sir-git made the three task commits on haiku. At spec, sir-architect decomposed the work on opus.

**Change surface:** `02972d6..51cfcbb` on `docs/app-tests-summary-shape`, 3 commits, 38 files changed, 284 insertions, 487 deletions (`git diff --stat 02972d6..docs/app-tests-summary-shape`, last line). Every changed line is a `///` line (T4 criterion 22). `git diff 02972d6..51cfcbb` shows the full diff. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

- **Test and CI concerns:** 1, in `reviews/T4.md` (A1).

Withdrawn at Gate 3, after re-measurement: T3 A1 said criterion 2's "gone from the whole project" overstated a census covering only `src/DungeonMaster.App.UiTests`. That project is the whole of line 44's population, and its 9 tracked `.cs` files (`git ls-files -- 'src/DungeonMaster.App.UiTests/*.cs'` at `51cfcbb`) are exactly the census's `TOTAL FILES=9`, so the wording holds and nothing is carried.

## 5. Metrics

- **userInteractions:** 3 (Gate 1, Gate 2 and this Gate 3; the closeout question is inside Gate 3)
- **escalationsRaised:** 1 (E1, Gate 1's scope question)
- **reviewRounds:** 0
