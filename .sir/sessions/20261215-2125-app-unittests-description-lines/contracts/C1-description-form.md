# C1: section 9 form for the description lines outside `<summary>` in src/DungeonMaster.App.UnitTests

Session 20261215-2125-app-unittests-description-lines. Frozen at Gate 2. Base `main` at `74fa99c` (`74fa99c7110f5d99ada14f0af9f5a6b1f532dce9`). Every figure below was measured by the architect in the worktree `C:/dm-wt/20261215-2125-app-unittests-description-lines` at that commit, or on a byte copy of it in the architect's scratch directory, with the command named beside it; the solution build and suite figures of section 10 are the orchestrator's probe at `74fa99c` (session `state.json` `verification`), and are labelled so. `<C>` abbreviates this directory, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261215-2125-app-unittests-description-lines/contracts`; `<WT>` abbreviates the worktree and `<AUT>` abbreviates `<WT>/src/DungeonMaster.App.UnitTests`. A criterion always spells all three out in full. This contract mirrors C1 of session 20261215-1834-app-tests-description-lines, the App.Tests slice of the same backlog row (`.sir/backlog.md` line 41 at `74fa99c`).

## 1. Scope: tasks and files

Every file is under `<AUT>`, the project src/DungeonMaster.App.UnitTests, and only these 12 files change.

| Task | Files (relative to `<AUT>`, in command order) |
|---|---|
| T1 | `Theme/BindablePropertyDefaultTests.cs` `Theme/DmThemeResolutionTests.cs` `Theme/MauiConversionMatrixTests.cs` `Theme/MauiPropertyTypeTests.cs` (4) |
| T2 | `Fixtures/AppFixture.cs` `Fixtures/AppFixtureTests.cs` `Fixtures/AppTestCollection.cs` `Fixtures/FakeDispatcher.cs` (4) |
| T3 | `AppSessionSwitchParityTests.cs` `Assets/ObjectAssets/ObjectKindInfoTests.cs` `Controls/BookmarkTabShapeNotchTests.cs` `ViewModels/FloorScopedRefreshTests.cs` (4) |
| T4 | no file: verification of the tip (section 10) |

The split is by folder (discussion D6): T1 `Theme/` (121 base description lines, 100 of them rewritten in 15 hunks); T2 `Fixtures/` (79 lines, 68 rewritten in 19 hunks); T3 the project root, `Assets/`, `Controls/` and `ViewModels/` (40 lines, 38 rewritten in 9 hunks), counted from section 3's hunks.

Re-measured: `python -I -B C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py census <AUT>` printed 15 lines ending `TOTAL FILES=14 ONESPACE=0 I1=0 DESC=251 DTAB=0 DEND=159 DMID=57 FILESOUT=12`, frozen as `<C>/desc-census-appunittests-base-74fa99c.txt`; its per-file lines are discussion.md's 14 paths with discussion.md's per-file figures, and the 12 with DTAB + DEND + DMID above 0 are discussion.md's 12. The two in-form files, `CreateDungeonPopupAutomationIdParityTests.cs` (11/0/0/0) and `DatabasePathSelectionTests.cs` (0/0/0/0), do not change and no task owns them. The predictor of section 3 was run over all 14 files the census lists and changed exactly the 12 of the table above (a byte comparison of each predicted file against the worktree file).

## 2. Rules

- **R1 form** (dotnet-format section 9: `disciplines/test.md` heading at line 405, rules at lines 410 (tag descriptions on a new line, two tabs from `///`), 411 (complete sentences ending with a period), 412 and 413 (line breaks only at sentence boundaries, never a sentence across `///` lines); the same rules in `disciplines/backend.md` heading at line 410, rules at lines 415-418): every description line outside `<summary>` is `///` followed by exactly two tabs and one complete sentence; no sentence runs across two `///` lines and no line holds two sentences. desc_shape.py measures it: DTAB 0, DEND 0 and DMID 0 over all of src/DungeonMaster.App.UnitTests (section 5: no kept exception).
- **R2 targets**: every rewritten line reads exactly its `+` line in `<C>/C1-targets.md`; summary_shape.py's DOCX (the fingerprint of every `///` line's exact bytes) equals the value in `<C>/shape-<task>-expected.txt`.
- **R3 words** (discussion D3): only line breaks move. Per file, summary_shape.py's DOCW and doc_tokens.py's DOCN and DOCT equal their base values. DOCW alone cannot see two words joined into one; DOCT can (control c4 of section 6).
- **R4 code**: every non-`///` line stays byte-identical: per file CODE and CODEX equal their base values.
- **R5 bytes**: CRLF terminators kept (CR equal to LF), LONECR 0, BOM unchanged (0 in all 12 files at base and at the target), XMLBAD 0.
- **R6 tags**: no tag line moves, is added or is removed. Every tag-only line (`<remarks>`, `</remarks>`, `<para>`, `</para>`, `<param ...>`, `</param>`, `<returns>`, `</returns>`, `<exception ...>`, `</exception>` and the like) keeps its bytes. No line outside `<summary>` in src/DungeonMaster.App.UnitTests holds a structural tag and text together (section 5), and no line's body is one self-closing `<see .../>`.

## 3. Targets

`<C>/C1-targets.md` lists every hunk: T1 15 hunks, 100 base lines to 44; T2 19 hunks, 68 to 39; T3 9 hunks, 38 to 22; 43 hunks, 206 base lines to 105, in 12 files. Each target was produced by the architect's predictor, which joins the description lines of one text block (consecutive description lines outside `<summary>` at one indent, ending at a tag-only line or a non-`///` line) with one space and splits them again after every `.`, `.)` or `."` followed by whitespace, except after `e.g.`, `i.e.`, `etc.`, `vs.` or `cf.` and except inside a tag, writing each sentence as indent, `///`, two tabs. That is desc_shape.py's DMID regex `\.\s+[A-Z0-9<("]` widened to any following character; every split it makes beyond DMID's was read:

- **Hidden boundary**: base `Theme/MauiConversionMatrixTests.cs` line 22 holds `BOTH DIRECTIONS ARE COVERED AND THAT IS THE POINT. int widens to everything and double`, two sentences that DMID cannot separate because the second opens on the lowercase C# keyword `int`. The sentence `int widens to everything and double narrows to nothing; ...` becomes target line 21 of its own. A scan of every DESC line of the 14 files for `\.[)"]?\s+[^A-Z0-9<("\s]` (a `.` then whitespace then anything DMID does not open on; scratch `hidden.py`, fixture `///<TAB><TAB>One. two.` matched and `///<TAB><TAB>One. Two.` not) finds that one line at base (251 DESC lines scanned) and 0 lines on the predicted tip (150 DESC lines scanned, equal to the tip census DESC). The same script's scan for `.)` or `."` followed by whitespace and a DMID opener finds 0 at both ends.
- **Abbreviations**: no `e.g.`, `i.e.`, `etc.`, `vs.` or `cf.` occurs in any rewritten block (section 5, inverse hole).

An independent applier of `C1-targets.md` (scratch `apply_targets.py`: parse each hunk's `-` and `+` lines, `<TAB>` read as 0x09, require the `-` block CRLF-joined to occur exactly once in the worktree file, replace it with the `+` block) reproduced the predicted tip byte for byte: `APPLIED FILES=12 HUNKS=43 IDENTICAL=12 DIFFERENT=0 BAD=0`.

The architect read every `+` line of the listing (105) and each split is a real sentence boundary, including the short capitalised headings the base already wrote at the start of longer lines (`THIS CLASS JOINS NO COLLECTION.`, `WHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.`, `THE APEX IS THE 4TH POINT OF THE PATH, index 3.`). All 105 `+` lines end in `.`; none ends in whitespace; none holds a backslash; the only non-ASCII character in them is the em dash U+2014 (15 occurrences, bytes E2 80 94).

The predicted tip copies yield these frozen outputs (the base outputs beside them were measured on the worktree at `74fa99c`). All expected and base files in `<C>` are written with LF terminators; every comparison uses `diff --strip-trailing-cr`, and `ctl_run.py` reads them with CRLF folded to LF.

| Command (run in the worktree) | Expected output | Base output |
|---|---|---|
| T1 description: `python -I -B .../desc_shape.py shape <AUT> <4 T1 files>` | `<C>/desc-T1-expected.txt` (5 lines, `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=65 DTAB=0 DEND=0 DMID=0 FILESOUT=0`) | `<C>/desc-T1-base-74fa99c.txt` (`TOTAL FILES=4 ONESPACE=0 I1=0 DESC=121 DTAB=0 DEND=82 DMID=25 FILESOUT=4`) |
| T1 summary: `python -I -B .../summary_shape.py shape <AUT> <4 T1 files>` | `<C>/shape-T1-expected.txt` (5 lines, TOTAL `TOTAL FILES=4 SUMMARIES=56 SUMBLOCKS=56 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`, as at base) | `<C>/shape-T1-base-74fa99c.txt` |
| T1 tokens: `python -I -B .../doc_tokens.py shape <AUT> <4 T1 files>` | `<C>/tokens-T1-base-74fa99c.txt` (unchanged: 5 lines, `TOTAL FILES=4 DOCN=2595`) | the same file |
| T2 description / summary / tokens, its 4 files | `<C>/desc-T2-expected.txt` (5 lines, `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=50 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T2-expected.txt` (TOTAL `TOTAL FILES=4 SUMMARIES=24 SUMBLOCKS=24 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T2-base-74fa99c.txt` (`TOTAL FILES=4 DOCN=1135`) | `<C>/desc-T2-base-74fa99c.txt` (`TOTAL FILES=4 ONESPACE=0 I1=0 DESC=79 DTAB=0 DEND=48 DMID=19 FILESOUT=4`), `<C>/shape-T2-base-74fa99c.txt` |
| T3 description / summary / tokens, its 4 files | `<C>/desc-T3-expected.txt` (5 lines, `TOTAL FILES=4 ONESPACE=0 I1=0 DESC=24 DTAB=0 DEND=0 DMID=0 FILESOUT=0`), `<C>/shape-T3-expected.txt` (TOTAL `TOTAL FILES=4 SUMMARIES=21 SUMBLOCKS=21 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`), `<C>/tokens-T3-base-74fa99c.txt` (`TOTAL FILES=4 DOCN=1032`) | `<C>/desc-T3-base-74fa99c.txt` (`TOTAL FILES=4 ONESPACE=0 I1=0 DESC=40 DTAB=0 DEND=29 DMID=13 FILESOUT=4`), `<C>/shape-T3-base-74fa99c.txt` |
| App.UnitTests census (T4): `python -I -B .../desc_shape.py census <AUT>` | `<C>/desc-census-appunittests-expected.txt` (15 lines, `TOTAL FILES=14 ONESPACE=0 I1=0 DESC=150 DTAB=0 DEND=0 DMID=0 FILESOUT=0`) | `<C>/desc-census-appunittests-base-74fa99c.txt` (`... DESC=251 DTAB=0 DEND=159 DMID=57 FILESOUT=12`) |
| `src` censuses (T4): `desc_shape.py census <WT>/src`, `summary_shape.py census <WT>/src` | `<C>/desc-census-expected-src.txt` (419 lines, `TOTAL FILES=418 ONESPACE=0 I1=0 DESC=2778 DTAB=102 DEND=385 DMID=140 FILESOUT=38`), `<C>/census-expected-src.txt` (419 lines, `TOTAL FILES=418 SUMMARIES=2154 SUMBLOCKS=2154 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0`) | `<C>/desc-census-base-74fa99c-src.txt` (`TOTAL FILES=418 ONESPACE=0 I1=0 DESC=2879 DTAB=102 DEND=544 DMID=197 FILESOUT=50`, equal to discussion.md's), `<C>/census-base-74fa99c-src.txt` (the same TOTAL as expected) |
| Line changes (orchestrator): `git diff --minimal --numstat 74fa99c HEAD -- src` in the worktree | `<C>/numstat-expected.txt` (12 lines, 105 added, 206 deleted) | none |
| Doc-only lines (orchestrator): `git diff --minimal -U0 74fa99c HEAD -- src` saved, then `python -I -B <C>/doc_only.py check <saved diff>` | exactly one line, `FILES=12 ADDED=105 DELETED=206 DOC=311 NONDOC=0` | none |

`...` stands for `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py`, `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py` and `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/doc_tokens.py` respectively. Each `shape` command prints one line per file, in the order the files are named, then a `TOTAL` line; each `census` prints one line per `.cs` file of the root in sorted order (skipping `bin` and `obj`), then a `TOTAL` line. A criterion quoting either names the lines it means. File order in every command is section 1's.

The `src` expected files were measured on a scratch mirror of every `.cs` file under `<WT>/src` (skipping `bin` and `obj`; 418 files) with the 14 App.UnitTests files replaced by their predicted copies; against the base files every differing line is a `DungeonMaster.App.UnitTests/` line or the TOTAL line (`diff --strip-trailing-cr <base> <expected> | grep '^[<>]' | grep -vc 'DungeonMaster.App.UnitTests/\|TOTAL'` printed 0 for both). The base files are the worktree's own census outputs at `74fa99c`. Over all 14 App.UnitTests files, `doc_tokens.py shape` prints `TOTAL FILES=14 DOCN=5216` on both the worktree and the predicted copy, every per-file line identical (`diff` exit 0).

Must-fire control for each comparison: `diff --strip-trailing-cr <base file> <expected file> | grep -c '^[<>]'` prints desc-T1 10, desc-T2 10, desc-T3 10, shape-T1 8, shape-T2 8, shape-T3 8, App.UnitTests census 26, `src` desc census 26, `src` summary census 24.

The numstat file was predicted with difflib on each file's text split on LF (CR kept); for every file its matched-line count equals the longest common subsequence (computed separately by dynamic programming), which is what `--minimal` reports (`.sir/lessons.md` line 64). The doc-only figure was measured by running `doc_only.py check` over a unified `-U0` diff of the base and predicted copies written from the same difflib opcodes: `FILES=12 ADDED=105 DELETED=206 DOC=311 NONDOC=0`. The architect runs no git (agent rule), so neither figure was measured with git; the orchestrator may confirm both before the freeze with `git diff --no-index --minimal --numstat` over the worktree's App.UnitTests files and the architect's predicted copies, and confirms both against git at the tip (section 10).

## 4. Per-file figures

DESC / DTAB / DEND / DMID at base, then at the target, from the frozen desc files; LF from the frozen shape files. CR equals LF, LONECR 0 and BOM 0 in every row at both ends; CODE, CODEX, DOCW, XMLBAD (0), SUMMARIES, SUMBLOCKS, NOTFORM and MIDSENT are equal at both ends in every row (the frozen shape files; field-by-field comparison by the architect: only LF, CR and DOCX differ, in all 12).

| Task | File (under `src/DungeonMaster.App.UnitTests`) | Base | Target | LF base -> target |
|---|---|---|---|---|
| T1 | Theme/BindablePropertyDefaultTests.cs | 37/0/21/8 | 24/0/0/0 | 368 -> 355 |
| T1 | Theme/DmThemeResolutionTests.cs | 50/0/42/13 | 21/0/0/0 | 339 -> 310 |
| T1 | Theme/MauiConversionMatrixTests.cs | 12/0/5/0 | 8/0/0/0 | 417 -> 413 |
| T1 | Theme/MauiPropertyTypeTests.cs | 22/0/14/4 | 12/0/0/0 | 461 -> 451 |
| T2 | Fixtures/AppFixture.cs | 31/0/19/9 | 21/0/0/0 | 137 -> 127 |
| T2 | Fixtures/AppFixtureTests.cs | 18/0/11/4 | 11/0/0/0 | 141 -> 134 |
| T2 | Fixtures/AppTestCollection.cs | 6/0/4/1 | 3/0/0/0 | 26 -> 23 |
| T2 | Fixtures/FakeDispatcher.cs | 24/0/14/5 | 15/0/0/0 | 123 -> 114 |
| T3 | AppSessionSwitchParityTests.cs | 9/0/7/3 | 5/0/0/0 | 97 -> 93 |
| T3 | Assets/ObjectAssets/ObjectKindInfoTests.cs | 8/0/5/3 | 6/0/0/0 | 214 -> 212 |
| T3 | Controls/BookmarkTabShapeNotchTests.cs | 19/0/14/5 | 10/0/0/0 | 116 -> 107 |
| T3 | ViewModels/FloorScopedRefreshTests.cs | 4/0/3/2 | 3/0/0/0 | 410 -> 409 |
| none | CreateDungeonPopupAutomationIdParityTests.cs (unchanged) | 11/0/0/0 | 11/0/0/0 | 206 -> 206 |
| none | DatabasePathSelectionTests.cs (unchanged) | 0/0/0/0 | 0/0/0/0 | 204 -> 204 |

`Theme/MauiConversionMatrixTests.cs` has DMID 0 at base and still changes: its five DEND lines are mid-sentence breaks, and its base line 22 holds section 3's hidden boundary.

Project totals, base -> target (DESC/DMID/DTAB/DEND/files out): src/DungeonMaster.App.UnitTests 251/57/0/159/12 -> 150/0/0/0/0. Every other project of `src` is unchanged.

## 5. DEND and DMID: every line read; no kept exception

The base holds 159 DEND lines in the 12 files (the App.UnitTests census). The architect read every one, each in its `///` run (scratch `dump.py`), and classified each by its last character (scratch classification over the census's DESC definition): a letter or digit 142, `,` 7, `>` 5, em dash 3, `:` 2 (the five figures sum to 159). **All 159 break a sentence in its middle** and are joined by section 3's targets, which leave DEND 0 in every file (section 4). The two `:` lines continue their sentence on the next line: `Fixtures/AppFixture.cs` base 63 (`Absence is a fact a consumer reports, not an exception:` then `a test asking whether a token exists ...`) and `Theme/BindablePropertyDefaultTests.cs` base 256 (`Two registrations in the same file pin it from opposite ends:` then `<c>DmInlineEditor.Text</c> registers ...`), each a colon inside one sentence that ends with `.` on a later line, not a lead-in to a list. The three em dash lines open an aside that continues on the next line (`BindablePropertyDefaultTests.cs` base 18, `DmThemeResolutionTests.cs` base 35, `AppFixtureTests.cs` base 120).

All 57 DMID lines are split by the targets, and the one hidden boundary of section 3 too. DMID is 0 over src/DungeonMaster.App.UnitTests at the tip.

**No kept exception.** After the joins no description line of src/DungeonMaster.App.UnitTests is counted out of form, so this session records no K13 or later; row 41's K1-K12, E1 and E2 are outside this session's files and unchanged. The grounds, each measured over `<AUT>` at `74fa99c`:

- Single-line elements: `grep -rcE --include=*.cs '^\s*///\s*<(param|returns|exception|typeparam|value|remarks|content|para|item|description|term|summary)( [^>]*)?>.*</(param|returns|exception|typeparam|value|remarks|content|para|item|description|term|summary)>' <AUT> --exclude-dir=bin --exclude-dir=obj`, its non-zero per-file counts listed (`| grep -v ':0$'`), prints nothing; the same pattern caught 6 in App.Tests' `FloorMapDrawableNonFiniteTests.cs` (that session's C1 section 5). The tag-only lines of App.UnitTests, by tag name (`grep -rhoE` of `^\s*///\s*<[^<>]*>\s*$` over `<AUT>`, counted): `summary` 232, `remarks` 62, `para` 58, `param` 48, `inheritdoc` 8, `returns` 6, `exception` 2, `typeparam` 2. No `<list>`, `<item>` or `<see .../>`-only line occurs.
- Other end punctuation: no `?` or `!` occurs on any `///` line of src/DungeonMaster.App.UnitTests: `grep -rn --include=*.cs -E '^\s*///.*[?!]' <AUT> --exclude-dir=bin --exclude-dir=obj` printed nothing.
- Every target line ends in `.` (section 3), and the tip census prints DEND 0 for all 14 files.

**Inverse hole.** A sentence split after an abbreviation (`e.g.`, `i.e.`, `etc.`) ends its first line in `.`, so neither DEND nor DMID sees it. `python -I -B C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/abbrev_scan.py scan <AUT> <the 14 files>` (unchanged; selftest `SELFTEST PASS=4 FAIL=0`) printed `TOTAL DESCLINES=251 SUSPECTS=4` (frozen as `<C>/abbrev-base-74fa99c.txt`; 251 equals the App.UnitTests census DESC). The architect read all 4: each is a real sentence end (`it.` three times, at `ObjectKindInfoTests.cs` base 15, `AppFixture.cs` base 124 inside the line, which the targets split after, and `BindablePropertyDefaultTests.cs` base 27, and `3.1).` at `BindablePropertyDefaultTests.cs` base 41). No sentence in App.UnitTests is split after an abbreviation. The same scan over the predicted tip prints `TOTAL DESCLINES=150 SUSPECTS=4`.

## 6. Must-fire controls

`<C>/ctl_run.py` is the operative definition: `python -I -B <C>/ctl_run.py <task> <finished file> <scratch dir>` copies the finished file into `<scratch dir>/tip/<rel>`, checks the three `shape` outputs against `<C>/ctl-<task>-tip-expected.txt`, then for each row writes `<scratch dir>/<cN>/<rel>` with the row's one replacement and checks the three outputs against `<C>/ctl-<task>-<cN>-expected.txt`. It never writes the worktree. It is the runner of session 20261215-1834-app-tests-description-lines with this session's rows; its measuring code (from `def run` to the end) is identical to that session's (CRLF folded) except that `run()` starts each instrument with `python -I -B` instead of `python -I`, so doc_tokens.py's import of summary_shape.py writes no `__pycache__` (measured: `python -I` alone writes one on an import by file location, `python -I -B` does not, on a scratch fixture). Its last line on the predicted tips is `CONTROLS TIP=MATCH MATCH=8 DIFFER=0 NOTFOUND=0` for T1, T2 and T3; on the unchanged worktree files at `74fa99c` it is `CONTROLS TIP=DIFFER MATCH=0 DIFFER=5 NOTFOUND=3` (T1), `CONTROLS TIP=DIFFER MATCH=0 DIFFER=3 NOTFOUND=5` (T2) and `CONTROLS TIP=DIFFER MATCH=0 DIFFER=3 NOTFOUND=5` (T3). Measured by the architect on the predicted tip copies and on the worktree files.

The bytes, as in `ctl_run.py` (`\r` 0x0D, `\n` 0x0A, `\t` 0x09; each old string occurs exactly once in the target file). The "fields that change" column was produced by the architect's comparison of each control's three outputs, field by field, with the tip's.

T1, `Theme/DmThemeResolutionTests.cs` (tip: LF 310, DESC 21, DEND 0, DMID 0, DOCN 750):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `the undeclared key is produced by detaching` | `the undeclared key is produced\r\n\t///\t\tby detaching` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1), FILESOUT. DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n///\t\t<c>DmTheme.Resolve&lt;T&gt;</c> is` | `///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT. <c>DmTheme.Resolve&lt;T&gt;</c> is` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1), FILESOUT. DOCW, DOCT unchanged |
| c3 | `///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n` | `///\t\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1), FILESOUT |
| c4 | `the undeclared key is produced by detaching` | `the undeclared key is producedby detaching` | two words joined | DOCX; DOCN (750 to 749), DOCT. **DOCW unchanged** |
| c5 | `whatever the call site looks like.` | `whatever the call site reads like.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public class DmThemeResolutionTests\r\n` | `public class DmThemeResolutionTests \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n` | `///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\n` | an LF terminator | CR (CR = LF - 1) |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tWHAT "FOR REAL"` | `///\t\t<para>\r\n///\t\tWHAT "FOR REAL"` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

T2, `Fixtures/AppFixture.cs` (tip: LF 127, DESC 21, DEND 0, DMID 0, DOCN 400):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `merges the seven theme dictionaries` | `merges the seven\r\n///\t\ttheme dictionaries` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1), FILESOUT. DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tTwo prerequisites, both measured.\r\n///\t\tA constructed` | `///\t\tTwo prerequisites, both measured. A constructed` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1), FILESOUT. DOCW, DOCT unchanged |
| c3 | `///\t\tTwo prerequisites, both measured.\r\n` | `///\t\t\tTwo prerequisites, both measured.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1), FILESOUT |
| c4 | `merges the seven theme dictionaries` | `merges the seventheme dictionaries` | two words joined | DOCX; DOCN (400 to 399), DOCT. **DOCW unchanged** |
| c5 | `Two prerequisites, both measured.` | `Two prerequisites, both observed.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public sealed class AppFixture : IDisposable\r\n` | `public sealed class AppFixture : IDisposable \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tTwo prerequisites, both measured.\r\n` | `///\t\tTwo prerequisites, both measured.\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\t<c>Application.Current</c> and` | `///\t\t<para>\r\n///\t\t<c>Application.Current</c> and` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

T3, `Controls/BookmarkTabShapeNotchTests.cs` (tip: LF 107, DESC 10, DEND 0, DMID 0, DOCN 473):

| Row | Old bytes | New bytes | Defect | Fields that change against the tip |
|---|---|---|---|---|
| c1 | `the ribbon collapses to two triangles` | `the ribbon collapses\r\n///\t\tto two triangles` | a sentence broken across two lines | LF, CR, DOCX; DESC, DEND (0 to 1), FILESOUT. DOCW, DOCN, DOCT unchanged |
| c2 | `///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n///\t\tThe path is built as` | `///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3. The path is built as` | two sentences on one line | LF, CR, DOCX; DESC, DMID (0 to 1), FILESOUT. DOCW, DOCT unchanged |
| c3 | `///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n` | `///\t\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n` | three tabs instead of two | DOCX; DTAB (0 to 1), FILESOUT |
| c4 | `the ribbon collapses to two triangles` | `the ribbon collapsesto two triangles` | two words joined | DOCX; DOCN (473 to 472), DOCT. **DOCW unchanged** |
| c5 | `not the safe limit.` | `not the safe bound.` | a changed word | DOCW, DOCX; DOCT |
| c6 | `public class BookmarkTabShapeNotchTests\r\n` | `public class BookmarkTabShapeNotchTests \r\n` | a code line's bytes changed | CODEX only |
| c7 | `///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n` | `///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\n` | an LF terminator | CR |
| c8 | `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE APEX IS` | `///\t\t<para>\r\n///\t\tTHE APEX IS` | a closing tag lost | LF, CR, XMLBAD (0 to 1), DOCX |

Every control runs on a byte copy in the caller's own scratch directory; **no control, and no injection of any kind, is made in the worktree.**

## 7. Instruments

- `desc_shape.py` (20261210-2300-app-tests-summary-shape, unchanged; discussion D5 needs no extension): `SELFTEST PASS=30 FAIL=0`.
- `summary_shape.py` (20261209-1756-app-summary-docs, unchanged): `SELFTEST PASS=29 FAIL=0`. Its DOCW covers the text after `///` on every `///` line, so words outside `<summary>` too; it removes all whitespace, so it cannot see two words joined.
- `doc_tokens.py` (20261214-2312-production-description-lines, unchanged, by its absolute path): DOCN and DOCT; `SELFTEST PASS=17 FAIL=0`.
- `abbrev_scan.py` (20261214-2312-production-description-lines, unchanged; an authoring measurement, no criterion runs it): section 5.
- `doc_diag.py` (20261209-1756-app-summary-docs, unchanged): T4's documentation builds. **Its APPSRC1591 and APPCS1570 fields do not count src/DungeonMaster.App.UnitTests**: its `APP_DIRS` are `\src\DungeonMaster.App\` and `\src\DungeonMaster.App.Core\`, and a `\src\DungeonMaster.App.UnitTests\` path does not contain the first (the character after `App` is `.`). Measured: with the three App.UnitTests injections of section 10 the control build prints `APPCS1570=0`. The control's counters are therefore NON1591, which counts every non-CS1591 diagnostic line of any project, and the per-(code, project, place) lines, which key App.UnitTests by its `.csproj` (`CS1570 DungeonMaster.App.UnitTests.csproj src 8`); both fire (section 10). No new counter is needed, so none is added.
- `<C>/ctl_run.py` (new, this session): section 6.
- `<C>/docctl_unittests.py` (new): T4's must-fire control for the src/DungeonMaster.App.UnitTests documentation build (section 10); `docctl_tests.py` of 20261215-1834-app-tests-description-lines with this session's project set and injections, its copying code unchanged.
- `<C>/doc_only.py` (new; the orchestrator runs it, no task does): the every-changed-line-is-a-`///`-line check over a saved diff, 20261215-1834-app-tests-description-lines' with this session's base `74fa99c` (only the session id and the base sha in its docstring differ, `diff` of the two with CR stripped); `SELFTEST PASS=6 FAIL=0`, including a fixture where one code line changes and NONDOC is 2.

Run every Python with `python -I -B`: `-I` alone does not stop an imported module's `__pycache__` from being written (section 6), and doc_tokens.py imports summary_shape.py.

## 8. Hazards (every implementer and reviewer)

- **H1** `Edit` strips trailing whitespace (tabs and spaces) from `new_string` while reporting success; key each edit on whole lines and never end `new_string` on whitespace. Every target line ends in `.` (105 of 105; 0 with trailing whitespace).
- **H2** `Edit` has been measured normalising every lone CR in the file it writes. Every file in scope has LONECR 0 at base (the shape base files), so there is nothing to lose; LONECR stays 0.
- **H3** `Write` emits LF: never use it on an existing file. `sed -i` rewrites CRLF to LF: never use it. A Python script that edits bytes is allowed if it writes the file's bytes back exactly, CRLF included.
- **H4** The Write and Edit tools turn a six-character backslash-u escape into the character it names. No target line contains a backslash (0 over the 105 `+` lines, architect scan). The only non-ASCII character in them is the em dash U+2014 (15 occurrences, bytes E2 80 94), written as the character itself.
- **H5** Implementers and reviewers run no git command, not even a read. Every git measurement (numstat, the doc-only diff, `git cat-file --filters`) is the orchestrator's.
- **H6** T1, T2 and T3 never build: see section 9. Their evidence is the instruments above, which read files and never build. Only T4 builds, after all three have landed.
- **H7** A copy of a file for a control or a comparison goes in the caller's own scratch directory, never the worktree and never the shared scratch root.
- **H8** `&lt;` and `&gt;` (`Resolve&lt;T&gt;`, `IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;`, `&lt;number&gt;`) are XML escapes and stay exactly as they are; `DmThemeResolutionTests.cs` base lines 297-298 split one `<c>` element after `string,`, and its target joins the two halves with one space.
- **H9** `Fixtures/FakeDispatcher.cs` base lines 13-14 split one `<c>InvalidOperationException: ...</c>` element across two lines; its target joins the halves with one space, so the element's text is unchanged as a token sequence (DOCT).

## 9. Schedule facts

- **Build concurrency: no.** The tasks share one worktree, and all 12 files belong to one project, src/DungeonMaster.App.UnitTests, so any build of their work writes the same `src/DungeonMaster.App.UnitTests/obj` and `bin` and those of the five projects it compiles against (`src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj` line 32 references `..\DungeonMaster.App\DungeonMaster.App.csproj`, which references Application, App.Core and Infrastructure at `src/DungeonMaster.App/DungeonMaster.App.csproj` lines 135-137). Resolution: T1, T2 and T3 have no build criterion and run in parallel (`dependsOn: []`); every build and suite is T4's, and T4 `dependsOn` T1, T2 and T3, so no build runs beside an editing task. T4 runs its builds serially in this order: the `tasklist` app-lock precheck (`.sir/lessons.md` line 29), the solution build with `--no-incremental` as its first build (line 74), `dotnet test --no-build` with its full log saved first (line 38), the App.UnitTests documentation build with `--no-incremental`, then the control build in its own scratch copy, then the censuses.
- **Injected defects: none in the shared tree.** Every control of section 6 is a byte copy in the caller's scratch directory (rows c1-c8 of T1, T2 and T3), and T4's documentation-build control (section 10, injections d1-d3) builds a copy in T4's scratch directory, with its own `obj` and `bin` (`Directory.Build.props` sets no output path; the architect's control builds left their `obj` and `bin` under the copies). No task owns a file it breaks. Nothing to order beyond T4's `dependsOn`.

## 10. Who verifies what at the tip

**T4** (owns no file, `dependsOn` T1, T2 and T3, runs no git and no injection in the worktree; 12 criteria in `manifest.json`, each saving its command's output to a named file in T4's scratch directory, precondition and control runs included, `.sir/lessons.md` line 86). The solution build and suite figures are the orchestrator's probe in this worktree at `74fa99c` (session `state.json` `verification`: build `0 Warning(s) 0 Error(s)`; tests App.UnitTests 238, DungeonMaster.Tests 1065, App.Tests 152; App.UnitTests documentation build exit 0, `88 Warning(s) 0 Error(s)`, doc_diag `CS1591 DungeonMaster.App.UnitTests.csproj src 74`, `CS1591 DungeonMaster.App.csproj obj 28`, `CS1591 DungeonMaster.Domain.csproj src 74`, `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`; git status clean after each). They hold at base as well, since no task changes a code line; the architect's documentation builds of a scratch copy of the worktree at `74fa99c` and of a scratch copy of the predicted tip each printed `88 Warning(s)`, `0 Error(s)` and the same four doc_diag lines.

- the app-lock precheck, `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe"`: `INFO: No tasks are running which match the specified criteria.` (the architect's run at `74fa99c` printed it)
- the fresh solution build: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`, `EXIT=0`
- `dotnet test --no-build`, its full log saved first: `EXIT=0`, three `Passed!` lines, with DungeonMaster.Tests 1065, App.UnitTests 238 and App.Tests 152
- the App.UnitTests documentation build, `dotnet build <AUT>/DungeonMaster.App.UnitTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`, with doc_diag.py `CS1591 DungeonMaster.App.UnitTests.csproj src 74`, `CS1591 DungeonMaster.App.csproj obj 28`, `CS1591 DungeonMaster.Domain.csproj src 74` and last line `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`
- the documentation-build must-fire control, injected into src/DungeonMaster.App.UnitTests itself (`.sir/lessons.md` line 84): `python -I -B <C>/docctl_unittests.py <WT> <T4 scratch>/dc` copies the six root files and src/DungeonMaster.App.UnitTests, App, App.Core, Application, Domain and Infrastructure (no bin, obj or TestResults) into T4's scratch directory and makes three byte replacements there, one in a file of each editing task:
  - d1, `src/DungeonMaster.App.UnitTests/Theme/BindablePropertyDefaultTests.cs` (T1): `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tBOTH HALVES ARE NOW REAL RUNTIME VALUES.` becomes `///\t\t<para>\r\n///\t\tBOTH HALVES ARE NOW REAL RUNTIME VALUES.` (CS1570)
  - d2, `src/DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs` (T2): `by <see cref="AppFixture"/>, which` becomes `by <see cref="NoSuchFixture"/>, which` (CS1574)
  - d3, `src/DungeonMaster.App.UnitTests/Assets/ObjectAssets/ObjectKindInfoTests.cs` (T3): `///\t\t</para>\r\n///\t\t<para>\r\n///\t\tONE TABLE FEEDS ALL FOUR THEORIES.` becomes `///\t\t<para>\r\n///\t\tONE TABLE FEEDS ALL FOUR THEORIES.` (CS1570)

  The script prints `INJECTED src/DungeonMaster.App.UnitTests/Theme/BindablePropertyDefaultTests.cs`, `INJECTED src/DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs`, `INJECTED src/DungeonMaster.App.UnitTests/Assets/ObjectAssets/ObjectKindInfoTests.cs` and a `COPY` line, and exits 0. Building the copy's App.UnitTests project (`dotnet build <T4 scratch>/dc/src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj --no-incremental -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`; App.UnitTests has the one TFM `net10.0` and resolves App to its plain `net10.0` TFM, so no `-f` is given and no WinUI XAML compiler runs: the architect's build log names only `net10.0` outputs) exits 0 with `93 Warning(s)` and `0 Error(s)`, and doc_diag.py prints `CS1570 DungeonMaster.App.UnitTests.csproj src 8`, `CS1574 DungeonMaster.App.UnitTests.csproj src 2`, `CS1591 DungeonMaster.App.UnitTests.csproj src 74`, `CS1591 DungeonMaster.App.csproj obj 28`, `CS1591 DungeonMaster.Domain.csproj src 74`, three `FILES CS157x` lines ending in the three injected files (`FILES CS1570 ...\src\DungeonMaster.App.UnitTests\Assets\ObjectAssets\ObjectKindInfoTests.cs`, `FILES CS1570 ...\src\DungeonMaster.App.UnitTests\Theme\BindablePropertyDefaultTests.cs`, `FILES CS1574 ...\src\DungeonMaster.App.UnitTests\Fixtures\FakeDispatcher.cs`), and last line `TOTAL LINES=186 NON1591=10 APPSRC1591=0 APPCS1570=0`. Measured by the architect on a copy of the worktree at `74fa99c` and on a copy of the predicted tip: identical but for the copy root in the `FILES` paths. The same build of the predicted tip copy without injections printed `88 Warning(s)`, `0 Error(s)` and `TOTAL LINES=176 NON1591=0 APPSRC1591=0 APPCS1570=0`, so the ten non-CS1591 lines are the injections'. APPCS1570 stays 0 by doc_diag's definition (section 7); the per-project lines and NON1591 are the counters. The architect's copy root was 130 characters long and the longest path under it after its build 252 characters; a path-length failure in T4's copy is reported, never worked around by building the copy outside T4's scratch. The old strings are a tag line pair with the first sentence of the line after it, and a cref with the words around it, none of which a task splits, so they hold the same bytes at `74fa99c` and at the tip (the script found each exactly once in both copies).
- `desc_shape.py census <AUT>` equals `<C>/desc-census-appunittests-expected.txt` (`TOTAL FILES=14 ONESPACE=0 I1=0 DESC=150 DTAB=0 DEND=0 DMID=0 FILESOUT=0`; control diff 26 lines), and no line of it counts a description line out of form (`grep -cE 'DTAB=[1-9]|DEND=[1-9]|DMID=[1-9]'` prints 0; 13 over the base file, its 12 out-of-form files and its TOTAL line).
- `desc_shape.py census <WT>/src` equals `<C>/desc-census-expected-src.txt` (control diff 26 lines).
- `summary_shape.py census <WT>/src` equals `<C>/census-expected-src.txt` (TOTAL unchanged; 12 per-file lines differ from base; control diff 24 lines).

The four census criteria are the only T4 criteria that fail at `74fa99c`.

**Orchestrator** (git evidence only, after T4 and before its review, handed to T4's reviewer and recorded in `reviews/T4.md`; then Gate 3):

- `git diff --minimal --numstat 74fa99c HEAD -- src` in the worktree, saved, then `diff --strip-trailing-cr <saved> <C>/numstat-expected.txt` prints nothing (12 lines, 105 added, 206 deleted).
- `git diff --minimal -U0 74fa99c HEAD -- src` in the worktree, saved, then `python -I -B <C>/doc_only.py check <saved>` prints exactly one line, `FILES=12 ADDED=105 DELETED=206 DOC=311 NONDOC=0`.
- A byte comparison against a committed copy uses `git cat-file --filters <ref>:<path>`, never `git show` (`.sir/lessons.md` line 73).

## 11. Gate 3 rows (orchestrator)

- **Trim of backlog row 41** (discussion D9). Restated from T4's tip `src` census summed by first path segment (DESC/DMID/DTAB/DEND/files out, measured on `<C>/desc-census-expected-src.txt`): src/DungeonMaster.App.UnitTests 150/0/0/0/0 done, with no kept exception; still open src/DungeonMaster.Tests 1076/139/102/372/29, which the row is trimmed to, never removed; unchanged and done src/DungeonMaster.App.Tests 179/0/0/8/3 (K5-K12), src/DungeonMaster.App 529/1/0/3/4 (K1-K4), App.Core 280/0/0/1/1 (E1) and App.UiTests 149/0/0/1/1 (E2), Application 213/0/0/0/0, Domain 161/0/0/0/0, Infrastructure 41/0/0/0/0; the tip `src` TOTAL is `DESC=2778 DTAB=102 DEND=385 DMID=140 FILESOUT=38`. The same sum over `<C>/desc-census-base-74fa99c-src.txt` gives App.UnitTests 251/57/0/159/12 and DungeonMaster.Tests 1076/139/102/372/29, row 41's figures at `832604b`. `.sir/backlog.md` at `74fa99c` holds 41 LF and 41 CR bytes (`tr -cd '\r' < .sir/backlog.md | wc -c` and `wc -l`), so it has no lone CR; the edit keeps CRLF and is checked with `git diff --stat` afterwards (`.sir/lessons.md` line 20).
- **Append of row R1** (discussion D10), verbatim from discussion.md with the code spans its line 34 names, in the place **Backlog** in `sir-phase-review` puts a Gate 3 row, its facts re-read at the Gate 3 base first.
