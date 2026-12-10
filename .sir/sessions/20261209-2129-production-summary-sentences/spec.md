# production-summary-sentences

Clear two backlog rows: one sentence per `<summary>` text line in the three production projects outside the App (App.Core, Application, Domain), and a true `<remarks>` on `MauiProgram.DatabasePathOverride`.

## Context

Base `main` at `cd50df4`. Row "Put each sentence of the 485 two-sentence `<summary>` text lines outside `src/DungeonMaster.App`" (filed by 20261209-1949-summary-sentences-handler-check): this session takes its production slice, 35 lines (`sentence_lines.py count` per project root at `cd50df4`: App.Core 21, Application 11, Domain 3), held in 34 `<summary>` elements across 22 files. 18 of those elements (16 App.Core, 2 Domain) already wrap a sentence across lines, so splitting at the boundary alone would leave them breaking dotnet-format section 9. Row "Correct the `<remarks>` on `MauiProgram.DatabasePathOverride`" (same session): `src/DungeonMaster.App/MauiProgram.cs:24-25` at `cd50df4` names `MauiWinUIApplication.CreateMauiApp()` as "the only production call site", while the callers are `Platforms/Windows/App.xaml.cs:28` and `Platforms/MacCatalyst/AppDelegate.cs:12`. Contracts C1 and C2 hold every figure with its command.

## Definition of done

- [ ] D1. No `<summary>` text line in `src/DungeonMaster.App.Core`, `src/DungeonMaster.Application` or `src/DungeonMaster.Domain` holds two sentences: the backlog row's count (`sentence_lines.py count`) prints `COUNT 0` for each project root, and both instruments' fixtures, holding the row's two controls, pass.
- [ ] D2. Each of the 34 elements reads exactly its target lines in C1 section 3, one sentence per `///<TAB><TAB>` line (each task's `summary_shape.py shape` output equals its `shape-T<n>-expected.txt`).
- [ ] D3. Words, punctuation and inline tags are unchanged in the 22 files (DOCW per file equals base), and no code line changes in the 22 files or in `MauiProgram.cs` (CODE and CODEX equal base).
- [ ] D4. The `DatabasePathOverride` remark reads exactly C2 section 2: it names both platform entry points, keeps the reason (they take no parameter), holds one sentence per line, and no longer contains `the only production call site` or `MauiWinUIApplication.CreateMauiApp()`.
- [ ] D5. Line endings and encoding preserved in the 23 files: CR equals LF, LONECR=0, BOM=0.
- [ ] D6. No other file of App.Core, Application, Domain or App changes: each project's tip `summary_shape.py census` equals its `census-expected-<project>.txt`.
- [ ] D7. The Debug solution builds from a fresh compile (`--no-incremental`, run first) with `0 Warning(s)` and `0 Error(s)`, and the documentation build reports `TOTAL LINES=186 NON1591=0 APPSRC1591=0 APPCS1570=0`, its must-fire control on Application and Domain printing `NON1591=6`.
- [ ] D8. Every suite passes with unchanged totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] D9. The session changes exactly the 23 paths the tasks own and leaves the worktree clean: `git -C C:/dm-wt/20261209-2129-production-summary-sentences diff --name-only cd50df4 HEAD` lists exactly those 23 paths and `git -C C:/dm-wt/20261209-2129-production-summary-sentences status --short` prints nothing, both run by the orchestrator after T5.

## Scope

Row 1, production slice: the 34 `<summary>` elements of C1 section 3, rebuilt one sentence per line (wrapped ones reflowed, rule S2), words unchanged. Row 2: the five-sentence `<remarks>` of `DatabasePathOverride`, its first sentence reworded and the element put one sentence per line (C2).

### Not in scope

- The four test projects' 450 lines of the same backlog row (DungeonMaster.Tests 325, App.Tests 56, App.UiTests 36, App.UnitTests 33 at `cd50df4`, per discussion.md); the row stays open with that figure.
- Out-of-form `<summary>` elements in the three projects that hold no sentence boundary (NOTFORM 20 in App.Core and 1 in Application at the tip, C1 section 6); carried to `.sir/backlog.md` at Gate 3 as a new row.
- Two-sentence lines in `<remarks>`, `<param>` and `<returns>` elements other than the `DatabasePathOverride` remark.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Wrapped elements holding a hit line | Reflow the whole element: join its text with single spaces and split at each sentence boundary (C1 S2) | 1 | dotnet-format section 9, `disciplines/backend.md:421` ("Never break a sentence across multiple `///` lines"); 18 of 34 elements wrap a sentence at `cd50df4` (T1 shape NOTFORM=33, T3 NOTFORM=2) |
| Is every predicate match a real boundary | Yes; no abbreviation followed by a capital among the 35 lines | 1 | Architect read all 35 lines and 34 elements (C1 S3) |
| The row's count | `sentence_lines.py` (the row's own definition); `summary_shape.py` MIDSENT is blind inside wrapped elements | 1 | C1 section 2; orchestrator re-ran: COUNT 21, 11, 3 at `cd50df4` |
| Census population | The census walk equals `git ls-files -- 'src/DungeonMaster.<project>/*.cs'` for all four projects (23, 76, 21, 79) | 1 | Orchestrator: walk and `git ls-files` lists compared with `diff`, exit 0 for each |
| doc_diag.py outside the App | Its NON1591 field sees Application and Domain; its App-only fields do not | 1 | C1 section 7 control, re-run by the orchestrator at `cd50df4`: `CS1570 ... Application ... 4`, `CS1574 ... Domain ... 2`, `TOTAL LINES=80 NON1591=6` |
| Build concurrency | No two builds at once in one worktree; only T5 builds, after T1-T4; T1-T4 run Python on their own files only | 1 | `.sir/lessons.md` line 29 (shared bin/obj locks); manifest `dependsOn` |
| Injected defects in the shared tree | None: every control runs on a copy in the task's scratch | 1 | C1 section 5, C2 section 4, C1 section 7 |
| Build-warning evidence | The solution build runs first and with `--no-incremental` | 1 | `.sir/lessons.md` line 74; orchestrator ran it at `cd50df4`: exit 0, `0 Warning(s)`, `0 Error(s)` |
| Remark scope | The whole `<remarks>` goes one sentence per line; only sentence 1's words change | 1 | Gate 1 decision ("Section 9 form"); C2 R2 (four of five sentences wrap at `cd50df4`) |
| Remark cref | `<see cref="CreateMauiApp"/>` resolves inside `MauiProgram`; platform files named with `<c>` | 1 | `MauiProgram.cs:48` at `cd50df4` already holds that cref; the platform types exist only in their own TFM |

## Contracts

- [C1 — production summary sentences and their instruments](contracts/C1-production-summary-sentences.md), with `contracts/shape-T1..T3-{base-cd50df4,expected}.txt` and `contracts/census-{base-cd50df4,expected}-{App.Core,Application,Domain,App}.txt`, and the reused `../20261209-1756-app-summary-docs/contracts/summary_shape.py`, `doc_diag.py` and `../20261209-1949-summary-sentences-handler-check/contracts/sentence_lines.py`.
- [C2 — the `DatabasePathOverride` remark](contracts/C2-mauiprogram-remark.md), with `contracts/shape-T4-{base-cd50df4,expected}.txt`.

## Open questions

None.
