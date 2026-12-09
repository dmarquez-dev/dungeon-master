# app-param-docs

Bring `DungeonMaster.App`'s `<param>` documentation to dotnet-format §9, closing `.sir/backlog.md` row 41 (20261204-2106-app-convention-sweep). Doc comments only.

## Context

Base `main` at `516c652`, worktree `C:/dm-wt/20261208-2034-app-param-docs` on `docs/app-param-docs`. Every figure below was measured in that worktree at the base, with the command beside it in `contracts/expected.md` §2.

- 57 single-line `<param>` tags in 14 App files (`git grep -c -E '/// <param name="[^"]*">.*</param>' HEAD -- 'src/DungeonMaster.App/*.cs'`), which §9 requires on three lines: open tag, a `///<TAB><TAB>` sentence, close tag.
- No build file sets `GenerateDocumentationFile`. The plain `-p:GenerateDocumentationFile=true` App build fails in `DungeonMaster.Domain` (CS1591 under TreatWarningsAsErrors) before App compiles, so the documentation build adds `-p:TreatWarningsAsErrors=false`. On it every App diagnostic is CS1591 (218 raw lines). CS1573, CS1572 and CS1570 are 0.
- CS1573 fires only on a member that documents some parameters and not others, so it is 0 at base and cannot measure this row alone. The population is measured two ways instead: a census of the generated XML documentation file (`contracts/param_census.py`, `TOTAL=32 MEMBERS=121` at base: 6 public, 22 private, 4 generated), and CS1591 for members with no doc comment at all (16 distinct sites outside `obj/`, two of them members with parameters: `ObjectPackRegistry.LoadPackAsync` and the `PackLoadResult` primary constructor).

## Definition of done

1. The 57 single-line `<param>` tags are in the §9 form; the row's grep prints 0 at the tip.
2. Every public documented App member with parameters has a `<param>` for each one: the census prints `TOTAL=26` at the tip, and its member lines are exactly the 26 private and generated members of `contracts/expected.md` §6.
3. No CS1591 outside `obj/` in the App documentation build at the tip (D4 = 0).
4. The documentation build reports no CS1573 at the tip, and a control that strips one `<param>` from a two-parameter member makes it report one.
5. No App diagnostic other than CS1591 in the documentation build at the tip (D2 = 0).
6. No behaviour change: every touched file's `CODE` digest (non-`///` lines, whitespace stripped) equals its base value.
7. The solution builds with 0 warnings and 0 errors, and the tests pass with the base totals (238, 1065, 150).
8. CRLF and tabs preserved in every touched file; per-file LF counts as predicted in `contracts/expected.md` §4; T1's doc text unchanged apart from whitespace (lesson 66), each with a must-fail control.
9. The session's diff touches only the 36 `.cs` files the manifest owns: no build file and no lock file.
10. `.sir/backlog.md` row 41 is removed at Gate 3.
11. The 19 multi-line `<param>` elements that were not in the §9 form (`contracts/expected.md` §7) are re-broken at sentence boundaries, words unchanged unless a named rewording is judged by the reviewer, so that the tree-wide shape command prints `FILES=79 PARAMS=171 BLOCKS=171 SINGLE=0` at the tip (base `FILES=79 PARAMS=152 BLOCKS=76 SINGLE=57`), with a must-fail control. Gate 2 decision D2.

## Scope

The 36 files owned in `manifest.json`: 13 for T1's reformat, 6 for T2's missing tags (with FloorMapDrawable's 4 single-line tags and the 5 non-§9 blocks in its files), 6 for T3's undocumented sites, 11 for T5's re-break of the other 14 non-§9 blocks. The chain is T1→T2→T3→T5→T4; T4 verifies the tip and owns nothing.

### Not in scope
- Private members, which §9 does not bind, and generated code: the 22 private and 4 generated census members, and the 112 CS1591 lines under `obj/` from MAUI's XAML source generator.
- Non-§9 `<summary>` blocks, such as `Platforms/Windows/App.xaml.cs:13-21`, and `LoadPackAsync`'s signature wrap at `ObjectPackRegistry.cs:11`.
- Any build-file change: the documentation build stays a command-line property.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Which form is §9? | Description on its own line, `///` + two tabs, complete sentences, line breaks only between sentences | discipline | `disciplines/backend.md`, "## 9. XML Documentation Comments" |
| Which population closes "members whose parameters lack a `<param>`"? | Public members: the census's public entries (6) plus the undocumented public members with parameters (2) | repo | `contracts/param_census.py`, D4 in `contracts/expected.md` §2 |
| Does a record's `<param>` cover its primary constructor and positional properties? | Yes: the compiler copies it to the `#ctor` entry and clears their CS1591 | repo | `NotebookSaveArgs` `#ctor` in the base XML; architect's scratch probe |
| Which TFM's XML does the census read? | `net10.0-windows10.0.19041.0`. The MacCatalyst files are measured by CS1591 alone | repo | `contracts/expected.md` §2 |
| Where does a new `<param>` go? | After `</summary>`, before `<returns>`, in declaration order | discipline | §9 example in `disciplines/backend.md` |
| How is `CreateMauiApp` documented? | `/// <inheritdoc/>` or a §9 `<summary>` block; LF figures are given for both | repo | `src/DungeonMaster.App/Behaviors/HandCursorBehavior.cs:21` |
| Which layout does `BehaviorCursorShape` take? | The multi-line enum form of `NotebookKind.cs`, with no trailing comma | repo | `src/DungeonMaster.App/Controls/NotebookView/NotebookKind.cs` |
| Does `LoadPackAsync` get a `<returns>`? | No; §9 does not require one | judgment | — |
| How long is each new description? | One sentence; each further sentence adds 1 to the file's LF figure and is named in the report | judgment | `contracts/expected.md` §4 |
| Can tasks build concurrently? | No: one worktree's shared `bin/` and `obj/`, so the tasks form the chain T1→T2→T3→T5→T4 | repo | architect's build-concurrency answer |
| How is a non-§9 block brought to §9? | Join its text lines, break after each sentence-ending period; words, punctuation and inline tags kept, so DOC stays equal to base; a rewording only if named with its base text and judged by the reviewer | judgment | `contracts/expected.md` §7, Gate 2 D2 |
| What if a restore rewrites a `packages.lock.json`? | No task owns one; the implementer reports it and leaves it alone, and the orchestrator settles it before Gate 3 | repo | lesson 42 |
| How does the census read the XML? | Straight after the documentation build: after the architect's later plain solution build the XML was absent and the census failed with FileNotFoundError | repo | spec-phase run of `param_census.py` |

## Contracts

- `contracts/expected.md`: the commands D1–D5 and T-WIDE, base and predicted tip shapes, the doc plan, the 26 residual census lines, and the 19 non-§9 sites with their target lines.
- `contracts/doc_shape.py`: per-file shape instrument (LF, CR, LONECR, BOM, SINGLE, PARAMS, BLOCKS, SUMMARIES, SUMBLOCKS, CODE, DOC).
- `contracts/param_census.py`: documented members whose parameter count exceeds their `<param>` count.

## Open questions

None after Gate 2.
