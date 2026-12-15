# app-description-lines

Bring every `///` description line outside `<summary>` in `src/DungeonMaster.App` into dotnet-format section 9 form, words unchanged, as the App slice of backlog row 41 (the description-line row filed by 20261210-2300-app-tests-summary-shape).

## Context

Base `main` at `97dbf47`. Re-measured in the worktree by the architect and again by the orchestrator: `desc_shape.py census src/DungeonMaster.App` prints `TOTAL FILES=79 ONESPACE=0 I1=0 DESC=778 DTAB=9 DEND=377 DMID=123 FILESOUT=38`, equal to `contracts/desc-census-app-base-97dbf47.txt` and to discussion.md's figures, in the 38 files discussion.md lists. Of the 377 DEND lines, 375 break a sentence in its middle and are joined; two legitimately end without a `.`. Contract C1 holds every target byte (`contracts/C1-targets.md`, 114 hunks, 495 lines to 246 in 38 files), every frozen figure and control with its command, and the instruments: the reused `desc_shape.py`, `summary_shape.py`, `doc_diag.py`, `doc_tokens.py` and `abbrev_scan.py`, and this session's `ctl_run.py`, `docctl_app.py` and `doc_only.py`. After the joins, four lines are still counted out of form by the instrument without being out of form by section 9 (kept exceptions K1-K4, C1 section 5; Gate 2 D1).

## Definition of done

- [ ] DoD1. The 13 T1 files (Behaviors, Controls, Converters, Graphics under src/DungeonMaster.App) are in form: T1's `desc_shape.py shape` output equals `contracts/desc-T1-expected.txt`, TOTAL `TOTAL FILES=13 ONESPACE=0 I1=0 DESC=153 DTAB=0 DEND=1 DMID=1 FILESOUT=2` (base `DESC=225 DTAB=0 DEND=121 DMID=47 FILESOUT=13`).
- [ ] DoD2. The 11 T2 files (the src/DungeonMaster.App root, Platforms, Services, Theme) are in form: equal to `contracts/desc-T2-expected.txt`, `TOTAL FILES=11 ONESPACE=0 I1=0 DESC=106 DTAB=0 DEND=0 DMID=0 FILESOUT=0` (base `DESC=184 DTAB=0 DEND=116 DMID=38 FILESOUT=11`).
- [ ] DoD3. The 14 T3 files (ViewModels, Views under src/DungeonMaster.App) are in form: equal to `contracts/desc-T3-expected.txt`, `TOTAL FILES=14 ONESPACE=0 I1=0 DESC=164 DTAB=0 DEND=2 DMID=0 FILESOUT=2` (base `DESC=263 DTAB=9 DEND=140 DMID=38 FILESOUT=14`).
- [ ] DoD4. Exactly four description lines of src/DungeonMaster.App are counted out of form, the kept exceptions K1-K4 of C1 section 5, each on one line (its `grep -c` prints 1 at the tip, 0 at base): K1 `NotebookView.xaml.cs` and K3 `DungeonHeaderViewModel.cs` (a parenthesised sentence, its period inside the closing parenthesis; DEND), K2 `DmPopup.xaml.cs` (one sentence holding `e.g. <c>`, which the DMID regex reads as a boundary; DMID), K4 `IDungeonEditingContext.cs` (a colon lead-in to the `<para>` blocks after it; DEND).
- [ ] DoD5. Every rewritten line reads its `+` line in `contracts/C1-targets.md`: the three `summary_shape.py shape` outputs, whose DOCX fingerprints every `///` byte, equal `contracts/shape-T{1,2,3}-expected.txt`.
- [ ] DoD6. Words unchanged (discussion D3): per file DOCW equals the base file's, and the `doc_tokens.py shape` outputs equal the base outputs (`TOTAL FILES=13 DOCN=5161`, `FILES=11 DOCN=3737`, `FILES=14 DOCN=5534`).
- [ ] DoD7. Code unchanged: per file CODE and CODEX equal the base file's.
- [ ] DoD8. Bytes kept in the 38 changed files: LF per file as C1 section 4 gives, CR equal to LF, LONECR 0, BOM 0, XMLBAD 0.
- [ ] DoD9. The instruments can fail: the selftests print `SELFTEST PASS=30`, `29` and `17` with `FAIL=0`; `ctl_run.py` ends `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1, T2 and T3 (base `DIFFER=5 NOTFOUND=3`, `DIFFER=5 NOTFOUND=3`, `DIFFER=4 NOTFOUND=4`); and the App documentation-build control, injected into src/DungeonMaster.App on a scratch copy, prints `TOTAL LINES=108 NON1591=6 APPSRC1591=0 APPCS1570=6`.
- [ ] DoD10. src/DungeonMaster.App's census equals `contracts/desc-census-app-expected.txt`, `TOTAL FILES=79 ONESPACE=0 I1=0 DESC=529 DTAB=0 DEND=3 DMID=1 FILESOUT=4` (control diff 78).
- [ ] DoD11. The description figures of all of `src` are the predicted tip's: `desc_shape.py census src` equals `contracts/desc-census-expected-src.txt`, `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=3005 DTAB=162 DEND=727 DMID=253 FILESOUT=76` (control diff 78).
- [ ] DoD12. No stray change in `src`: `summary_shape.py census src` equals `contracts/census-expected-src.txt` (control diff 76).
- [ ] DoD13. Only the `///` lines of the 38 owned files change: `git diff --minimal --numstat 97dbf47 HEAD -- src` in the worktree prints the 38 lines of `contracts/numstat-expected.txt` (246 added, 495 deleted), and `doc_only.py check` over the saved `git diff --minimal -U0 97dbf47 HEAD -- src` prints `FILES=38 ADDED=246 DELETED=495 DOC=741 NONDOC=0`.
- [ ] DoD14. The Debug solution builds from a fresh compile (`--no-incremental`, the first build after the edits) with `0 Warning(s)` and `0 Error(s)`.
- [ ] DoD15. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] DoD16. The src/DungeonMaster.App documentation build (`--no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`) prints with `doc_diag.py` `TOTAL LINES=186 NON1591=0 APPSRC1591=0 APPCS1570=0`, as at base.
- [ ] DoD17. Gate 3 trims backlog row 41, never removes it (discussion D9): it restates the row for src/DungeonMaster.App.Tests, src/DungeonMaster.App.UnitTests and src/DungeonMaster.Tests from the tip `src` census summed by first path segment (DESC/DMID/DTAB/DEND/files out 305/56/60/191/29, 251/57/0/159/12, 1076/139/102/372/29), marks src/DungeonMaster.App done, and names K1-K4 beside E1 and E2 as the kept exceptions of the projects done.

## Scope

T1, T2 and T3 rewrite their files to the C1 targets: the lines of one text block are joined and broken again only at sentence ends, every description line on `///` plus two tabs; `ToolTileView.xaml.cs`'s nine three-tab lines lose one tab; the one sentence boundary the DMID regex cannot see (`. _imageCache` in `FloorMapDrawable.cs`) is split too. T1, T2 and T3 edit with `Edit` or a Python byte edit that writes CRLF back, never build, and run in parallel. T4 verifies the tip after all three: the solution build, every suite, the App documentation build and its control, and the App and `src` censuses. The orchestrator runs the git evidence after T4 and before its review, and trims row 41 at Gate 3.

### Not in scope

- The description lines of src/DungeonMaster.App.Tests, src/DungeonMaster.App.UnitTests and src/DungeonMaster.Tests: route, backlog row 41, which Gate 3 trims to these three projects with the figures of DoD17 (discussion D9).
- Changing the punctuation or words of K1-K4 to end them in `.` or clear DMID: discussion D3 forbids changing words or punctuation; all four are settled here as kept exceptions (Gate 2 D1) and named in row 41's restatement, so nothing is deferred.
- Building src/DungeonMaster.App.UiTests: it references no project (no `ProjectReference` in its csproj), sits outside the solution and none of its files change; nothing is deferred.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are discussion.md's base figures right | Yes: App 778/9/377/123/38, `src` 3254/171/1101/375/110, every per-file figure of the 38 files | 1 | Architect and orchestrator re-ran `desc_shape.py census` in the worktree at `97dbf47`; equal to `contracts/desc-census-app-base-97dbf47.txt` and `contracts/desc-census-base-97dbf47-src.txt` |
| Which DEND lines are joined and which kept (discussion D4) | 375 joined; 2 legitimately end otherwise (`DungeonHeaderViewModel.cs` base line 64 `.)`, `IDungeonEditingContext.cs` base line 13 `:`) | 1 | C1 section 5; every DEND line read by the architect |
| Can any line be rebuilt into form by moving a tag | No: 0 single-line elements in `src`, 0 `<code>` or `<list>` bodies in App; DTAB 9 is only `ToolTileView.xaml.cs`'s three-tab lines | 1 | C1 section 5 greps, each with a fixture that must match |
| Which lines stay counted out of form | K1-K4, kept as recorded exceptions (Gate 2 D1); App ends `DEND=3 DMID=1 FILESOUT=4`, so discussion D4's "DMID reaches 0" holds for every line but K2, which would need a word change | Gate 2 D1 | C1 section 5; `disciplines/backend.md` lines 417-420 |
| Hidden sentence boundaries DMID cannot see | One (`a Parallel call. _imageCache` in `FloorMapDrawable.cs`), split by the targets; 0 remain | 1 | C1 section 3 scan over the App's description lines: base 1, tip 0 |
| Is any sentence split after an abbreviation | No; K2's `e.g.` is mid-sentence | 1 | `abbrev_scan.py scan` over the 79 files: `TOTAL DESCLINES=778 SUSPECTS=29`, each read; the orchestrator's re-run equals `contracts/abbrev-base-97dbf47.txt` |
| Line length | No limit in section 9; some joined lines exceed 300 columns, as `src` already does | 1 | `disciplines/backend.md` lines 412-420 |
| Build concurrency | No two builds at once: one project, shared `obj` and `bin`; T1-T3 never build and run in parallel; T4 builds serially after all three | 1 | `src/DungeonMaster.App/DungeonMaster.App.csproj` lines 135-137; C1 section 9 |
| Injected defects in the shared tree | None: every control and the documentation-build control run on copies in the task's own scratch | 1 | C1 sections 6, 9 and 10 |
| Does the App documentation build have a must-fire control in its own project | Yes: `docctl_app.py` injects into one App file of each task on a scratch copy built `-f net10.0`, the plain TFM, which avoids the MAX_PATH XAML trap | 1 | C1 section 10; `.sir/lessons.md` line 84; the orchestrator's re-run printed `TOTAL LINES=108 NON1591=6 APPSRC1591=0 APPCS1570=6` |
| Build-warning evidence | T4's solution build runs first and with `--no-incremental`, and the App documentation build with `--no-incremental` | 1 | `.sir/lessons.md` line 74 |
| Suite totals and T4's build figures | DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152; solution build 0/0; App documentation build `TOTAL LINES=186 NON1591=0` | 1 | Orchestrator's probe in the worktree at `97dbf47`, with T4 criteria 2-7's commands; T4 criteria 3-6's greps run on that log print 3, 1, 0, 1, 1 |
| Predicted git evidence | 38 numstat lines, 246 added and 495 deleted, every changed line a `///` line | 1 | Orchestrator: `git diff --no-index --minimal --numstat` and `-U0` per file, worktree against a tip built by an independent applier of `C1-targets.md`; equal to `contracts/numstat-expected.txt`, `doc_only.py` `NONDOC=0` (selftest 6/0) |
| Do the frozen criteria hold and fail as written | Yes: on the independently applied tip every T1-T3 instrument output equals its expected file and each control runner prints `MATCH=8`; at base each equals its base file and the change-asserting ones fail; every T4 census figure and control count reproduces | 1 | Orchestrator's runs in the worktree and on the applied tip, which is byte-identical to the architect's predicted tip in all 79 App files |
| Writing route | `Edit`, or a Python byte edit that writes CRLF back; no backslash in any target line; non-ASCII only U+2014 and U+2026 | 1 | C1 hazards; `.sir/lessons.md` lines 20 and 68 |
| Who runs the git evidence | The orchestrator, after T4 and before its review, handing the output to T4's reviewer | 1 | `.sir/lessons.md` line 49; C1 section 10 |
| Agents | T1-T4 `sir-backend-engineer` (production code; T4 verifies), on opus; sir-git on haiku with each file's owning project (DungeonMaster.App) and the 72-column body wrap | Discussion D7 | manifest.json; `.sir/lessons.md` lines 31 and 82 |

## Contracts

- [C1 — section 9 form for the description lines outside `<summary>` in src/DungeonMaster.App, the kept exceptions, the controls and the instruments](contracts/C1-description-form.md), with `contracts/C1-targets.md`, the frozen base and expected outputs (`contracts/{desc,shape}-T{1,2,3}-*.txt`, `contracts/tokens-T{1,2,3}-base-97dbf47.txt`, `contracts/desc-census-*`, `contracts/census-*-src.txt`, `contracts/ctl-T{1,2,3}-*-expected.txt`, `contracts/numstat-expected.txt`, `contracts/abbrev-base-97dbf47.txt`), this session's `contracts/ctl_run.py`, `docctl_app.py` and `doc_only.py`, and the reused `../20261210-2300-app-tests-summary-shape/contracts/desc_shape.py`, `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py`, and `../20261214-2312-production-description-lines/contracts/doc_tokens.py` and `abbrev_scan.py`.

## Open questions

None. Gate 2 decided D1 (K1-K4 kept as recorded exceptions, words and punctuation unchanged, as drafted), D2 (the orchestrator runs the git evidence of DoD13 after T4 and before its review, hands it to T4's reviewer and records it in `reviews/T4.md`, as drafted) and D3 (the row 41 trim of DoD17 is the orchestrator's at Gate 3, restated from T4 criterion 11's `src` census and recorded in `report.md`, as drafted). No answer changed a criterion: T1 21, T2 19, T3 21, T4 12, 73 in all.
