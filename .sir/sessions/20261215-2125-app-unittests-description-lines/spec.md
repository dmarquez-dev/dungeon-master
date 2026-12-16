# app-unittests-description-lines

Bring every `///` description line outside `<summary>` in `src/DungeonMaster.App.UnitTests` into dotnet-format section 9 form, words unchanged, as the App.UnitTests slice of the description-line backlog row (`.sir/backlog.md` line 41 at `74fa99c`, filed by 20261210-2300-app-tests-summary-shape), and add the user's release-build row R1 to the backlog at Gate 3.

## Context

Base `main` at `74fa99c`. Re-measured in the worktree by the architect and again by the orchestrator: `desc_shape.py census src/DungeonMaster.App.UnitTests` prints `TOTAL FILES=14 ONESPACE=0 I1=0 DESC=251 DTAB=0 DEND=159 DMID=57 FILESOUT=12`, equal to `contracts/desc-census-appunittests-base-74fa99c.txt` and to discussion.md, in the 12 files discussion.md lists. All 12 change. The architect read all 159 DEND lines: every one breaks a sentence in its middle, so all are joined and **this session keeps no exception** (no K13). All 57 DMID lines are split, and so is the one sentence boundary the DMID regex cannot see (`POINT. int widens` in `Theme/MauiConversionMatrixTests.cs`). Contract C1 holds every target byte (`contracts/C1-targets.md`, 43 hunks, 206 base lines to 105, in 12 files), every frozen figure and control with its command, and the instruments: the reused `desc_shape.py`, `summary_shape.py`, `doc_diag.py`, `doc_tokens.py` and `abbrev_scan.py`, and this session's `ctl_run.py`, `docctl_unittests.py` and `doc_only.py`.

## Definition of done

- [ ] DoD1. The 4 T1 files (`Theme/` under src/DungeonMaster.App.UnitTests) are in form: T1's `desc_shape.py shape` output equals `contracts/desc-T1-expected.txt`, TOTAL `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=65 DTAB=0 DEND=0 DMID=0 FILESOUT=0` (base `DESC=121 DTAB=0 DEND=82 DMID=25 FILESOUT=4`), and the hidden boundary `POINT. int widens` in `Theme/MauiConversionMatrixTests.cs` is split.
- [ ] DoD2. The 4 T2 files (`Fixtures/`) are in form: equal to `contracts/desc-T2-expected.txt`, `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=50 DTAB=0 DEND=0 DMID=0 FILESOUT=0` (base `DESC=79 DTAB=0 DEND=48 DMID=19 FILESOUT=4`).
- [ ] DoD3. The 4 T3 files (the project root, `Assets/`, `Controls/`, `ViewModels/`) are in form: equal to `contracts/desc-T3-expected.txt`, `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=24 DTAB=0 DEND=0 DMID=0 FILESOUT=0` (base `DESC=40 DTAB=0 DEND=29 DMID=13 FILESOUT=4`).
- [ ] DoD4. No description line of src/DungeonMaster.App.UnitTests is kept out of form: every DEND line is joined, and no line of the tip census of that project has DTAB, DEND or DMID above 0.
- [ ] DoD5. Every rewritten line reads its `+` line in `contracts/C1-targets.md`: the three `summary_shape.py shape` outputs, whose DOCX fingerprints every `///` byte, equal `contracts/shape-T{1,2,3}-expected.txt`.
- [ ] DoD6. Words unchanged (discussion D3): per file DOCW equals the base file's, and the `doc_tokens.py shape` outputs equal the base outputs (`TOTAL FILES=4 DOCN=2595`, `DOCN=1135`, `DOCN=1032`).
- [ ] DoD7. Code unchanged: per file CODE and CODEX equal the base file's.
- [ ] DoD8. Bytes kept in the 12 changed files: LF per file as C1 section 4 gives, CR equal to LF, LONECR 0, BOM 0, XMLBAD 0.
- [ ] DoD9. The instruments can fail: the selftests print `SELFTEST PASS=30`, `29` and `17` with `FAIL=0`; `ctl_run.py` ends `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1, T2 and T3 (base `DIFFER=5 NOTFOUND=3`, `DIFFER=3 NOTFOUND=5`, `DIFFER=3 NOTFOUND=5`); and the App.UnitTests documentation-build control, injected into src/DungeonMaster.App.UnitTests on a scratch copy, prints `CS1570 DungeonMaster.App.UnitTests.csproj src 8`, `CS1574 DungeonMaster.App.UnitTests.csproj src 2` and `TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=0`.
- [ ] DoD10. src/DungeonMaster.App.UnitTests' census equals `contracts/desc-census-appunittests-expected.txt`, `TOTAL FILES=14 ONESPACE=0 I1=0 DESC=150 DTAB=0 DEND=0 DMID=0 FILESOUT=0` (control diff 26).
- [ ] DoD11. The description figures of all of `src` are the predicted tip's: `desc_shape.py census src` equals `contracts/desc-census-expected-src.txt`, `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=2778 DTAB=102 DEND=385 DMID=140 FILESOUT=38` (control diff 26).
- [ ] DoD12. No stray change in `src`: `summary_shape.py census src` equals `contracts/census-expected-src.txt` (control diff 24).
- [ ] DoD13. Only the `///` lines of the 12 owned files change: `git diff --minimal --numstat 74fa99c HEAD -- src` in the worktree prints the 12 lines of `contracts/numstat-expected.txt` (105 added, 206 deleted), and `doc_only.py check` over the saved `git diff --minimal -U0 74fa99c HEAD -- src` prints `FILES=12 ADDED=105 DELETED=206 DOC=311 NONDOC=0`.
- [ ] DoD14. The Debug solution builds from a fresh compile (`--no-incremental`, the first build after the edits) with `0 Warning(s)` and `0 Error(s)`.
- [ ] DoD15. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD16. The src/DungeonMaster.App.UnitTests documentation build (`--no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`) prints with `doc_diag.py` `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`, as at base.
- [ ] DoD17. Gate 3 trims the description-line backlog row, never removes it (discussion D9): it marks src/DungeonMaster.App.UnitTests done (150/0/0/0/0, no kept exception) and restates the row for src/DungeonMaster.Tests alone (DESC/DMID/DTAB/DEND/files out 1076/139/102/372/29), from the tip `src` census summed by first path segment, with the tip `src` TOTAL (`DESC=2778 DTAB=102 DEND=385 DMID=140 FILESOUT=38`).
- [ ] DoD18. Gate 3 appends row R1 (discussion D10) to `.sir/backlog.md`, its words as discussion.md gives them and its code spans as discussion.md line 34 names, after re-reading its facts at the Gate 3 base and restating any that moved at that ref.

## Scope

T1, T2 and T3 rewrite their files to the C1 targets: the description lines of one text block are joined and broken again only at sentence ends, every description line on `///` plus two tabs; tag-only lines keep their bytes; the `<c>` elements split across two lines in `DmThemeResolutionTests.cs` and `FakeDispatcher.cs` are joined with one space. T1, T2 and T3 edit with `Edit` or a Python byte edit that writes CRLF back, never build, and run in parallel. T4 verifies the tip after all three: the solution build, every suite, the App.UnitTests documentation build and its control, and the App.UnitTests and `src` censuses. The orchestrator runs the git evidence after T4 and before its review, and makes both backlog edits at Gate 3.

### Not in scope

- The description lines of src/DungeonMaster.Tests: route, the description-line backlog row, which Gate 3 trims to that one project with the figures of DoD17 (discussion D9); no separate disposition is needed (`.sir/lessons.md` line 85).
- The release-build work itself (a GitHub Actions workflow, a release asset, versioning): route, row R1, which Gate 3 appends (DoD18, discussion D10); no separate disposition is needed.
- `CreateDungeonPopupAutomationIdParityTests.cs` and `DatabasePathSelectionTests.cs`: already in form (11/0/0/0 and 0/0/0/0); nothing is deferred.
- Building src/DungeonMaster.App.UiTests: none of its files change and it sits outside the solution; nothing is deferred.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are discussion.md's base figures right | Yes: App.UnitTests 251/57/0/159/12 and every per-file figure of the 14 files; `src` 2879/197/102/544/50 | 1 | Architect and orchestrator re-ran `desc_shape.py census` in the worktree at `74fa99c` (the orchestrator's after its probe build, `obj` and `bin` present); equal to `contracts/desc-census-appunittests-base-74fa99c.txt` and `contracts/desc-census-base-74fa99c-src.txt` |
| Which DEND lines are joined and which kept (discussion D4) | All 159 joined; none legitimately ends otherwise, so no K13 | 1 | C1 section 5: every DEND line read (last character: letter or digit 142, `,` 7, `>` 5, em dash 3, `:` 2, both `:` lines mid-sentence); no single-line element, no `<list>`, `<item>` or `<see/>`-only line, no `?` or `!` on any `///` line; every target line ends in `.` |
| Is DEND an upper bound here, as discussion.md line 16 says | No: it is exact for this project, 159 of 159 are real breaks | 1 | C1 section 5 |
| Hidden sentence boundaries DMID cannot see | One (`POINT. int widens` in `Theme/MauiConversionMatrixTests.cs` base line 22), split by the targets; 0 remain | 1 | C1 section 3 scan: 1 of 251 lines at base, 0 of 150 at the tip; the orchestrator's run of T1 criterion 3's two greps printed `1`, `0` at base and `0`, `1` on the applied tip |
| Is any sentence split after an abbreviation | No: 4 suspects in 251 lines, each a real sentence end | 1 | `abbrev_scan.py scan` (C1 section 5), `contracts/abbrev-base-74fa99c.txt` |
| How many files change | All 12 out-of-form files; the 2 in-form files do not | 1 | C1 sections 1 and 4; the predictor changed exactly 12 of 14 files |
| Line length | No limit in section 9; joined lines may be long, as `src` already has | 1 | `disciplines/test.md` lines 405-413 |
| Does `python -I` alone stop `__pycache__` (discussion D5's "or `-I`") | No: an imported module's cache is still written; every command uses `python -I -B` | 1 | Architect's scratch fixture (`-I` wrote `__pycache__`, `-I -B` did not); C1 section 7; `doc_tokens.py` imports `summary_shape.py` |
| Build order (discussion D8) | T4's solution build runs first and with `--no-incremental`, the App.UnitTests documentation build after the suites, also with `--no-incremental`; both compile fresh, which is D8's purpose | 1 | `.sir/lessons.md` line 74; C1 section 9; precedent 20261215-1834-app-tests-description-lines |
| Build concurrency | No two builds at once: one project, shared `obj` and `bin`; T1-T3 never build and run in parallel; T4 builds serially after all three | 1 | C1 section 9; `src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj` line 32; `src/DungeonMaster.App/DungeonMaster.App.csproj` lines 135-137 |
| Injected defects in the shared tree | None: every control and the documentation-build control run on copies in the task's own scratch | 1 | C1 sections 6, 9 and 10 |
| Does the App.UnitTests documentation build have a must-fire control in its own project | Yes: `docctl_unittests.py` injects into one App.UnitTests file of each task on a scratch copy; doc_diag's APPCS1570 does not count App.UnitTests, so the counters are NON1591 and the per-project lines | 1 | C1 sections 7 and 10; `.sir/lessons.md` line 84; the orchestrator's run of T4 criterion 8's three commands printed the 3 `INJECTED` lines, `EXIT=0`, `CS1570 DungeonMaster.App.UnitTests.csproj src 8`, `CS1574 DungeonMaster.App.UnitTests.csproj src 2`, `TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=0` |
| Suite totals and T4's build figures | DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152; solution build 0/0; App.UnitTests documentation build `TOTAL LINES=176 NON1591=0` | 1 | Orchestrator's probe in the worktree at `74fa99c` (`state.json` `verification`) |
| Predicted git evidence | 12 numstat lines, 105 added and 206 deleted, every changed line a `///` line | 1 | Orchestrator: `git diff --no-index --minimal --numstat` and `-U0` per file, worktree against a tip built by an independent applier of `C1-targets.md` (`BAD=0`, byte-identical to the architect's in all 12 files); equal to `contracts/numstat-expected.txt`; `doc_only.py check` `FILES=12 ADDED=105 DELETED=206 DOC=311 NONDOC=0` (selftest 6/0) |
| Do the frozen criteria hold and fail as written | Yes: on the independently applied tip every T1-T3 instrument output equals its expected file and each control runner prints `MATCH=8`; at base each equals its base file and the change-asserting ones fail; every T4 census figure, grep, tasklist and control count reproduces | 1 | Orchestrator's runs in the worktree and on the applied tip |
| Writing route | `Edit`, or a Python byte edit that writes CRLF back; no backslash in any target line; the only non-ASCII character is U+2014 | 1 | C1 hazards H1-H4; `.sir/lessons.md` lines 20 and 68 |
| Who runs the git evidence | The orchestrator, after T4 and before its review, handing the output to T4's reviewer and recording it in `reviews/T4.md` | Gate 2 D1 | `.sir/lessons.md` line 49; C1 section 10 |
| Who makes the backlog edits | The orchestrator at Gate 3: the row-41 trim from T4 criterion 11's `src` census, and the R1 append, both recorded in `report.md` | Gate 2 D2 | Discussion D9 and D10; C1 section 11 |
| Agents | T1-T3 `sir-test-engineer` (test project), T4 `sir-backend-engineer` (verification), on opus; sir-git on haiku with each file's owning project (DungeonMaster.App.UnitTests) and the 72-column body wrap | Discussion D7 | manifest.json; precedent 20261215-1834-app-tests-description-lines; `.sir/lessons.md` lines 31 and 82 |

## Contracts

- [C1 — section 9 form for the description lines outside `<summary>` in src/DungeonMaster.App.UnitTests, the controls and the instruments](contracts/C1-description-form.md), with `contracts/C1-targets.md`, the frozen base and expected outputs (`contracts/{desc,shape}-T{1,2,3}-*.txt`, `contracts/tokens-T{1,2,3}-base-74fa99c.txt`, `contracts/desc-census-*`, `contracts/census-*-src.txt`, `contracts/ctl-T{1,2,3}-*-expected.txt`, `contracts/numstat-expected.txt`, `contracts/abbrev-base-74fa99c.txt`), this session's `contracts/ctl_run.py`, `docctl_unittests.py` and `doc_only.py`, and the reused `../20261210-2300-app-tests-summary-shape/contracts/desc_shape.py`, `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py`, and `../20261214-2312-production-description-lines/contracts/doc_tokens.py` and `abbrev_scan.py`.

## Open questions

None. Gate 2 decided D1 (the orchestrator runs DoD13's git evidence after T4 and before its review, hands it to T4's reviewer and records it in `reviews/T4.md`, as drafted) and D2 (the orchestrator makes DoD17's trim and DoD18's append at Gate 3, recorded in `report.md`, as drafted). No answer changed a criterion, a figure or a command. T1 20, T2 19, T3 19, T4 12, 70 in all.
