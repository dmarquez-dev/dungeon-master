# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 `docs/TODO.md` item 5 corrected (R-A, E1) | T1 (criteria 1, 3, 12) | covered | met (T1 criteria 1, 3, 12 met, `reviews/T1.md`) |
| DoD2 `XCUT-002` AMENDED block, the row's grep (R-B, E11) | T1 (criteria 10, 11) | covered | met (T1 criteria 10, 11 met) |
| DoD3 `INFRA-020` clause (R-C, E9) | T1 (criteria 6, 7); facts G1-G3 orchestrator | covered | met (T1 criteria 6, 7 met; G1-G3 below) |
| DoD4 6b-xv figure's source named (R-D, E3) | T1 (criterion 5) | covered | met (T1 criterion 5 met) |
| DoD5 seven `DependencyInjection.cs` citations record the rename (R-E) | T1 (criteria 4, 6, 8, 9) | covered | met (T1 criteria 4, 6, 8, 9 met) |
| DoD6 CRLF, 0 lone CR, predicted sha256, no cited line moves | T1 (criteria 2-10) | covered | met (T1 criteria 2-10 met) |
| DoD7 outside `.sir/` only the six owned files change; nothing under `src/` | orchestrator: a task has no git | uncovered; orchestrator's by Gate 2 D2; evidence `git diff --name-only 3c61c63..<tip>` from the main checkout, recorded here at Gate 3 | met, the orchestrator's own row: `git -C <main checkout> diff --name-only 3c61c63..docs/audit-record-amendments` at tip `9f47176` printed exactly the six owned paths (`docs/TODO.md`, `docs/audit/00-master-index.md`, `01-domain-application.md`, `02-infrastructure.md`, `03-app-shell-and-views.md`, `06-cross-cutting.md`), none under `src/` |
| DoD8 five rows removed from `.sir/backlog.md` at Gate 3 | orchestrator: the edit is Gate 3's | uncovered; orchestrator's by Gate 2 D2; evidence `git diff 3c61c63..<tip> -- .sir/backlog.md`, recorded here at Gate 3 | applied after approval, then met: `git diff -- .sir/backlog.md` in the main checkout after the Gate 3 edit prints `5 deletions(-)`, no insertion, the five removed lines being exactly the rows of 2026-08-24-async-disposal-and-threading-discipline, 2026-08-17-code-quality-audit (XCUT-002 and INFRA-020), 2026-09-30-canvaspoint-finiteness-guard and 20261110-1857-tests-audit-corrections; CR 54 = LF 54 after; the records commit carries it to the branch |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| O1 edits E1-E11 (C1 section 6) | T1 | T1 | covered; predicted `applied` | applied, confirmed: the six after-hashes equal C1 section 9.2 (T1 criteria 3-10, reviewer-reproduced) |
| O2 `ara_check.py` (C1 section 7) | T1 | T1, T1-review | covered; predicted `applied` | applied, confirmed: recreated at sha256 `479bee39…6046` and run before and after (T1 criteria 2-10) |
| O3 `ara_measure.py` (C1 section 8) | T1 | T1, T1-review | covered; predicted `applied` | applied, confirmed: recreated at sha256 `897ce915…141f` and run on the base tree (T1 criterion 1) |
| O4 git facts G1-G7 (C1 section 3.2) | orchestrator | orchestrator | covered; re-read before Gate 2, results below | applied: G1-G7 re-read before Gate 2, results below |

## G1-G7, re-read by the orchestrator before Gate 2 (main checkout unless named)

- G1 `git cat-file -p 7a4bb2d`: body line 8 is `Replaces nine migrations with one InitialCreate matching the new model:`. Matches.
- G2 `git ls-tree -r --name-only 7a4bb2d^ -- src/DungeonMaster.Infrastructure/Migrations | grep -oE '[0-9]{14}_[A-Za-z]+' | sort -u`: six identifiers, `20260511004006_InitialCreate`, `20260511120000_RemoveFloorNumberUniqueIndex`, `20260513022818_AddDungeonNotesMaxLength`, `20260513201245_AddPlacedObjects`, `20260518000000_MigrateToCanvasPoint`, `20260518193652_AddPlacedObjectScale`. The same at `7a4bb2d` prints one, `20260805014736_InitialCreate`. `grep -c Snapshot` on the parent listing prints 1 (near-miss, no identifier). Matches.
- G3 `git show --name-status -M --format= 7a4bb2d -- src/DungeonMaster.Infrastructure/Migrations`: ten `D` lines; `R082 ...20260518193652_AddPlacedObjectScale.Designer.cs -> ...20260805014736_InitialCreate.Designer.cs`; `R070 ...20260511004006_InitialCreate.cs -> ...20260805014736_InitialCreate.cs`; `M AppDbContextModelSnapshot.cs`. The first draft's expectation ("deletes five and renames the sixth") did not match this output, so E9 was redrafted to identifier counts before the gate. The revised G3 predicate holds.
- G4 `git log --diff-filter=R -M --name-status --format='%h %ad %s' --date=short -- '*DependencyInjection.cs' '*InfrastructureServiceCollectionExtensions.cs'`: `69e3c14 2026-10-16 refactor(infra): rename DependencyInjection.cs to match the type it declares`, `R100`. Matches.
- G5 `git ls-tree -r --name-only 3c61c63 -- .dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard .sir/sessions/20261110-1857-tests-audit-corrections/measurement.md`: lists `reviews/T2.md`, the canvaspoint `measurement.md` and the M3 file. Matches.
- G6 `git -C C:/dm-wt/20261203-2219-audit-record-amendments status --porcelain`: no output, after the build and test probes. Matches; re-read at dispatch.
- G7 `git grep -n DependencyInjection 3c61c63 -- docs/audit | wc -l`: 50. Control: the same output holds exactly 1 line for `02-infrastructure.md:7`. Matches.
