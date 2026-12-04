# Record correction notes

Goal: close four documentation-only `.sir/backlog.md` rows by adding a dated census block to `UIKIT-022`, filing `MASTER-182` with its layer entry `TEST-033`, and adding dated same-line notes to two closed DIR sessions' records; then remove those four rows from the backlog at Gate 3.

## Context

Batch chosen at Gate 1 from `.sir/backlog.md` at base `d09bec2`. Rows are named by session and subject, never by backlog line number.

- **R-A** (2026-08-26-settle-the-app-boundaries, UIKIT-022 census). At the audit base `45495c1` the 19 layer `.cs` files print 0 leading-space lines each except `Graphics/FloorMapDrawable.cs`, which prints 429, the entry's own figure: the audit's census was right when written. `413be78` (pin-the-build, 2026-08-17) took that file from 429 to 0, which answers the `AMENDED 6b-xviii` block's "NOT MEASURED" and shows its "FALSE" is drift, not falsification. At `d09bec2` all 24 files print 0. The row's named control does not exist at `45495c1`, so the base side is controlled by the drawable's own 429.
- **R-B** (2026-09-11-measure-then-close-the-test-gaps). `IUnitOfWorkFactory.cs:17-19` documents `OperationCanceledException`; no test asserts it (36 `CreateAsync(` lines across the four test projects, 33 with `CancellationToken.None`, the other 3 a substitute set-up and the token pass-through test). The register's last row is `MASTER-181`, the tests layer's last entry `TEST-032`.
- **R-C** (2026-08-26-settle-the-app-boundaries). `app-core-presentation.cs:37-38` still calls `DungeonDetailPage` the page boundary UIKIT-005 names; the same contract draws the boundary at the view model at `:218-223`; `DungeonDetailPage.xaml.cs` names no `GetDungeonDetail` type (count 0).
- **R-D** (2026-08-17-pin-the-build). T3's whitespace-only criterion (`manifest.json:94`), section 7's coverage sentence (`editorconfig.md:318-320`) and section 8's one-directional amendment (`:356-360`) are each incomplete, as that session's `reviews/T3.md:48-55` records.

The exact bytes of every edit, the measured facts and the edit/check instrument `rcn.py` are frozen in `contracts/C1-record-correction-notes.md`.

## Definition of done

- [ ] DoD1. `UIKIT-022` carries a dated `AMENDED 20261203-2349-record-correction-notes` block directly after the `AMENDED 6b-xviii` block and before `### UIKIT-023`, naming each file's count at `45495c1` and `d09bec2`, the command and the control, and recording `413be78` as the converting commit; the 6b-xviii text is untouched (C1 E1).
- [ ] DoD2. `00-master-index.md` holds `MASTER-182` as its last register row, citing `TEST-033`, with a blank status cell; its row count reads 182 by note on the `:173` paragraph; no line at or above `:369` or at or below `:566` moves (C1 E2-E4, U1).
- [ ] DoD3. `05-tests.md` holds `TEST-033` after `TEST-032` and before `## Layer verdict`, with its census and control; `## Summary` is unchanged (C1 E5).
- [ ] DoD4. `app-core-presentation.cs:39` ends with a dated note naming this session, recording that the boundary is drawn at the view model and that `DungeonDetailPage.xaml.cs` names no `GetDungeonDetail` type; no line moves (C1 E6).
- [ ] DoD5. The three pin-the-build passages each end with a dated note naming this session; `manifest.json` still parses with `ACCEPTANCE [8, 12, 6]`; `editorconfig.md` keeps its one lone CR; no line moves (C1 E7-E9).
- [ ] DoD6. Each of the six files' sha256 equals C1 section 1's prediction, written by one `rcn.py apply` run and nothing else.
- [ ] DoD7. No file under `src/` changes, and outside `.sir/` the session changes only the six owned files.
- [ ] DoD8. The four rows are removed from `.sir/backlog.md` at Gate 3; the `00-master-index.md:NNN` sweep row (2026-09-11-measure-then-close-the-test-gaps) stays.

## Scope

T1 recreates `rcn.py` by extraction from C1, checks the base state against C1 section 6.1, applies E1-E9 in one run, and checks the after state against section 6.2. The orchestrator re-read the git facts G1-G9 (C1 section 3.2) before Gate 2, recorded in `coverage.md`, and owns DoD7 and DoD8 at Gate 3.

### Not in scope

- The rows passed over at Gate 1: the `00-master-index.md:NNN` stale-citation sweep, the eight lone CR in `.dir-sdlc/backlog.md`, the permanently deferred row, the BP bold-parity classification, and every row changing source, build, tooling or tests.
- Rewording the `AMENDED 6b-xviii` block on `UIKIT-022`; the new block records the drift beside it.
- Correcting the 43 citations into `00-master-index.md:370-564`, which E2 moves by one line (C1 U1): 41 in closed session records, `.sir/log.md:14` (a historical project-log line) and `05-tests.md:132` (already not its target's line); by `git grep -noE "00-master-index[.]md:[0-9]+" d09bec2 -- docs src .sir .dir-sdlc` filtered to cited lines 370-564. They belong to the sweep row.
- Writing the `CreateAsync` cancellation test `TEST-033` describes.
- The stale "TWO keep naming them" sentence at `app-core-presentation.cs:36` (at `d09bec2` the mapper is called only from `FloorListViewModel.cs:61` and `:112`, by `git grep -n "DungeonDetailPresentationMapper\." d09bec2 -- src`): Gate 2 D6 deferred it, to be carried to `.sir/backlog.md` as a new row at Gate 3.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| How many tasks? | One, `sir-architect` / `architecture`, as the precedent docs-only session | 1 repo | `.sir/sessions/20261203-2219-audit-record-amendments/manifest.json` |
| Which tool writes the six files? | `rcn.py apply` only; `Edit` is ruled out because `editorconfig.md` carries a lone CR | 1 repo | `.sir/lessons.md:20-21`; C1 section 1 (EC lone CR at `:333`) |
| Note form for an addition rather than a replacement | ` [note by 20261203-2349-record-correction-notes, 2026-12-03: ...]` on the passage's last line, the family of `[corrected from <old> by ...]` | 1 repo | `.sir/sessions/20261118-0052-c3-census-citation/session.json` C1; C1 section 2 |
| Is a note on a closed record a correction of a miscount? | No: the four passages were right or incomplete when written, so nothing is replaced; the notes add, and `sir-core`'s closed-record rule leaves the original text standing | 1 repo | C1 section 2; `reviews/T3.md:48-55` |
| TEST-033's severity, category, effort, risk | `S3`, `async`, `XS`, `low`, following `MASTER-172`/`173` | 1 repo | `00-master-index.md:360-361` |
| Does any criterion need a build or test run? | No; no file under `src/` is written, so build concurrency and injection ordering do not arise | 1 repo | manifest T1 criteria; C1 section 1 |
| Base-side control for R-A | `FloorMapDrawable.cs`'s 429 at `45495c1`; the row's named migration control does not exist there | 1 repo | G3, G5 (`git cat-file -e` exit 128) |
| The 45 lines in E9 | Told by the pin-the-build record, not re-measured; the note says so | 1 repo | `.dir-sdlc/sessions/2026-08-17-pin-the-build/reviews/T3.md:29` |

## Contracts

- `contracts/C1-record-correction-notes.md` — every edit's bytes (as `rcn.py` constants), the measured facts F1-F8 and G1-G9, and the predicted `check` outputs before and after.

## Open questions

None outside Gate 2's decisions.
