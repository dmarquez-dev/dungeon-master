# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| D1. Progress row lists `e55eb85`, `artifacts d40d1b1` (Gate 2, E1-ALT) and the merge `7684c5e` | T1 | covered (T1's sha criterion, E1); the orchestrator re-reads the commit facts with `git log -1 --format="%h %p %s" e55eb85` and the same for `7684c5e` | met: T1 8/8 met (`reviews/T1.md`); orchestrator re-read at Gate 3: `git log -1 --format="%h %p %s" e55eb85` prints parent `8784326`, `7684c5e` prints parents `850a10b d40d1b1`, `d40d1b1` prints parent `e55eb85` |
| D2. Dated intake-census caption on the Source documents table | T1 | covered (sha and caption-placement criteria, E2) | met: T1 8/8 met (`reviews/T1.md`) |
| D3. MASTER-047 and MASTER-107 (Gate 2, E3c) cite `:625` | T1 | covered (sha and `:623`/`:625` count criteria, E3a, E3c) | met: T1 8/8 met (`reviews/T1.md`) |
| D4. MASTER-051's live citation reads `:625`; the historical `:623` is kept | T1 | covered (count criteria, E3b) | met: T1 8/8 met (`reviews/T1.md`) |
| D5. All 181 rows carry 11 unescaped pipes | T1 | covered (`ROWS 181 PIPES 11:181`, E4a, E4b) | met: T1 8/8 met (`reviews/T1.md`) |
| D6. MASTER-171 narrative carries the dated AMENDED note | T1 | covered (sha and re-measure criteria, E5) | met: T1 8/8 met (`reviews/T1.md`) |
| D7. 04's "all 58" carries the dated AMENDED block | T2 | covered (sha, placement, count and re-measure criteria, E6); the orchestrator re-reads 58/62/75 with `git ls-tree -r --name-only <ref> -- src/DungeonMaster.App \| grep -c '[.]cs$'` at `57b7eba`, `f18681b`, `5b24c57` | met: T2 6/6 met (`reviews/T2.md`); orchestrator re-read at Gate 3 with the command named here: 58 at `57b7eba`, 62 at `f18681b`, 75 at `5b24c57` |
| D8. No register line moves; both files all-CRLF, 0 lone CR | T1, T2 | covered (line-ending and line-stability criteria) | met: T1 8/8 met and T2 6/6 met |
| D9. Only the two audit files change outside `.sir/` | orchestrator | orchestrator: tasks have no git. Evidence: `git -C <worktree> diff --name-only 5b24c57 HEAD -- docs src`, recorded in the report | met (orchestrator row, approved at Gate 2): `git -C C:/dm-wt/20261203-1753-register-record-corrections diff --name-only 5b24c57 HEAD -- docs src` prints exactly `docs/audit/00-master-index.md` and `docs/audit/04-app-controls-and-theme.md` |
| D10. The five backlog rows are removed at Gate 3 | orchestrator | orchestrator: no task owns `.sir/backlog.md`. Evidence: the Gate 3 backlog edit, each row named by its session and subject, recorded in the report | met (applied after approval): the Gate 3 backlog edit removed exactly five rows, 2026-09-08-fixtures-and-de-duplication (Session 6 Progress commits), 2026-10-09-core-layer-batch (Source documents caption), 2026-10-09-uikit-layer-batch (two stale citations), 2026-10-16-infra-layer-batch (MASTER-051 raw pipes) and 20261110-1618-audit-record-corrections (MASTER-171 RotationDirection restatement); `git diff --stat -- .sir/backlog.md` prints 5 deletions and no insertions |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| O1 edits E1-E5 with E3c (C1 section 4) | T1 | T1 | covered; predicted `applied` | applied (T1's edits; post-edit sha `3f558733...` matches C1's prediction, `reviews/T1.md`); prediction confirmed |
| O2 edit E6 (C1 section 5) | T2 | T2 | covered; predicted `applied` | applied (T2's edit; post-edit sha `19445635...` matches C1's prediction, `reviews/T2.md`); prediction confirmed |
| O3 `rrc_check.py` (C1 section 6) | T1, T2 | T1, T2 and their reviewers | covered; predicted `applied` | applied (both tasks and both reviewers ran the instrument, copy sha `c8f75023...`); prediction confirmed |
| O4 git-history facts (C1 section 3, items 1, 7, 8) | orchestrator | orchestrator | orchestrator: re-read with the git commands C1 names; evidence recorded in the report | applied: re-read at Gate 3 with C1's commands (see D1 and D7); every fact matches C1 |
