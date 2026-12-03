# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1. The `Platforms/Windows/App.xaml.cs` listing (`:38-40`) carries a pointer and a dated AMENDED block stating its section 9 deviations (D1 = A at Gate 2: both kinds plus `:27`) | T1 (criteria 1, 4, 5, 9, 10; E1, E6) | covered; git fact G1 (file unchanged `45495c1`..`be80273`) re-read by orchestrator before Gate 2: `git diff --stat 45495c1 be80273 -- src/DungeonMaster.App/Platforms/Windows/App.xaml.cs` printed nothing, with `git cat-file -e 45495c1:<path>` succeeding | met (T1 10/10 met, `reviews/T1.md`; criteria 1, 4, 5, 9, 10 reviewer-reproduced) |
| DoD2. UI-024's 6b-xix census reads 12 across 6 files with `AppDelegate.cs:6` listed and a `[corrected from 11 across 5 ...]` annotation, and a dated block explains the walking predicate with a must-match on `AppDelegate.cs:6` and a near-miss on `CreateDungeonViewModel.cs:21` | T1 (criteria 1, 4, 6, 9, 10; E2, E5) | covered; G2-G5 re-read by orchestrator: `git log --format=%h -S'undocumented public sites across' -- docs/audit/03-app-shell-and-views.md` printed `41198bd`; `measure/census.py <repo> 41198bd nowalk` printed 11 across 5 and `walk` 12 across 6, the difference `AppDelegate.cs [6]`; `git show 41198bd:.../CreateDungeonViewModel.cs` `:17-21` read as C1 states; `git show 41198bd:.../AppDelegate.cs` `:5-6` read as C1 states | met (T1 10/10 met, `reviews/T1.md`; criteria 1, 4, 6, 9, 10) |
| DoD3. UI-032's 6b-xix block prints the bare hex predicate as its control, with a `[corrected from "the identical hex predicate" ...]` annotation | T1 (criteria 1, 7, 9, 10; E4) | covered; G6 re-read by orchestrator: `git show 41198bd:<f> \| grep -cE` gave attribute form 0 on the four views and `Tokens.xaml`, bare form 0 on the four and 87 on `Tokens.xaml` (67 `<Color>` element lines, 20 others) | met (T1 10/10 met, `reviews/T1.md`; criteria 1, 7, 9, 10) |
| DoD4. UI-026's 6b-xix block names both remaining field lines, `:12` and `:13`, with `:13` described as the opener of the wrapped `_categories` declaration | T1 (criteria 1, 8, 9, 10; E3) | covered; G7 re-read by orchestrator: `git show 41198bd:.../ObjectPaletteView.xaml.cs` `:12-14` read as C1 states | met (T1 10/10 met, `reviews/T1.md`; criteria 1, 8, 9, 10) |
| DoD5. The file stays all-CRLF with 0 lone CR, no line at or above `:1276` moves, and outside `.sir/` the session changes only `docs/audit/03-app-shell-and-views.md` | T1 (criteria 1, 2, 3, 10) plus orchestrator | covered; the path clause is the orchestrator's (tasks have no git): at Gate 3 `git -C <worktree> diff --name-only be80273 HEAD -- docs src` must print only `docs/audit/03-app-shell-and-views.md`, recorded in the report | met: T1 criteria 1, 2, 3, 10 met (`reviews/T1.md`, CRLF 2706 of 2706, LONE_CR 0); orchestrator at Gate 3: `git -C C:/dm-wt/20261203-1933-ui-audit-block-corrections diff --name-only be80273 HEAD -- docs src` printed only `docs/audit/03-app-shell-and-views.md`, and the same command with no pathspec printed the same single path |
| DoD6. The four backlog rows are removed from `.sir/backlog.md` at Gate 3 | orchestrator | orchestrator; no task owns `.sir/backlog.md`; evidence: the Gate 3 backlog edit, its removed rows named by session and subject in the report | met, applied after approval: `git diff --stat -- .sir/backlog.md` printed `4 deletions(-)`, removing 2026-08-17-code-quality-audit (App.xaml.cs listing) and the three 2026-10-12-ui-layer-batch rows (UI-024 census, UI-032 predicate, UI-026 field lines); CRLF 63 to 59, 0 lone CR; no row added |

<!-- Contract operations: C1 declares no code operation. Its section 9 lists
     who consumes each of its parts (the edits and two instruments: T1 and
     its reviewer; the git facts G1-G7: the orchestrator), and none is a
     name a whole-word search could find, so no row is written here. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
