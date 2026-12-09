# app-param-docs

Close `.sir/backlog.md:41` (20261204-2106-app-convention-sweep): bring `DungeonMaster.App`'s `<param>` documentation to dotnet-format §9 — document every public member whose parameters lack a `<param>` tag, and put the single-line `<param>` tags on their own lines in the §9 form. Doc comments only; no behaviour change.

## Context

- Base: `main` at `516c652` (preflight fast-forwarded, `gh` ready, no CLAUDE.md or auto-memory override lines).
- The row, as numbered in `.sir/backlog.md` at `516c652`, line 41: measure the public members of `DungeonMaster.App` whose parameters lack a `<param>` tag (the earlier figure of 14, recorded by 20261204-2106-app-convention-sweep, was an upper bound with known false positives) and document them; put the 57 single-line `<param>` tags in 14 `DungeonMaster.App` files on their own lines in the §9 form. Its check: a documentation-generating build of `DungeonMaster.App` reports no CS1573, with a control member stripped of one `<param>` that must report it, and the grep below prints nothing at the tip.
- Measured in this phase at `HEAD` = `516c652`: `git grep -c -E '/// <param name="[^"]*">.*</param>' HEAD -- 'src/DungeonMaster.App/*.cs'` lists 14 files summing 57 (NotebookSaveArgs.cs 5, NotebookTarget.cs 5, NotebookView.xaml.cs 2, FloorMapDrawable.cs 4, FloorMapPalette.cs 11, AddAreaWithOutlineArgs.cs 2, MoveAreaOutlineArgs.cs 3, PlaceObjectArgs.cs 5, RemoveAreaArgs.cs 2, RemovePlacedObjectArgs.cs 2, ReorderFloorArgs.cs 2, UpdateAreaArgs.cs 5, UpdateFloorArgs.cs 4, UpdatePlacedObjectArgs.cs 5), the same figure the row recorded at `140c763`.
- Not yet measured: the CS1573 population. No build file sets `GenerateDocumentationFile` (lesson line 28), so CS1573 is seen only by a documentation-generating build; CS1573 fires only on a member that documents some parameters and not others, so the spec phase must also decide how a member with no `<param>` at all is found (CS1591 or a census), and say which population closes the row.
- The convention: `../dm-conventions/backend/dotnet-format.md` §9, to be read at spec time.
- Lessons that bind this session: 20 (Edit on CRLF files: trailing whitespace stripped from `new_string`, lone CR, `git diff --stat` after edits), 28 (crefs and doc diagnostics need a documentation-generating build), 29 and 42 (a running `DungeonMaster.App.exe` locks `bin`; restores rewrite `packages.lock.json`), 45 (test counts derived, never recalled), 64 (`--minimal` numstat for line-change counts), 66 (a block-presence instrument needs a per-file LF-count delta and a whitespace-insensitive comparison against startRef, each with a must-fail control), 68 (no `\uXXXX` escapes through Write/Edit), 69 (session files LF, project `.sir/` files CRLF).

## Decisions

- Track: Standard (Gate 1). 14+ files and every tag added is its own checkable claim.
- Branch: `docs/app-param-docs`.
- No build file gains `GenerateDocumentationFile`; the documentation build is a one-off command-line property (e.g. `-p:GenerateDocumentationFile=true`), so the committed change is doc comments only.
- The §9 form is read from `../dm-conventions/backend/dotnet-format.md` at spec time, not from memory.
- Dispatch models: implementers and reviewer on opus; sir-git on haiku.
- CRLF and tab indentation preserved in every touched file, byte-checked after each edit.
- `.sir/backlog.md:41` is removed at Gate 3 once its check passes.
