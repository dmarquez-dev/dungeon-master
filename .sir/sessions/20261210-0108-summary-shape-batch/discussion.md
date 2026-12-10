# summary-shape-batch

Clear the next slice of the dotnet-format section 9 summary-shape backlog: bring every `<summary>` in production code into section 9 form, and put each sentence of the two-sentence summary lines in DungeonMaster.App.UnitTests and DungeonMaster.App.UiTests on its own line, words unchanged.

## Context

- PR mode · gh ready. Preflight found no CLAUDE.md or auto-memory line overriding the closeout. Base `main` at `19bee2d`.
- Convention: dotnet-format section 9 (`C:\Users\dmarq\Development\Repos\dm-conventions\backend\dotnet-format.md:365-409`): tag descriptions on a new line indented two tabs from `///`; complete sentences; line breaks only at sentence boundaries, never a sentence across `///` lines, each continuation line begins a new sentence.
- Backlog rows taken: `.sir/backlog.md` line 42 (20261209-2129-production-summary-sentences: the 21 out-of-form `<summary>` elements in App.Core and Application) and line 41 (20261209-1949-summary-sentences-handler-check: the 450 two-sentence `<summary>` text lines in the four test projects), App.UnitTests and App.UiTests slices only.
- Census run this session over `src` at `19bee2d` (working tree of the clean main checkout), skipping directories named `bin` and `obj`, files read as CRLF bytes split on CRLF. Script: a scratch-only instrument (not durable); the spec phase re-states its definition in a contract.
  - Form check per `<summary>` block: opener line whose text after leading tabs is exactly `/// <summary>`; each body line's text after leading tabs starts `///` + exactly two tabs, has no trailing whitespace and ends on `.`, `!`, `?` or `:` optionally followed by `)`, `"` or `'`; closer is the opener's indentation + `/// </summary>`; at least one body line. A block whose opener line holds more than `/// <summary>` is out of form.
  - Two-sentence count: body lines matching line 41's regex `\.\s+[A-Z0-9<("]`.
  - Controls run on a fixture: `///<TAB><TAB>One. Two.` counted 1 two-sentence line; `///<TAB><TAB>Small (e.g. the sidebar) ones.` counted 0; a sentence broken across two body lines counted 1 out-of-form block; a one-sentence well-formed block counted 0.
  - Results (summaries / out of form / two-sentence lines / files with two-sentence lines): App 461/0/0/0; App.Core 117/20/0/0 (7 files out of form); Application 146/1/0/0; Domain 105/0/0/0; Infrastructure 23/1/0/0; App.Tests 239/130/56/23; App.UiTests 101/41/36/4; App.UnitTests 116/62/33/8; DungeonMaster.Tests 842/345/325/51.
  - App.Core 117/97-in-form and Application 146/145 match line 42's figures at `67a2d34`; the 325/56/36/33 two-sentence counts match line 41.
- The Infrastructure site is on no row: `src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonReadRepository.cs:18-22`, the `FloorProjection` summary, one sentence wrapped across three body lines.

## Decisions

- D1 (Gate 1, track): Standard.
- D2 (Gate 1, E1 `ambiguous`, answered "Production form plus App.UnitTests and App.UiTests", the recommended option): scope is (a) all 22 out-of-form `<summary>` elements in production code — App.Core 20 in 7 files, Application 1, Infrastructure 1 — brought into section 9 form, and (b) the 69 two-sentence lines of App.UnitTests (33, 8 files) and App.UiTests (36, 4 files) split one sentence per `///<TAB><TAB>` line. DungeonMaster.Tests (325) and App.Tests (56) stay on line 41.
- D3: words unchanged; only `///` line breaks and indentation move; CRLF terminators and tab indentation kept; every edited file byte-checked (CR/LF counts, no lone CR, no BOM change) per the project's Edit/Write lessons.
- D4: in the two test projects, only line 41's two-sentence lines move; summaries out of form for other reasons (App.UnitTests 62 and App.UiTests 41 out-of-form blocks, units are blocks not lines) are not reshaped this session. Where splitting a two-sentence line sits inside a block that also wraps a sentence across lines, the spec phase decides the minimal handling and states it in a criterion.
- D5: one parallel doc-only task per project (App.Core, Application, Infrastructure — the last two may be merged — App.UnitTests, App.UiTests), implementers on opus, then one verify task on opus: the census over `src`, the Debug solution build run first (or `--no-incremental`) with its three summary lines quoted, and every test suite; a non-comment-line comparison against the base for every edited file.
- D6: at Gate 3, backlog line 42 is removed and line 41 is rewritten to the two projects it still holds (DungeonMaster.Tests 325, App.Tests 56).
- D7: branch `docs/summary-shape-batch`; no human checks (no behaviour change).
