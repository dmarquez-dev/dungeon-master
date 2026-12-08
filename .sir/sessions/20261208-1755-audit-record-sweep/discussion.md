# audit-record-sweep

Close the three open `.sir/backlog.md` rows that correct the audit and session record: the stale `00-master-index.md:NNN` citation sweep, the BP bold-marker parity check on audit files 01-04, and the dated note on `app-core-presentation.cs`. Documentation only; no `src` file changes.

## Context

- Base: `main` at `e637d34` (preflight fast-forwarded, `gh` ready, no CLAUDE.md or auto-memory override lines).
- The three rows, as numbered in `.sir/backlog.md` at `e637d34`:
  - `:30` (2026-09-11-measure-then-close-the-test-gaps) — sweep `docs/audit/` and `.dir-sdlc/sessions/` for `00-master-index.md:NNN` citations made stale by later insertions, starting with 6b-iii's `measurement.md:3`, which cites `:522`.
  - `:42` (20261110-1857-tests-audit-corrections) — run BP over `docs/audit/0[1-4]*.md`, classify each of the six flagged AMENDED blocks (openers at `01-domain-application.md:2270`, `02-infrastructure.md:159`, `03-app-shell-and-views.md:411`, `:840`, `:2314`, `04-app-controls-and-theme.md:1366`, as numbered at `4d874be`) as a rendering defect or an instrument miss, repair the defective ones, and carry BP as a script or test outside `.sir/sessions/`.
  - `:43` (20261203-2349-record-correction-notes) — add a dated `[note by <session>, <date>: ...]` note to `.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs:35-39`, byte-level, keeping CRLF and 232 lines.
- Measured in this phase at `HEAD` = `e637d34`:
  - `git grep -n -E "00-master-index\.md:[0-9]+" HEAD -- docs/audit .dir-sdlc/sessions | wc -l` prints 178; `git grep -c` over the same pathspec lists 68 files: 5 under `docs/audit` (01: 36, 03: 2, 04: 11, 05: 7, 06: 1 = 57) and 63 under `.dir-sdlc/sessions` (121; `git grep -l ... -- .dir-sdlc/sessions | wc -l` prints 63). Not yet split by whether each citation was right when written.
  - `git grep -n -E "00-master-index\.md:522" HEAD -- .dir-sdlc/sessions docs/audit` prints 5 lines, all in `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/` (`contracts/new-entries.md:83`, `log.md:8`, `manifest.json:132`, `measurement.md:3`, `spec.md:9`).
  - `git log --oneline 4d874be..HEAD` over audit files 01-04 lists 4 commits (`87788bc`, `9f47176`, `5a623dd`, `9b6ff35`), so row `:42`'s six opener lines must be re-measured at the base before use.
  - Row `:43`'s premises still hold at `HEAD`: `git grep -n "DungeonDetailPresentationMapper\." HEAD -- src` shows production calls only at `FloorListViewModel.cs:61` and `:112` (the rest are in `DungeonMaster.Tests`); `git grep -c "note by" HEAD -- <the contract>` prints 1.
- Governing rule (sir-core, **A figure in a closed session's record is corrected only if it was wrong when written**): a closed record's figure is corrected in place, with `[corrected from <old> by <session id>, <YYYY-MM-DD>]`, only if it was wrong at the ref it was read at; one right then and different now is drift and is left. Row `:30`'s wording ("made stale by later insertions") describes drift, which is why its scope is E1.
- Lessons that bind this session: 20 and 21 (Edit on CRLF files, lone CR; byte-level writes), 33 (master-index row locators written `grep -n '^. NNN . MASTER-NNN '` at a named commit, never `|`), 44 (cite spans by full range with `grep -n` at a named commit), 47 (read the whole audit entry, AMENDED blocks included), 56 (`git grep -- docs/audit`, never plain `grep -r docs`), 64 (`--minimal` numstat), 68 (no `\uXXXX` escapes through Write/Edit), 69 (session files LF, project `.sir/` files CRLF).

## Decisions

- Track: Standard. Three rows, each a set of independently checkable claims (up to 178 citations, six classified blocks, one note), so Small would record none of them.
- Branch: `docs/audit-record-sweep`.
- E1 (asked inside Gate 1, reason `ambiguous`): the scope of row `:30`. Answer: correct only citations that were wrong when written; leave drift. Each of the 178 citations is measured against `00-master-index.md` at the commit that wrote it (e.g. via `git log`/`git blame` on the citing line); a wrong one is corrected in place with `[corrected from <old> by 20261208-1755-audit-record-sweep, 2026-12-08]` on the same line; drifted ones are left untouched, and the full census (current / drifted / wrong-when-written, each drifted citation with its MASTER row) is recorded in the session directory. That census closes the row. Options not taken: re-anchoring drifted `docs/audit` citations with dated notes; dropping row `:30`.
- Row `:42`'s BP instrument is carried outside `.sir/sessions/`, as the row requires; where it lives (a test in `DungeonMaster.Tests` or a committed script) is the spec phase's call against the existing `docs/audit` test precedent, if any.
- No `src` production file changes; `.sir/backlog.md` rows `:30`, `:42`, `:43` are removed at Gate 3 if their checks pass.
