# C2 -- BP, bold-marker parity of AMENDED blocks: definition, classification at e637d34, repairs

Consumers: `T2` (classifies, repairs `docs/audit/03` and `04`, records the classification) and `T4` (carries BP as
a committed test). Backlog row answered (by session and subject, lessons.md:33): 20261110-1857-tests-audit-corrections,
classify the AMENDED blocks BP flags in the other audit files, repair the defective ones, and carry BP outside
`.sir/sessions/`. Line numbers are as numbered at `e637d34` unless a ref is named. Every audit file is CRLF with
no lone CR at `e637d34` (`C1-files.md`).

## 1. The definition (BP)

The rule both consumers apply. It is the backlog row's definition with two changes, each forced by a measured
instrument miss (section 2):

- **Lines.** A file's text is split on LF; a trailing CR is removed from each line.
- **Fences.** A line beginning with three backticks toggles fenced code; fenced lines, and the fence lines
  themselves, are skipped by everything below.
- **Opener.** A line, outside fenced code and outside an open block, whose left-trimmed text starts `**[` and
  contains `[AMENDED`.
- **Closer.** The first line, from the opener itself on, whose right-trimmed text ends `]**`; or, from the line
  after the opener on, ends `]`. So an opener line ending `]**` is a one-line block.
- **Structure.** An opener met while a block is open, or a block still open at end of file, is reported as a
  flagged block (at `e637d34` neither occurs: every file's opener count equals its block count, 135 in all --
  00: 14, 01: 25, 02: 9, 03: 16, 04: 15, 05: 51, 06: 5).
- **Paragraphs.** A block's non-fenced lines are grouped into paragraphs, split at lines that are empty or hold
  only whitespace.
- **Code spans (change 1).** In each paragraph, its lines joined with LF, code spans are removed as CommonMark
  pairs them: a run of N backticks opens a span that the next run of exactly N backticks closes, across line
  breaks; a run with no closing partner is literal text. The row's definition removed spans line by line.
  Each span, its backticks included, is replaced by one character that is not `*` (amended A2, E3): deleting it
  outright would fuse an italic `*` on each side into a `**` that does not render, as at `05-tests.md:264`, where
  deletion flags block `05-tests.md:262-284`. Section 2's figures were measured with this substitution.
- **Count.** Non-overlapping occurrences of `**`, left to right, in what remains.
- **Verdict (change 2).** A block is flagged if any of its paragraphs has an odd count. Bold cannot cross a
  paragraph break, so a paragraph is the unit that renders; every block the row's per-block parity flags still has
  an odd paragraph, so this flags a superset of the row's definition and never fewer.

Scope of the committed test: every `*.md` file in `docs/audit` (seven at `e637d34`), read through
`RepoPaths.ReadAppSources(string, string)` (`src/DungeonMaster.Tests/App/Theme/RepoPaths.cs:132`) with root
`Path.Combine(RepoPaths.Root, "docs", "audit")`; `00`, `05` and `06` are included because they pass and a guard
over them costs nothing.

## 2. The flags at e637d34, classified

The row's six openers were numbered at `4d874be`; four commits have touched files 01-04 since
(`git log --oneline 4d874be..e637d34 -- <01-04>`: `87788bc`, `9f47176`, `5a623dd`, `9b6ff35`). Re-measured with the
row's own instrument, `python -I C:/dm-wt/20261208-1755-audit-record-sweep/.sir/sessions/20261110-1857-tests-audit-corrections/bp.py <file>...`
(worktree bytes sha256 `54522a2ef868ceb0e508a0005fc65b988f63076e6054a9d6d6a9bde25f35168f`), it prints
`01 ... odd 1`, `02 ... odd 1`, `03 ... odd 5`, `04 ... odd 2`, `05 ... odd 0`, `06 ... odd 0`: nine flags.

| # | block at e637d34 | at 4d874be | classification | mechanism, read by eye |
| --- | --- | --- | --- | --- |
| 1 | `01-domain-application.md:2270-2394` | `:2270` | instrument miss | code span `` `:12, ... :52, `` opens on `:2314` and closes `` :55` `` on `:2315`; per-line removal pairs `:2315`'s stray backtick with `` `<param>` ``'s and deletes the `**` after `:55`. Every paragraph is even once spans are resolved across the break. |
| 2 | `02-infrastructure.md:159-261` | `:159` | instrument miss | same mechanism: `` `grep -c `` opens on `:211`, `` 'MaximumLength(100)'` `` closes on `:212`. Closes with a plain `]`, which the definition already accepts. |
| 3 | `03-app-shell-and-views.md:411-450` | `:411` | rendering defect | last paragraph `:445-450` has no open bold; `:450` ends `unchanged.]**`, an unmatched `**` that renders literally |
| 4 | `03-app-shell-and-views.md:840-870` | `:840` | rendering defect | as #3; paragraph `:864-870`, `:870` ends `unchanged.]**` |
| 5 | `03-app-shell-and-views.md:1278-1301` | (added by `5a623dd`) | rendering defect | one paragraph; `:1301` ends `changed.**]**`: the `**` after `changed.` closes the bold, the final `**` is unmatched (the TEST-029 shape) |
| 6 | `03-app-shell-and-views.md:1303-1324` | (added by `5a623dd`) | rendering defect | as #5; `:1324` ends `deleted.**]**` |
| 7 | `03-app-shell-and-views.md:2369-2399` | `:2314` | rendering defect | as #3; paragraph `:2388-2399`, `:2399` ends `` `:20-22`.]** `` |
| 8 | `04-app-controls-and-theme.md:1435-1498` | `:1366` | rendering defect | as #5; paragraph `:1489-1498`, `:1498` ends `` `XS`.**]** `` |
| 9 | `04-app-controls-and-theme.md:1500-1512` | (added by `9b6ff35`) | rendering defect | as #5; one paragraph, `:1512` ends `deleted.**]**` |

Under section 1's definition, run by the architect's scratch implementation over all seven files at `e637d34`,
exactly blocks #3-#9 are flagged (each by the one odd paragraph named above) and #1 and #2 are not. A second,
independent check -- that within every paragraph the `**` runs alternate opener (followed by non-space) and closer
(preceded by non-space) -- agrees on 01-06 after the repairs of section 3; it reports one paragraph in
`00-master-index.md:606`, a nested `**UPWARD**` inside an open bold, which CommonMark renders and BP does not flag.

**Instrument misses are handled by fixing the instrument, not by an allowlist.** The committed scanner resolves
code spans per paragraph across line breaks (change 1), and `T4` proves it with a fixture of the #1 shape that the
row's per-line instrument flags and BP does not, beside fixtures of the #3 and #5 shapes that BP flags. No path or
line is named in the test as an exception.

## 3. The repairs

Each defective block is repaired by deleting the two characters `**` at the end of its closer line -- the unmatched
marker -- and nothing else. Lines: `03-app-shell-and-views.md` `:450`, `:870`, `:1301`, `:1324`, `:2399`;
`04-app-controls-and-theme.md` `:1498`, `:1512`. After the repair the closers read `unchanged.]`, `changed.**]`
and so on, the plain-`]` and `.**]` forms each file already uses (03 closes blocks with `.**]` at `:625` and
`:1276`, and with `]` at `:266`, `:1450` and others). No line count changes.

Predicted bytes, when the docs/audit census (C1) corrects no citation in that file:

| file | sha256 at e637d34 | sha256 after the repairs | `*` count before / after |
| --- | --- | --- | --- |
| `docs/audit/03-app-shell-and-views.md` | `68a96d7575416a17ab05c2c0e61ca975b76bd8589780e6b2ddb812a53af2743a` | `8823efe913d29991b361c983bce1f66125b1a908ea8873422137d855ab20395d` | 2910 / 2900 |
| `docs/audit/04-app-controls-and-theme.md` | `3d3e6d8c009268fa1e433854c6ec9a09c0ec7a43249ec10953f14571a7c4f257` | `198929934498f8894dce022a196c00fe8cbd8c629f826da9f6f2434f947f08a0` | 1875 / 1871 |

If C1 corrects a citation in 03 or 04, the predicted sha256 no longer applies to that file, and the byte proof is
the inverse check: re-append `**` to the repaired closers and undo the C1 corrections (C1 section 3.5), which
must reproduce the base sha256. The repair is a byte-level patch by a script in the task's scratch (lessons.md:20,
:21, :68); no `Edit`, `Write` or `sed -i` on an audit file.

Lesson 47 applies: before repairing, read each of #3-#9 whole, AMENDED text included, and confirm the deleted
marker is the unmatched one. If the reading finds the unmatched marker elsewhere in a block, the task stops and
escalates rather than repairing a different byte than section 3 names.

## 4. Fixture shapes the committed test proves (T4)

Each is written as exact bytes, CRLF, into a temporary directory and read through the same reader as the
production fact:

- F1, flagged -- the TEST-029 / #5 shape: `**[AMENDED x -- h.**` then `body **b.**]**`.
- F2, not flagged -- a `**` inside a code span: `**[AMENDED x -- h.**` then ``body **b** `**c**`.**]**``.
- F3, not flagged -- the #1 instrument miss: a code span opening on one line and closing on the next, with `**`
  after it, for example `**[AMENDED x -- h.**`, ``note **5**. **true count `:12,``, ``:55`**, with `<p>` at `:81`.]``.
- F4, flagged -- the #3 shape: an even opener paragraph, a blank line, then a paragraph ending `unchanged.]**`.
- F5, flagged -- two odd paragraphs whose sum is even, which the row's per-block parity misses.
- F6, not flagged -- an odd `**` inside a fenced block within the block.
- F7, flagged -- an opener with no closer before end of file.
- F8, not flagged (amended A2, E3) -- the `05-tests.md:264` shape: an italic `*`, a code span and an italic `*`
  with no space between them, for example `**[AMENDED x -- h.**` then ``body *`a`*.]``, which a scanner that deletes
  spans instead of replacing them flags.
