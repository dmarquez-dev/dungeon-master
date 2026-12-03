# Register record corrections

Clear five `.sir/backlog.md` rows from the "Corrections to the audit record" section whose fix lands in the audit register, `docs/audit/00-master-index.md` (one also touches `docs/audit/04-app-controls-and-theme.md`), and remove those five rows from the backlog at Gate 3.

## Context

PR mode · gh ready. `preflight` found no CLAUDE.md or auto-memory override of the PR closeout.

Session base: `5b24c57` (main, fast-forwarded by preflight). Each row was re-measured at that base in the discuss phase and still holds. Backlog line numbers below are `.sir/backlog.md` as it stands at `5b24c57`; the spec phase re-reads each row's full text there.

1. **`.sir/backlog.md:41`** (2026-09-08-fixtures-and-de-duplication) -- the register's Session 6 Progress row, `00-master-index.md:58` (`sed -n '58p'`), lists five 6b-ii commits (`71972eb`, `a36074d`, `8b74f54`, `cf32061`, `8784326`). Add `e55eb85` (`git log -1 --format="%h %s" e55eb85` prints `e55eb85 docs(audit): correct seven mis-citations in audit records against 850a10b`) and the merge `7684c5e` (`git log -1 --format="%h %p %s" 7684c5e` prints parents `850a10b d40d1b1`, subject `Merge branch 'dir/2026-09-08-fixtures-and-de-duplication' into chore/repo-audit`).
2. **`.sir/backlog.md:45`** (2026-10-09-core-layer-batch) -- the `## Source documents` heading is at `00-master-index.md:173`; its table (`:175-183`) has no caption and totals 167. A census of register rows (lines matching `^\| \d+ \| MASTER-\d+ `, by the scratch script described below) prints 181. Add a caption or dated header saying the per-document totals are an intake census, not current figures.
3. **`.sir/backlog.md:46`** (2026-10-09-uikit-layer-batch) -- two parts:
   - MASTER-047's cell, `00-master-index.md:235`, cites `:623` for the MASTER-164 narrative's no-commit-hash convention. `grep -n -o "T6. cannot invoke git" docs/audit/00-master-index.md` prints `:625` among ten matches (235, 295, 596, 606, 625, 646, 665, 678, 680, 682), and `sed -n '623p'` now prints a chevron-size paragraph ("Do not read these three numbers..."). The spec phase confirms which of those matches is the MASTER-164 narrative sentence the cell quotes.
   - `04-app-controls-and-theme.md:1421` still reads "all 58 `.cs` files" (`grep -n -o "all 58 .\.cs. files"`). The row says it was a session-base count, later 62; the current figure and its population are measured at spec.
4. **`.sir/backlog.md:50`** (2026-10-16-infra-layer-batch) -- MASTER-051's cell, `00-master-index.md:239`, carries 13 pipes not preceded by a backslash; every other one of the 181 register rows carries 11. Escape the two raw pipes, in `UIKit\.|CoreGraphics\.` and in `"warning|error"`, as `\|`.
5. **`.sir/backlog.md:65`** (20261110-1618-audit-record-corrections) -- MASTER-171's narrative, `00-master-index.md:398`, says `grep -rn "RotationDirection" src/` "returns **6 lines in 3 files**", true only in an unbuilt tree (the row records 46 lines, 40 of them binary matches under bin and obj, in a built worktree on 2026-11-10). Restate it with the row's instrument, `grep -rn RotationDirection src --include=*.cs --exclude-dir=obj --exclude-dir=bin | grep -v 'Tests/'`.

The pipe and row census came from a discuss-phase scratch script (Python, regex `(?<!\\)\|` per line over lines starting `| ` and containing `| MASTER-NNN |`; and the 181-row census over `^\| \d+ \| MASTER-\d+ `). It lives in this thread's scratch and does not outlive it: the spec phase re-creates its instrument, with a control, before freezing any count.

Rows passed over in the same section, and why (from the Gate 1 card): `:36` (docs/TODO.md), `:37` (04's UIKIT-022 census, a new measurement), `:38` (06-cross-cutting.md), `:39` (03-app-shell-and-views.md), `:40` (02-infrastructure.md), `:42` (a sweep of stale `00-master-index.md:NNN` citations across docs/audit and .dir-sdlc/sessions, better after this session moves the register's lines), `:43` (files a new register entry), `:44` (01-domain-application.md:1037), `:47`-`:49` (AMENDED blocks in 03-app-shell-and-views.md), and in "Appended at Gate 3" `:66` (seven citations across four audit files) and `:67` (bold-marker audit of 01-04).

## Decisions

- Track: Standard (Gate 1, user-confirmed). Branch: `docs/register-record-corrections` (branchType `docs`).
- A narrative correction is made as a dated AMENDED block naming this session (`20261203-1753-register-record-corrections`, 2026-12-03), in the form the audit files already use; the spec phase reads an existing AMENDED block for the exact form before freezing it.
- A mechanical fix is edited in place: the two pipe escapes in MASTER-051, the two missing commit hashes in the Session 6 Progress row, and the `:623` -> `:625` citation.
- Scope extension accepted at Gate 1 (a default): MASTER-051's cell (`:239`) also cites `:623` twice for the same MASTER-164 convention; correct those two citations together with MASTER-047's, since they name the same line.
- Every figure an edit writes is measured at the session base with its command beside it; line citations are taken with `grep -n` at a named ref. Edits that insert lines move later line numbers, so citations into `00-master-index.md` are written against the base ref or re-measured after every task lands.
- `00-master-index.md` is CRLF in the main checkout's working tree (`tr -cd '\r' < <file> | wc -c` prints 691, `wc -l` prints 691, at `5b24c57`) with lines thousands of characters long; edits go through `Edit` keyed on unique text, never `Write` or `sed -i`, with a lone-CR count before and after (lessons.md:20-21).
- No behaviour change and no human checks. The five backlog rows are removed from `.sir/backlog.md` at Gate 3.
