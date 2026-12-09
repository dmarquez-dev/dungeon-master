# App summary docs and MapEditorState provenance

This session brings DungeonMaster.App's `<summary>` elements to the dotnet-format section 9 form, wraps the `ObjectPackRegistry.LoadPackAsync` declaration as section 3 requires, and records MapEditorState's old-field-to-new-property provenance in its own doc comments. It closes two `.sir/backlog.md` rows: line 43 (20261208-2034-app-param-docs) and line 13 (2026-08-27-give-the-editor-a-seam), with line numbers as of `14c8570`.

## Context

- Base: `main` at `14c8570` (preflight fast-forwarded and printed it as `head`). PR mode, gh ready, no CLAUDE.md or auto-memory override lines.
- Row 43's census was re-run in this session at `14c8570`, using the row's own instrument (`summary_census.py` in this thread's scratch, which is not kept). It counts `<summary>` occurrences on `///` lines, minus elements matching `^(\t*)/// <summary>\r\n(?:\1///\t\t\S[^\r\n]*\.\r\n)+\1/// </summary>\r\n` (multiline), on the CRLF working-tree bytes of the files `git ls-files -- 'src/DungeonMaster.App/*.cs'` lists. Result: 79 files, 460 summaries, 145 not in section 9 form, in 41 files. These match the row's figures at `961eff3`. Controls: a single-line `/// <summary>X.</summary>` counted 1, and a section 9 block counted 0.
- `ObjectPackRegistry.LoadPackAsync` sits on one line, two parameters, at `src/DungeonMaster.App/Assets/ObjectAssets/ObjectPackRegistry.cs:26` at `14c8570` (`git grep -n`).
- `src/DungeonMaster.App.Core/Editor/MapEditorState.cs`: at `14c8570` its class `<remarks>` (lines 11-23, by `git grep -n "remarks>" 14c8570`) says what is and is not owned here, and holds no provenance note. The mapping the row names is in `.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/contracts/app-core-editor.cs`, which is tracked.
- `.sir/lessons.md:26`: shipping source never cites a `.sir/` path. The same reasoning applies to a `.dir-sdlc/` session path.
- Line-ending lessons that apply: `.sir/lessons.md:20`, `:69`, `:73`. Source files are CRLF in the working tree and the blob is LF under autocrlf.

## Decisions

- Track: Standard. Gate 1 approved it at 18:00Z.
- Branch: `docs/app-summary-docs` (`branchType` `docs`).
- Row 13 is closed by its first option: the old-field-to-new-property mapping goes into MapEditorState's doc comments, and no comment points to the frozen contract path (`.sir/lessons.md:26`). This was a Gate 1 default, not corrected.
- Any MapEditorState doc text that is new or touched is written in section 9 form. The file's other App.Core comments are not reformatted, because row 43 covers `src/DungeonMaster.App` only. This was a Gate 1 default, not corrected.
- Scope: doc comments plus the one `LoadPackAsync` declaration wrap. No other non-`///` line changes. No behaviour change, and no human checks.
- Definition of done, a Gate 1 default:
  - row 43's count prints 0 over `src/DungeonMaster.App`, with both controls;
  - every touched file's non-`///` lines are unchanged except the wrapped declaration;
  - the solution builds with 0 warnings;
  - every test suite passes with unchanged totals;
  - row 13's mapping appears in MapEditorState's doc comments, and both backlog rows are removed at Gate 3.
