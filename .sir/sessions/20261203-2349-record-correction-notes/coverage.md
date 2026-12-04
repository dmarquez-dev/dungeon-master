# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 UIKIT-022 census block (R-A) | T1 (criteria 5, 6, with 1-4) | covered | met (criteria 1-6 met, reviews/T1.md) |
| DoD2 MASTER-182 row, row-count note, no cited line moved (R-B) | T1 (criteria 7, 8) | covered | met (criteria 7, 8 met) |
| DoD3 TEST-033 layer entry (R-B) | T1 (criteria 9, 10) | covered | met (criteria 9, 10 met) |
| DoD4 app-core-presentation.cs note (R-C) | T1 (criteria 11, 12) | covered | met (criteria 11, 12 met) |
| DoD5 three pin-the-build notes, lone CR kept (R-D) | T1 (criteria 13-16) | covered | met (criteria 13-16 met) |
| DoD6 six files hash to C1's predictions, one apply run | T1 (criteria 1-4) | covered | met (criteria 1-4 met; 2 and 3 reviewer-reproduced) |
| DoD7 no file under `src/` changes; outside `.sir/` only the six owned files | orchestrator: a task has no git. Evidence at Gate 3: `git diff --name-only d09bec2..<tip> -- src` prints nothing, and `git diff --name-only d09bec2..<tip> -- . ':!.sir'` lists exactly the six owned paths; recorded in the report | uncovered, orchestrator's (T1 criterion 3 backs it in part) | met, orchestrator's row: in the main checkout at tip `87788bc`, `git diff --name-only d09bec2..87788bc -- src` printed nothing, and `git diff --name-only d09bec2..87788bc -- . ':!.sir'` printed exactly the six paths of T1's `owns` |
| DoD8 four backlog rows removed at Gate 3, sweep row stays | orchestrator: the Gate 3 backlog edit. Evidence: `git diff d09bec2..<tip> -- .sir/backlog.md` shows exactly four removed rows and the sweep row still present; recorded in the report | uncovered, orchestrator's | met after approval, orchestrator's row: in the main checkout, `git diff --stat d09bec2 -- .sir/backlog.md` printed `1 insertion(+), 4 deletions(-)` (the four rows removed, the carried D6 row added), and `grep -c -e '00-master-index.md:NNN' .sir/backlog.md` printed 1, the sweep row |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `rcn.py check` (C1 section 5) | T1 (extracted into its scratch) | T1 (criteria 2, 4-9, 11, 13, 16), T1 reviewer | covered; predicted `called` | applied; prediction refuted. `rcn.py` is an instrument extracted into scratch and never committed, so it has no repository call site: `git grep -n -w -e rcn 87788bc` printed nothing, and C1 has no operation with a known repository consumer to control the search with. What applied it: T1's before- and after-runs, criteria 2 and 4 met, 2 reviewer-reproduced (reviews/T1.md) |
| `rcn.py apply` (C1 section 5) | T1 (extracted into its scratch) | T1, once (criterion 3) | covered; predicted `called` | applied; prediction refuted, for the same reason and the same empty search. What applied it: T1's single run, criterion 3 met, reviewer-reproduced (reviews/T1.md) |
| Edit texts E1-E9 (C1 section 4) | T1 | T1 through `apply` | covered; predicted `applied` | applied; prediction confirmed. The one `apply` run printed E1-E9 each `ANCHOR_COUNT 1` and the six files hash to C1 section 1's predictions (criteria 3, 4) |
| Git facts G1-G9 (C1 section 3.2) | orchestrator | orchestrator, before Gate 2 | covered; re-read below | applied: the orchestrator's re-read before Gate 2, recorded below |

## G1-G9, re-read by the orchestrator before Gate 2 (main checkout, at the refs named)

- G1: `git ls-tree -r --name-only 45495c1 -- src/DungeonMaster.App/Controls src/DungeonMaster.App/Converters src/DungeonMaster.App/Behaviors src/DungeonMaster.App/Graphics src/DungeonMaster.App/Theme` piped to `grep '\.cs$'` listed 19 paths, the 19 non-absent `45495c1` cells of E1's table.
- G2: the same at `d09bec2` listed 24 paths; `diff` against the 24 rows of E1's table (simulated apply) whose `d09bec2` cell is not `absent` exited 0 (the table holds 25 rows).
- G3: `git show 45495c1:<path> | grep -c '^ '` per G1 path printed 0 for 18 files and 429 for `Graphics/FloorMapDrawable.cs`.
- G4: `git show 45495c1:src/DungeonMaster.App/Graphics/FloorMapDrawable.cs | grep -c "^$TAB"` (`TAB=$(printf '\t')`) printed 0; control, the same at `d09bec2` printed 732.
- G5: `git cat-file -e 45495c1:src/DungeonMaster.Infrastructure/Migrations/20260818232300_UtcDateTimeTimestampsAndScaleWithoutStoreDefault.cs` exited 128 ("exists on disk, but not in '45495c1'"); `git grep -c '^ ' d09bec2 -- <that path>` printed 110.
- G6: `git grep -c '^ ' d09bec2 -- <the 24 G2 paths>` printed nothing, exit 1; control, the same command on the migration printed `:110`, exit 0.
- G7: `git log --format='%h %ad %s' --date=short 45495c1..d09bec2 -- src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` lists `413be78 2026-08-17 build: standardize tab indentation and enforce via build`; `git show 413be78^:<that path> | grep -c '^ '` printed 429, at `413be78` 0.
- G8: `git cat-file -p d09bec2:<path> | tr -cd '\r' | wc -c` printed 0 for `04`, `00`, `05`, `app-core-presentation.cs` and `manifest.json` (blob LF 1910, 691, 2535, 232, 109), and 361 for `editorconfig.md` (blob LF 360): that blob keeps CRLF and its lone CR.
- G9: `git -C C:/dm-wt/20261203-2349-record-correction-notes status --porcelain` printed nothing, exit 0, after the build/test probe.
