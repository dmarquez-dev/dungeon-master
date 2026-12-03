<!-- frozen at Gate 2: 20261203-1753-register-record-corrections, 2026-12-03 (E1-ALT and E3c selected) -->

# C1 -- Register record corrections: every edit's exact text, the measured facts, and the check instrument

Consumers: `T1` (owns `docs/audit/00-master-index.md`, edits E1-E5) and `T2` (owns
`docs/audit/04-app-controls-and-theme.md`, edit E6). Every figure below was measured by the architect at
`5b24c57` (session base, startRef for both tasks) on the session worktree
`C:/dm-wt/20261203-1753-register-record-corrections` (built once, so `src/**/bin` and `src/**/obj` exist),
with the command stated beside it. Commands run from the worktree root unless an absolute path is given.
Both audit files were byte-identical between the worktree and the main checkout at `5b24c57` (`cmp` on both
pairs printed nothing and exited 0).

## 0. Universals

- **U1. No line of `00-master-index.md` moves.** Its line count stays 691 (E2 turns blank line 172 into the
  heading and line 173 into the caption; E5 appends to line 398). Reason: `docs/audit/` cites register lines by
  number (`grep -rnoE "00-master-index[.]md:[0-9]+" docs/audit` piped to `wc -l` printed 56 citations at `5b24c57`, among them
  `05-tests.md:132` -> `:536` and `01-domain-application.md:924` and `:1424` -> `:628`), and the register cites
  itself (`:239`, `:299`, `:349`, `:625`, `:687`, ...). Every line number this session writes into 00 is
  therefore true both at `5b24c57` and in the merged file.
- **U2. Spans this session writes into 00 hold no `|` and no backslash** (lessons.md:33). Measured over the new
  text of E2 and E5 by `simulate.py` (architect scratch): 0 spans with either character, 0 pipes and 0
  backslashes anywhere in the new text. **The one deliberate exception is E4**, which inserts a backslash
  before a pipe *inside two existing spans* of `MASTER-051`; that is the fix itself, and the register already
  renders a pipe in a span that way (`MASTER-114` at `:302` holds `grep -icE "warning\|error"` at `5b24c57`).
  GFM strips the `\` of `\|` in a table cell before inline parsing, code spans included, so the cell renders
  `|` (GitHub Flavored Markdown Spec 0.29-gfm, section 4.10 Tables (extension): "It is possible to include a
  pipe in a cell's content by escaping it, including inside other inline spans"; cited from memory, not
  fetched this session).
- **U3. No commit hash for this session's own commits** appears in any edit. Hashes that do appear are
  measured facts about earlier commits.
- **U4. Tools.** Both files are CRLF with 0 lone CR at `5b24c57` (section 1). Edit with `Edit` only, keyed on
  the `old_string` given below (each occurs exactly once at `5b24c57`); never `Write`, never `sed -i`, never a
  script that rewrites the file. No `new_string` ends in whitespace (none below does; measured: 0 new lines with
  trailing whitespace). Take a lone-CR count (section 6) before the first edit and after the last.

## 1. Files

| File | owner | sha256 at `5b24c57` | CR / CRLF / lone CR / lines at `5b24c57` | predicted sha256 after | after |
| --- | --- | --- | --- | --- | --- |
| `docs/audit/00-master-index.md` | T1 | `8ea70167bac746adef54a9e013bfca541b46004f872b41d86f41ab27b78b7618` | 691 / 691 / 0 / 691 | `3f558733f69aa387f397579886f7edbfdbf7e35bd5fce77ca2e5200183ce523a` (E1-ALT and E3c, selected at Gate 2) | 691 / 691 / 0 / 691 |
| `docs/audit/04-app-controls-and-theme.md` | T2 | `4b36846e7bcedce20e0a1f069c635667e85b87d5660d247d8be4dece48ce989c` | 1896 / 1896 / 0 / 1896 | `194456353f5ce2292fd80fd69d94601d334487671e56bfd6213aee084c9b65a5` | 1910 / 1910 / 0 / 1910 |

Base figures: `rrc_check.py` (section 6) and, independently, `sha256sum` (coreutils) on both paths; they
agree. Predicted figures: the architect applied E1-E6 below to scratch copies of the base bytes (each
`old_string` with LF mapped to CRLF), and `sha256sum` and `rrc_check.py` on the results printed the values
above. Reverting every edit on the copies reproduced the base bytes exactly. **The predicted sha256 is the
operational definition of "applied exactly as written"**: it fails on any byte differing anywhere in the file.
Gate 2 selected both options of section 7, so the 00 figure above is section 7's "E1-ALT and E3c" row.

## 2. Forms

- **AMENDED opener** (both files; note the trailing space before the label):
  `**[AMENDED 20261203-1753-register-record-corrections, 2026-12-03 -- ` then the label (the backlog row's
  session and subject, never a backlog line number, lessons.md:33), then `: ` or `, ` and a headline ending
  `.**`. **Closer** `**]**`. Precedents read: `00-master-index.md:269`, `:307`, `:318`, `:366` (cell form,
  ending `No existing wording in this cell is changed.**]**`), `:676` (narrative, own paragraph), and
  `04-app-controls-and-theme.md:237` and `:1366` (paragraph form, hard-wrapped, `Classification: X.**`).
- **In 00 (E5): inline**, appended to the end of the narrative paragraph's own line after one space, ending
  `No existing wording in this paragraph is changed.**]**`. This departs from the narrative precedent at `:676`
  (own paragraph) only to satisfy U1; the inline form is the register's own cell form (`:269`).
- **In 04 (E6): own paragraph**, a blank line then hard-wrapped lines (no line over 104 characters; no line
  break inside a backtick span), inserted immediately after the 6b-xviii block's closing line `:1429`, so the
  existing blank line `:1430` and `### UIKIT-025` (`:1431` at `5b24c57`) follow it, now at `:1444` and `:1445`.
  04 lines below `:1429` move by 14; `grep -rnoE "04-app-controls-and-theme[.]md:(14[3-9][0-9]|1[5-8][0-9][0-9])"`
  over `docs` and `.sir/backlog.md` printed nothing at `5b24c57` (control: the same shape with `:[0-9]+` printed
  4 citations, to `:504`, `:225` twice and `:1366`), and `grep -noE ":1[4-8][0-9][0-9]"` on 04 itself printed
  nothing (control: `grep -coE ":12[0-9][0-9]"` printed 8).
- **Mechanical fixes** (E1, E3a, E3b, E4a, E4b) are edited in place with no annotation (Gate 1 decision).

## 3. Decisions settled here (each re-read from the tree at `5b24c57`)

1. **The MASTER-164 sentence is `:625`.** `grep -n '^- [*][*].MASTER-16[3-5].'` printed `:604` (MASTER-163),
   `:609` (MASTER-164), `:628` (MASTER-165), so the MASTER-164 narrative spans `:609-627`. Of the ten
   `T6. cannot invoke git` matches, four carry the full quoted sentence `T6. cannot invoke git; the orchestrator
   writes the closure with commit evidence at Gate 3` (`:235`, `:295`, `:625`, `:678`); `:235` and `:295` are
   register cells quoting it and `:678` is inside a later narrative (after `:628`), so `:625` is the only one
   in the MASTER-164 narrative. It reads `**Status is left UNCLOSED here and carries no commit hash.** The
   conversion shipped in 6b-iv, but `T6` cannot invoke git; ...`. At the 6b-xiii merge `65542c6` the same
   sentence was at `:623` (`git grep -n -o` at that ref), so `:623` was true when written and has drifted by 2.
2. **Only one of MASTER-051's two `:623` tokens is a citation.** `:239` holds `the MASTER-164 narrative at
   :623 states the *opposite* convention` (a live pointer: E3b corrects it) and `An earlier draft of this cell
   cited :623 as "the convention this follows"` (a record of what a draft once cited: **kept**, since rewriting
   it would falsify history). After T1: `` `:623` `` occurs 1 time in 00 (the kept one; MASTER-107's at
   `:295` is corrected by E3c, selected at Gate 2), `` `:625` `` 16 times (13 at `5b24c57`).
3. **The caption sits at `:173` with the heading moved up to `:172`.** CommonMark lets an ATX heading interrupt
   a paragraph (CommonMark Spec 0.31.2, section 4.2: "ATX headings need not be separated from surrounding
   content by blank lines, and they can interrupt paragraphs"; cited from memory, not fetched this session),
   so line 171's paragraph still ends at 171 and the heading renders. Rejected: caption at `:174`
   directly above the table header (whether a GFM table may interrupt a paragraph is renderer-dependent); a new
   caption line (moves every later line, violating U1).
4. **Register census.** `grep -c '^. [0-9][0-9]* . MASTER-[0-9][0-9]* '` printed `181` (lines `:189` to `:369`,
   contiguous); the Python census of section 6 printed `ROWS 181`, the same lines, with its row-shape control.
   Unescaped pipes per row: 180 rows carry 11 and `MASTER-051` (`:239`) carries 13 at `5b24c57`; predicted
   after T1: all 181 carry 11.
5. **167 vs 158 vs 181.** `:687` reads `Source record count 167 reconciles to master entry count 158 with 9
   merges`; the table total `:183` is 167; the register holds 181 rows. The caption states exactly these.
6. **MASTER-171's figures** (built worktree, absolute path `C:/dm-wt/20261203-1753-register-record-corrections/src`
   in place of `src`, so only the path prefix of each output line differs):
   - instrument `grep -rn RotationDirection src --include=*.cs --exclude-dir=obj --exclude-dir=bin` piped to
     `grep -v 'Tests/'`: **6** lines, 3 files -- `RotationDirection.cs:6` (`public enum RotationDirection`),
     `ControlsPaletteView.xaml.cs:14`, `:27`, `:28`, `DungeonDetailPage.xaml.cs:199`, `:210`. Without the
     `grep -v` stage it also prints 6 (the filter removes nothing at `5b24c57`).
   - bare `grep -rn "RotationDirection" src/`: **46** lines (`wc -l`); `Binary file` lines **40**
     (`grep -c 'Binary file'`); of those, **26** contain `/bin/` and **14** contain `/obj/`; **0** contain
     neither; non-binary lines **6**. These reproduce the 46/40 the backlog row recorded on 2026-11-10.
   - The declaring file: `find src -name 'Rot*Direction.cs'` (bin/obj excluded) prints only
     `src/DungeonMaster.Domain/Entities/Floors/RotationDirection.cs`; `MASTER-111` at `:299` records the rename
     (6b-xvii).
7. **The 58 in 04.** Population (the 6b-xviii record does not define it; it is recovered by reproduction): the
   tracked `.cs` files under `src/DungeonMaster.App`. `git ls-tree -r --name-only <ref> -- src/DungeonMaster.App`
   piped to `grep -c '[.]cs$'` printed **58** at `57b7eba` (the 6b-xviii base, per that session's
   `reviews/T9.md:68`), **62** at `f18681b` (`Merge branch 'dir/2026-10-09-uikit-layer-batch' into
   chore/repo-audit`), **75** at `5b24c57`. Near-miss control: `grep -c '[.]csproj$'` on the same listing at
   `5b24c57` printed 1 (`DungeonMaster.App.csproj`), which `[.]cs$` does not match. Second count, a different
   tool: `find src/DungeonMaster.App -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*' | wc -l` on the
   built worktree printed **75** (with bin and obj included it prints 92). Treated as an AMENDED block, not an
   in-place edit: it is a figure inside a dated narrative that was true of the tree its session measured.
8. **6b-ii's commit list.** `git log --format="%h %p %s" 850a10b..d40d1b1` lists seven commits on the
   6b-ii branch: the five the row names, `e55eb85` (parent `8784326`), and `d40d1b1` (parent `e55eb85`,
   `docs(audit): record session 6b-ii fixtures and de-duplication outcome`). The backlog row asks for
   `e55eb85` and the merge `7684c5e` only. Gate 2 selected E1-ALT, so E1 also lists `d40d1b1` as
   `artifacts`, in the form of the Session 5 row at `:57` (`merged dfa49d7, artifacts 65b9a8a`).

## 4. T1 edits -- `docs/audit/00-master-index.md`

Apply in the order given. Each `old_string` occurs exactly once at `5b24c57`, and once each earlier edit has
landed (measured in that order on the scratch copy). Fenced text is the exact string; the fence is not part
of it. Lines inside a fence are separate lines of the file.

#### E1 -- backlog row 2026-09-08-fixtures-and-de-duplication, the Session 6 Progress row (`:58`)

old_string:

```text
`8784326` on `dir/2026-09-08-fixtures-and-de-duplication`, merged to `chore/repo-audit` at its Gate 3 |
```

new_string (E1-ALT, selected at Gate 2: the records commit `d40d1b1` is listed as `artifacts`, the form the Session 5 row at `:57` uses):

```text
`8784326`, `e55eb85`, artifacts `d40d1b1` on `dir/2026-09-08-fixtures-and-de-duplication`, merged to `chore/repo-audit` at its Gate 3 as `7684c5e` |
```

#### E2 -- backlog row 2026-10-09-core-layer-batch, the Source documents caption (`:171-173`)

old_string:

```text
target frameworks rather than from any decision a test author made.

## Source documents
```

new_string:

```text
target frameworks rather than from any decision a test author made.
## Source documents
*Dated 2026-12-03 by session 20261203-1753-register-record-corrections.* The per-document totals in this table are the **intake census** of the 2026-08-17 audit, left unedited as that record, and are not current figures: they count the 167 source records the six layer documents produced, which reconcile to the 158 master entries the audit filed with 9 merges (the reconciliation statement at `:687`). The master index below has grown since: it holds **181** rows, `MASTER-001` to `MASTER-181` (`grep -c '^. [0-9][0-9]* . MASTER-[0-9][0-9]* '` on this file printed `181` at `5b24c57`).
```

#### E3a -- backlog row 2026-10-09-uikit-layer-batch, MASTER-047's citation (`:235`)

old_string:

```text
The convention this follows is stated in the `MASTER-164` narrative in this file, at `:623`**
```

new_string:

```text
The convention this follows is stated in the `MASTER-164` narrative in this file, at `:625`**
```

#### E3b -- Gate 1 scope extension, MASTER-051's live citation (`:239`)

old_string:

```text
and the `MASTER-164` narrative at `:623` states the *opposite* convention
```

new_string:

```text
and the `MASTER-164` narrative at `:625` states the *opposite* convention
```

#### E3c -- selected at Gate 2, MASTER-107's identical stale citation (`:295`)

old_string:

```text
The convention is stated in the `MASTER-164` narrative in this file, at `:623`**
```

new_string:

```text
The convention is stated in the `MASTER-164` narrative in this file, at `:625`**
```

#### E4a -- backlog row 2026-10-16-infra-layer-batch, MASTER-051's first raw pipe (`:239`)

old_string:

```text
then to `UIKit\.|CoreGraphics\.`, returns
```

new_string:

```text
then to `UIKit\.\|CoreGraphics\.`, returns
```

#### E4b -- backlog row 2026-10-16-infra-layer-batch, MASTER-051's second raw pipe (`:239`)

old_string:

```text
**not** from `grep -icE "warning|error"`, which returns 2
```

new_string:

```text
**not** from `grep -icE "warning\|error"`, which returns 2
```

#### E5 -- backlog row 20261110-1618-audit-record-corrections, the MASTER-171 narrative (`:398`)

old_string:

```text
it is the reason `MASTER-171` is a naming entry rather than a dead-code one.
```

new_string:

```text
it is the reason `MASTER-171` is a naming entry rather than a dead-code one. **[AMENDED 20261203-1753-register-record-corrections, 2026-12-03 -- 20261110-1618-audit-record-corrections, the `RotationDirection` count: the bare command's result above holds only in an unbuilt tree.** The words above, "`grep -rn "RotationDirection" src/` returns **6 lines in 3 files**", describe a tree with no build output, because the bare command also reads `bin` and `obj`. Run on this session's built worktree at `5b24c57`, it printed **46** lines, **40** of them `Binary file` matches, 26 under `bin` and 14 under `obj` (counted with `wc -l` on its output, and with `grep -c 'Binary file'` on its output and `grep -c '/bin/'` and `grep -c '/obj/'` on its `Binary file` lines). The count this paragraph means is the one an instrument reading `.cs` sources only gives: `grep -rn RotationDirection src --include=*.cs --exclude-dir=obj --exclude-dir=bin`, its output filtered by `grep -v 'Tests/'`, printed **6** lines in **3** files at `5b24c57` -- the declaration `public enum RotationDirection` at `src/DungeonMaster.Domain/Entities/Floors/RotationDirection.cs:6` and five references, at `src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml.cs:14`, `:27` and `:28` and `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:199` and `:210`. The declaring file is now `RotationDirection.cs`, not `RotateDirection.cs`: 6b-xvii renamed it, as `MASTER-111` at `:299` records. The file name and line numbers earlier in this paragraph are 6b-iii's, as printed at `1407090`, and are left standing as that record. Every line number in this note is as numbered at `5b24c57`. No existing wording in this paragraph is changed.**]**
```

## 5. T2 edit -- `docs/audit/04-app-controls-and-theme.md`

#### E6 -- backlog row 2026-10-09-uikit-layer-batch, the "all 58 `.cs` files" figure (`:1420-1429` block)

old_string:

```text
record's severity, category and risk are unchanged; **effort is corrected from `S` to `XS`.**]**
```

new_string:

```text
record's severity, category and risk are unchanged; **effort is corrected from `S` to `XS`.**]**

**[AMENDED 20261203-1753-register-record-corrections, 2026-12-03 -- 2026-10-09-uikit-layer-batch, the
`.cs` file count: "all 58 `.cs` files" above is that session's base figure, not a current one.
Classification: DRIFT.** Previous wording, verbatim, from the layer-wide `<param>` paragraph above,
joined across its line break: *"reports **14** public members across all 58 `.cs` files of
`DungeonMaster.App`"*. The population is the tracked `.cs` files under `src/DungeonMaster.App`:
`git ls-tree -r --name-only <ref> -- src/DungeonMaster.App`, filtered by `grep -c '[.]cs$'`, prints
**58** at `57b7eba`, the 6b-xviii session base, **62** at `f18681b`, the merge that closed that session,
and **75** at `5b24c57`. A second count agrees at `5b24c57`:
`find src/DungeonMaster.App -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*'`, run on this
session's built worktree, prints **75**. So the 58 was true of the tree that session measured and was
four short by the time its block merged. The **14** was counted over those 58 files and is not
re-measured here: it remains the upper bound the paragraph above describes, over that population only.
**Nothing above is deleted.**]**
```

## 6. `rrc_check.py` -- the check instrument (not a deliverable)

Recreate it byte for byte with the `Write` tool in your own scratch directory; it holds no backslash by design
(chr(92) and chr(124) stand in), so no tool layer can halve one. Its `sha256sum` is
`c8f75023313da24814a902c6e789986f841135fd3cbde9185fbaa9cc2cc67724` (LF, trailing newline); if yours differs,
compare against this text before trusting it. Run: `python -I <scratch>/rrc_check.py <file> [needle ...]`, the
file as a `C:/...` path. It prints `CONTROLS PASS` (a line-ending fixture `a CRLF b CR c LF` must give
CR 2 LF 2 CRLF 1 lone CR 1; the row shape must match `| 51 | MASTER-051 | x |` and none of four near-misses;
the unescaped-pipe pattern must find 2 in `a|b\|c|`) or exits 2, then `SHA256`, `CR LF CRLF LONE_CR LINES`,
`ROWS n PIPES k:count ...`, and `COUNT n needle` per needle.

```python
import hashlib
import re
import sys

BS = chr(92)
PIPE = chr(124)
ROW = re.compile("^" + BS + PIPE + " [0-9]+ " + BS + PIPE + " MASTER-[0-9]+ ")
UNESC = re.compile("(?<!" + BS + BS + ")" + BS + PIPE)


def endings(data):
    cr = data.count(bytes([13]))
    lf = data.count(bytes([10]))
    crlf = data.count(bytes([13, 10]))
    return cr, lf, crlf, cr - crlf


def controls():
    cr, lf, crlf, lone = endings(bytes([97, 13, 10, 98, 13, 99, 10]))
    ok = (cr, lf, crlf, lone) == (2, 2, 1, 1)
    must = "| 51 | MASTER-051 | x |"
    near = ["|| 51 | MASTER-051 |", "`| 51 | MASTER-051 `", " | 51 | MASTER-051 |", "| 51 | CORE-051 |"]
    ok = ok and bool(ROW.match(must)) and not any(ROW.match(n) for n in near)
    ok = ok and len(UNESC.findall("a" + PIPE + "b" + BS + PIPE + "c" + PIPE)) == 2
    print("CONTROLS " + ("PASS" if ok else "FAIL"))
    if not ok:
        sys.exit(2)


def main(path):
    controls()
    data = open(path, "rb").read()
    cr, lf, crlf, lone = endings(data)
    print("SHA256 " + hashlib.sha256(data).hexdigest())
    print("CR %d LF %d CRLF %d LONE_CR %d LINES %d" % (cr, lf, crlf, lone, lf))
    text = data.decode("utf-8")
    rows = [line for line in text.split(chr(13) + chr(10)) if ROW.match(line)]
    dist = {}
    for line in rows:
        n = len(UNESC.findall(line))
        dist[n] = dist.get(n, 0) + 1
    print("ROWS %d PIPES %s" % (len(rows), " ".join("%d:%d" % (k, dist[k]) for k in sorted(dist))))
    for needle in sys.argv[2:]:
        print("COUNT %d %s" % (text.count(needle), needle))


main(sys.argv[1])
```

Measured outputs (architect, `5b24c57`, and on the predicted post-edit copies):

| run | output |
| --- | --- |
| 00 at `5b24c57`, needles `` `:623` `` `` `:625` `` | `CONTROLS PASS`; sha as section 1; `CR 691 LF 691 CRLF 691 LONE_CR 0 LINES 691`; `ROWS 181 PIPES 11:180 13:1`; `COUNT 4`; `COUNT 13` |
| 00 predicted after T1 (E1-ALT and E3c selected at Gate 2), same needles | `CONTROLS PASS`; predicted sha; `CR 691 LF 691 CRLF 691 LONE_CR 0 LINES 691`; `ROWS 181 PIPES 11:181`; `COUNT 1`; `COUNT 16` |
| 04 at `5b24c57` | `CR 1896 LF 1896 CRLF 1896 LONE_CR 0 LINES 1896`; `ROWS 0` |
| 04 predicted after T2, needle `` all 58 `.cs` files `` | `CR 1910 LF 1910 CRLF 1910 LONE_CR 0 LINES 1910`; `ROWS 0`; `COUNT 3` (the original at `:1421` plus the headline and the quote of E6) |

## 7. Options for Gate 2 -- both SELECTED at Gate 2 and now folded into section 4 (E1's new_string is E1-ALT; E3c is applied after E3b). The predicted 00 sha256 is the "E1-ALT and E3c" row below.

- **E1-ALT** replaces E1's `new_string` (same `old_string`) with:

  ```text
  `8784326`, `e55eb85`, artifacts `d40d1b1` on `dir/2026-09-08-fixtures-and-de-duplication`, merged to `chore/repo-audit` at its Gate 3 as `7684c5e` |
  ```

- **E3c** (MASTER-107's identical stale pointer at `:295`, outside the five rows and the Gate 1 extension):
  old_string `` The convention is stated in the `MASTER-164` narrative in this file, at `:623`** `` (count 1 at
  `5b24c57`), new_string the same with `` `:625` ``.

| selection | predicted 00 sha256 after T1 | `` `:623` `` / `` `:625` `` counts |
| --- | --- | --- |
| none (default) | `9730721b48e7a23b930f5ec0b11cf43d2cc7c1f5efbd7408d7213e26af84990d` | 2 / 15 |
| E1-ALT | `23a2622155a94d75c13c9cd13c6b53e1923f2fae0c6c01fa6c5595a611bf8e54` | 2 / 15 |
| E3c | `50bbc6686f94abb7de5de22adbb3d3b75a51c01665f56c443b5f0adcadb21473` | 1 / 16 |
| E1-ALT and E3c | `3f558733f69aa387f397579886f7edbfdbf7e35bd5fce77ca2e5200183ce523a` | 1 / 16 |

Section 1 and this table were recomputed by the orchestrator at Gate 2 after it narrowed one sentence of E5
("The path and line numbers ... taken at" became "The file name and line numbers ... as printed at", because
that paragraph says its folder was rewritten after 6b-v). The script applied the fenced text of this contract
to the base bytes with LF mapped to CRLF. Its control undid that one change in memory and reproduced the
architect's earlier default `b1655ca8...ef74`, and its 04 result reproduced `194456353f...65a5`.

## 8. Operations and their consumers

| op | operation | consuming task | how consumed |
| --- | --- | --- | --- |
| O1 | Edits E1-E5 (section 4) | T1 | applied with `Edit` |
| O2 | Edit E6 (section 5) | T2 | applied with `Edit` |
| O3 | `rrc_check.py` (section 6) | T1, T2 (and their reviewers) | recreated in own scratch, run before and after |
| O4 | Git-history facts (section 3 items 1, 7, 8) | orchestrator | re-read with the git commands named there; tasks have no git |
