# production-description-lines

Bring every `///` description line outside `<summary>` in `src/DungeonMaster.App.Core`, `src/DungeonMaster.Application`, `src/DungeonMaster.Domain` and `src/DungeonMaster.App.UiTests` into dotnet-format section 9 form, words unchanged, as the next slice of backlog row 41 (the description-line row filed by 20261210-2300-app-tests-summary-shape).

## Context

Base `main` at `422d022`. Gate 1 E1 (discussion D2) took four projects in one session; Infrastructure is already at 0. Re-measured in the worktree at `422d022` by the architect and again by the orchestrator: `desc_shape.py census src` prints `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3301 DTAB=184 DEND=1226 DMID=452 FILESOUT=133`, equal to `contracts/desc-census-base-422d022-src.txt`; over the four projects DESC 850, DMID 77, DTAB 13 (all in `CanvasPoint.cs`) and DEND 127, in the 25 files discussion.md lists. Of the 127 DEND lines, 125 break a sentence in its middle and are joined; the other two end a sentence without a `.` and are kept (E1, E2; discussion D4). Contract C1 holds every target byte (`contracts/C1-targets.md`, 87 hunks, 225 lines to 178 in 24 files), every frozen figure and control with its command, and the instruments: the reused `desc_shape.py`, `summary_shape.py` and `doc_diag.py`, and this session's `doc_tokens.py` (a word-boundary check that `summary_shape.py`'s DOCW cannot make), `ctl_run.py`, `docctl.py` and `abbrev_scan.py`.

## Definition of done

- [ ] DoD1. src/DungeonMaster.App.Core is in form: `desc_shape.py census` over it ends `TOTAL FILES=23 ONESPACE=0 I1=0 DESC=280 DTAB=0 DEND=1 DMID=0 FILESOUT=1` (base `DESC=331 DTAB=0 DEND=114 DMID=61 FILESOUT=13`) and equals `desc-census-appcore-expected.txt`; the T1 `desc_shape.py shape` output equals `desc-T1-expected.txt`.
- [ ] DoD2. src/DungeonMaster.Application and src/DungeonMaster.Domain are in form: their censuses end `TOTAL FILES=76 ONESPACE=0 I1=0 DESC=213 DTAB=0 DEND=0 DMID=0 FILESOUT=0` and `TOTAL FILES=21 ONESPACE=0 I1=0 DESC=161 DTAB=0 DEND=0 DMID=0 FILESOUT=0` and equal their expected files; the two T2 `shape` outputs equal `desc-T2app-expected.txt` and `desc-T2dom-expected.txt`.
- [ ] DoD3. Exactly two description lines in the four projects end without a `.`, the kept exceptions of C1 section 5: E1 in `src/DungeonMaster.App.Core/Interop/CapturedSubscription.cs` (`still being resolvable."` on one line: `grep -c` prints 1, 0 at base) and E2 in `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs`, whose project census is unchanged.
- [ ] DoD4. Every rewritten line reads its `+` line in `C1-targets.md`: the three per-group `summary_shape.py shape` outputs, whose DOCX fingerprints every `///` byte, equal `shape-T1-expected.txt`, `shape-T2app-expected.txt` and `shape-T2dom-expected.txt`.
- [ ] DoD5. Words unchanged (discussion D3): per file DOCW equals the base file's, and the `doc_tokens.py shape` outputs (DOCN and DOCT, which keep word boundaries) equal the base outputs (`TOTAL FILES=13 DOCN=4963`, `FILES=5 DOCN=1075`, `FILES=6 DOCN=1898`).
- [ ] DoD6. Code unchanged: per file CODE and CODEX equal the base file's.
- [ ] DoD7. Bytes kept in the 24 changed files: LF per file as C1 section 4 gives, CR equal to LF, LONECR 0, BOM 0, XMLBAD 0.
- [ ] DoD8. The instruments can fail: the selftests print `SELFTEST PASS=30`, `29` and `17` with `FAIL=0`; `ctl_run.py` ends `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1 and T2 (base `DIFFER=3 NOTFOUND=5` and `DIFFER=4 NOTFOUND=4`); and the documentation-build control on a scratch copy prints `TOTAL LINES=80 NON1591=6 APPSRC1591=0 APPCS1570=2`.
- [ ] DoD9. The description figures of all of `src` are the predicted tip's: `desc_shape.py census src` equals `desc-census-expected-src.txt`, `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3254 DTAB=171 DEND=1101 DMID=375 FILESOUT=110` (control diff 50).
- [ ] DoD10. No stray change in `src`: `summary_shape.py census src` equals `census-expected-src.txt` (control diff 48).
- [ ] DoD11. Only the `///` lines of the 24 owned files change: `git diff --minimal --numstat 422d022 HEAD -- src` in the worktree prints the 24 lines of `numstat-expected.txt` (178 added, 225 deleted), and every `+` or `-` line of `git diff --minimal -U0 422d022 HEAD -- src` is a `///` line (403 at the predicted tip).
- [ ] DoD12. The Debug solution builds from a fresh compile (`--no-incremental`, the first build after the edits) with `0 Warning(s)` and `0 Error(s)`, and the App.UiTests project, outside the solution, builds the same way 0/0.
- [ ] DoD13. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD14. The four documentation builds (Domain, Application, App.Core, App.UiTests; `--no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`) print with `doc_diag.py` `TOTAL LINES=74 NON1591=0` three times and `TOTAL LINES=48 NON1591=0`, as at base.
- [ ] DoD15. Gate 3 trims backlog row 41, never removes it (discussion D8): it restates the row for App, App.Tests, App.UnitTests and DungeonMaster.Tests from the tip `src` census summed by first path segment (DESC/DMID/DTAB/DEND/files out 778/123/9/377/38, 305/56/60/191/29, 251/57/0/159/12, 1076/139/102/372/29) and names E1 and E2 as the two kept exceptions in the projects this session took.

## Scope

T1 rewrites the 13 App.Core files and T2 the 5 Application and 6 Domain files, each to the C1 targets: the lines of one text block are joined and broken again only at sentence ends, every description line on `///` plus two tabs; `CanvasPoint.cs`'s 13 three-tab lines lose one tab. T1 and T2 edit with `Edit` or a Python byte edit that writes CRLF back, never build, and run in parallel. T3 verifies the tip after both: every build, suite, documentation build and `src` census. The orchestrator runs the git evidence after T3 and before its review, and trims row 41 at Gate 3.

### Not in scope

- The description lines of src/DungeonMaster.App, src/DungeonMaster.App.Tests, src/DungeonMaster.App.UnitTests and src/DungeonMaster.Tests: route, backlog row 41, which Gate 3 trims to these four projects with the figures of DoD15 (discussion D8).
- Changing the punctuation of E1 or E2 to end them in `.`: discussion D3 forbids changing words or punctuation; both are settled here as kept exceptions and named in row 41's restatement, so nothing is deferred.
- Running App.UiTests' Appium suite: no file of `src/DungeonMaster.App.UiTests` changes; its build and documentation build run in T3.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are discussion.md's base figures right | Yes: the `src` census and every per-project and per-file figure of the 25 files | 1 | Architect and orchestrator re-ran `desc_shape.py census` in the worktree at `422d022`; equal to `contracts/desc-census-base-422d022-src.txt` |
| Does summary_shape.py's DOCW cover words outside `<summary>` (discussion D5) | Yes, every `///` line's text; but it deletes all whitespace, so it cannot see two words joined or one split | 1 | `summary_shape.py` docstring lines 39-43 and code lines 83-90 (20261209-1756-app-summary-docs contracts) |
| How the joined-words hole is closed | `doc_tokens.py` DOCN and DOCT, the whitespace-split token sequence of every `///` body with the six structural tags dropped | 1 | C1 section 7; `SELFTEST PASS=17 FAIL=0`, re-run by the orchestrator; control c4 (DOCW equal, DOCT changes) |
| Which DEND lines are joined and which kept (discussion D4) | 125 joined; E1 (period inside a closing quotation mark) and E2 (colon list lead-in) kept, as changing either changes punctuation | 1 | C1 section 5; target DEND 1 in `CapturedSubscription.cs` and `FloorSidebarAutomationTests.cs`, 0 in every other file |
| Is any sentence split after an abbreviation, invisible to DEND and DMID | No | 1 | `abbrev_scan.py scan` over the 129 files: `TOTAL DESCLINES=850 SUSPECTS=44`, each read as a real sentence end; the orchestrator's re-run gives the same 44 lines as `contracts/abbrev-base-422d022.txt` |
| Are heading-style fragments (`THE ONE-OWNER RULE.`, `MASTER-166.`, `Escalation E6.`) sentences | Yes, each on its own line | 1 | `FloorSidebarAutomationTests.cs` lines 20 and 45 already do this |
| Do the `<para>` lines of `CanvasPoint.cs` move | No: they stay at `///` plus two tabs; only its 13 three-tab text lines lose a tab | 1 | C1 rule R6 |
| Is there a line-length limit on a joined sentence | No: section 9 sets none; the longest target line is 378 columns (`FloorReorderDrop.cs`), and `src` already holds `///` lines of 673 | 1 | `disciplines/backend.md` section 9 (lines 412-420); orchestrator's column count, tabs as 4 |
| Does src/DungeonMaster.App.UiTests need a task | No: its one out-of-form line is E2, so no file changes; T3 criterion 15 proves its census unchanged | 1 | C1 sections 1 and 5 |
| Build concurrency | No two builds at once: T1 and T2 never build and run in parallel; T3 builds serially after both | 1 | App.Core's csproj lines 8-9 and Application's line 4 reference Domain, so builds share `obj`; C1 section 9 |
| Injected defects in the shared tree | None: every control and the documentation-build control run on copies in the task's own scratch | 1 | C1 sections 6 and 10 |
| Build-warning evidence | T3's solution build runs first and with `--no-incremental`, and every documentation build with `--no-incremental` | 1 | `.sir/lessons.md` line 74 |
| Suite totals | DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152; App.UiTests is not in the solution | 1 | Orchestrator's probe and T3 criteria 3-6 run at `422d022` |
| Predicted git numstat | 24 lines, 178 added and 225 deleted, all 403 changed lines `///` lines | 1 | Orchestrator: `git diff --no-index --minimal --numstat` and `-U0` per file, worktree against the predicted tip, equal to `numstat-expected.txt`; the `///`-only predicate's control fires on a code line |
| Do the frozen criteria hold and fail as written | Yes: every T1 and T2 criterion passes on the predicted tip (68 checks) and every change-asserting one fails at base; every T3 command run as written at base prints the figures its criterion states | 1 | Orchestrator's runs in the worktree and on the predicted tip tree |
| Writing route | `Edit`, or a Python byte edit that writes the CRLF bytes back; no backslash in any target line; the only non-ASCII character is the em dash (23) | 1 | C1 hazards H1-H4; `.sir/lessons.md` lines 20 and 68 |
| Who runs the git evidence | The orchestrator, after T3 and before its review, handing the output to T3's reviewer | 1 | `.sir/lessons.md` line 49; C1 section 10 |
| Agents | T1, T2 and T3 `sir-backend-engineer` (production code; T3 verifies), on opus; sir-git on haiku with each file's owning project and the 72-column body wrap | Discussion D7 | manifest.json; `.sir/lessons.md` lines 31 and 82 |

## Contracts

- [C1 — section 9 form for the description lines outside `<summary>` in four projects, the kept exceptions, the controls and the instruments](contracts/C1-description-form.md), with `contracts/C1-targets.md`, the frozen base and expected outputs (`contracts/{desc,shape}-{T1,T2app,T2dom}-*.txt`, `contracts/tokens-*-base-422d022.txt`, `contracts/desc-census-*`, `contracts/census-*-src.txt`, `contracts/ctl-T{1,2}-*-expected.txt`, `contracts/numstat-expected.txt`, `contracts/abbrev-base-422d022.txt`), this session's `contracts/doc_tokens.py`, `ctl_run.py`, `docctl.py` and `abbrev_scan.py`, and the reused `../20261210-2300-app-tests-summary-shape/contracts/desc_shape.py` and `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py`.

## Open questions

None. Gate 2 decided D1 (a T3 verification task after T1 and T2 runs the builds, suites, documentation builds and `src` censuses, as drafted) and D2 (the orchestrator runs the git evidence of DoD11 after T3 and before its review, hands it to T3's reviewer and records it in `reviews/T3.md`; the row 41 trim of DoD15 is restated at Gate 3 from T3 criterion 13's census and recorded in `report.md`, as drafted). Neither answer changed a criterion: T1 21, T2 23, T3 15, 59 in all.
