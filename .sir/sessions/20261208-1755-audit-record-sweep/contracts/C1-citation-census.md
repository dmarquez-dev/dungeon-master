# C1 -- the `00-master-index.md:NNN` citation census: population, evidence, rules, corrections

Consumers: `T1` (evidence ids `C001`-`C122`, the citations under `.dir-sdlc/sessions/`) and `T2` (`C123`-`C179`,
the citations under `docs/audit/`). Backlog row answered (named by session and subject, lessons.md:33):
2026-09-11-measure-then-close-the-test-gaps, the sweep for `00-master-index.md:NNN` citations made stale by
later insertions. User decision E1 (Gate 1): correct only citations that were wrong when written; leave drift;
the full census closes the row. Every number below is as measured at `e637d34` unless a ref is named.

Data files beside this one (all frozen at Gate 2):

- `C1-citation-evidence.json` -- one record per occurrence, ids `C001`-`C179`, plus the master-index text the
  rules need. sha256 `705c0f438889e99f262d5fac712014ec3b309ae22c8cca22bdd3aa07a301ff9b`.
- `C1-files.md` -- every file a census task may write: evidence ids, CR / LF / CRLF / lone CR / lines, final
  CRLF, BOM.
- `C1-base.sha256` -- the base sha256 of those files, `sha256sum -c` format, absolute worktree paths.

## 1. Population

The predicate is `00-master-index\.md:[0-9]+` (with an optional `-N` range suffix), over the tracked files under
`docs/audit` and `.dir-sdlc/sessions`. Measured two ways at `e637d34`, both 179 occurrences:
`git grep -o -E "00-master-index\.md:[0-9]+" e637d34 -- docs/audit .dir-sdlc/sessions | wc -l` (179; the `-n`
line form prints 178, because `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/manifest.json:163`
holds two), and, in the worktree with no git,
`grep -rnoE "00-master-index\.md:[0-9]+" C:/dm-wt/20261208-1755-audit-record-sweep/docs/audit C:/dm-wt/20261208-1755-audit-record-sweep/.dir-sdlc/sessions | wc -l` (179).
The `.dir-sdlc` population is 122 occurrences on 121 lines in 63 files; `docs/audit` is 57 on 57 lines in 5 files
(01: 36, 03: 2, 04: 11, 05: 7, 06: 1). Three citations are ranges: `C008` (`:445-449`), `C067` and `C070`
(`:261-262`).

Outside the predicate, and so outside this census (named so nobody counts them in): bare in-file citations
such as `` `:625` `` without the file name; `00-master-index.md 568/568` (a line-count pair,
`.dir-sdlc/sessions/2026-09-08-fixtures-and-de-duplication/log.md:299`); `'00-master-index.md 2 insertions'`
(a diff stat, `.dir-sdlc/sessions/2026-09-18-drawsessionresult-none-rejection/log.md:31`); register-row prose
such as "rows remain at 303/304". `grep -rnoE "00-master-index\.md [0-9]+" <the two roots>` prints those 2.

## 2. Why the evidence is frozen, and how it was produced

Tasks have no git (lessons.md:49), and the census needs the master index as it stood when each citation was
written. The architect produced the evidence in decomposition with object reads only (`git grep <ref>`,
`git blame <ref>`, `git log -G`, `git show <ref>:<path>`, `git rev-list`); every value a task needs is in
`C1-citation-evidence.json`. A task reads that file and the worktree, never git. If the evidence cannot
answer a question (section 4.4), the task escalates; it never guesses and never substitutes a command.

Each record holds: `id`, `path`, `line`, `occurrence_on_line`, `token`, `cited_first`, `cited_last`;
`W` and `W_ordinal` (section 3.1); `blame_commit` (for reference only; it differs from `W` where a later
commit only reflowed the line); `window_start_basis`, `window_start_date`, `window` (section 3.2);
`versions` -- one entry per DISTINCT master-index blob in the window, each with its `refs`, `mi_blob`,
`mi_lines`, `cited` (line number to key, for every cited line), `near` (line number to key, the 8 lines either
side), and `named_ids` (for each `MASTER-NNN` named on the citing line, its register-row line and detail-entry
opener line in that blob); `masters_on_citing_line`; `at_base.cited` (keys of the cited lines at `e637d34`);
and `hint`, a machine pre-sort (`named-hit` / `named-miss` / `unnamed`) that is NOT a classification. Every key
is the first 12 hex of the sha256 of a master-index line's text (CR stripped) and resolves in the top-level
`lines` table. Top-level `outlines` holds, per distinct blob, every line that is a heading, a register row, a
bold-led bullet or paragraph, or an indented `**[AMENDED` opener, as `[line, key]` -- the index a task uses to
locate a target that is not near the cited line.

## 3. Definitions

### 3.1 Writing commit `W`

`W` is the earliest commit in `git log --reverse --format=%h -G '00-master-index\.md:N([^0-9]|$)' e637d34 -- <file>`
whose tree's `<file>` holds at least `W_ordinal` occurrences of the token, where `W_ordinal` is this
occurrence's position among the same token's occurrences in the file at `e637d34`. `git blame` is not used
because a reflow (for example `291e3d1` in `01-domain-application.md`) re-attributes a line whose citation is
older.

### 3.2 Reading window

A citation was read some time between its session's start and `W`, so it is judged against every version of
`00-master-index.md` in that span, not against `W` alone (the 5c session's records, committed in `e1a9315`,
cite the index as it stood at its base `d33ec23` and also after `541f1c7`). The window start date `D` is: for a
file under `.dir-sdlc/sessions/<YYYY-MM-DD-...>/` or `<YYYYMMDD-HHMM-...>/`, the directory's date; for a
`docs/audit` line, the date of the nearest `[AMENDED <id>, <YYYY-MM-DD>` found scanning upward from the citing
line through non-blank lines, else `W`'s author date. The window is `B0 = git rev-list -1 --before="<D> 00:00" W`
followed by every commit of `git log --reverse --format=%h B0..W -- docs/audit/00-master-index.md`.

### 3.3 Target

The target is what the citing text says is at the cited line: a `MASTER-NNN` register row, Status cell, detail
entry, `AMENDED` block, qualification, note or convention; a quoted phrase; or a named section or bullet
(`Session 5's declared 32 entries`, `the coverage-attestation note`). It is read from the citing sentence, and
where the line is a bare citation (a JSON `sources` entry, a table cell) from the nearest enclosing record that
says what it supports (the same JSON object, table row or paragraph). A `MASTER-NNN` id on the citing line is
evidence of the target, not the target: `C...` records whose `hint` is `named-hit` can still be wrong, and
`named-miss` can still be right (`.dir-sdlc/sessions/2026-09-29-dungeon-facade-lookup-extraction/manifest.json:72`
names `MASTER-105`/`107`/`177` but cites the no-commit-hash convention at `:623`, which is there).

A citation whose context names nothing that could be found or missed is UNANCHORED. It is classed by rule as
right when written -- no correction is made without positive evidence -- and its target is recorded as
`unanchored: <the cited line's content at the window's first version, abbreviated>`.

### 3.4 Classes (E1)

- **right when written**: at one or more window versions, each cited line is (a) the line that holds the target,
  or (b) the first line -- heading, register row, detail-entry opener, `AMENDED` opener -- of the block the citing
  text names as the target. For a range, the range contains the target's line or its block's first line.
- **wrong-when-written**: the target can be identified (it is not unanchored) and no window version satisfies
  (a) or (b).
- Every right-when-written citation is then **current** if, at `e637d34`, the cited line(s) satisfy (a) or (b)
  for the same target, else **drifted**.

So each citation gets exactly one of `current`, `drifted`, `wrong-when-written`.

### 3.5 Correction (wrong-when-written only)

- The corrected number `M` is the target's line -- for a block target, its first line; for a range, the target's
  first and last lines -- at the FIRST window version whose master index holds the target. The census records `M`
  and that version's ref.
- The line is rewritten in place: the token's number becomes `M`, and immediately after the token -- or, when the
  token sits in a code span, immediately after that span's closing backtick -- the text
  ` [corrected from <old> by 20261208-1755-audit-record-sweep, 2026-12-08]` is inserted, where `<old>` is the
  original number or range exactly as it stood, and the leading space is part of the insertion. In a JSON string
  the insertion lands inside the same string, so the file still parses.
- Nothing else on the line changes, no other line changes, and no line is added or removed. The file keeps its
  CR, LF, CRLF and lone-CR counts, its BOM state and its final-newline state (`C1-files.md`); two files have no
  final newline (`.dir-sdlc/sessions/2026-08-28-the-control-kit/manifest.json` and `.../state.json`) and keep none.
- Inserted bytes are printable ASCII only: no tab, CR, LF, backslash or `|`.
- **Tool** (lessons.md:20-21, :68): every write is a byte-level patch by a script the task writes in its own
  scratch; no `Edit`, no `Write`, no `sed -i` on any cited file. Every cited file is CRLF with no lone CR at
  `e637d34` (`C1-files.md`), and `Write` emits LF; `Edit` strips trailing whitespace from `new_string`.
- **Inverse check** (the byte-identity proof): deleting every inserted note (with its leading space) and restoring
  `<old>` in the token before it reproduces the file's base sha256 in `C1-base.sha256`. Its must-fail control is
  the same check on a scratch copy with one byte changed on a line the correction did not touch, which must
  print a mismatch.

### 3.6 A target the evidence cannot place

If a wrong-when-written target is not on any cited, `near` or `outlines` line of the first window version that
holds it, the task stops before writing that file and escalates with the citation id, the target's text and the
ref; the orchestrator measures `M` with `git show <ref>:docs/audit/00-master-index.md | grep -n -F '<fragment>'`
and hands it back. A drifted citation whose target cannot be placed at `e637d34` by reading the worktree file
`docs/audit/00-master-index.md` (unchanged by this session) is recorded with `not located` and the reason.

## 4. The census files

`T1` writes `C:/dm-wt/20261208-1755-audit-record-sweep/.sir/sessions/20261208-1755-audit-record-sweep/census-dir-sdlc.md`
(rows `C001`-`C122`); `T2` writes `.../census-docs-audit.md` (rows `C123`-`C179`). Both are UTF-8 without BOM,
LF line endings (session-directory files are LF, lessons.md:69), and hold, in this order:

1. A heading naming the population (ids, root, occurrence count) and the base `e637d34`.
2. A counts line per class, each beside the command that recounts it from this file, for example
   ``grep -c -E '^\| C[0-9]{3} \|.*\| drifted \|' <this file>``.
3. One table, header exactly
   `| id | citation | cited | W | window | target | fragment | right at | class | corrected to | target at e637d34 |`,
   then one row per evidence record in id order:
   - `id`: the evidence id. `citation`: `` `<path>:<line>` ``, with ` #2` appended for a second occurrence on a line.
     `cited`: the original number or range. `W`: as in the evidence. `window`: `<first ref>..<last ref>`.
   - `target`: what the citation means (section 3.3), at most 100 characters, naming the `MASTER-NNN` id when the
     target belongs to one.
   - `fragment`: at most 60 characters copied verbatim from the master-index line that satisfies (a) or (b) at the
     first `right at` ref (for a wrong-when-written row, from line `M` at the correction ref), containing no `|`,
     backtick or backslash; `-` for an unanchored row.
   - `right at`: the window refs at which (a) or (b) holds, comma-separated, or `none`.
   - `class`: `current`, `drifted` or `wrong-when-written`.
   - `corrected to`: `M @ <ref>` for a wrong-when-written row, else `-`.
   - `target at e637d34`: for a target that belongs to a register row, the output of
     `grep -n '^. NNN . MASTER-NNN ' C:/dm-wt/20261208-1755-audit-record-sweep/docs/audit/00-master-index.md`
     as `<line>` with the command named once in the file's header (lessons.md:33, never `|` in the pattern);
     for another target, its line at `e637d34` and how it was found; for an unanchored row, `-`.
   No cell holds a `|`.
4. A section `## Corrections` listing every wrong-when-written row: id, file:line, old, `M`, ref, and the inverse
   check's result for its file.
5. `T2` only: a section `## For BP` stating whether any inserted note ended a line of an `AMENDED` block (it must
   not change BP's verdict; C2 section 1).

## 5. What a census task may not do

It does not edit `00-master-index.md` or `02-infrastructure.md`, does not re-anchor drifted citations, does not add
notes to drifted or current citations, does not touch `.sir/backlog.md` (row removal is the orchestrator's at
Gate 3), and does not state a commit hash of this session's own commits anywhere.
