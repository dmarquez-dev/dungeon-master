# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. 57 single-line `<param>` tags in the §9 form; row grep prints 0 | T1 (53), T2 (4), T4 (grep 0, opener control 171) | covered | met: T1 12/12, T2 17/17, T4 15/15 met |
| 2. Census `TOTAL=26`, residual exactly `contracts/expected.md` §6 | T2, T3, T4 | covered | met: T2 17/17, T3 15/15, T4 15/15 met |
| 3. No CS1591 outside `obj/` (D4 = 0) | T3, T4 | covered | met: T3 15/15, T4 15/15 met |
| 4. No CS1573, with a must-fire control | T1 (control on its own file), T4 (D3 = 0, reviewer-reproduced control) | covered | met: T1 12/12, T4 15/15 met |
| 5. No App diagnostic other than CS1591 (D2 = 0) | T1, T2, T3, T4 | covered | met: T1 12/12, T2 17/17, T3 15/15, T4 15/15 met |
| 6. `CODE` digests equal to base | T1, T2, T3, T4 | covered | met: T1 12/12, T2 17/17, T3 15/15, T4 15/15 met |
| 7. Solution build 0/0; tests 238, 1065, 150 | T4 | covered | met: T4 15/15 met, its test criterion on the single-run reading; one reviewer run failed the known-intermittent allocation test (T4 advisory A1) |
| 8. CRLF, tabs, per-file LF, T1 DOC unchanged, each with a must-fail control | T1, T2, T3, T4 | covered | met: T1 12/12, T2 17/17, T3 15/15, T4 15/15 met |
| 9. Diff touches only the 36 owned `.cs` files; no build or lock file | orchestrator: tasks have no git | uncovered, orchestrator's (Gate 2 D3): evidence is `git -C C:/dm-wt/20261208-2034-app-param-docs diff --minimal --numstat 516c652..<tip>` listing exactly the 36 files, and `git -C C:/dm-wt/20261208-2034-app-param-docs status --short` printing nothing before Gate 3, both recorded in this cell | met (orchestrator's row, run at Gate 3 at tip `961eff3`): `git -C C:/dm-wt/20261208-2034-app-param-docs diff --minimal --numstat 516c652..HEAD` listed 36 paths, all `.cs` under `src/DungeonMaster.App/`; matched against the union of `manifest.json` `owns` (36 globs) with `fnmatch`: 0 changed-not-owned, 0 owned-not-changed; control naming `DungeonMaster.App.csproj` and `packages.lock.json` flagged both; `git -C C:/dm-wt/20261208-2034-app-param-docs status --short` printed nothing |
| 10. `.sir/backlog.md` row 41 removed | orchestrator at Gate 3 | uncovered, orchestrator's: the Gate 3 backlog edit, recorded in `report.md` | met (applied after approval): the row opening `2026-12-04 20261204-2106-app-convention-sweep Measure the public members` was removed from `.sir/backlog.md` at Gate 3; `git diff --stat -- .sir/backlog.md` printed 1 insertion and 1 deletion, the insertion being the carried spec-routing row |
| 11. The 19 non-§9 `<param>` blocks re-broken; T-WIDE `FILES=79 PARAMS=171 BLOCKS=171 SINGLE=0` with a must-fail control | T2 (5 sites), T5 (14 sites), T4 (T-WIDE and its control) | covered (added by Gate 2 D2) | met: T2 17/17, T5 24/24, T4 15/15 met |

<!-- Contract operations: one row per declared contract operation. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|

No contract declares an operation. `contracts/doc_shape.py` and `contracts/param_census.py` are instruments, rules whose end state is `applied`, evidenced by the runs each task's criteria quote.
