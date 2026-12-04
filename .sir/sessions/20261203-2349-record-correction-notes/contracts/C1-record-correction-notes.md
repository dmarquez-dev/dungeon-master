# C1 -- record correction notes: every edit, the measured facts, and the instrument

Consumer: `T1` (owns the six files of section 1, applies edits E1-E9 with `rcn.py`). Every file was read in
the session worktree `C:/dm-wt/20261203-2349-record-correction-notes` at `d09bec2` (session base, T1's
startRef). Every line number below is as numbered at `d09bec2` unless a ref is named. The four corrections
answer four `.sir/backlog.md` rows, named by session and subject (lessons.md:33), never by backlog line:

| corr. | backlog row (session: subject) | edits | file |
| --- | --- | --- | --- |
| R-A | 2026-08-26-settle-the-app-boundaries: record the re-measured leading-whitespace census on `UIKIT-022` as a dated block | E1 | `docs/audit/04-app-controls-and-theme.md` |
| R-B | 2026-09-11-measure-then-close-the-test-gaps: file a numbered register entry for `IUnitOfWorkFactory.CreateAsync`'s untested `OperationCanceledException` contract | E2, E3, E4, E5 | `docs/audit/00-master-index.md`, `docs/audit/05-tests.md` |
| R-C | 2026-08-26-settle-the-app-boundaries: dated note after the `app-core-presentation.cs` paragraph calling `DungeonDetailPage` the page boundary | E6 | `.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs` |
| R-D | 2026-08-17-pin-the-build: dated notes after three stale passages of that session's record | E7, E8, E9 | `.dir-sdlc/sessions/2026-08-17-pin-the-build/manifest.json`, `.../contracts/editorconfig.md` |

The exact bytes of every edit are the string constants of `rcn.py` (section 5); this contract does not
restate them, so there is one copy. Section 6.2 prints the two R-A table rows and every needle; to read
an edit in full, run `rcn.py apply` on a scratch copy of the six files, or read the constants `E1`,
`ROW182`, `N173`, `E5`, `NCS`, `NMJ`, `NEC320`, `NEC360` in section 5.

## 0. Universals

- **U1. Which lines move.**
  - `00-master-index.md`: no line at or above `:369` and no line at or below `:566` moves. E2 inserts the
    `MASTER-182` row as `:370`; E3 removes one of the two consecutive blank lines `:564-565` (the line
    before `### Session 7`, which stays at `:566`); so only `:370-:564` move, by +1. Reason: the file cites
    its own `:625` fifteen times ("the `MASTER-164` narrative in this file at `:625`", by
    ``grep -o 'narrative in this file[^`]*`:[0-9]*`' docs/audit/00-master-index.md | sort | uniq -c``,
    which prints `13` and `2` for the two spellings), `:173` cites `:687`, and
    `01-domain-application.md:924` and `:1424` cite `00-master-index.md:628`; all 18 are true at
    `d09bec2` (`rcn.py check` anchors `625`, `687`, `628`) and all 18 stay true. The lines that do move
    are cited only by closed session records (section 3.1, F7) and by `05-tests.md:132`, which states its
    own anchor ("at `:536` after this session's appends") and already differs from `:563` at `d09bec2`.
  - `04-app-controls-and-theme.md`: E1 inserts 69 lines before `### UIKIT-023` (`:1232`). Citations into
    `:1232` or later from live files: `.sir/backlog.md:53` cites `:1366` "as numbered at `4d874be`"
    (anchored, stays true) and `.dir-sdlc/backlog.md:487` cites `:1339` (the DIR backlog, not edited);
    the other 7 are in closed session records (F7).
  - `05-tests.md`: E5 inserts 65 lines before `## Layer verdict` (`:2481`); nothing cites `05-tests.md` at
    `:2481` or later and the file cites none of its own lines there (F7).
  - `app-core-presentation.cs`, `manifest.json`, `editorconfig.md`: **line-neutral**; each note is
    appended to the last line of its passage. Reason: `app-core-presentation.cs:60` is cited by
    `.dir-sdlc/sessions/2026-09-14-pluralise-entity-namespaces/log.md:15`, `editorconfig.md:356` by
    `.sir/sessions/20261118-0114-backlog-triage/triage/rows-0091-0109.md:45`, and in `manifest.json` a
    new array element would change the frozen criteria count of the pin-the-build T3 (`ACCEPTANCE [8, 12, 6]`
    in section 6 stays `[8, 12, 6]`).
- **U2. Tool** (lessons.md:20-21). The six files are written by one run of `rcn.py apply` and by nothing
  else: no `Edit`, no `Write`, no `sed -i`, no other script. `editorconfig.md` carries one lone CR (at the
  end of `:333`), and `Edit` has been measured normalising lone CR (lessons.md:20, FORM 13; lessons.md:21);
  `rcn.py` patches bytes, refuses to write unless the six base hashes match section 1 and every anchor is
  unique when applied, and writes only if all six results hash to their predicted values. **The
  predicted sha256 is the operational definition of "applied exactly as written".**
- **U3. Note forms** (section 2).
- **U4.** The text E2 and E4 add to `00-master-index.md` holds no backslash, and no `|` except the eleven
  cell separators of the `MASTER-182` row, the same count as `MASTER-181`'s (lessons.md:33; asserted by
  the architect's `sim.py`, and the row's count by F5).
- **U5.** No commit hash of this session's own commits appears in any edit. The refs the edits write are
  `45495c1`, `d09bec2` and `413be78` (E1) and `d09bec2` (E6), all earlier commits; section 3.2 routes
  every git fact the edits state to the orchestrator.
- **U6.** Every added byte is ASCII (asserted by `sim.py`); the six files keep their line endings, BOM
  state and final-newline state (section 6: `CR`/`LF`/`CRLF`/`LONE_CR`/`BOM`/`ENDS_NL`).
- **U7. Width.** E1 lines are at most 108 characters and E5 lines at most 104 (the files' block widths),
  except a heading or a line that is one code span: E1 has two such lines (113, 114), E5 one heading
  (107). Inline notes are not wrapped (U1). No added line carries trailing whitespace or a tab.

## 1. Files

| key | file | sha256 at `d09bec2` (worktree bytes) | CR / LF / CRLF / lone CR / lines |
| --- | --- | --- | --- |
| 04 | `docs/audit/04-app-controls-and-theme.md` | `194456353f5ce2292fd80fd69d94601d334487671e56bfd6213aee084c9b65a5` | 1910 / 1910 / 1910 / 0 / 1910 |
| 00 | `docs/audit/00-master-index.md` | `a2a3d5dcabf47a4d83e59a400e213c9073fe9ea380c73abde0978ec10a33ee54` | 691 / 691 / 691 / 0 / 691 |
| 05 | `docs/audit/05-tests.md` | `15c93faaeff5b1720eeb151c6e1aeb7395a697ff8a53a4d628834e7773a7d32a` | 2535 / 2535 / 2535 / 0 / 2535 |
| CS | `.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs` | `e94426357620af94034daaf94da952acb8c24f69564db77caa95523de86bf2ca` | 232 / 232 / 232 / 0 / 232 |
| MJ | `.dir-sdlc/sessions/2026-08-17-pin-the-build/manifest.json` | `5354fa2d1b4d3662a4abfc71963b5eff4bf3242593b9cf900006f6f5449c7234` | 109 / 109 / 109 / 0 / 109, no final newline |
| EC | `.dir-sdlc/sessions/2026-08-17-pin-the-build/contracts/editorconfig.md` | `0b165f2e4e6f7547da3f43299c9fbe3ad6acf57f1a70504915eca8a976a1b9d0` | 361 / 360 / 360 / **1** / 360 |

Predicted after T1:

| key | sha256 after T1 | CR / LF / CRLF / lone CR / lines | MAXLEN |
| --- | --- | --- | --- |
| 04 | `3d3e6d8c009268fa1e433854c6ec9a09c0ec7a43249ec10953f14571a7c4f257` | 1979 / 1979 / 1979 / 0 / 1979 | 1735 |
| 00 | `10c4b8913ea3300ebb3c3e4fbccf89d264c3f1176ddb917ef80f51db0e91dc2c` | 691 / 691 / 691 / 0 / 691 | 18178 |
| 05 | `e9a3d38e0f8e561134dfe15071a3919510b1cfa8927f955a6f7bbba6afc23acc` | 2600 / 2600 / 2600 / 0 / 2600 | 211 |
| CS | `318dd0f2748c7f1a8c85e58e2bbe5349eb97cea492aa9ab4cfeeb9ca12478549` | 232 / 232 / 232 / 0 / 232 | 690 |
| MJ | `f43739e4bed1ded653222c6fae2e995ff31b46d4c58ff2dcf52099932e8aebda` | 109 / 109 / 109 / 0 / 109, no final newline | 814 |
| EC | `699b2c670e84b7bb682b38c4fab6beca9e43710b1b01ec0aaccc8fa7127f6c76` | 361 / 360 / 360 / **1** / 360 | 661 |

Base figures: `rcn.py check` (section 6.1) and, independently, the architect's `le.py` (a byte count:
`b.count(b'\r')`, `b.count(b'\n')`, `b.count(b'\r\n')`), controlled on the fixture `a\r\nb\rc\n`, which
printed `CR 2 LF 2 CRLF 1 LONE_CR 1`; `tr -cd '\r' | wc -c` printed 1910, 691 and 2535 for 04, 00 and 05.
They agree. `00`'s base sha256 equals the post-T1 hash 20261203-2219-audit-record-amendments froze for
it (its `manifest.json:28`), an independent sign that the worktree holds the merged state. The lone CR
in EC is at byte 18785, the end of `:333`, directly after the opening backtick of a code span that the
record's author meant to read as the escape sequence for CR LF. Predicted figures: `rcn.py apply` on a scratch copy
of the six base files (section 6.2 is `rcn.py check` on that copy). **The blob side is not measured by
the architect** (no git): G8 in section 3.2.

## 2. Forms

- **AMENDED block** (E1): its own paragraphs after a blank line at the end of the entry, directly after
  the `AMENDED 6b-xviii` block's closer, opener `**[AMENDED 20261203-2349-record-correction-notes,
  2026-12-03 -- ` then the backlog row's session and subject, headline ending `.**`, closer `**]**`, as
  the `AMENDED 20261203-1753-register-record-corrections` block on `UIKIT-024` (`04:1431`, inside the entry
  opening at `04:1325`). Bold markers in
  E1: 10, even (`sim.py`).
- **Register row and layer entry** (E2, E5): the pattern of `MASTER-177` to `MASTER-181`, each of which
  cites a layer entry (`CORE-034`, `CORE-035`, `UI-037`, `CORE-036`, `CORE-026`): `MASTER-182` cites
  `TEST-033`, so the running total of entries with no source record (`00:377`, `00:379-394`, `00:691`)
  stays eighteen and no total sentence moves. Status cell blank, the register's open form (`MASTER-158`,
  `00:346`, the only other open row: section 3.1, F5). The layer entry follows `CORE-036`'s shape
  (`01:3449`): yaml block, a bold filing paragraph, `**What.**`, `**Why it matters.**`,
  `**Suggested direction.**`, plus a census paragraph.
- **Same-line note** (E4, E6, E7, E8, E9), for a passage that is incomplete or one-directional rather
  than miscounted: ` [note by 20261203-2349-record-correction-notes, 2026-12-03: <text>]`, appended after
  one space to the last line of the passage. It is the family of the settled replacement form
  `[corrected from <old> by <session>, <date>]` (`.sir/sessions/20261118-0052-c3-census-citation/session.json`,
  criterion C1; applied at `.sir/sessions/20261105-1907-core-heavy-rows/contracts/C3-enum-census.md:182`):
  square brackets, the correcting session id and the date, on the same line; `note by` replaces
  `corrected from <old> by` because nothing is replaced. In `manifest.json` (E7) the note is inside the
  JSON string, before its closing quote, and holds no `"` and no backslash, so the string stays one
  string and the array keeps its length. In `app-core-presentation.cs` (E6) it is part of the `//`
  comment line, outside every project (section 3.1, F6).

## 3. Measured facts

### 3.1 In the worktree at `d09bec2` (architect, this session; T1 re-reads them through section 6.1)

Each fact is stated with the command that produced it, run on `C:/dm-wt/20261203-2349-record-correction-notes`.

- **F1. R-A, the current side.** `find src/DungeonMaster.App/{Controls,Converters,Behaviors,Graphics,Theme}
  -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*'` lists 24 files, the 24 rows of E1's table whose
  `d09bec2` cell is `0`; `grep -c '^ '` on each prints 0, and `grep -c "^$TAB"` with `TAB=$(printf '\t')`
  prints a non-zero count on 23 of them (0 on `Behaviors/BehaviorCursorShape.cs`, which has no indented
  line). Control: `grep -c '^ '` on
  `src/DungeonMaster.Infrastructure/Migrations/20260818232300_UtcDateTimeTimestampsAndScaleWithoutStoreDefault.cs`
  prints 110.
- **F2. R-A, the base population, derived from records (G1 confirms it from git).** `04`'s scope table
  (`:5-13`) gives `.cs`+`.xaml` counts Controls 22, Converters 2, Behaviors 3, Graphics 1, Theme 1; the
  union of the layer `.cs` paths in `04`'s yaml `locations:` blocks (`awk` over the fenced yaml, `grep -oE`
  for `src/DungeonMaster.App/(Controls|Converters|Behaviors|Graphics|Theme)/...cs`, `sort -u`) is 16 paths,
  and the "Read and found sound" list (`:18-25`) adds 3 `.cs` files (`DmDivider.xaml.cs`, `DmPopup.xaml.cs`,
  `NotebookAffordance.cs`): 19, with Converters 2, Behaviors 3, Graphics 1, Theme 1 and Controls 12, each
  equal to the scope table's split. Against F1: one base-only file (`Converters/GreaterThanZeroConverter.cs`,
  deleted by 20261103-2239-app-follow-ups, `04:237-244`) and six current-only files; 19 - 1 + 6 = 24.
- **F3. R-A, the conversion's owner.** `.dir-sdlc/sessions/2026-08-17-pin-the-build/manifest.json:77`
  lists `src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` in T3's `owns` (T3 at `:66-67`, "Reformat
  the 62 IDE0055-flagged source files to tabs and enforce IDE0055"); `00-master-index.md:53`, Session 1's
  `## Progress` row, lists `413be78` among its commits.
- **F4. R-B, the contract and the census.** `IUnitOfWorkFactory.cs:17-19` holds the `<exception
  cref="OperationCanceledException">` element; `UnitOfWorkFactory.cs:16` calls
  `dbContextFactory.CreateDbContextAsync(cancellationToken)`; `InfrastructureServiceCollectionExtensions.cs:30`
  registers `AddDbContextFactory<AppDbContext>`. `grep -rn --include=*.cs --exclude-dir=bin
  --exclude-dir=obj 'CreateAsync(' src/DungeonMaster.Tests src/DungeonMaster.App.Tests
  src/DungeonMaster.App.UnitTests src/DungeonMaster.App.UiTests` prints 36 lines; piped to
  `grep -c 'CreateAsync(CancellationToken.None)'` it prints 33; the other 3, by `grep -v` on the same
  pipe, are `CommandHandlerTestBase.cs:69`, `:81` and `UnitOfWorkSubstitute.cs:24`; `grep -rl` on the same
  command lists no file outside `src/DungeonMaster.Tests`. Predicate check: must match,
  `UnitOfWorkTests.cs:126` (`CreateFactory().CreateAsync(CancellationToken.None)`, counted); near-miss,
  `UnitOfWorkTests.cs:115`, a cancellation test's name without `CreateAsync(` (not counted). Control:
  the same command with `'ThrowAsync<OperationCanceledException>'` prints 5 lines,
  `DungeonReadRepositoryFloorDetailTests.cs:154`, `DungeonReadRepositoryTests.cs:102` and `:130`,
  `DungeonWriteRepositoryTests.cs:269`, `UnitOfWorkTests.cs:134`, whose tests are named at `:140`,
  `:83`, `:109`, `:248` and `:115` for `GetFloorDetailAsync`, `GetSummariesAsync`, `GetDetailAsync`,
  `LoadAsync` and `CommitAsync`. `CommandHandlerTestBase.cs:79-81` is the `Received(1)` chain;
  `SqliteInMemoryTestBase.cs:66-67` is `CreateFactory()`; `TestDbContextFactory.cs:7-8` is its summary.
  The source records: `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/HANDOFF-session-6b-iv.md:125-126`
  and `.dir-sdlc/sessions/2026-09-18-dispatcher-test-gaps/measurement.md:169-183` (read).
- **F5. R-B, the register.** `grep -c '^. [0-9][0-9]* . MASTER-[0-9][0-9]* ' docs/audit/00-master-index.md`
  prints 181; `MASTER-181` is `:369`, the table's last row, followed by the blank `:370` and
  `**Three entries added after the audit.**` at `:371`. Status cells (`awk -F'|'` field 11 over `:189-369`,
  leading token): `MASTER-158` (`:346`) is the only blank one. `awk -F'|'` prints 11 pipes for `MASTER-181`
  and 12 for `MASTER-180` (pre-existing). `05-tests.md`'s `## Summary` (`:75-84`) prints `**Total** | 32`;
  `01-domain-application.md`'s prints 33 with `CORE-034`-`CORE-036` appended after it, and
  `03-app-shell-and-views.md`'s 36 with `UI-037` appended: neither was updated (the precedent E5 states).
  `MASTER-172` is `S3 | TEST | async | XS | low`, `MASTER-173` `S3 | TEST | testability | XS | low` (`:360-361`).
- **F6. R-C.** `app-core-presentation.cs:35-39` is the paragraph, the clause at `:37-38`; `:218-223` the
  WHERE THE MAPPING HAPPENS paragraph, its sentence "That is ... audit." at `:219-222`; `:7` says "It is not
  compiled", and `find . -name '*.csproj'` lists nine projects, all under `src/`, so the file is in no
  project. `grep -c GetDungeonDetail src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs`
  prints 0; control, the same on `src/DungeonMaster.App/ViewModels/DungeonDetailViewModel.cs` prints 2.
  5b's removal: `.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/coverage.md:25` (definition-of-done
  item 17, "Dead `GetDungeonDetail` import removed", met).
- **F7. Inbound citations.** `grep -rnoE "<file>[.]md:[0-9]+"` over `docs`, `src`, `.sir`, `.dir-sdlc`, kept
  where the cited line is at or after the edit point (`awk -F'md:'` on the cited number, `wc -l`): `00` at
  `:370` or later, 86 hits, 43 of them in `:370-:564`, the only range that moves; the hits from `docs`,
  `src`, `.sir/backlog.md`, `.sir/lessons.md` and `.dir-sdlc/backlog.md` are three, `05-tests.md:132`
  (`:536`, in the moving range, already not the note's line) and `01-domain-application.md:924` and
  `:1424` (`:628`, which does not move); the rest are closed session records;
  `04` at `:1232` or later, 2 live (U1) and 7 in closed session records; `05` at `:2481` or later, 0.
  In-file, ``grep -noE '`:(3[7-9][0-9]|[4-9][0-9][0-9])(-[0-9]+)?`'`` on `00` finds its self-citations
  `:625` (15) and `:687` (1) among citations of other files' lines.
- **F8. R-D.** `manifest.json:94` is T3's (`:66`) second criterion, "Whitespace-only: `git diff -w ...`",
  which also says "no BOM change"; `editorconfig.md:305-307` permits BOM removal; `:314-320` is the
  `--include` bullet, "none is missed" on `:320`; `:356-360` the section 8 blockquote, "necessary but no
  longer sufficient" on `:356`. The 45: `.dir-sdlc/sessions/2026-08-17-pin-the-build/reviews/T3.md:29`
  (8 + 24 + 3 + 10 = 45 across four files), and its findings A1 `:48-49`, D1 `:51-52`, D2 `:54-55`; the
  same session's `log.md:23` also says 45. Told by that record, not re-measured (no git, and the tree has
  moved): the notes say so.

### 3.2 At other refs (git; the orchestrator owns these -- tasks have no git, lessons.md:49)

The architect runs no git. Each fact below is written into E1 (G1-G7) or bounds the write (G8, G9), and
is **re-read by the orchestrator with the command named before Gate 2 closes**, the output recorded in
`coverage.md`. Any difference reopens E1's text and the predicted hashes.

| # | fact | command (main checkout) | expected | source of the expectation |
| --- | --- | --- | --- | --- |
| G1 | the base population | `git ls-tree -r --name-only 45495c1 -- src/DungeonMaster.App/{Controls,Converters,Behaviors,Graphics,Theme}`, piped to `grep '[.]cs$'` | exactly the 19 paths of E1's table whose `45495c1` cell is not `absent` | F2 (records), orchestrator's spec-phase count of 19 |
| G2 | the current population | the same at `d09bec2` | exactly the 24 paths whose `d09bec2` cell is not `absent` | F1 |
| G3 | base counts | `git show 45495c1:<path> \| grep -c '^ '` per G1 path | 0 for 18, 429 for `Graphics/FloorMapDrawable.cs` | orchestrator, spec phase |
| G4 | base tab count of the drawable | `git show 45495c1:src/DungeonMaster.App/Graphics/FloorMapDrawable.cs \| grep -c "^$TAB"`, `TAB=$(printf '\t')` | 0 | the entry's own figure; **not yet measured by anyone this session** |
| G5 | the named control | `git cat-file -e 45495c1:src/DungeonMaster.Infrastructure/Migrations/20260818232300_UtcDateTimeTimestampsAndScaleWithoutStoreDefault.cs`; `git show d09bec2:<that path> \| grep -c '^ '` | exit 128; 110 | orchestrator, spec phase; F1 |
| G6 | current side, second route | `git grep -c '^ ' d09bec2 -- <the 24 paths>` | no output, exit 1 | orchestrator, spec phase |
| G7 | the conversion commit | `git log --format='%h %ad %s' --date=short 45495c1..d09bec2 -- src/DungeonMaster.App/Graphics/FloorMapDrawable.cs`; `git show 413be78^:<that path> \| grep -c '^ '` and the same at `413be78` | a line `413be78 2026-08-17 build: standardize tab indentation and enforce via build`; 429; 0 | orchestrator, spec phase |
| G8 | blob line endings of the six files | `git cat-file -p d09bec2:<path> \| tr -cd '\r' \| wc -c` per file | recorded, not predicted: `text=auto` (`.gitattributes:1`) stores LF for CRLF, and the lone CR may survive in EC's blob | -- |
| G9 | the worktree is `d09bec2`'s bytes | `git -C C:/dm-wt/20261203-2349-record-correction-notes status --porcelain` | no output, before T1 is dispatched | section 1 hashes |

## 4. Edits (T1, applied by `rcn.py apply` in this order)

| edit | row | file | anchor (must occur once when applied) | effect | lines |
| --- | --- | --- | --- | --- | --- |
| E1 | R-A | 04 | `### UIKIT-023 -- ` (`:1232`) | the `AMENDED 20261203-2349-record-correction-notes` block, then a blank line, inserted before the heading, so it follows the `AMENDED 6b-xviii` block (`:1125-1230`) and its blank `:1231` | +69 |
| E2 | R-B | 00 | CRLF CRLF `**Three entries added after the audit.**` (`:369`-`:371`) | the `MASTER-182` row inserted as `:370` | +1 |
| E3 | R-B | 00 | CRLF CRLF CRLF `### Session 7 -- ` (`:563`-`:566`) | one of the two blank lines before `### Session 7` removed (U1) | -1 |
| E4 | R-B | 00 | ``printed `181` at `5b24c57`).`` CRLF (`:173`) | same-line note: the index now holds 182 rows | 0 |
| E5 | R-B | 05 | CRLF `## Layer verdict` CRLF (`:2480-2481`) | the `TEST-033` entry, then a blank line, inserted before `## Layer verdict`, after `TEST-032`'s last block | +65 |
| E6 | R-C | CS | `arrive from nowhere.` CRLF (`:39`) | same-line note after the paragraph `:35-39` | 0 |
| E7 | R-D (a) | MJ | `no edit to any non-whitespace character.",` CRLF (`:94`) | note inside T3's second criterion string, before its closing quote | 0 |
| E8 | R-D (c) | EC | ``and no file under `Migrations/` is touched.`` CRLF (`:320`) | same-line note after section 7's coverage sentence (`:318-320`) | 0 |
| E9 | R-D (b) | EC | `the build is what proves completeness.` CRLF (`:360`) | same-line note at the end of section 8's blockquote (`:356-360`) | 0 |

## 5. `rcn.py` -- the edit and check instrument (not a deliverable)

T1 recreates it byte for byte in its own scratch directory by extraction from this file, never by
retyping:

```sh
python -I -c "import sys,hashlib;t=open(sys.argv[1],'rb').read();s=t.split(b'<!-- BEGIN rcn.py -->\n',1)[1].split(b'<!-- END rcn.py -->',1)[0];s=s.split(b'\n',1)[1].rsplit(b'\n'+bytes([96])*3,1)[0]+b'\n';open(sys.argv[2],'wb').write(s);print(hashlib.sha256(s).hexdigest())" C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261203-2349-record-correction-notes/contracts/C1-record-correction-notes.md <own scratch>/rcn.py
```

It must print `0f9f309a22500d9f92a1fbb1454268b0b781de5a8662b56646f9919bfd710fba`. The script's `check` mode is read-only; `apply` is the only writer of the six
files (U2).

<!-- BEGIN rcn.py -->
```python
"""rcn.py -- session 20261203-2349-record-correction-notes, contract C1.

usage:
  python -I rcn.py check <worktree>   read-only: prints the census of section 6 of C1
  python -I rcn.py apply <worktree>   applies E1-E9 in memory, writes the six files only if
                                      every anchor is unique when applied and every result
                                      hashes to its predicted sha256; prints APPLIED or ABORT
Pass <worktree> in C:/... form (lessons.md:25).
"""
import hashlib
import json
import re
import sys

S = '20261203-2349-record-correction-notes'
D = '2026-12-03'
NOTE = '[note by ' + S + ', ' + D + ': '

F04 = 'docs/audit/04-app-controls-and-theme.md'
F00 = 'docs/audit/00-master-index.md'
F05 = 'docs/audit/05-tests.md'
FCS = '.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs'
FMJ = '.dir-sdlc/sessions/2026-08-17-pin-the-build/manifest.json'
FEC = '.dir-sdlc/sessions/2026-08-17-pin-the-build/contracts/editorconfig.md'
FILES = [F04, F00, F05, FCS, FMJ, FEC]

BASE = {
    F04: '194456353f5ce2292fd80fd69d94601d334487671e56bfd6213aee084c9b65a5',
    F00: 'a2a3d5dcabf47a4d83e59a400e213c9073fe9ea380c73abde0978ec10a33ee54',
    F05: '15c93faaeff5b1720eeb151c6e1aeb7395a697ff8a53a4d628834e7773a7d32a',
    FCS: 'e94426357620af94034daaf94da952acb8c24f69564db77caa95523de86bf2ca',
    FMJ: '5354fa2d1b4d3662a4abfc71963b5eff4bf3242593b9cf900006f6f5449c7234',
    FEC: '0b165f2e4e6f7547da3f43299c9fbe3ad6acf57f1a70504915eca8a976a1b9d0',
}
PRED = {
    F04: '3d3e6d8c009268fa1e433854c6ec9a09c0ec7a43249ec10953f14571a7c4f257',
    F00: '10c4b8913ea3300ebb3c3e4fbccf89d264c3f1176ddb917ef80f51db0e91dc2c',
    F05: 'e9a3d38e0f8e561134dfe15071a3919510b1cfa8927f955a6f7bbba6afc23acc',
    FCS: '318dd0f2748c7f1a8c85e58e2bbe5349eb97cea492aa9ab4cfeeb9ca12478549',
    FMJ: 'f43739e4bed1ded653222c6fae2e995ff31b46d4c58ff2dcf52099932e8aebda',
    FEC: '699b2c670e84b7bb682b38c4fab6beca9e43710b1b01ec0aaccc8fa7127f6c76',
}

ROWS = [
    ('Behaviors/BehaviorCursorShape.cs', 'absent', '0'),
    ('Behaviors/CanvasLongPressDetector.cs', '0', '0'),
    ('Behaviors/DispatcherLongPressTimer.cs', 'absent', '0'),
    ('Behaviors/HandCursorBehavior.cs', '0', '0'),
    ('Behaviors/HoverOrLongPressBehavior.cs', '0', '0'),
    ('Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs', '0', '0'),
    ('Controls/BookmarkTabShape.cs', '0', '0'),
    ('Controls/DmCard/DmCard.xaml.cs', '0', '0'),
    ('Controls/DmConfirmPopup/DmConfirmPopup.xaml.cs', '0', '0'),
    ('Controls/DmDivider/DmDivider.xaml.cs', '0', '0'),
    ('Controls/DmFlagBanner/DmFlagBanner.xaml.cs', '0', '0'),
    ('Controls/DmInlineEditor/DmInlineEditor.xaml.cs', '0', '0'),
    ('Controls/DmPopup/DmPopup.xaml.cs', '0', '0'),
    ('Controls/DmSearchBar/DmSearchBar.xaml.cs', '0', '0'),
    ('Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs', '0', '0'),
    ('Controls/NotebookAffordance.cs', '0', '0'),
    ('Controls/NotebookView/NotebookKind.cs', 'absent', '0'),
    ('Controls/NotebookView/NotebookSaveArgs.cs', 'absent', '0'),
    ('Controls/NotebookView/NotebookTarget.cs', 'absent', '0'),
    ('Controls/NotebookView/NotebookView.xaml.cs', '0', '0'),
    ('Converters/GreaterThanZeroConverter.cs', '0', 'absent'),
    ('Converters/GuidEqualityConverter.cs', 'absent', '0'),
    ('Converters/NotNullConverter.cs', '0', '0'),
    ('Graphics/FloorMapDrawable.cs', '**429**', '0'),
    ('Theme/DmTheme.cs', '0', '0'),
]

E1 = [
    '**[AMENDED ' + S + ', ' + D + ' -- 2026-08-26-settle-the-app-boundaries, the',
    'leading-whitespace census re-measured file by file at the audit base and at this session\'s base.',
    'Classification: the entry\'s leading-space census was CORRECT at `45495c1`, so Correction 1 of the',
    '`AMENDED 6b-xviii` block above records DRIFT, not a falsified measurement.** Previous wording,',
    'verbatim, from `What.`: *"A leading-whitespace census across the layer\'s 19 `.cs` files returns 429',
    'space-indented lines and 0 tab-indented lines in `FloorMapDrawable.cs`; every other file in the layer',
    'is tab-indented with zero space-indented lines."* The population is the tracked `.cs` files under the',
    'five directories, listed by',
    '`git ls-tree -r --name-only <ref> -- src/DungeonMaster.App/{Controls,Converters,Behaviors,Graphics,Theme}`',
    'filtered by `grep \'[.]cs$\'`: **19** paths at `45495c1`, the base this document names under',
    '`## Method`, and **24** at `d09bec2`, this session\'s base. Each count is `grep -c \'^ \'` over one blob',
    'read from git, `git show <ref>:<path>`, which keeps leading spaces. Every git figure in this block was',
    'measured by this session\'s orchestrator, because the task that wrote the block could not run git.',
    '',
    '| File, under `src/DungeonMaster.App/` | `45495c1` | `d09bec2` |',
    '|---|---|---|',
] + ['| `' + p + '` | ' + b + ' | ' + c + ' |' for (p, b, c) in ROWS] + [
    '',
    'At `45495c1` 18 files print 0 and `Graphics/FloorMapDrawable.cs` prints 429, the entry\'s own figure,',
    'so the census misstated no file and nothing in `What.` is corrected; on the same blob',
    '`grep -c "^$TAB"`, with `TAB=$(printf \'\\t\')`, prints 0, the entry\'s other figure. That 429 is also',
    'the base side\'s positive control: the same predicate through the same pipe at the same ref prints a',
    'non-zero count on a file that holds leading spaces, so the 18 zeros are measurements. The control the',
    'source row names,',
    '`src/DungeonMaster.Infrastructure/Migrations/20260818232300_UtcDateTimeTimestampsAndScaleWithoutStoreDefault.cs`,',
    'does not exist at `45495c1` (`git cat-file -e` on it exits 128), so it controls the current side only,',
    'where the same command prints 110 at `d09bec2`. At `d09bec2` all 24 files print 0, and',
    '`git grep -c \'^ \' d09bec2 -- <the 24 paths>` prints no file. Membership differs by seven files:',
    '`Converters/GreaterThanZeroConverter.cs` is at the base only (deleted, as the',
    '`AMENDED 20261103-2239-app-follow-ups` block on `UIKIT-004` records), and the six marked absent at',
    '`45495c1` were added since; 19 - 1 + 6 = 24.',
    '',
    'Which commit converted `FloorMapDrawable.cs`, the question the `AMENDED 6b-xviii` block left "NOT',
    'MEASURED BY THIS SESSION": `413be78` (2026-08-17, "build: standardize tab indentation and enforce via',
    'build"), one of Session 1\'s commits in the `## Progress` table of `00-master-index.md` (Pin the build,',
    'whose T3 owned the file, `.dir-sdlc/sessions/2026-08-17-pin-the-build/manifest.json:77`).',
    '`git log --format=\'%h %ad %s\' --date=short 45495c1..d09bec2 -- src/DungeonMaster.App/Graphics/FloorMapDrawable.cs`',
    'lists it, and `grep -c \'^ \'` prints 429 on the file at `413be78^` and 0 at `413be78`. The entry\'s 429',
    'is therefore right for `45495c1`, and the 6b-xviii figures, 0 leading-space lines, 722 leading-tab',
    'lines and 898 in total, are right for the later tree that block measured. The words FALSE and',
    'FALSIFIED in that block, and its title correction, are left as written, because nothing in this',
    'register deletes previous wording; read this block alongside them. Not re-measured here: whether each',
    'of the other 18 base files was tab-indented, and the entry\'s doc-comment half, which the 6b-xviii block',
    'covers. The record\'s severity, category, effort and risk are unchanged.**]**',
    '',
]

ROW182 = ('| 182 | MASTER-182 | S3 | TEST | async | XS | low | IUnitOfWorkFactory.CreateAsync documents an '
          'OperationCanceledException that no test asserts | TEST-033 | |')

N173 = (' ' + NOTE + 'this session appends `MASTER-182`, so the index now holds 182 rows, `MASTER-001` to '
        '`MASTER-182`, and the same command prints `182` on this file after the append. The reconciliation '
        'statement is still at `:687`, because the same session removed one of two consecutive blank lines '
        'above `### Session 7` so that no line from there on moved.]')

E5 = [
    '### TEST-033 -- IUnitOfWorkFactory.CreateAsync documents an OperationCanceledException that no test asserts',
    '',
    '```yaml',
    'id: TEST-033',
    'layer: TEST',
    'severity: S3',
    'category: async',
    'authority: judgment',
    'citation: n/a',
    'locations:',
    '  - src/DungeonMaster.Application/Common/Interfaces/IUnitOfWorkFactory.cs:17-19',
    '  - src/DungeonMaster.Infrastructure/Persistence/UnitOfWorkFactory.cs:14-19',
    'effort: XS',
    'risk: low',
    'independent: true',
    '```',
    '',
    '**Filed by session ' + S + ' on ' + D + ', not by the 2026-08-17 audit.**',
    'The register row is `MASTER-182` in `00-master-index.md`, filed open, with no test written. The gap',
    'was raised by `2026-09-11-measure-then-close-the-test-gaps` (6b-iii), whose hand-off recommends a',
    'numbered entry alongside `MASTER-172` and `MASTER-173`',
    '(`.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/HANDOFF-session-6b-iv.md:125-126`),',
    'and `2026-09-18-dispatcher-test-gaps` (6b-x) recorded it as adjacent and left it out at its Gate 2',
    '(`.dir-sdlc/sessions/2026-09-18-dispatcher-test-gaps/measurement.md:169-183`). The `## Summary` table',
    'above is the 2026-08-17 intake census and is not changed by this entry, as `01-domain-application.md`\'s',
    'and `03-app-shell-and-views.md`\'s are not for the entries appended to them.',
    '',
    '**What.** `IUnitOfWorkFactory.cs:17-19` documents `<exception cref="OperationCanceledException">`,',
    '"Thrown when `<paramref name="cancellationToken"/>` is cancelled before the session is created.", and',
    'no test in any of the four test projects asserts it. `UnitOfWorkFactory.cs:16` forwards the token to',
    '`dbContextFactory.CreateDbContextAsync(cancellationToken)`; whether the factory production registers',
    '(`AddDbContextFactory<AppDbContext>` at `InfrastructureServiceCollectionExtensions.cs:30`) observes an',
    'already-cancelled token is not measured here.',
    '',
    '**The census, measured on this session\'s worktree at `d09bec2`.**',
    '`grep -rn --include=*.cs --exclude-dir=bin --exclude-dir=obj \'CreateAsync(\'` over',
    '`src/DungeonMaster.Tests`, `src/DungeonMaster.App.Tests`, `src/DungeonMaster.App.UnitTests` and',
    '`src/DungeonMaster.App.UiTests` prints 36 lines, all in `src/DungeonMaster.Tests`: 33 pass',
    '`CancellationToken.None`, and the other 3 are the substitute\'s set-up (`UnitOfWorkSubstitute.cs:24`,',
    '`Arg.Any<CancellationToken>()`), the pass-through test\'s name (`CommandHandlerTestBase.cs:69`) and its',
    'assertion (`:79-81`, `Received(1).CreateAsync(token)`), which proves the token arrives and nothing about',
    'cancellation. Control: the same command with `\'ThrowAsync<OperationCanceledException>\'` prints 5',
    'lines, the already-cancelled-token tests of the factory\'s siblings, `UnitOfWorkTests.cs:134`',
    '(`CommitAsync`), `DungeonWriteRepositoryTests.cs:269` (`LoadAsync`), `DungeonReadRepositoryTests.cs:102`',
    '(`GetSummariesAsync`) and `:130` (`GetDetailAsync`), and `DungeonReadRepositoryFloorDetailTests.cs:154`',
    '(`GetFloorDetailAsync`), so the predicate finds the cancellation tests the suite has, and none of the',
    'five passes a cancelled token to `CreateAsync`.',
    '',
    '**Why it matters.** A documented exception is a contract a caller may rely on, and no test pins this',
    'one, while each of the five sibling persistence calls above has a test for the same cancellation case.',
    'If the registered factory does not observe the token, the `<exception>` element is false and',
    'nothing reports it. The suite\'s own route to the factory cannot settle this either: `CreateFactory()`',
    '(`SqliteInMemoryTestBase.cs:66-67`) hands `UnitOfWorkFactory` a `TestDbContextFactory` that implements',
    'only `CreateDbContext` and takes the interface\'s default `CreateDbContextAsync`',
    '(`TestDbContextFactory.cs:7-8`), so a test through it measures that default, not the registered',
    'factory. This is the shape of `MASTER-172` and `MASTER-173`, a coverage gap beside behaviour that',
    'exists: its severity, effort and risk follow theirs (`S3`, `XS`, `low`), and its category follows',
    '`MASTER-172`\'s (`async`).',
    '',
    '**Suggested direction.** Add one test that calls `CreateAsync` with an already-cancelled token on a',
    '`UnitOfWorkFactory` built over the factory `AddDbContextFactory` registers, and asserts',
    '`OperationCanceledException`. If it fails, the finding becomes a production one: either `CreateAsync`',
    'checks the token itself or the `<exception>` element is corrected, and choosing between them is a',
    'design decision, not part of writing the test.',
    '',
]

NCS = (' ' + NOTE + 'the clause at :37-38 calling DungeonDetailPage the page boundary UIKIT-005 names as '
       'the place to map is superseded by this same contract, which draws that boundary at the view model '
       'rather than in the page (WHERE THE MAPPING HAPPENS, :218-223, the sentence at :219-222). '
       'DungeonDetailPage.xaml.cs names no GetDungeonDetail type: sub-session 5b removed the import '
       '(.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/coverage.md:25), and '
       'grep -c GetDungeonDetail src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs '
       'prints 0 at d09bec2.]')

NMJ = (' ' + NOTE + 'the words `no BOM change` and the `git diff -w` proxy contradict '
       '`contracts/editorconfig.md` section 7 (:305-307), which permits and expects BOM removal on three of '
       'the 62 files. A BOM is not whitespace, so `git diff -w` shows each permitted BOM strip as a '
       'difference; the T3 review ruled this criterion met against section 7 rather than its literal wording '
       '(`reviews/T3.md:48-49`), and a task inheriting it verbatim hits the same false positive.]')

NEC320 = (' ' + NOTE + 'covered here means the `--include` footprint matches the dry-run report\'s 62 '
          'files, not that the formatter finishes the whitespace goal, which it did not: 45 leading-space '
          'lines survived the scoped run and T3 fixed them by hand (section 8\'s note below; '
          '`reviews/T3.md:29` and `:54-55`).]')

NEC360 = (' ' + NOTE + 'this records one direction only. The converse also held: after the scoped '
          'formatter run the grep above still printed 45 leading-space lines inside multi-line collection '
          'expressions, which `IDE0055` does not flag (`GeometryScaleTests.cs` 8, `ThemeDictionaryTests.cs` '
          '24, `ThemeTokenParityTests.cs` 3, `TokenNamingTests.cs` 10), so each check is blind to a class '
          'the other sees and neither replaces the other. Source: `reviews/T3.md:29` and `:51-52` of this '
          'record, as recorded there; the correcting session did not re-measure it.]')

CRLF = b'\r\n'


def lines(ls):
    return CRLF.join(l.encode('utf-8') for l in ls)


# (key, file, anchor, replacement) -- the anchor must occur exactly once when the edit is applied
EDITS = [
    ('E1', F04, b'### UIKIT-023 -- ', lines(E1) + CRLF + b'### UIKIT-023 -- '),
    ('E2', F00, b'\r\n\r\n**Three entries added after the audit.**',
     CRLF + ROW182.encode('utf-8') + b'\r\n\r\n**Three entries added after the audit.**'),
    ('E3', F00, b'\r\n\r\n\r\n### Session 7 -- ', b'\r\n\r\n### Session 7 -- '),
    ('E4', F00, b'printed `181` at `5b24c57`).\r\n',
     b'printed `181` at `5b24c57`).' + N173.encode('utf-8') + CRLF),
    ('E5', F05, b'\r\n## Layer verdict\r\n', CRLF + lines(E5) + b'\r\n## Layer verdict\r\n'),
    ('E6', FCS, b'arrive from nowhere.\r\n', b'arrive from nowhere.' + NCS.encode('utf-8') + CRLF),
    ('E7', FMJ, b'no edit to any non-whitespace character.",\r\n',
     b'no edit to any non-whitespace character.' + NMJ.encode('utf-8') + b'",\r\n'),
    ('E8', FEC, b'and no file under `Migrations/` is touched.\r\n',
     b'and no file under `Migrations/` is touched.' + NEC320.encode('utf-8') + CRLF),
    ('E9', FEC, b'the build is what proves completeness.\r\n',
     b'the build is what proves completeness.' + NEC360.encode('utf-8') + CRLF),
]

# (file, needle) -- counted as substrings of the file's bytes, decoded as UTF-8
NEEDLES = [
    (F04, '[AMENDED ' + S),
    (F04, '| `Graphics/FloorMapDrawable.cs` | **429** | 0 |'),
    (F04, '| `Converters/GreaterThanZeroConverter.cs` | 0 | absent |'),
    (F04, 'read from git, `git show <ref>:<path>`, which keeps leading spaces.'),
    (F04, '`git grep -c \'^ \' d09bec2 -- <the 24 paths>` prints no file.'),
    (F04, 'where the same command prints 110 at `d09bec2`.'),
    (F04, 'prints 429 on the file at `413be78^` and 0 at `413be78`.'),
    (F04, 'NOT MEASURED BY THIS SESSION: which session converted the file'),
    (F04, '[AMENDED 6b-xviii, 2026-10-09 -- this entry\'s FILE-INDENTATION CLAIM IS FALSE'),
    (F00, '| 182 | MASTER-182 |'),
    (F00, NOTE),
    (F00, 'it holds **181** rows'),
    (F05, '### TEST-033 -- '),
    (F05, 'id: TEST-033'),
    (F05, '| **Total** | 32 |'),
    (FCS, NOTE),
    (FCS, 'DungeonDetailPage is the page'),
    (FMJ, NOTE),
    (FMJ, 'no BOM change'),
    (FEC, NOTE),
    (FEC, 'none is missed'),
    (FEC, 'necessary but no longer sufficient'),
]

# (file, regex over each line, CR stripped) -- every matching line number is printed
ANCHORS = [
    (F04, r'^### UIKIT-02[23] '),
    (F04, r'^\*\*\[AMENDED '),
    (F00, r'^\| 18[0-2] \| MASTER-'),
    (F00, r'^### Session 7 '),
    (F00, r'^- \*\*`MASTER-165` -- '),
    (F00, r'^- Source record count 167 reconciles'),
    (F00, r'^  \*\*Status is left UNCLOSED here'),
    (F00, r'^\*\*Three entries added after the audit\.\*\*'),
    (F00, r'^  \*\*What 6b-iii must do'),
    (F05, r'^### TEST-03[23] '),
    (F05, r'^## (Layer verdict|Attestation|Summary)$'),
    (FCS, r'^// TWO keep naming them'),
    (FCS, r'^// WHERE THE MAPPING HAPPENS'),
    (FCS, r'^using DungeonMaster\.Domain\.Entities\.Floor;'),
    (FMJ, r'Whitespace-only: `git diff -w'),
    (FEC, r'^## [78]\. '),
    (FEC, r'none is missed'),
    (FEC, r'necessary but no longer sufficient'),
    (FEC, r'proves completeness'),
]


def stats(b):
    cr = b.count(b'\r')
    lf = b.count(b'\n')
    crlf = b.count(b'\r\n')
    text = b.decode('utf-8')
    maxlen = max(len(l.rstrip('\r')) for l in text.split('\n'))
    return 'CR %d LF %d CRLF %d LONE_CR %d LINES %d BOM %s ENDS_NL %s MAXLEN %d' % (
        cr, lf, crlf, cr - crlf, lf, b.startswith(b'\xef\xbb\xbf'), b.endswith(b'\n'), maxlen)


def check(root):
    fx = b'a\r\nb\rc\n'
    ok = stats(fx).startswith('CR 2 LF 2 CRLF 1 LONE_CR 1 LINES 2')
    print('CONTROL fixture', stats(fx), 'PASS' if ok else 'FAIL')
    for f in FILES:
        b = open(root + '/' + f, 'rb').read()
        text = b.decode('utf-8')
        h = hashlib.sha256(b).hexdigest()
        state = 'BASE' if h == BASE[f] else ('PRED' if h == PRED[f] else 'OTHER')
        print('FILE', f)
        print('  SHA256', h, state)
        print('  ' + stats(b))
        for nf, n in NEEDLES:
            if nf == f:
                print('  COUNT', text.count(n), n[:70])
        ls = text.split('\n')
        for af, a in ANCHORS:
            if af == f:
                hits = [str(i + 1) for i, l in enumerate(ls) if re.search(a, l.rstrip('\r'))]
                print('  ANCHOR', ','.join(hits) if hits else '(none)', '<' + a + '>')
        if f == F04:
            rx = re.compile(r'^\| `([A-Za-z]+/[^`]+\.cs)` \| (absent|0|\*\*429\*\*) \| (absent|0) \|$')
            whole = sum(1 for l in ls if rx.match(l.rstrip('\r')))
            print('  RA_TABLE_REGEX_WHOLE_FILE', whole)
            i0 = next((i for i, l in enumerate(ls) if l.startswith('**[AMENDED ' + S)), None)
            i1 = next((i for i, l in enumerate(ls) if l.startswith('### UIKIT-023 ')), None)
            if i0 is None:
                print('  RA_TABLE (no block)')
            else:
                ms = [m for m in (rx.match(l.rstrip('\r')) for l in ls[i0:i1]) if m]
                print('  RA_TABLE ROWS', len(ms),
                      'BASE_PRESENT', sum(m.group(2) != 'absent' for m in ms),
                      'CURRENT_PRESENT', sum(m.group(3) != 'absent' for m in ms),
                      'BASE_NONZERO', [m.group(1) for m in ms if m.group(2) not in ('0', 'absent')],
                      'CURRENT_NONZERO', [m.group(1) for m in ms if m.group(3) not in ('0', 'absent')])
        if f == FMJ:
            j = json.loads(text)
            print('  JSON OK TASKS', len(j['tasks']), 'ACCEPTANCE',
                  [len(t['acceptance']) for t in j['tasks']])
            crit = j['tasks'][2]['acceptance'][1]
            print('  T3 CRITERION 2 STARTS', crit[:40], 'HAS_NOTE', NOTE in crit)


def apply(root):
    data = {f: open(root + '/' + f, 'rb').read() for f in FILES}
    for f in FILES:
        h = hashlib.sha256(data[f]).hexdigest()
        if h != BASE[f]:
            print('ABORT base mismatch', f, h)
            return 1
    for key, f, anchor, repl in EDITS:
        n = data[f].count(anchor)
        print('EDIT', key, f, 'ANCHOR_COUNT', n)
        if n != 1:
            print('ABORT anchor not unique', key)
            return 1
        data[f] = data[f].replace(anchor, repl, 1)
    bad = [f for f in FILES if hashlib.sha256(data[f]).hexdigest() != PRED[f]]
    for f in FILES:
        print('RESULT', f, hashlib.sha256(data[f]).hexdigest())
    if bad:
        print('ABORT predicted sha256 mismatch', bad)
        return 1
    for f in FILES:
        with open(root + '/' + f, 'wb') as o:
            o.write(data[f])
    for f in FILES:
        if hashlib.sha256(open(root + '/' + f, 'rb').read()).hexdigest() != PRED[f]:
            print('ABORT read-back mismatch', f)
            return 1
    print('APPLIED 9 edits to 6 files')
    return 0


if __name__ == '__main__':
    if len(sys.argv) != 3 or sys.argv[1] not in ('check', 'apply'):
        print(__doc__)
        sys.exit(2)
    if sys.argv[1] == 'check':
        check(sys.argv[2])
    else:
        sys.exit(apply(sys.argv[2]))
```
<!-- END rcn.py -->

## 6. Predicted outputs of `rcn.py check`

Each `COUNT` line prints the count, then the needle's first 70 characters; each `ANCHOR` line prints every
matching line number, then the regex. The `CONTROL fixture` line must print `PASS` (it fails if the byte
census miscounts a lone CR). In section 6.2 the `RA_TABLE` line is the R-A table census: 25 rows, 19
with a base count, 24 with a current count, the one non-zero base count on `Graphics/FloorMapDrawable.cs`,
none current; `RA_TABLE_REGEX_WHOLE_FILE` is its control, the same row regex over the whole file, which
prints 0 at the base, so the regex matches no other table in `04` (the four-column `AMENDED 6b-xviii`
table at `:1175-1182` is the near-miss it must not match).

### 6.1 Before `rcn.py apply` (worktree at `d09bec2`)

```text
CONTROL fixture CR 2 LF 2 CRLF 1 LONE_CR 1 LINES 2 BOM False ENDS_NL True MAXLEN 3 PASS
FILE docs/audit/04-app-controls-and-theme.md
  SHA256 194456353f5ce2292fd80fd69d94601d334487671e56bfd6213aee084c9b65a5 BASE
  CR 1910 LF 1910 CRLF 1910 LONE_CR 0 LINES 1910 BOM False ENDS_NL True MAXLEN 1735
  COUNT 0 [AMENDED 20261203-2349-record-correction-notes
  COUNT 0 | `Graphics/FloorMapDrawable.cs` | **429** | 0 |
  COUNT 0 | `Converters/GreaterThanZeroConverter.cs` | 0 | absent |
  COUNT 0 read from git, `git show <ref>:<path>`, which keeps leading spaces.
  COUNT 0 `git grep -c '^ ' d09bec2 -- <the 24 paths>` prints no file.
  COUNT 0 where the same command prints 110 at `d09bec2`.
  COUNT 0 prints 429 on the file at `413be78^` and 0 at `413be78`.
  COUNT 1 NOT MEASURED BY THIS SESSION: which session converted the file
  COUNT 1 [AMENDED 6b-xviii, 2026-10-09 -- this entry's FILE-INDENTATION CLAIM I
  ANCHOR 1089,1232 <^### UIKIT-02[23] >
  ANCHOR 237,353,464,558,596,1010,1125,1266,1366,1431,1473,1563,1693,1805 <^\*\*\[AMENDED >
  RA_TABLE_REGEX_WHOLE_FILE 0
  RA_TABLE (no block)
FILE docs/audit/00-master-index.md
  SHA256 a2a3d5dcabf47a4d83e59a400e213c9073fe9ea380c73abde0978ec10a33ee54 BASE
  CR 691 LF 691 CRLF 691 LONE_CR 0 LINES 691 BOM False ENDS_NL True MAXLEN 18178
  COUNT 0 | 182 | MASTER-182 |
  COUNT 0 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 1 it holds **181** rows
  ANCHOR 368,369 <^\| 18[0-2] \| MASTER->
  ANCHOR 566 <^### Session 7 >
  ANCHOR 628 <^- \*\*`MASTER-165` -- >
  ANCHOR 687 <^- Source record count 167 reconciles>
  ANCHOR 625 <^  \*\*Status is left UNCLOSED here>
  ANCHOR 371 <^\*\*Three entries added after the audit\.\*\*>
  ANCHOR 563 <^  \*\*What 6b-iii must do>
FILE docs/audit/05-tests.md
  SHA256 15c93faaeff5b1720eeb151c6e1aeb7395a697ff8a53a4d628834e7773a7d32a BASE
  CR 2535 LF 2535 CRLF 2535 LONE_CR 0 LINES 2535 BOM False ENDS_NL True MAXLEN 211
  COUNT 0 ### TEST-033 -- 
  COUNT 0 id: TEST-033
  COUNT 1 | **Total** | 32 |
  ANCHOR 2311 <^### TEST-03[23] >
  ANCHOR 75,2481,2531 <^## (Layer verdict|Attestation|Summary)$>
FILE .dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs
  SHA256 e94426357620af94034daaf94da952acb8c24f69564db77caa95523de86bf2ca BASE
  CR 232 LF 232 CRLF 232 LONE_CR 0 LINES 232 BOM False ENDS_NL True MAXLEN 104
  COUNT 0 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 1 DungeonDetailPage is the page
  ANCHOR 36 <^// TWO keep naming them>
  ANCHOR 218 <^// WHERE THE MAPPING HAPPENS>
  ANCHOR 60 <^using DungeonMaster\.Domain\.Entities\.Floor;>
FILE .dir-sdlc/sessions/2026-08-17-pin-the-build/manifest.json
  SHA256 5354fa2d1b4d3662a4abfc71963b5eff4bf3242593b9cf900006f6f5449c7234 BASE
  CR 109 LF 109 CRLF 109 LONE_CR 0 LINES 109 BOM False ENDS_NL False MAXLEN 572
  COUNT 0 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 1 no BOM change
  ANCHOR 94 <Whitespace-only: `git diff -w>
  JSON OK TASKS 3 ACCEPTANCE [8, 12, 6]
  T3 CRITERION 2 STARTS Whitespace-only: `git diff -w <T2-commit HAS_NOTE False
FILE .dir-sdlc/sessions/2026-08-17-pin-the-build/contracts/editorconfig.md
  SHA256 0b165f2e4e6f7547da3f43299c9fbe3ad6acf57f1a70504915eca8a976a1b9d0 BASE
  CR 361 LF 360 CRLF 360 LONE_CR 1 LINES 360 BOM False ENDS_NL True MAXLEN 113
  COUNT 0 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 1 none is missed
  COUNT 1 necessary but no longer sufficient
  ANCHOR 298,344 <^## [78]\. >
  ANCHOR 320 <none is missed>
  ANCHOR 356 <necessary but no longer sufficient>
  ANCHOR 360 <proves completeness>
```

### 6.2 After `rcn.py apply`

```text
CONTROL fixture CR 2 LF 2 CRLF 1 LONE_CR 1 LINES 2 BOM False ENDS_NL True MAXLEN 3 PASS
FILE docs/audit/04-app-controls-and-theme.md
  SHA256 3d3e6d8c009268fa1e433854c6ec9a09c0ec7a43249ec10953f14571a7c4f257 PRED
  CR 1979 LF 1979 CRLF 1979 LONE_CR 0 LINES 1979 BOM False ENDS_NL True MAXLEN 1735
  COUNT 1 [AMENDED 20261203-2349-record-correction-notes
  COUNT 1 | `Graphics/FloorMapDrawable.cs` | **429** | 0 |
  COUNT 1 | `Converters/GreaterThanZeroConverter.cs` | 0 | absent |
  COUNT 1 read from git, `git show <ref>:<path>`, which keeps leading spaces.
  COUNT 1 `git grep -c '^ ' d09bec2 -- <the 24 paths>` prints no file.
  COUNT 1 where the same command prints 110 at `d09bec2`.
  COUNT 1 prints 429 on the file at `413be78^` and 0 at `413be78`.
  COUNT 1 NOT MEASURED BY THIS SESSION: which session converted the file
  COUNT 1 [AMENDED 6b-xviii, 2026-10-09 -- this entry's FILE-INDENTATION CLAIM I
  ANCHOR 1089,1301 <^### UIKIT-02[23] >
  ANCHOR 237,353,464,558,596,1010,1125,1232,1335,1435,1500,1542,1632,1762,1874 <^\*\*\[AMENDED >
  RA_TABLE_REGEX_WHOLE_FILE 25
  RA_TABLE ROWS 25 BASE_PRESENT 19 CURRENT_PRESENT 24 BASE_NONZERO ['Graphics/FloorMapDrawable.cs'] CURRENT_NONZERO []
FILE docs/audit/00-master-index.md
  SHA256 10c4b8913ea3300ebb3c3e4fbccf89d264c3f1176ddb917ef80f51db0e91dc2c PRED
  CR 691 LF 691 CRLF 691 LONE_CR 0 LINES 691 BOM False ENDS_NL True MAXLEN 18178
  COUNT 1 | 182 | MASTER-182 |
  COUNT 1 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 1 it holds **181** rows
  ANCHOR 368,369,370 <^\| 18[0-2] \| MASTER->
  ANCHOR 566 <^### Session 7 >
  ANCHOR 628 <^- \*\*`MASTER-165` -- >
  ANCHOR 687 <^- Source record count 167 reconciles>
  ANCHOR 625 <^  \*\*Status is left UNCLOSED here>
  ANCHOR 372 <^\*\*Three entries added after the audit\.\*\*>
  ANCHOR 564 <^  \*\*What 6b-iii must do>
FILE docs/audit/05-tests.md
  SHA256 e9a3d38e0f8e561134dfe15071a3919510b1cfa8927f955a6f7bbba6afc23acc PRED
  CR 2600 LF 2600 CRLF 2600 LONE_CR 0 LINES 2600 BOM False ENDS_NL True MAXLEN 211
  COUNT 1 ### TEST-033 -- 
  COUNT 1 id: TEST-033
  COUNT 1 | **Total** | 32 |
  ANCHOR 2311,2481 <^### TEST-03[23] >
  ANCHOR 75,2546,2596 <^## (Layer verdict|Attestation|Summary)$>
FILE .dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs
  SHA256 318dd0f2748c7f1a8c85e58e2bbe5349eb97cea492aa9ab4cfeeb9ca12478549 PRED
  CR 232 LF 232 CRLF 232 LONE_CR 0 LINES 232 BOM False ENDS_NL True MAXLEN 690
  COUNT 1 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 1 DungeonDetailPage is the page
  ANCHOR 36 <^// TWO keep naming them>
  ANCHOR 218 <^// WHERE THE MAPPING HAPPENS>
  ANCHOR 60 <^using DungeonMaster\.Domain\.Entities\.Floor;>
FILE .dir-sdlc/sessions/2026-08-17-pin-the-build/manifest.json
  SHA256 f43739e4bed1ded653222c6fae2e995ff31b46d4c58ff2dcf52099932e8aebda PRED
  CR 109 LF 109 CRLF 109 LONE_CR 0 LINES 109 BOM False ENDS_NL False MAXLEN 814
  COUNT 1 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 2 no BOM change
  ANCHOR 94 <Whitespace-only: `git diff -w>
  JSON OK TASKS 3 ACCEPTANCE [8, 12, 6]
  T3 CRITERION 2 STARTS Whitespace-only: `git diff -w <T2-commit HAS_NOTE True
FILE .dir-sdlc/sessions/2026-08-17-pin-the-build/contracts/editorconfig.md
  SHA256 699b2c670e84b7bb682b38c4fab6beca9e43710b1b01ec0aaccc8fa7127f6c76 PRED
  CR 361 LF 360 CRLF 360 LONE_CR 1 LINES 360 BOM False ENDS_NL True MAXLEN 661
  COUNT 2 [note by 20261203-2349-record-correction-notes, 2026-12-03: 
  COUNT 1 none is missed
  COUNT 1 necessary but no longer sufficient
  ANCHOR 298,344 <^## [78]\. >
  ANCHOR 320 <none is missed>
  ANCHOR 356 <necessary but no longer sufficient>
  ANCHOR 360 <proves completeness>
```

`diff` of the two outputs is 96 lines (`diff ... | wc -l`, architect).

## 7. Operations and their consumers

This session ships documentation only; no source declaration crosses a task boundary, so no declaration
needs an owning source file. The contract's operations are the instrument's two modes and the frozen
texts:

| operation | defined by | consumed by |
| --- | --- | --- |
| `rcn.py check <worktree>` | section 5 | T1 (before and after its run; criteria 2 and 4-13); the T1 reviewer, re-run on the worktree |
| `rcn.py apply <worktree>` | section 5 | T1, once (criterion 3) |
| the edit texts E1-E9 (constants of `rcn.py`) | section 5 | T1, through `apply` |
| G1-G9 | section 3.2 | the orchestrator, before Gate 2 (G9 before dispatch) |
