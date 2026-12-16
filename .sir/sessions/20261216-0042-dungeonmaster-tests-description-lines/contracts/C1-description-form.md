# C1: section 9 form for the description lines outside `<summary>` in src/DungeonMaster.Tests

Session 20261216-0042-dungeonmaster-tests-description-lines. Frozen at Gate 2. Base `main` at `5085b8b` (`5085b8bd6c3bb56944baec4debae6bef99865be8`). Every figure below was measured by the architect in the worktree `C:/dm-wt/20261216-0042-dungeonmaster-tests-description-lines` at that commit, or on a byte copy of it (or of the predicted tip) in the architect's scratch directory, with the command named beside it; the solution build and suite figures of section 10 are the orchestrator's probe at `5085b8b` (session `state.json` `verification`), and are labelled so. `<C>` abbreviates this directory, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261216-0042-dungeonmaster-tests-description-lines/contracts`; `<WT>` abbreviates the worktree and `<DMT>` abbreviates `<WT>/src/DungeonMaster.Tests`. A criterion always spells all three out in full. This contract mirrors C1 of session 20261215-2125-app-unittests-description-lines, the App.UnitTests slice of the same backlog row (`.sir/backlog.md` line 41 at `5085b8b`, read with `grep -n` in the worktree, byte-identical to the main checkout's copy by `cmp`), of which this is the last project.

## 1. Scope: tasks and files

Every file is under `<DMT>`, the project src/DungeonMaster.Tests, and only these 26 files change.

| Task | Files (relative to `<DMT>`, in command order) |
|---|---|
| T1 | `App/Theme/BindablePropertyDefaultsMatchTokensTests.cs` `App/Theme/DmThemeKeysResolveTests.cs` `App/Theme/GeometryScaleTests.cs` `App/Theme/IconFontCoverageTests.cs` `App/Theme/IconFontFixture.cs` `App/Theme/IconFontFixtureTests.cs` `App/Theme/ImplicitStyleTests.cs` (7) |
| T2 | `App/Theme/RepoPaths.cs` `App/Theme/ThemeSource.cs` `App/Theme/TokenBindingFixture.cs` `App/Theme/TokenTypeMatchesTargetPropertyTests.cs` `App/Theme/TrueTypeCmap.cs` `App/Theme/TrueTypeCmapTests.cs` (6) |
| T3 | `App/Accessibility/FloorExpandToggleTests.cs` `App/Accessibility/SemanticDescriptionTests.cs` (2) |
| T4 | `App/Layout/FloorDragHandleDropTargetTests.cs` `App/Layout/FloorDragHandleTests.cs` (2) |
| T5 | `App/ViewModels/FailureIsSurfacedTests.cs` `App/ViewModels/ResultSentinelIsAbsentTests.cs` `App/Views/PlaceVertexOutcomeIsEnsuredTests.cs` `AppCore/FloorReorderKeysTests.cs` `Application/Common/Handlers/CommandHandlerTestBase.cs` `Application/Common/Handlers/DungeonNotFoundHandlerTestBase.cs` `Application/Features/Dungeons/Validators/NonFiniteScaleRejectionTests.cs` `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` `Infrastructure/Persistence/DateTimeNowIsAbsentTests.cs` (9) |
| T6 | no file: verification of the tip (section 10) |

The split (discussion D6) is by folder, `App/Theme/` in two halves: T1 135 base description lines rewritten in 30 hunks; T2 95 in 30; T3 104 in 23; T4 109 in 19; T5 39 in 12 (counted from section 3's hunks). T3 and T4 hold 82 of the 102 DTAB lines, T1 the other 20 (`App/Theme/IconFontCoverageTests.cs`).

Re-measured: `python -I -B C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py census <DMT>` printed 140 lines ending `TOTAL FILES=139 ONESPACE=0 I1=0 DESC=1076 DTAB=102 DEND=372 DMID=139 FILESOUT=29`, frozen as `<C>/desc-census-dmtests-base-5085b8b.txt`; its 29 lines with DTAB + DEND + DMID above 0 are discussion.md's 29 paths with discussion.md's per-file figures. Three of the 29 do not change, because every counted line in them is a kept exception (section 5): `App/Theme/ConfirmButtonStateParityTests.cs` (26/0/1/0), `App/Theme/ThemeHygieneTests.cs` (39/0/3/0) and `Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` (8/0/1/0), DESC/DTAB/DEND/DMID; no task owns them. The predictor of section 3 was run over all 139 files the census lists and changed exactly the 26 of the table above (a byte comparison of each predicted file against the worktree file, `FILES=139 CHANGED=26`).

## 2. Rules

- **R1 form** (dotnet-format section 9: `disciplines/test.md` heading at line 405, rules at lines 410 (tag descriptions on a new line, two tabs from `///`), 411 (complete sentences ending with a period), 412 and 413 (line breaks only at sentence boundaries, never a sentence across `///` lines); the same rules in `disciplines/backend.md` heading at line 410, rules at lines 415-418; each read with `grep -n`): every description line outside `<summary>` is `///` followed by exactly two tabs and one complete sentence; no sentence runs across two `///` lines and no line holds two sentences. Section 9 states no other indentation for content nested in `<para>` or `<list>`: a description line inside `<para>` takes two tabs like any other (section 5). desc_shape.py measures it: DTAB 0 and DMID 0 over all of src/DungeonMaster.Tests, and DEND 10, the ten kept exceptions of section 5 and no other line.
- **R2 targets**: every rewritten line reads exactly its `+` line in `<C>/C1-targets.md`; summary_shape.py's DOCX (the fingerprint of every `///` line's exact bytes) equals the value in `<C>/shape-<task>-expected.txt`.
- **R3 words** (discussion D3): only line breaks and indentation move. Per file, summary_shape.py's DOCW and doc_tokens.py's DOCN and DOCT equal their base values. DOCW alone cannot see two words joined into one; DOCT can (control c4 of section 6).
- **R4 code**: every non-`///` line stays byte-identical: per file CODE and CODEX equal their base values.
- **R5 bytes**: CRLF terminators kept (CR equal to LF), LONECR 0, BOM unchanged (0 in all 26 files at base and at the target), XMLBAD 0.
- **R6 tags**: no tag line moves, is added or is removed. Every tag-only line (`<remarks>`, `</remarks>`, `<para>`, `</para>`, `<param ...>`, `</param>`, `<returns>`, `</returns>`, `<typeparam ...>`, `<list ...>`, `<item>`, `<description>` and the like) keeps its bytes, including the one-space `/// <remarks>` lines and the two-tab `///<TAB><TAB><para>` lines around the 102 three-tab lines. None of the 741 `-` and `+` lines of `<C>/C1-targets.md` is a tag-only line, a blank `///` line or a `<summary>` line (architect scan over the listing: `LINES 741 TAGONLY-OR-SUMMARY 0`).

## 3. Targets

`<C>/C1-targets.md` lists every hunk: T1 30 hunks, 135 base lines to 68; T2 30 hunks, 95 to 61; T3 23 hunks, 104 to 49; T4 19 hunks, 109 to 54; T5 12 hunks, 39 to 27; 114 hunks, 482 base lines to 259, in 26 files. Each target was produced by the architect's predictor, which joins the description lines of one text block (consecutive description lines outside `<summary>` at one indent, ending at a tag-only line, a blank `///` line or a non-`///` line) with one space and splits them again after every `.`, `.)`, `."`, `.</b>` or `.</i>` followed by whitespace, except after `e.g.`, `i.e.`, `etc.`, `vs.` or `cf.` and except inside a tag or an open inline element, writing each sentence as indent, `///`, two tabs. That is desc_shape.py's DMID regex `\.\s+[A-Z0-9<("]` widened to any following character and to a closing `)`, `"`, `</b>` or `</i>` after the period; the predictor flagged every split it made beyond DMID's (one, `App/Theme/GeometryScaleTests.cs` base lines 24-25, `<c>Padding="</c>.` then `contracts/theme-source.md §3.5 measured`, a sentence opening on a lowercase path, which the base already breaks there and the target keeps) and every split it declined inside an element or after an abbreviation (none). The listing rows of `App/Theme/ThemeHygieneTests.cs` base lines 100-101 are held out of the join (section 5, K15 and K16).

- **Hidden boundaries**: none. `python -I -B <C>/hidden_scan.py <DMT> <the 139 files>` (frozen this session as an authoring instrument; `SELFTEST PASS=4 FAIL=0`, a fixture `///<TAB><TAB>One. two.` that must match and `///<TAB><TAB>One. Two.` that must not) prints `TOTAL DESCLINES=1076 HIDDEN=0 CLOSED=0` at base (frozen as `<C>/hidden-base-5085b8b.txt`) and `TOTAL DESCLINES=853 HIDDEN=0 CLOSED=0` on the predicted tip: no DESC line holds a `.` then whitespace then a character DMID does not open on, and none holds a `.)`, `."`, `.</b>` or `.</i>` then whitespace then a DMID opener. 1076 and 853 equal the base and tip census DESC. Unlike App.UnitTests' `POINT. int widens`, src/DungeonMaster.Tests has no sentence boundary DMID cannot see, so no task carries a hidden-boundary criterion.
- **Abbreviations**: none in a rewritten block (section 5, inverse hole).

An independent applier of `C1-targets.md` (scratch `apply_targets.py`: parse each hunk's `-` and `+` lines, `<TAB>` read as 0x09, require the `-` block CRLF-joined and CRLF-terminated to occur exactly once in the worktree file, replace it with the `+` block) reproduced the predicted tip byte for byte: `APPLIED FILES=26 HUNKS=114 IDENTICAL=26 DIFFERENT=0 BAD=0`.

The architect read every `+` line of the listing (259) and each split is a real sentence boundary, including the short capitalised headings the base already wrote at the start of longer lines (`MASTER-164.`, `WHAT WAS BROKEN.`, `NOTHING HERE ASSERTS.`, `MASTER-068 / TEST-017.`) and the citation sentence `<c>MASTER-040</c>.` in `App/Accessibility/SemanticDescriptionTests.cs`, which the base already set after a sentence end on one line (a DMID boundary). Every join of a line ending in `:` continues one sentence (`App/Accessibility/FloorExpandToggleTests.cs` base 20, `App/Layout/FloorDragHandleTests.cs` base 151 and 222, `App/Theme/BindablePropertyDefaultsMatchTokensTests.cs` base 27, `App/Theme/DmThemeKeysResolveTests.cs` base 47). All 259 `+` lines end in `.`; none ends in whitespace; none holds a backslash; the only non-ASCII characters in them are the em dash U+2014 (60 occurrences, bytes E2 80 94), the ellipsis U+2026 (2, bytes E2 80 A6) and the en dash U+2013 (1, bytes E2 80 93), written as the characters themselves.

The predicted tip copies yield these frozen outputs (the base outputs beside them were measured on the worktree at `5085b8b`). All expected and base files in `<C>` are written with LF terminators; every comparison uses `diff --strip-trailing-cr`, and `ctl_run.py` reads them with CRLF folded to LF.

| Command (run in the worktree) | Expected output | Base output |
|---|---|---|
| T1 description: `python -I -B .../desc_shape.py shape <DMT> <7 T1 files>` | `<C>/desc-T1-expected.txt` (8 lines, `TOTAL FILES=7 ONESPACE=0 I1=0 DESC=160 DTAB=0 DEND=0 DMID=0 FILESOUT=0`) | `<C>/desc-T1-base-5085b8b.txt` (`TOTAL FILES=7 ONESPACE=0 I1=0 DESC=227 DTAB=20 DEND=103 DMID=36 FILESOUT=7`) |
| T1 summary: `python -I -B .../summary_shape.py shape <DMT> <7 T1 files>` | `<C>/shape-T1-expected.txt` (8 lines, TOTAL `TOTAL FILES=7 SUMMARIES=101 SUMBLOCKS=101 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`, as at base) | `<C>/shape-T1-base-5085b8b.txt` |
| T1 tokens: `python -I -B .../doc_tokens.py shape <DMT> <7 T1 files>` | `<C>/tokens-T1-base-5085b8b.txt` (unchanged: 8 lines, `TOTAL FILES=7 DOCN=6662`) | the same file |
| T2, its 6 files | `<C>/desc-T2-expected.txt` (7 lines, `TOTAL FILES=6 ONESPACE=0 I1=0 DESC=203 DTAB=0 DEND=2 DMID=0 FILESOUT=2`: K17 and K18), `<C>/shape-T2-expected.txt` (TOTAL `TOTAL FILES=6 SUMMARIES=106 SUMBLOCKS=106 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T2-base-5085b8b.txt` (`TOTAL FILES=6 DOCN=5750`) | `<C>/desc-T2-base-5085b8b.txt` (`TOTAL FILES=6 ONESPACE=0 I1=0 DESC=237 DTAB=0 DEND=66 DMID=30 FILESOUT=6`), `<C>/shape-T2-base-5085b8b.txt` |
| T3, its 2 files | `<C>/desc-T3-expected.txt` (3 lines, `TOTAL FILES=2 ONESPACE=0 I1=0 DESC=55 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T3-expected.txt` (TOTAL `TOTAL FILES=2 SUMMARIES=28 SUMBLOCKS=28 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T3-base-5085b8b.txt` (`TOTAL FILES=2 DOCN=1888`) | `<C>/desc-T3-base-5085b8b.txt` (`TOTAL FILES=2 ONESPACE=0 I1=0 DESC=110 DTAB=38 DEND=80 DMID=25 FILESOUT=2`), `<C>/shape-T3-base-5085b8b.txt` |
| T4, its 2 files | `<C>/desc-T4-expected.txt` (3 lines, `TOTAL FILES=2 ONESPACE=0 I1=0 DESC=54 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T4-expected.txt` (TOTAL `TOTAL FILES=2 SUMMARIES=14 SUMBLOCKS=14 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T4-base-5085b8b.txt` (`TOTAL FILES=2 DOCN=1724`) | `<C>/desc-T4-base-5085b8b.txt` (`TOTAL FILES=2 ONESPACE=0 I1=0 DESC=109 DTAB=44 DEND=88 DMID=33 FILESOUT=2`), `<C>/shape-T4-base-5085b8b.txt` |
| T5, its 9 files | `<C>/desc-T5-expected.txt` (10 lines, `TOTAL FILES=9 ONESPACE=0 I1=0 DESC=87 DTAB=0 DEND=3 DMID=0 FILESOUT=1`: K20-K22), `<C>/shape-T5-expected.txt` (TOTAL `TOTAL FILES=9 SUMMARIES=63 SUMBLOCKS=63 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T5-base-5085b8b.txt` (`TOTAL FILES=9 DOCN=3344`) | `<C>/desc-T5-base-5085b8b.txt` (`TOTAL FILES=9 ONESPACE=0 I1=0 DESC=99 DTAB=0 DEND=30 DMID=15 FILESOUT=9`), `<C>/shape-T5-base-5085b8b.txt` |
| DungeonMaster.Tests census (T6): `python -I -B .../desc_shape.py census <DMT>` | `<C>/desc-census-dmtests-expected.txt` (140 lines, `TOTAL FILES=139 ONESPACE=0 I1=0 DESC=853 DTAB=0 DEND=10 DMID=0 FILESOUT=6`) | `<C>/desc-census-dmtests-base-5085b8b.txt` (`... DESC=1076 DTAB=102 DEND=372 DMID=139 FILESOUT=29`) |
| `src` censuses (T6): `desc_shape.py census <WT>/src`, `summary_shape.py census <WT>/src` | `<C>/desc-census-expected-src.txt` (419 lines, `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=2555 DTAB=0 DEND=23 DMID=1 FILESOUT=15`), `<C>/census-expected-src.txt` (419 lines, `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2154 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`) | `<C>/desc-census-base-5085b8b-src.txt` (`TOTAL FILES=418 ONESPACE=0 I1=0 DESC=2778 DTAB=102 DEND=385 DMID=140 FILESOUT=38`, equal to discussion.md's), `<C>/census-base-5085b8b-src.txt` (the same TOTAL as expected) |
| Line changes (orchestrator): `git diff --minimal --numstat 5085b8b HEAD -- src` in the worktree | `<C>/numstat-expected.txt` (26 lines, 259 added, 482 deleted) | none |
| Doc-only lines (orchestrator): `git diff --minimal -U0 5085b8b HEAD -- src` saved, then `python -I -B <C>/doc_only.py check <saved diff>` | exactly one line, `FILES=26 ADDED=259 DELETED=482 DOC=741 NONDOC=0` | none |

`...` stands for `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py`, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py` and `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/doc_tokens.py` respectively. Each `shape` command prints one line per file, in the order the files are named, then a `TOTAL` line; each `census` prints one line per `.cs` file of the root in sorted order (skipping `bin` and `obj`), then a `TOTAL` line. A criterion quoting either names the lines it means. File order in every command is section 1's.

The `src` expected files were measured on a scratch copy of `<WT>/src` (skipping `bin`, `obj` and `TestResults`; 418 `.cs` files) with the 26 files replaced by their predicted copies; against the base files every differing line is a `DungeonMaster.Tests/` line or the TOTAL line (`diff --strip-trailing-cr <base> <expected> | grep '^[<>]' | grep -vc 'DungeonMaster.Tests/\|TOTAL'` printed 0 for both). The base files are the worktree's own census outputs at `5085b8b`. Over the 29 out-of-form files, `doc_tokens.py shape` prints `TOTAL FILES=29 DOCN=22026` on both the worktree and the predicted copy, every per-file line identical (`diff` exit 0); over the same 29 files summary_shape.py's per-file fields differ only in LF, CR and DOCX, in exactly the 26 changed files, and not at all in the 3 others (field-by-field comparison by the architect).

Must-fire control for each comparison: `diff --strip-trailing-cr <base file> <expected file> | grep -c '^[<>]'` prints desc-T1 16, desc-T2 14, desc-T3 6, desc-T4 6, desc-T5 20, shape-T1 14, shape-T2 12, shape-T3 4, shape-T4 4, shape-T5 18, DungeonMaster.Tests census 54, `src` desc census 54, `src` summary census 52.

The numstat file was predicted with difflib on each file's bytes split on LF; for every file its matched-line count equals the longest common subsequence (computed separately by dynamic programming, `LCSMISMATCH 0`), which is what `--minimal` reports (`.sir/lessons.md` line 64); paths are in byte order, as git prints them. The doc-only figure was measured by running `doc_only.py check` over a unified `-U0` diff of the base and predicted copies written from the same difflib opcodes: `FILES=26 ADDED=259 DELETED=482 DOC=741 NONDOC=0`. The architect runs no git (agent rule), so neither figure was measured with git; the orchestrator may confirm both before the freeze with `git diff --no-index --minimal --numstat` over the worktree's files and a copy built by applying `C1-targets.md`, and confirms both against git at the tip (section 10).

## 4. Per-file figures

DESC / DTAB / DEND / DMID at base, then at the target, from the frozen desc files; LF from the frozen shape files. CR equals LF, LONECR 0 and BOM 0 in every row at both ends; CODE, CODEX, DOCW, XMLBAD (0), SUMMARIES, SUMBLOCKS, NOTFORM and MIDSENT are equal at both ends in every row (the frozen shape files; field-by-field comparison by the architect: only LF, CR and DOCX differ, in all 26).

| Task | File (under `src/DungeonMaster.Tests`) | Base | Target | LF base -> target |
|---|---|---|---|---|
| T1 | App/Theme/BindablePropertyDefaultsMatchTokensTests.cs | 18/0/15/5 | 8/0/0/0 | 75 -> 65 |
| T1 | App/Theme/DmThemeKeysResolveTests.cs | 48/0/39/15 | 24/0/0/0 | 311 -> 287 |
| T1 | App/Theme/GeometryScaleTests.cs | 90/0/16/6 | 80/0/0/0 | 1224 -> 1214 |
| T1 | App/Theme/IconFontCoverageTests.cs | 26/20/18/6 | 14/0/0/0 | 210 -> 198 |
| T1 | App/Theme/IconFontFixture.cs | 22/0/11/3 | 14/0/0/0 | 175 -> 167 |
| T1 | App/Theme/IconFontFixtureTests.cs | 4/0/3/1 | 2/0/0/0 | 78 -> 76 |
| T1 | App/Theme/ImplicitStyleTests.cs | 19/0/1/0 | 18/0/0/0 | 560 -> 559 |
| T2 | App/Theme/RepoPaths.cs | 28/0/9/7 | 26/0/0/0 | 286 -> 284 |
| T2 | App/Theme/ThemeSource.cs | 68/0/6/2 | 64/0/0/0 | 773 -> 769 |
| T2 | App/Theme/TokenBindingFixture.cs | 30/0/8/3 | 25/0/0/0 | 428 -> 423 |
| T2 | App/Theme/TokenTypeMatchesTargetPropertyTests.cs | 62/0/11/4 | 56/0/1/0 (K17) | 622 -> 616 |
| T2 | App/Theme/TrueTypeCmap.cs | 24/0/17/8 | 15/0/0/0 | 363 -> 354 |
| T2 | App/Theme/TrueTypeCmapTests.cs | 25/0/15/6 | 17/0/1/0 (K18) | 504 -> 496 |
| T3 | App/Accessibility/FloorExpandToggleTests.cs | 35/24/28/9 | 16/0/0/0 | 303 -> 284 |
| T3 | App/Accessibility/SemanticDescriptionTests.cs | 75/14/52/16 | 39/0/0/0 | 585 -> 549 |
| T4 | App/Layout/FloorDragHandleDropTargetTests.cs | 27/16/21/9 | 15/0/0/0 | 202 -> 190 |
| T4 | App/Layout/FloorDragHandleTests.cs | 82/28/67/24 | 39/0/0/0 | 426 -> 383 |
| T5 | App/ViewModels/FailureIsSurfacedTests.cs | 10/0/8/3 | 5/0/0/0 | 295 -> 290 |
| T5 | App/ViewModels/ResultSentinelIsAbsentTests.cs | 8/0/2/1 | 7/0/0/0 | 181 -> 180 |
| T5 | App/Views/PlaceVertexOutcomeIsEnsuredTests.cs | 8/0/1/0 | 7/0/0/0 | 281 -> 280 |
| T5 | AppCore/FloorReorderKeysTests.cs | 19/0/15/7 | 11/0/0/0 | 124 -> 116 |
| T5 | Application/Common/Handlers/CommandHandlerTestBase.cs | 5/0/0/1 | 6/0/0/0 | 94 -> 95 |
| T5 | Application/Common/Handlers/DungeonNotFoundHandlerTestBase.cs | 3/0/0/1 | 4/0/0/0 | 77 -> 78 |
| T5 | Application/Features/Dungeons/Validators/NonFiniteScaleRejectionTests.cs | 7/0/0/1 | 8/0/0/0 | 121 -> 122 |
| T5 | Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs | 23/0/4/0 | 22/0/3/0 (K20-K22) | 205 -> 204 |
| T5 | Infrastructure/Persistence/DateTimeNowIsAbsentTests.cs | 16/0/0/1 | 17/0/0/0 | 312 -> 313 |
| none | App/Theme/ConfirmButtonStateParityTests.cs (unchanged) | 26/0/1/0 | 26/0/1/0 (K13) | unchanged |
| none | App/Theme/ThemeHygieneTests.cs (unchanged) | 39/0/3/0 | 39/0/3/0 (K14-K16) | unchanged |
| none | Infrastructure/Async/ConfigureAwaitDisciplineTests.cs (unchanged) | 8/0/1/0 | 8/0/1/0 (K19) | unchanged |

Project totals, base -> target (DESC/DMID/DTAB/DEND/files out): src/DungeonMaster.Tests 1076/139/102/372/29 -> 853/0/0/10/6. Every other project of `src` is unchanged.

## 5. DEND, DMID and DTAB: every line read; ten kept exceptions

**DTAB.** All 102 DTAB lines are description lines inside a `<para>` element written with three tabs after `///` where every other line takes two: `App/Accessibility/FloorExpandToggleTests.cs` 24 (base 12-16, 19-22, 25-34, 37-41), `App/Accessibility/SemanticDescriptionTests.cs` 14 (15-19, 22-23, 26-32), `App/Layout/FloorDragHandleDropTargetTests.cs` 16 (11-16, 19-24, 27-30), `App/Layout/FloorDragHandleTests.cs` 28 (12-20, 23-28, 31-35, 151-154, 157-160) and `App/Theme/IconFontCoverageTests.cs` 20 (11-16, 19-23, 26-30, 33-36), each run between a two-tab `///<TAB><TAB><para>` line and its `///<TAB><TAB></para>` (architect's `dump.py` over the five files; the line sets sum to 102). None is a continuation indent of a hanging line, none is `<list>` or `<item>` content, and none is a code listing. Section 9 (`disciplines/test.md` line 410) gives tag descriptions two tabs and states no deeper indent for nested content; the repository writes nested content at two tabs everywhere else: over every `.cs` file of `<WT>/src` (skipping `bin` and `obj`), the description lines outside `<summary>` lying between a `<para>` line and its `</para>` take two tabs 942 times and three tabs 102 times, all 102 in these five files (scratch `para_prefix.py`; the 102 equals the census DTAB, a second count by a different predicate), and the nested `<list>` of `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` (base lines 17-33) writes its `<description>` text at two tabs under a four-tab `<description>` tag. So all 102 are rewritten at two tabs, words unchanged, and DTAB is 0 over src/DungeonMaster.Tests at the tip.

**DEND.** The base holds 372 DEND lines in the 29 files (the DungeonMaster.Tests census). The architect read every one, each in its `///` run (scratch `dump.py`), and classified each by its last character (scratch classification over the census's DESC definition): a letter or digit 334, `,` 13, `:` 10, `>` 8, em dash 3, `;` 2, `"` 2 (the seven figures sum to 372). **362 break a sentence in its middle** and are joined by section 3's targets, among them the sentence row 41 names in the `<returns>` of `ReadStoredPositionAsync` (`Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` base lines 183-184, `... row, each with the` then `<c>typeof()</c> SQLite reports for it.`, target line 183). **Ten legitimately end otherwise** and are kept exceptions, numbered on from row 41's K12 (discussion D4 and D10; no backlog row):

| Id | File (under `src/DungeonMaster.Tests`) | Line at base / at tip | Text (after `///` and two tabs) | Why it is kept |
|---|---|---|---|---|
| K13 | App/Theme/ConfirmButtonStateParityTests.cs | 19 / 19 | `The other two states of the group are excluded on purpose:` | a colon lead-in to the two `<para>` elements after it, which name the states; ending it in `.` changes punctuation (as K4, K6 and E2) |
| K14 | App/Theme/ThemeHygieneTests.cs | 98 / 98 | `TWO FILES SURVIVE BY DESIGN, and neither is reachable by these patterns:` | a colon lead-in to the two-row listing after it |
| K15 | App/Theme/ThemeHygieneTests.cs | 100 / 100 | `Controls\DmDivider\DmDivider.xaml.cs        IconFontSize default 16.0` | a listing row (a path, then aligned columns), not a sentence; joining it to K16 or ending it in `.` changes the listing's layout or punctuation |
| K16 | App/Theme/ThemeHygieneTests.cs | 101 / 101 | `Controls\DmInlineEditor\DmInlineEditor.xaml.cs  FontSize 18.0, FontFamily "EBGaramondRegular"` | the second listing row, as K15 |
| K17 | App/Theme/TokenTypeMatchesTargetPropertyTests.cs | 175 / 169 | `The results that matter, using 7 as the probe value:` | a colon lead-in to the `ACCEPTED` and `DROPPED` `<para>` elements after it |
| K18 | App/Theme/TrueTypeCmapTests.cs | 257 / 252 | `Four segments, each present for a reason a shifted array would break:` | a colon lead-in to the four segment `<para>` elements after it |
| K19 | Infrastructure/Async/ConfigureAwaitDisciplineTests.cs | 16 / 16 | `<b>This test is the only enforcement of the rule that will exist.</b>` | a sentence whose period sits inside the closing `</b>`; ending the line in `.` moves punctuation (as E1, K1 and K3) |
| K20 | Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs | 16 / 16 | `The three non-finite values do <b>not</b> behave alike, so no single statement covers them:` | a colon lead-in to the `<list>` after it (as K6) |
| K21 | Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs | 37 / 37 | `<b>Why these tests no longer route through <c>Dungeon.AddPlacedObject</c> and <c>IUnitOfWork.CommitAsync</c>.</b>` | a bold heading sentence, its period inside `</b>`, as K19 |
| K22 | Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs | 44 / 44 | `<b>NO LONGER REACHABLE.</b>` | a bold heading sentence, its period inside `</b>`, as K19 |

Each kept line keeps its bytes: K13-K16 and K19 sit in the three files no task changes; K17, K18 and K20-K22 sit outside every hunk of `C1-targets.md`. The predictor kept each by itself, since each is the last line of its block (K13, K14, K17, K18, K20) or ends in `.</b>` followed by a new sentence (K19, K21, K22), except K15 and K16, which it holds out of the join explicitly (section 3). The tip census of src/DungeonMaster.Tests prints DEND 10, exactly these: `App/Theme/ConfirmButtonStateParityTests.cs` 1, `App/Theme/ThemeHygieneTests.cs` 3, `App/Theme/TokenTypeMatchesTargetPropertyTests.cs` 1, `App/Theme/TrueTypeCmapTests.cs` 1, `Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` 1, `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` 3. The 362 plus the 10 are the base 372; with row 41's 13 kept DEND lines in other projects (E1, E2, K1, K3-K12) the `src` tip DEND is 23.

**DMID.** All 139 DMID lines are split by the targets, each at a real sentence boundary (the `+` lines of section 3, read). None is a K2-like abbreviation: no `e.g.`, `i.e.`, `etc.`, `vs.` or `cf.` precedes a DMID boundary (the predictor declined no split after an abbreviation). DMID is 0 over src/DungeonMaster.Tests at the tip, and 1 over `src` (K2).

**Inverse hole.** A sentence split after an abbreviation ends its first line in `.`, so neither DEND nor DMID sees it. `python -I -B C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/abbrev_scan.py scan <DMT> <the 139 files>` (unchanged; selftest `SELFTEST PASS=4 FAIL=0`) printed `TOTAL DESCLINES=1076 SUSPECTS=60` (frozen as `<C>/abbrev-base-5085b8b.txt`; 1076 equals the census DESC). The architect read all 60: each is a real sentence end (short final words such as `it.`, `at.`, `on.`, `in.`, `so.`, `up.`, `to.`, `is.`, `id.`, `ID.`; quoted file names such as `"Controls.Base.xaml".` and `"*.xaml".`; and numbers such as `3.1).` and `0.35.`). No sentence in src/DungeonMaster.Tests is split after an abbreviation. The same scan over the predicted tip prints `TOTAL DESCLINES=853 SUSPECTS=60`.

## 6. Must-fire controls

`<C>/ctl_run.py` is the operative definition: `python -I -B <C>/ctl_run.py <task> <finished file> <scratch dir>` copies the finished file into `<scratch dir>/tip/<rel>`, checks the three `shape` outputs against `<C>/ctl-<task>-tip-expected.txt`, then for each row writes `<scratch dir>/<cN>/<rel>` with the row's one replacement and checks the three outputs against `<C>/ctl-<task>-<cN>-expected.txt`. It never writes the worktree. Its measuring code (from `def run` to the end) is identical to that of 20261215-2125-app-unittests-description-lines' runner (`diff` of the two sections with CR stripped printed nothing); only the docstring and `TASKS` differ. Its last line on the predicted tips is `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1-T5; on the unchanged worktree files at `5085b8b` it is `CONTROLS TIP=DIFFER MATCH=0 DIFFER=2 NOTFOUND=6` (T1), `CONTROLS TIP=DIFFER MATCH=0 DIFFER=5 NOTFOUND=3` (T2), `CONTROLS TIP=DIFFER MATCH=0 DIFFER=4 NOTFOUND=4` (T3), `CONTROLS TIP=DIFFER MATCH=0 DIFFER=3 NOTFOUND=5` (T4) and `CONTROLS TIP=DIFFER MATCH=0 DIFFER=7 NOTFOUND=1` (T5). Measured by the architect on the predicted tip copies and on the worktree files.

The bytes, as in `ctl_run.py` (`\r` 0x0D, `\n` 0x0A, `\t` 0x09; each old string occurs exactly once in the target file, architect count). The "fields that change" column was produced by the architect's comparison of each control's three outputs, field by field, with the tip's.

T1, `App/Theme/DmThemeKeysResolveTests.cs` (tip: LF 287, DESC 24, DEND 0, DMID 0, DOCN 1096):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `the keys the application WILL ask for at run time` | `the keys the application WILL ask for\r\n\t///\t\tat run time` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1). DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n///\t\tThe keyed-element scan` | `///\t\tTHE XAML HALF IS NO LONGER A LINT. The keyed-element scan` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1). DOCW, DOCT unchanged |
| c3 | `///\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n` | `///\t\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1) |
| c4 | `the keys the application WILL ask for at run time` | `the keys the application WILL ask forat run time` | two words joined | DOCX; DOCN (1096 to 1095), DOCT. **DOCW unchanged** |
| c5 | `whatever the call site looks like.` | `whatever the call site reads like.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public class DmThemeKeysResolveTests\r\n` | `public class DmThemeKeysResolveTests \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n` | `///\t\tTHE XAML HALF IS NO LONGER A LINT.\n` | an LF terminator | CR (CR = LF - 1) |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE XAML HALF` | `///\t\t<para>\r\n///\t\tTHE XAML HALF` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

T2, `App/Theme/TrueTypeCmapTests.cs` (tip: LF 496, DESC 17, DEND 1 (K18), DMID 0, DOCN 437):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `so a reviewer can read what each test feeds the parser` | `so a reviewer can read\r\n///\t\twhat each test feeds the parser` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (1 to 2). DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tMASTER-101 / TEST-015.\r\n///\t\tThe parser used to be` | `///\t\tMASTER-101 / TEST-015. The parser used to be` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1). DOCW, DOCT unchanged |
| c3 | `///\t\tThey execute here.\r\n` | `///\t\t\tThey execute here.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1) |
| c4 | `so a reviewer can read what each test feeds the parser` | `so a reviewer can readwhat each test feeds the parser` | two words joined | DOCX; DOCN (437 to 436), DOCT. **DOCW unchanged** |
| c5 | `They execute here.` | `They run here.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public class TrueTypeCmapTests\r\n` | `public class TrueTypeCmapTests \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tThey execute here.\r\n` | `///\t\tThey execute here.\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tEvery fixture is BYTES` | `///\t\t<para>\r\n///\t\tEvery fixture is BYTES` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

T3, `App/Accessibility/FloorExpandToggleTests.cs` (tip: LF 284, DESC 16, DEND 0, DMID 0, DOCN 572):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `walk reached the chevron zero times` | `walk reached the chevron\r\n///\t\tzero times` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1). DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tMASTER-164.\r\n///\t\tThe toggle was a` | `///\t\tMASTER-164. The toggle was a` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1). DOCW, DOCT unchanged |
| c3 | `///\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\r\n` | `///\t\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1) |
| c4 | `walk reached the chevron zero times` | `walk reached the chevronzero times` | two words joined | DOCX; DOCN (572 to 571), DOCT. **DOCW unchanged** |
| c5 | `the chevron zero times.` | `the chevron nil times.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public class FloorExpandToggleTests\r\n` | `public class FloorExpandToggleTests \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\r\n` | `///\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE FOOTPRINT` | `///\t\t<para>\r\n///\t\tTHE FOOTPRINT` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

T4, `App/Layout/FloorDragHandleTests.cs` (tip: LF 383, DESC 39, DEND 0, DMID 0, DOCN 1239):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `a drop that misses every target is discarded silently` | `a drop that misses every target\r\n///\t\tis discarded silently` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1). DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n///\t\tThe reorder itself` | `///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD. The reorder itself` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1). DOCW, DOCT unchanged |
| c3 | `///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n` | `///\t\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1) |
| c4 | `a drop that misses every target is discarded silently` | `a drop that misses every targetis discarded silently` | two words joined | DOCX; DOCN (1239 to 1238), DOCT. **DOCW unchanged** |
| c5 | `not an ergonomics entry.` | `not an ergonomic entry.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public class FloorDragHandleTests\r\n` | `public class FloorDragHandleTests \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n` | `///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE SEVERITY IS UPWARD` | `///\t\t<para>\r\n///\t\tTHE SEVERITY IS UPWARD` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

T5, `Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` (tip: LF 204, DESC 22, DEND 3 (K20-K22), DMID 0, DOCN 739):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `row, each with the <c>typeof()</c> SQLite` | `row, each with the\r\n\t///\t\t<c>typeof()</c> SQLite` | a sentence broken across two lines: exactly row 41's defect, so the c1 copy is byte-identical to the base file (`cmp` exit 0) | LF, CR, DOCX; DESC, DEND (3 to 4). DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n///\t\tThe statement` | `///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two. The statement` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1). DOCW, DOCT unchanged |
| c3 | `///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n` | `///\t\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1) |
| c4 | `the fixture's one open connection` | `the fixture's oneopen connection` | two words joined | DOCX; DOCN (739 to 738), DOCT. **DOCW unchanged** |
| c5 | `the fixture's one open connection` | `the fixture's single open connection` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public sealed class CanvasPointNonFinitePersistenceTests : SqliteInMemoryTestBase\r\n` | the same with one space before `\r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n` | the same with `\n` in place of `\r\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\t<b>NO LONGER REACHABLE.</b>` | `///\t\t<para>\r\n///\t\t<b>NO LONGER REACHABLE.</b>` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

Every control runs on a byte copy in the caller's own scratch directory; **no control, and no injection of any kind, is made in the worktree.**

## 7. Instruments

- `desc_shape.py` (20261210-2300-app-tests-summary-shape, unchanged; discussion D5 needs no extension): `SELFTEST PASS=30 FAIL=0`.
- `summary_shape.py` (20261209-1756-app-summary-docs, unchanged): `SELFTEST PASS=29 FAIL=0`. Its DOCW covers the text after `///` on every `///` line, so words outside `<summary>` too; it removes all whitespace, so it cannot see two words joined.
- `doc_tokens.py` (20261214-2312-production-description-lines, unchanged, by its absolute path): DOCN and DOCT; `SELFTEST PASS=17 FAIL=0`.
- `abbrev_scan.py` (20261214-2312-production-description-lines, unchanged; an authoring measurement, no criterion runs it): section 5.
- `<C>/hidden_scan.py` (new; an authoring measurement, no criterion runs it): section 3. `SELFTEST PASS=4 FAIL=0`.
- `doc_diag.py` (20261209-1756-app-summary-docs, unchanged): T6's documentation builds. **Its APPSRC1591 and APPCS1570 fields do not count src/DungeonMaster.Tests**: its `APP_DIRS` are `\src\DungeonMaster.App\` and `\src\DungeonMaster.App.Core\`, and no src/DungeonMaster.Tests path contains either. The control's counters are therefore NON1591, which counts every non-CS1591 diagnostic line of any project, and the per-(code, project, place) lines, which key DungeonMaster.Tests by its `.csproj` (`CS1570 DungeonMaster.Tests.csproj src 12`); both fire (section 10). doc_diag also prints one `FILES <code> <path>` line per distinct src-place path and code, CS1591 included, so a criterion names the `FILES` lines it means.
- `<C>/ctl_run.py` (new, this session): section 6.
- `<C>/docctl_dmtests.py` (new): T6's must-fire control for the src/DungeonMaster.Tests documentation build (section 10); `docctl_unittests.py` of 20261215-2125-app-unittests-description-lines with this session's project set and injections, its copying code unchanged (`diff` of the two `def main` sections with CR stripped printed nothing).
- `<C>/doc_only.py` (new; the orchestrator runs it, no task does): the every-changed-line-is-a-`///`-line check over a saved diff, 20261215-2125-app-unittests-description-lines' with this session's id and base `5085b8b` (only those two strings in its docstring differ, `diff` of the two with CR stripped); `SELFTEST PASS=6 FAIL=0`.

Run every Python with `python -I -B`: `-I` alone does not stop an imported module's `__pycache__` from being written, and doc_tokens.py imports summary_shape.py. After all of the architect's runs this directory holds no `__pycache__` (`ls -a | grep -c pycache` printed 0).

**Evidence logs (discussion D8; `.sir/lessons.md` lines 86 and 87).** Every command that produces a criterion's evidence (an instrument run, a selftest, a control run, the precheck, a build, the test run, the documentation-build control) is preceded by an `echo "CMD: <the command>"` into its named log, so the log's first line is the command as run, flags included, and the command's output follows. Where the instrument's output is compared with a frozen file, the comparison reads the log with its `CMD:` line removed (`grep -v '^CMD: '`, which no instrument line matches: every instrument line begins with a path, `TOTAL`, `PASS`, `FAIL`, `SELFTEST`, `TIP`, `c<N>`, `CONTROLS`, `INJECTED`, `NOTFOUND`, `COPY`, `EXISTS`, `+ ` or `- `), and the comparison's own result is saved as an `EXIT=` line. A `grep -c` over a saved log is re-runnable from that log and is quoted in the report.

## 8. Hazards (every implementer and reviewer)

- **H1** `Edit` strips trailing whitespace (tabs and spaces) from `new_string` while reporting success; key each edit on whole lines and never end `new_string` on whitespace. Every target line ends in `.` (259 of 259; 0 with trailing whitespace).
- **H2** `Edit` has been measured normalising every lone CR in the file it writes. Every file in scope has LONECR 0 at base (the shape base files), so there is nothing to lose; LONECR stays 0.
- **H3** `Write` emits LF: never use it on an existing file. `sed -i` and `perl -i` rewrite CRLF to LF: never use them. A Python script that edits bytes is allowed if it writes the file's bytes back exactly, CRLF included.
- **H4** The Write and Edit tools turn a six-character backslash-u escape into the character it names. No target line contains a backslash (0 over the 259 `+` lines, architect scan). The only non-ASCII characters in them are U+2014, U+2026 and U+2013 (section 3), written as the characters themselves. The two kept listing rows K15 and K16 hold backslashes; they are in a file no task edits.
- **H5** Implementers and reviewers run no git command, not even a read. Every git measurement (numstat, the doc-only diff, `git cat-file --filters`) is the orchestrator's.
- **H6** T1-T5 never build: see section 9. Their evidence is the instruments above, which read files and never build. Only T6 builds, after all five have landed.
- **H7** A copy of a file for a control or a comparison goes in the caller's own scratch directory, never the worktree and never the shared scratch root.
- **H8** `&lt;`, `&gt;` and `&amp;` are XML escapes and stay exactly as they are (`[^&gt;]*?`, `&amp;#xNNNN;`, `Resolve&lt;T&gt;`); the targets keep every one.
- **H9** A DTAB line's third tab is removed by the rewrite, never by deleting a tab from the `<para>` tag lines around it, which keep their two tabs (R6).
- **H10** The ten kept exceptions (section 5) keep their bytes. K17, K18 and K20-K22 sit in owned files outside every hunk; an edit that ends one of them in `.` or joins it to its neighbour fails criterion 1 or 2 of its task (DEND and DOCX).

## 9. Schedule facts

- **Build concurrency: no.** The tasks share one worktree, and all 26 files belong to one project, src/DungeonMaster.Tests, so any build of their work writes the same `src/DungeonMaster.Tests/obj` and `bin` and those of the four projects it compiles against (`src/DungeonMaster.Tests/DungeonMaster.Tests.csproj` lines 21-24 reference Domain, Application, Infrastructure and App.Core); the solution build T6 runs also writes every other project's. Resolution: T1-T5 have no build criterion and run in parallel (`dependsOn: []`); every build and suite is T6's, and T6 `dependsOn` T1, T2, T3, T4 and T5, so no build runs beside an editing task. T6 runs its commands serially in this order: the `tasklist` app-lock precheck (`.sir/lessons.md` line 29), the solution build with `--no-incremental` as its first build (line 74), `dotnet test --no-build` with its full log saved first (line 38), the DungeonMaster.Tests documentation build with `--no-incremental`, then the control copy and its build in T6's own scratch, then the censuses.
- **Injected defects: none in the shared tree.** Every control of section 6 is a byte copy in the caller's scratch directory (rows c1-c8 of T1-T5), and T6's documentation-build control (section 10, injections d1-d5) builds a copy in T6's scratch directory, with its own `obj` and `bin` (`Directory.Build.props` sets no output path; the architect's control builds left their `obj` and `bin` under the copies). No task owns a file it breaks. Nothing to order beyond T6's `dependsOn`.

## 10. Who verifies what at the tip

**T6** (owns no file, `dependsOn` T1-T5, runs no git and no injection in the worktree; 14 criteria in `manifest.json`, each saving its command's output, with the command line first, to a named file in T6's scratch directory, precondition and control runs included). The solution build and suite figures are the orchestrator's probe in this worktree at `5085b8b` (session `state.json` `verification`: solution build `0 Warning(s) 0 Error(s)`; tests DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152; DungeonMaster.Tests documentation build doc_diag `CS1591 DungeonMaster.Domain.csproj src 74`, `CS1591 DungeonMaster.Tests.csproj src 968`, `TOTAL LINES=1042 NON1591=0 APPSRC1591=0 APPCS1570=0`). They hold at base as well, since no task changes a code line; the architect's documentation build of a scratch copy of the predicted tip printed `521 Warning(s)`, `0 Error(s)`, exit 0, and the same three doc_diag lines.

- the app-lock precheck, `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe"`: `INFO: No tasks are running which match the specified criteria.` (the architect's run at `5085b8b` printed it)
- the fresh solution build, `dotnet build <WT>/src/DungeonMaster.sln --no-incremental`: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`, `EXIT=0`, its log's first line the `CMD:` line naming `--no-incremental` (`.sir/lessons.md` line 87)
- `dotnet test <WT>/src/DungeonMaster.sln --no-build`, its full log saved first: `EXIT=0`, three result lines, with DungeonMaster.Tests 1065, App.UnitTests 238 and App.Tests 152
- the DungeonMaster.Tests documentation build, `dotnet build <DMT>/DungeonMaster.Tests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`, with doc_diag.py `CS1591 DungeonMaster.Domain.csproj src 74`, `CS1591 DungeonMaster.Tests.csproj src 968`, no `CS157` line, and last line `TOTAL LINES=1042 NON1591=0 APPSRC1591=0 APPCS1570=0`
- the documentation-build must-fire control, injected into src/DungeonMaster.Tests itself (`.sir/lessons.md` line 84): `python -I -B <C>/docctl_dmtests.py <WT> <T6 scratch>/dc` copies the six root files and src/DungeonMaster.Tests, Domain, Application, Infrastructure and App.Core (no bin, obj or TestResults) into T6's scratch directory and makes five byte replacements there, one in a file of each editing task:
  - d1, `src/DungeonMaster.Tests/App/Theme/DmThemeKeysResolveTests.cs` (T1): `///\t\t</para>\r\n\t///\t\t<para>\r\n\t///\t\tTHE COMPENSATING CONTROL` becomes `///\t\t<para>\r\n\t///\t\tTHE COMPENSATING CONTROL` (CS1570)
  - d2, `src/DungeonMaster.Tests/App/Theme/TrueTypeCmap.cs` (T2): `<see cref="IconFontCoverageTests"/>` becomes `<see cref="NoSuchCoverageTests"/>` (CS1574)
  - d3, `src/DungeonMaster.Tests/App/Accessibility/SemanticDescriptionTests.cs` (T3): `///\t\t</para>\r\n/// </remarks>` becomes `/// </remarks>` (CS1570)
  - d4, `src/DungeonMaster.Tests/App/Layout/FloorDragHandleDropTargetTests.cs` (T4): `///\t\t</para>\r\n/// </remarks>` becomes `/// </remarks>` (CS1570)
  - d5, `src/DungeonMaster.Tests/Application/Common/Handlers/CommandHandlerTestBase.cs` (T5): `<see cref="DungeonNotFoundHandlerTestBase{THandler}"/>` becomes `<see cref="NoSuchHandlerTestBase{THandler}"/>` (CS1574)

  The script prints the five `INJECTED` lines in that order and a `COPY` line, and exits 0. Building the copy's DungeonMaster.Tests project (`dotnet build <T6 scratch>/dc/src/DungeonMaster.Tests/DungeonMaster.Tests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`; every project in the copy has the one TFM `net10.0`) exits 0 with `529 Warning(s)` and `0 Error(s)`, and doc_diag.py prints `CS1570 DungeonMaster.Tests.csproj src 12`, `CS1574 DungeonMaster.Tests.csproj src 4`, `CS1591 DungeonMaster.Domain.csproj src 74`, `CS1591 DungeonMaster.Tests.csproj src 968`, five `FILES CS157x` lines ending in the five injected files (`FILES CS1570 ...\src\DungeonMaster.Tests\App\Accessibility\SemanticDescriptionTests.cs`, `FILES CS1570 ...\src\DungeonMaster.Tests\App\Layout\FloorDragHandleDropTargetTests.cs`, `FILES CS1570 ...\src\DungeonMaster.Tests\App\Theme\DmThemeKeysResolveTests.cs`, `FILES CS1574 ...\src\DungeonMaster.Tests\App\Theme\TrueTypeCmap.cs`, `FILES CS1574 ...\src\DungeonMaster.Tests\Application\Common\Handlers\CommandHandlerTestBase.cs`), and last line `TOTAL LINES=1058 NON1591=16 APPSRC1591=0 APPCS1570=0`. Measured by the architect on a copy of the worktree at `5085b8b` and on a copy of the predicted tip: identical but for the copy root in the `FILES` paths (`diff` of the two diag files with the root replaced printed nothing). The same build of the predicted tip copy without injections printed `521 Warning(s)`, `0 Error(s)` and `TOTAL LINES=1042 NON1591=0 APPSRC1591=0 APPCS1570=0`, so the sixteen non-CS1591 lines are the injections'. The architect's copy root was 139 characters long and the longest path under it after its build 261 characters, and the build still succeeded; a path-length failure in T6's copy is reported, never worked around by building the copy outside T6's scratch. The old strings are tag lines (d1 with the first words of the text line after them, d3 and d4 with the `/// </remarks>` line after them) and crefs, none of which a task splits, so they hold the same bytes at `5085b8b` and at the tip (the script found each exactly once in both copies).
- `desc_shape.py census <DMT>` equals `<C>/desc-census-dmtests-expected.txt` (`TOTAL FILES=139 ONESPACE=0 I1=0 DESC=853 DTAB=0 DEND=10 DMID=0 FILESOUT=6`; control diff 54 lines); no line of it counts a DTAB or DMID line (`grep -cE 'DTAB=[1-9]|DMID=[1-9]'` prints 0; 24 over the base file); and its DEND lines are exactly the six kept-exception files of section 5 and the TOTAL line (`grep -c 'DEND=[1-9]'` prints 7; 26 over the base file, its 25 files with a DEND line and its TOTAL line).
- `desc_shape.py census <WT>/src` equals `<C>/desc-census-expected-src.txt` (control diff 54 lines).
- `summary_shape.py census <WT>/src` equals `<C>/census-expected-src.txt` (TOTAL unchanged; 26 per-file lines differ from base; control diff 52 lines).

The five census criteria are the only T6 criteria that fail at `5085b8b`.

**Orchestrator** (git evidence only, after T6 and before its review, handed to T6's reviewer and recorded in `reviews/T6.md`; then Gate 3):

- `git diff --minimal --numstat 5085b8b HEAD -- src` in the worktree, saved, then `diff --strip-trailing-cr <saved> <C>/numstat-expected.txt` prints nothing (26 lines, 259 added, 482 deleted).
- `git diff --minimal -U0 5085b8b HEAD -- src` in the worktree, saved, then `python -I -B <C>/doc_only.py check <saved>` prints exactly one line, `FILES=26 ADDED=259 DELETED=482 DOC=741 NONDOC=0`.
- A byte comparison against a committed copy uses `git cat-file --filters <ref>:<path>`, never `git show` (`.sir/lessons.md` line 73).

## 11. Gate 3 rows (orchestrator)

- **Removal of backlog row 41** (discussion D9). After this session lands no project remains in the row: T6's tip `src` census summed by first path segment (DESC/DMID/DTAB/DEND/files out, measured on `<C>/desc-census-expected-src.txt`) gives src/DungeonMaster.Tests 853/0/0/10/6, all ten DEND lines kept exceptions K13-K22 (section 5), and every other project unchanged with only its recorded exceptions (E1, E2, K1-K12); the tip `src` TOTAL is `DESC=2555 DTAB=0 DEND=23 DMID=1 FILESOUT=15`. The same sum over `<C>/desc-census-base-5085b8b-src.txt` gives DungeonMaster.Tests 1076/139/102/372/29, row 41's figures. Before the removal the orchestrator greps `.sir/backlog.md` for rows that borrow row 41's terms by position (`the row above`, `the row below`) or by subject (`description-line`, `desc_shape`, `DEND`, `DMID`, `DTAB`, `K12`, `20261210-2300`), and inlines in the same edit anything a surviving row borrows (`.sir/lessons.md` line 80). The kept exceptions E1, E2 and K1-K12 stay recorded in the sessions that kept them, and K13-K22 in this session's spec (discussion D9 and D10). `.sir/backlog.md` is CRLF; count its CR and LF bytes before the edit, keep CRLF, and check with `git diff --stat` afterwards (`.sir/lessons.md` lines 20 and 69).
